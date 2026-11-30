-------------------------------------------------------------------------------
-- 战斗跑在 C# 移植版上（port/BattleNative → libzjzbattle.so，LuaJIT ffi 调用）
--
-- 原版 BattleField.run() 每步：Battle.Update(0.1) → 复制 SyncSystem 的事件 → ClearBattleEvent
--   → 若 _connected：ServerStateManager.receiveFrameEvent(复制品)，队列非空则 _startSync = true。
-- 画面只吃这条事件流。移植版模式下 Lockstep 每步改调 Port.Step：.so 跑一步，
-- 用它的事件拼出同样的 MsgDef.SyncFrameEvent 交给 receiveFrameEvent。
--
-- 操作：Recorder 包装的 CustomHelper.PlaceBuilding/UpgradeBuilding/SendFightMsg、规则机器人、重放注入，
-- 都转成 Recorder 记录格式 {t, p, a} 交给 .so（zjz_input），不再进原版 BattleField 的处理函数。
-- IL2CPP 的 Battle 照样建好放在 BattleField._battleManager（界面代码判空用），但不推进；
-- Port.shadow = true 时同步推进它，逐帧逐条比对两边的逻辑事件（校验用，结果写 files/port_shadow.json）。
--
-- 开关：Port.enabled（存档 save.engine = "il2cpp" 时关闭）。加载或初始化失败自动走原版。
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"
local okffi, ffi = pcall(require, "ffi")

local Port = {}
S.Port = Port

Port.enabled = true          -- 新对局用移植版
Port.shadow = false          -- 同时推进原版 Battle 并比对（开发/校验用）
Port.active = false          -- 当前对局在移植版上
Port.ABI = 1

local EXT = "/sdcard/Android/data/com.dygame.fight/files"
pcall(function() EXT = UnityEngine.Application.persistentDataPath end)
local INTERNAL = "/data/data/com.dygame.fight/files"   -- /sdcard 不能执行 .so，开发包从这里加载
local DEV_SO = EXT .. "/native/libzjzbattle.so"

-- 移植版读取的配置（DataBaseConfig 路径的文件名）
local CONFIGS = { "AIstrategy.json", "BGM.json", "BattleConfig.json", "BuffCfg.json", "Building.json",
    "EffectConfig.json", "Guild_AI.json", "HeadConfig.json", "MagicCfg.json", "Mercenary.json", "PVE.json",
    "ProjectileCfg.json", "RuneConfig.json", "ST.json", "ShowDesc.json", "SkillCfg.json", "SoundAtkMelee.json",
    "SystemSound.json", "TargetCfg.json", "Title.json", "Tower.json", "TriggerConditionCfg.json", "Unit.json",
    "WarBoss.json", "const_def.json" }

if okffi then
    ffi.cdef [[
typedef struct { int type, id, iArg1; float fArg2; int hasPos; float x, y, z; int sOff, sLen; } zjz_event;
int zjz_version(void);
const char* zjz_last_error(void);
const char* zjz_result(void);
int zjz_set_config(const char* name, int nlen, const char* text, int tlen);
int zjz_reset_configs(void);
int zjz_begin(const char* json, int len);
int zjz_input(const char* json, int len);
int zjz_step(float dt);
zjz_event* zjz_events(void);
const char* zjz_strings(void);
int zjz_query(const char* json, int len);
int zjz_selftest(int kind);
]]
end

local function lastError(lib)
    local p = lib.zjz_last_error()
    return p ~= nil and ffi.string(p) or "?"
end

local function copyFile(src, dst)
    local f = io.open(src, "rb")
    if not f then return false end
    local data = f:read("*a")
    f:close()
    local o = io.open(dst, "wb")
    if not o then return false end
    o:write(data)
    o:close()
    return true
end

