-------------------------------------------------------------------------------
-- 移植校验用的“标准答案”（开发用，不进正式包）
--
-- 用战斗记录在设备上无画面重放一局，把 PC 端移植版需要的东西全写出来：
--   users   Battle.Init 收到的 UserData 列表（逐字段）
--   inputs  按帧排好序的操作（和 Replay.Apply 同一套）
--   events  逻辑层原始事件（没经过画面层改写），浮点用 %.9g，能精确还原 float
--   trace   每帧状态：随机数内部状态 + 每个活着单位的位置和血量
-- 输出 files/oracle/<id>.json。PC 端 port/BattleCli 读它逐帧对比，找第一处分歧。
--
--   Oracle.Dump(id, { traceFrames = 3000 })
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local Oracle = {}
S.Oracle = Oracle

local DIR = "/sdcard/Android/data/com.dygame.fight/files/oracle"

local function f9(v)
    if v == nil then return nil end
    return string.format("%.9g", v)
end

local R
local function refl()
    if R then return R end
    local b = S.Boot.refl()
    local pub = b.BF.Instance + b.BF.Public
    local priv = b.BF.Instance + b.BF.NonPublic
    local I = typeof("System.Int32")
    local r = {}
    r.tUD = tolua.findtype("MsgDef.UserData")
    r.ud = {}
    for _, k in ipairs({ "uid", "order", "king_id", "talent_list", "skill_list", "building_list", "is_ai_mode",
        "ai_strategy", "ai_gold_level", "diamond_num", "war_coin_num", "rune_list", "free_card_data" }) do
        r.ud[k] = tolua.getproperty(r.tUD, k, pub)
    end
    r.fRandom = tolua.getfield(b.tBattle, "random", pub)
    r.tBR = tolua.findtype("BattleManager.Random")
    r.fSysRandom = tolua.getfield(r.tBR, "random", priv)
    r.tSR = tolua.findtype("System.Random")
    r.fInext = tolua.getfield(r.tSR, "inext", priv)
    r.fInextp = tolua.getfield(r.tSR, "inextp", priv)
    r.fSeed = tolua.getfield(r.tSR, "SeedArray", priv)
    r.getActor = tolua.getmethod(b.tBattle, "GetActor", I)
    r.tActor = tolua.findtype("BattleManager.Actor")
    r.pTransform = tolua.getproperty(r.tActor, "Transform", pub)
    r.tTC = tolua.findtype("BattleManager.TransformComponent")
    r.pPos = tolua.getproperty(r.tTC, "Position", pub)
    r.tV3 = tolua.findtype("BattleManager.Vector3")
    r.vx = tolua.getfield(r.tV3, "X", pub)
    r.vy = tolua.getfield(r.tV3, "Y", pub)
    r.vz = tolua.getfield(r.tV3, "Z", pub)
    R = r
    return r
end

-- .NET List<T> → Lua 数组
local function items(l)
    if l == nil then return nil end
    local b = S.Boot.refl()
    local t = l:GetType()
    local cnt = tolua.getproperty(t, "Count", b.BF.Instance + b.BF.Public)
    local item = tolua.getmethod(t, "get_Item", typeof("System.Int32"))
    local out = {}
    for i = 0, cnt:Get(l, nil) - 1 do out[#out + 1] = item:Call(l, i) end
    return out
end

local function dumpUsers(list)
    local r = refl()
    local out = {}
    for _, u in ipairs(items(list)) do
        local o = {}
        for k, p in pairs(r.ud) do
            local v = p:Get(u, nil)
            if k:find("_list$") and k ~= "rune_list" then v = items(v) end
            if type(v) == "userdata" then v = tostring(v) end
            o[k] = v
        end
        out[#out + 1] = o
    end
    return out
end

local function rngState(bt)
    local r = refl()
    local br = r.fRandom:Get(bt)
    if br == nil then return "nil" end
    local sr = r.fSysRandom:Get(br)
    if sr == nil then return "nil" end
    local arr = r.fSeed:Get(sr)
    local sum = 0
    local sim = S.Sim.refl()
    local n = sim.arrLen:Get(arr, nil)
    for i = 0, n - 1 do sum = (sum * 31 + sim.arrGet:Call(arr, i)) % 4294967296 end
    return r.fInext:Get(sr) .. "," .. r.fInextp:Get(sr) .. "," .. string.format("%.0f", sum)
end

-- Battle._updateActorList 里的全部单位（按列表顺序，也就是更新顺序）
local function actorsOf(bt)
    local r = refl()
    if not r.fUpd then
        local b = S.Boot.refl()
        r.fUpd = tolua.getfield(b.tBattle, "_updateActorList", b.BF.Instance + b.BF.NonPublic)
        r.pActorID = tolua.getproperty(r.tActor, "ActorID", b.BF.Instance + b.BF.Public)
    end
    return items(r.fUpd:Get(bt)) or {}
end

local function actorState(a)
    local r = refl()
    local s = tostring(r.pActorID:Get(a, nil))
    local ok, tr = pcall(function() return r.pTransform:Get(a, nil) end)
    if ok and tr ~= nil then
        local p = r.pPos:Get(tr, nil)
        s = s .. ":" .. f9(r.vx:Get(p)) .. ":" .. f9(r.vy:Get(p)) .. ":" .. f9(r.vz:Get(p))
    end
    local at = S.Sim.attriOf(a)
    if at ~= nil then
        local sim = S.Sim.refl()
        s = s .. ":" .. f9(sim.attriGet:Call(at, sim.curHp))
    end
    return s
end

function Oracle.Dump(id, opts)
    opts = opts or {}
    local Sim = S.Sim
    local t0 = os.clock()
    local rec = assert(S.Replay.Load(id))
    local h = rec.header
    assert(h.seed and type(h.players) == "table", "record has no seed/players")
    local me, opp = h.players[1], h.players[2]
    for i, inp in ipairs(rec.inputs) do inp._i = i end
    table.sort(rec.inputs, function(x, y)
        if x.f ~= y.f then return x.f < y.f end
        return x._i < y._i
    end)
    local bopts = { cfg = h.cfg, seed = h.seed, events = "none",
        me = { uid = me.uid, king = me.king, runes = me.runes, buildings = me.buildings, skills = me.skills },
        controller = opp.controller or "native", aiGold = opp.gold or 3, aiStrategy = opp.strategy or 1,
        aiKing = opp.king or 101, aiRunes = opp.runes or "" }
    local users = dumpUsers(S.Boot.BuildUserList(bopts))
    local sim = Sim.New(bopts)

    local events, trace, live = {}, {}, {}
    local sr = Sim.refl()
    local fe0
    local nextI = 1
    local st = { unhandled = {}, applied = 0 }
    local traceFrames = opts.traceFrames or 100000
    local limit = ((rec.result and rec.result.frames) or 0) + (opts.extraFrames or 600)
    while not sim.ended and sim.frame < limit do
        local frame = sim.frame
        while nextI <= #rec.inputs and rec.inputs[nextI].f <= frame do
            local inp = rec.inputs[nextI]
            nextI = nextI + 1
            local ok, e = pcall(S.Replay.Apply, inp, st, sim.bt)
            if ok then st.applied = st.applied + 1 else st.unhandled[#st.unhandled + 1] = "err:" .. tostring(e) end
        end
        sr.update:Call(sim.bt, Sim.INTERVAL)
        -- 事件：全部原样
        local fe = sr.getEvents:Call(sim.sync)
        local list = fe and sr.pEvents:Get(fe, nil)
        if list then
            if not sr.lCount then
                local lt = list:GetType()
                sr.lCount = tolua.getproperty(lt, "Count", S.Boot.refl().BF.Instance + S.Boot.refl().BF.Public)
                sr.lItem = tolua.getmethod(lt, "get_Item", typeof("System.Int32"))
            end
            for i = 0, sr.lCount:Get(list, nil) - 1 do
                local ev = sr.lItem:Call(list, i)
                local t = sr.eType:Get(ev, nil)
                local eid = sr.eId:Get(ev, nil)
                local p = sr.ePos:Get(ev, nil)
                local x, y, z
                if p then
                    x = f9(sr.vx:Get(p, nil)); z = f9(sr.vz:Get(p, nil))
                    local vy = tolua.getproperty(sr.tV3, "vY", S.Boot.refl().BF.Instance + S.Boot.refl().BF.Public)
                    y = f9(vy:Get(p, nil))
                end
                events[#events + 1] = { frame, t, eid, sr.eI1:Get(ev, nil), f9(sr.eF2:Get(ev, nil)), x, y, z,
                    sr.eS3:Get(ev, nil) }
                if t == 0 then live[eid] = true end
                if t == 28 then sim.loserGroup = eid end
            end
        end
        sr.clear:Call(sim.sync)
        if frame < traceFrames then
            local parts = { rngState(sim.bt) }
            for _, a in ipairs(actorsOf(sim.bt)) do parts[#parts + 1] = actorState(a) end
            trace[#trace + 1] = table.concat(parts, " ")
        end
        sim.frame = sim.frame + 1
        if sr.pEnd:Get(sim.bt, nil) then sim.ended = true end
        if opts.budget and sim.frame % 50 == 0 then coroutine.step() end
    end
    local out = {
        id = id, cfg = h.cfg, seed = h.seed, ai = 0, gameMode = 1, interval = Sim.INTERVAL,
        users = users, inputs = rec.inputs, events = events, trace = trace,
        frames = sim.frame, ended = sim.ended, loserGroup = sim.loserGroup, winner = sim:Winner(),
        applied = st.applied, unhandled = st.unhandled, sec = os.clock() - t0,
        modHash = S.Mods and S.Mods.hash or "vanilla",
    }
    os.execute("mkdir -p " .. DIR .. " && chmod 777 " .. DIR)
    local path = DIR .. "/" .. id .. ".json"
    local f = assert(io.open(path, "w"))
    f:write(json.encode(out))
    f:close()
    os.execute("chmod 666 " .. path)
    return { path = path, frames = sim.frame, events = #events, sec = out.sec, applied = st.applied,
        unhandled = #st.unhandled, loserGroup = sim.loserGroup }
end

return Oracle