-- 开发包：优先用 files/native/ 里推上来的 .so（复制到内部存储再加载）；否则用 APK 自带的 lib/arm64-v8a
function Port.Load()
    if Port.lib then return Port.lib end
    if Port.loadError then return nil, Port.loadError end
    if not okffi then Port.loadError = "no ffi"; return nil, Port.loadError end
    local lib, errs = nil, {}
    local dev = S.Sim or S.Oracle or S.Train          -- 开发包才有的模块（正式包排除）
    if dev and copyFile(DEV_SO, INTERNAL .. "/libzjzbattle.so") then
        local ok, l = pcall(ffi.load, INTERNAL .. "/libzjzbattle.so")
        if ok then lib = l; Port.source = "dev" else errs[#errs + 1] = tostring(l) end
    end
    if not lib then
        local ok, l = pcall(ffi.load, "zjzbattle")
        if ok then lib = l; Port.source = "apk" else errs[#errs + 1] = tostring(l) end
    end
    if not lib then
        Port.loadError = table.concat(errs, "; ")
        return nil, Port.loadError
    end
    local v = lib.zjz_version()
    if v ~= Port.ABI then
        Port.loadError = "ABI " .. tostring(v) .. ", want " .. Port.ABI
        return nil, Port.loadError
    end
    local st = { lib.zjz_selftest(1), lib.zjz_selftest(2), lib.zjz_selftest(3) }
    if st[1] ~= 1 or st[2] ~= 2 or st[3] ~= 3 then
        Port.loadError = "selftest " .. table.concat(st, ",")
        return nil, Port.loadError
    end
    Port.lib = lib            -- 不能卸载：句柄留到进程结束
    S.log("battle core loaded (" .. Port.source .. ")")
    return lib
end

-- 配置文本取游戏自己的缓存（模组已经合并进去），模组变了才重新传
function Port.SyncConfigs()
    local lib = assert(Port.Load())
    local key = (S.Mods and S.Mods.hash) or "vanilla"
    if Port.cfgKey == key then return end
    local n = 0
    for _, name in ipairs(CONFIGS) do
        local ok, t = pcall(CustomHelper.ReadConfig, name)
        if ok and type(t) == "string" and #t > 0 then
            if lib.zjz_set_config(name, #name, t, #t) ~= 0 then error("set_config " .. name .. ": " .. lastError(lib)) end
            n = n + 1
        end
    end
    lib.zjz_reset_configs()
    Port.cfgKey = key
    S.log("battle core configs: " .. n .. " (" .. key .. ")")
end

-------------------------------------------------------------------------------
-- 反射
-------------------------------------------------------------------------------
local R
local function refl()
    if R then return R end
    local b = S.Boot.refl()
    local pub = b.BF.Instance + b.BF.Public
    local r = { b = b }
    r.tFE = tolua.findtype("MsgDef.SyncFrameEvent")
    r.pEvents = tolua.getproperty(r.tFE, "events", pub)
    r.tEv = tolua.findtype("MsgDef.SyncEvent")
    r.eType = tolua.getproperty(r.tEv, "eventType", pub)
    r.eId = tolua.getproperty(r.tEv, "id", pub)
    r.eI1 = tolua.getproperty(r.tEv, "iArg1", pub)
    r.eF2 = tolua.getproperty(r.tEv, "fArg2", pub)
    r.ePos = tolua.getproperty(r.tEv, "pos", pub)
    r.eS3 = tolua.getproperty(r.tEv, "sArg3", pub)
    r.tV3 = tolua.findtype("MsgDef.Vector3")
    r.vx = tolua.getproperty(r.tV3, "vX", pub)
    r.vy = tolua.getproperty(r.tV3, "vY", pub)
    r.vz = tolua.getproperty(r.tV3, "vZ", pub)
    r.fPause = tolua.getfield(b.tBF, "_isPause", b.F)
    r.fConnected = tolua.getfield(b.tBF, "_connected", b.F)
    r.fSSM = tolua.getfield(b.tBF, "_serverStateManager", b.F)
    r.fStartSync = tolua.getfield(b.tBF, "_startSync", b.F)
    r.tSSM = tolua.findtype("ServerStateManager")
    r.receive = tolua.getmethod(r.tSSM, "receiveFrameEvent", r.tFE)
    r.pQueue = tolua.getproperty(r.tSSM, "ServerEventFrameQueue", pub)
    -- 校验用：原版 Battle 一步
    r.update = tolua.getmethod(b.tBattle, "Update", typeof("System.Single"))
    r.pSync = tolua.getproperty(b.tBattle, "SyncSystem", pub)
    r.tSync = tolua.findtype("BattleManager.BattleSyncSystem")
    r.getEvents = tolua.getmethod(r.tSync, "GetBattleEvents")
    r.clear = tolua.getmethod(r.tSync, "ClearBattleEvent")
    R = r
    return r
end
Port.refl = refl

local function listAccess(list)
    local r = refl()
    if not r.lAdd then
        local lt = list:GetType()
        r.lAdd = tolua.getmethod(lt, "Add", r.tEv)
        r.lCount = tolua.getproperty(lt, "Count", r.b.BF.Instance + r.b.BF.Public)
        r.lItem = tolua.getmethod(lt, "get_Item", typeof("System.Int32"))
    end
    return r
end

-- .NET List<T> → Lua 数组
local function items(l)
    if l == nil then return {} end
    local b = S.Boot.refl()
    local t = l:GetType()
    local cnt = tolua.getproperty(t, "Count", b.BF.Instance + b.BF.Public)
    local item = tolua.getmethod(t, "get_Item", typeof("System.Int32"))
    local out = {}
    for i = 0, cnt:Get(l, nil) - 1 do out[#out + 1] = item:Call(l, i) end
    return out
end

-- MsgDef.UserData 列表 → JSON（和 Offline/Oracle.lua 同样逐字段）
local UD_FIELDS = { "uid", "order", "king_id", "talent_list", "skill_list", "building_list", "is_ai_mode",
    "ai_strategy", "ai_gold_level", "diamond_num", "war_coin_num", "rune_list", "free_card_data" }
function Port.DumpUsers(list)
    local b = S.Boot.refl()
    local pub = b.BF.Instance + b.BF.Public
    local out = {}
    for _, u in ipairs(items(list)) do
        local o = {}
        for _, k in ipairs(UD_FIELDS) do
            local v = tolua.getproperty(b.tUD, k, pub):Get(u, nil)
            if k:find("_list$") and k ~= "rune_list" then v = items(v) end
            if type(v) == "userdata" then v = tostring(v) end
            o[k] = v
        end
        out[#out + 1] = o
    end
    return out
end

-------------------------------------------------------------------------------
-- 对局
-------------------------------------------------------------------------------
local function call(fn, s) return fn(s, #s) end

-- list：传给原版 Battle.Init 的同一份 user_list；cfg：BattleConfig ID
function Port.Begin(list, seed, cfg, opts)
    local lib = assert(Port.Load())
    Port.SyncConfigs()
    local users = Port.DumpUsers(list)
    local head = json.encode({ users = users, seed = seed, ai = 0, cfg = cfg, gameMode = 1 })
    if call(lib.zjz_begin, head) ~= 0 then error("zjz_begin: " .. lastError(lib)) end
    local bc = (require "Data/BattleData").configs["BattleCfg"][tostring(cfg)] or {}
    Port.winTypes, Port.loseTypes = {}, {}
    for _, v in ipairs(bc.WinType or { 1 }) do Port.winTypes[tonumber(v)] = true end
    for _, v in ipairs(bc.LoseType or { 1 }) do Port.loseTypes[tonumber(v)] = true end
    Port.frame = 0
    Port.active = true
    Port.failed = nil
    Port.stats = { steps = 0, events = 0, ms = 0 }
    Port.shadowOn = Port.shadow and not (opts and opts.noShadow)
    Port.report = Port.shadowOn and { frames = 0, events = 0, mismatches = 0, first = {}, inputs = {} } or nil
    return true
end

function Port.End(reason)
    if not Port.active then return end
    Port.active = false
    if Port.report then
        Port.report.reason = reason
        Port.report.stats = Port.stats
        pcall(function()
            local f = io.open(EXT .. "/port_shadow.json", "w")
            f:write(json.encode(Port.report))
            f:close()
        end)
        S.log(string.format("port shadow: %d frames, %d events, %d mismatches", Port.report.frames,
            Port.report.events, Port.report.mismatches))
    end
end

-- 一条操作（Recorder 格式）。返回 1 生效 / 0 被拒（钱不够等）
function Port.Input(inp)
    local lib = Port.lib
    local s = json.encode(inp)
    local r = call(lib.zjz_input, s)
    if r < 0 then logError("[Offline] port input " .. s .. ": " .. lastError(lib)) end
    if Port.report then
        local t = Port.report.inputs
        if #t < 400 then t[#t + 1] = { f = Port.frame, inp = inp, r = r } end
    end
    return r
end

-- 界面操作：给移植版；校验模式下原版也照常收到（走 C# 原来的处理函数）
function Port.FromUI(inp, orig, ...)
    Port.Input(inp)
    if Port.shadowOn then return orig(...) end
end

function Port.Query(q)
    local lib = Port.lib
    local s = json.encode(q)
    local n = call(lib.zjz_query, s)
    if n < 0 then error("zjz_query " .. s .. ": " .. lastError(lib)) end
    local o = json.decode(ffi.string(lib.zjz_result(), n))
    for k, v in pairs(o) do if v == json.null then o[k] = nil end end
    return o
end

function Port.PlayerState(pid) return Port.Query({ q = "player", p = pid }) end
function Port.BattleState() return Port.Query({ q = "battle" }) end

-------------------------------------------------------------------------------
-- 一步
-------------------------------------------------------------------------------
local function eq(a, b) return a == b or (a ~= a and b ~= b) end   -- NaN 相等

-- 原版 Battle 也走一步，逐条比对
local function shadowStep(bt, evs, n, pool, interval)
    local r = refl()
    local rep = Port.report
    r.update:Call(bt, interval)
    local sync = r.pSync:Get(bt, nil)
    local fe = r.getEvents:Call(sync)
    local list = fe and r.pEvents:Get(fe, nil)
    local m = 0
    if list then listAccess(list); m = r.lCount:Get(list, nil) end
    local bad = nil
    if m ~= n then bad = string.format("count il2cpp %d port %d", m, n) end
    for i = 0, math.min(m, n) - 1 do
        if bad then break end
        local ev = r.lItem:Call(list, i)
        local e = evs[i]
        local t, id, i1, f2 = r.eType:Get(ev, nil), r.eId:Get(ev, nil), r.eI1:Get(ev, nil), r.eF2:Get(ev, nil)
        local p = r.ePos:Get(ev, nil)
        local s3 = r.eS3:Get(ev, nil)
        local ps = (e.sLen >= 0) and ffi.string(pool + e.sOff, e.sLen) or nil
        local same = t == e.type and id == e.id and i1 == e.iArg1 and eq(f2, e.fArg2)
            and ((p == nil) == (e.hasPos == 0)) and s3 == ps
        if same and p ~= nil then
            same = eq(r.vx:Get(p, nil), e.x) and eq(r.vy:Get(p, nil), e.y) and eq(r.vz:Get(p, nil), e.z)
        end
        if not same then
            bad = string.format("#%d il2cpp %s|%s|%s|%.9g|%s|%s  port %d|%d|%d|%.9g|%s|%s", i, tostring(t), tostring(id),
                tostring(i1), f2 or 0, p and string.format("%.9g,%.9g,%.9g", r.vx:Get(p, nil), r.vy:Get(p, nil),
                r.vz:Get(p, nil)) or "nil", tostring(s3), e.type, e.id, e.iArg1, e.fArg2,
                e.hasPos ~= 0 and string.format("%.9g,%.9g,%.9g", e.x, e.y, e.z) or "nil", tostring(ps))
        end
    end
    r.clear:Call(sync)
    rep.frames = rep.frames + 1
    rep.events = rep.events + n
    if bad then
        rep.mismatches = rep.mismatches + 1
        if #rep.first < 20 then rep.first[#rep.first + 1] = "f" .. Port.frame .. " " .. bad end
        if rep.mismatches == 1 then logError("[Offline] port shadow mismatch f" .. Port.frame .. ": " .. bad) end
    end
end

Port._shadowStep = shadowStep   -- Offline/PortCheck 无画面比对也用

-- 代替 BattleField.run()（Lockstep 调用）
function Port.Step(bf, interval)
    local r = refl()
    local lib = Port.lib
    if r.fPause:Get(bf) then return end
    local t0 = os.clock()
    local n = lib.zjz_step(interval)
    if n < 0 then error("zjz_step: " .. lastError(lib)) end
    local evs = lib.zjz_events()
    local pool = lib.zjz_strings()
    local fe = tolua.createinstance(r.tFE)
    local list = r.pEvents:Get(fe, nil)
    listAccess(list)
    for i = 0, n - 1 do
        local e = evs[i]
        local ev = tolua.createinstance(r.tEv)
        r.eType:Set(ev, e.type, nil)
        r.eId:Set(ev, e.id, nil)
        r.eI1:Set(ev, e.iArg1, nil)
        r.eF2:Set(ev, e.fArg2, nil)
        if e.hasPos ~= 0 then
            local v = tolua.createinstance(r.tV3)
            r.vx:Set(v, e.x, nil)
            r.vy:Set(v, e.y, nil)
            r.vz:Set(v, e.z, nil)
            r.ePos:Set(ev, v, nil)
        end
        if e.sLen >= 0 then r.eS3:Set(ev, ffi.string(pool + e.sOff, e.sLen), nil) end
        r.lAdd:Call(list, ev)
    end
    Port.frame = Port.frame + 1
    if Port.shadowOn then
        local bt = r.b.fBM:Get(bf)
        local ok, err = pcall(shadowStep, bt, evs, n, pool, interval)
        if not ok then
            logError("[Offline] port shadow: " .. tostring(err))
            Port.shadowOn = false
        end
    end
    if r.fConnected:Get(bf) then
        local ssm = r.fSSM:Get(bf)
        r.receive:Call(ssm, fe)
        local q = r.pQueue:Get(ssm, nil)
        if q ~= nil then
            r.qCount = r.qCount or tolua.getproperty(q:GetType(), "Count", r.b.BF.Instance + r.b.BF.Public)
            if r.qCount:Get(q, nil) > 0 then r.fStartSync:Set(bf, true) end
        end
    end
    local st = Port.stats
    st.steps = st.steps + 1
    st.events = st.events + n
    st.ms = st.ms + (os.clock() - t0) * 1000
end

-------------------------------------------------------------------------------
-- 原版 syncBattleEvent 在胜负条件含 2（突破）时，收到事件 27 会直接调 _battleManager.BattleOver(1/2)
-- （BattleField.c syncBattleEvent case 0x1b）。移植版要在同一时刻收到同样的调用。
-------------------------------------------------------------------------------
local _syncing = BattleField.Syncing
BattleField.Syncing = function(mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...)
    local res = { _syncing(mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...) }
    if Port.active and eventType == 27 and (Port.winTypes[2] or Port.loseTypes[2]) then
        pcall(function()
            local x = math.floor(pos.x)
            if x == 1 and Port.winTypes[2] then Port.Input({ t = "over", p = 0, a = { group = 1 } }) end
            if x == 2 and Port.loseTypes[2] then Port.Input({ t = "over", p = 0, a = { group = 2 } }) end
        end)
    end
    return unpack(res)
end

-- 开关：存档 save.engine = "il2cpp" 用原版，其余（默认）用移植版
function Port.SetEngine(name)
    if S.save then S.save.engine = name; pcall(S.Persist) end
end

function Port.Enabled()
    if S.save and S.save.engine == "il2cpp" then return false end
    return Port.enabled
end

return Port
