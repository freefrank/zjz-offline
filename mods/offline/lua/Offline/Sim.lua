-------------------------------------------------------------------------------
-- 无画面战斗模拟（开发 / 训练用，不进正式包）
--
-- 原版 BattleField.run() 每步做的事（反汇编确认）：
--   Battle.Update(interval) → SyncSystem.GetBattleEvents() → 复制 → ClearBattleEvent()
--   → ServerStateManager.receiveFrameEvent(复制品)  ← 画面只吃这条事件流
-- 这里直接 new 一个 Battle，不建 BattleField，自己 Update + 取事件 + 清空，
-- 不渲染，一帧里能跑很多步。
--
-- 注意：Battle 有静态字段（地图尺寸等），模拟只能一局一局跑，不能和正在进行的对战同时跑。
--
--   Sim.New(opts)            建一局；opts 同 Boot.BuildUserList（cfg, seed, me, controller, aiGold...）
--   sim:Step()               跑一步，返回本步事件（opts.events 决定收集多少）
--   Sim.Match(opts)          跑完一局（双方可各挂规则机器人），返回结果
--   Sim.CheckReplay(id)      用战斗记录做确定性校验：无画面重放，事件和原局对比
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local Sim = {}
S.Sim = Sim

local INTERVAL = 0.1            -- BattleField._serverUpdateInterval
Sim.INTERVAL = INTERVAL
local OUT_DIR = "/sdcard/Android/data/com.dygame.fight/files"

local R
local function refl()
    if R then return R end
    local b = S.Boot.refl()
    local BF = b.BF
    local pub = BF.Instance + BF.Public
    local I = typeof("System.Int32")
    local r = { b = b }
    r.update = tolua.getmethod(b.tBattle, "Update", typeof("System.Single"))
    r.pSync = tolua.getproperty(b.tBattle, "SyncSystem", pub)
    r.pEnd = tolua.getproperty(b.tBattle, "BattleEnd", pub)
    r.pWinner = tolua.getproperty(b.tBattle, "Winner", pub)
    r.pFrame = tolua.getproperty(b.tBattle, "FrameCount", pub)
    r.round = tolua.getmethod(b.tBattle, "GetCurrentRound")
    r.tSync = tolua.findtype("BattleManager.BattleSyncSystem")
    r.getEvents = tolua.getmethod(r.tSync, "GetBattleEvents")
    r.clear = tolua.getmethod(r.tSync, "ClearBattleEvent")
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
    r.vz = tolua.getproperty(r.tV3, "vZ", pub)
    -- 战神血量：Battle.LeftGOW / RightGOW → Actor._components 里的 AttriComponent.Get(curHp / maxHp)
    r.pLeftGOW = tolua.getproperty(b.tBattle, "LeftGOW", pub)
    r.pRightGOW = tolua.getproperty(b.tBattle, "RightGOW", pub)
    r.tActor = tolua.findtype("BattleManager.Actor")
    r.fComps = tolua.getfield(r.tActor, "_components", b.F)
    r.tAttri = tolua.findtype("BattleManager.AttriComponent")
    r.tAttriType = tolua.findtype("BattleManager.AttriType")
    local toEnum = tolua.getmethod(tolua.findtype("System.Enum"), "ToObject", typeof("System.Type"), I)
    r.curHp = toEnum:Call(r.tAttriType, 1)
    r.maxHp = toEnum:Call(r.tAttriType, 2)
    r.attriGet = tolua.getmethod(r.tAttri, "Get", r.tAttriType)
    r.arrGet = tolua.getmethod(tolua.findtype("System.Array"), "GetValue", I)
    r.arrLen = tolua.getproperty(tolua.findtype("System.Array"), "Length", pub)
    R = r
    return r
end
Sim.refl = refl

-- 单位的 AttriComponent（找不到返回 nil）
local function attriOf(actor)
    local r = refl()
    if actor == nil then return nil end
    local comps = r.fComps:Get(actor)
    if comps == nil then return nil end
    local n = r.arrLen:Get(comps, nil)
    for i = 0, n - 1 do
        local c = r.arrGet:Call(comps, i)
        if c ~= nil and c:GetType() == r.tAttri then return c end
    end
    return nil
end
Sim.attriOf = attriOf

-------------------------------------------------------------------------------
-- 预热：进程里没进过战斗场景时 Battle.Init 会抛异常（依赖战斗场景留下的静态状态），
-- 先进一局训练赛马上退出。只能在协程里调。
-------------------------------------------------------------------------------
Sim.warm = false
local _bfStart = BattleField.Start
BattleField.Start = function(...)
    Sim.warm = true
    return _bfStart(...)
end

local function scene() return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name end

function Sim.EnsureWarm()
    if Sim.warm then return true end
    S.StartMatch({ cfg = 40007, controller = "native", aiGold = 3, mode = "warmup" })
    local t = 0
    while not S.bootOK and t < 90 do coroutine.wait(0.5); t = t + 0.5 end
    coroutine.wait(1)
    S.currentBot = nil
    pcall(BattleField.restart)
    t = 0
    while scene() ~= "MainScene" and t < 90 do coroutine.wait(0.5); t = t + 0.5 end
    coroutine.wait(2)
    return Sim.warm
end

-------------------------------------------------------------------------------
-- 一局
-------------------------------------------------------------------------------
local SimMT = {}
SimMT.__index = SimMT

-- opts.events: "all" 收集全部事件 | "key" 只收战神血量/结束等关键事件（默认，训练用）| "none"
function Sim.New(opts)
    local r = refl()
    local b = r.b
    local list = S.Boot.BuildUserList(opts)
    local listType = b.pUserList:Get(tolua.createinstance(b.tNF), nil):GetType()
    local I = typeof("System.Int32")
    local bt = tolua.createinstance(b.tBattle)
    local init = tolua.getmethod(b.tBattle, "Init", listType, I, I, I, I)
    local seed = opts.seed or math.random(1, 2000000000)
    init:Call(bt, list, seed, 0, opts.cfg, 1)
    local sim = setmetatable({
        bt = bt, seed = seed, opts = opts, frame = 0, ended = false,
        mode = opts.events or "key", events = {},
        loserGroup = nil, preStep = nil,
    }, SimMT)
    sim.sync = r.pSync:Get(bt, nil)
    return sim
end

local KEY = { [28] = true }

function SimMT:drain()
    local r = refl()
    local fe = r.getEvents:Call(self.sync)
    if fe == nil then return end
    local list = r.pEvents:Get(fe, nil)
    if not r.lCount and list then
        local lt = list:GetType()
        r.lCount = tolua.getproperty(lt, "Count", r.b.BF.Instance + r.b.BF.Public)
        r.lItem = tolua.getmethod(lt, "get_Item", typeof("System.Int32"))
    end
    local n = list and r.lCount:Get(list, nil) or 0
    if n > 0 and self.mode ~= "none" then
        local all = self.mode == "all"
        for i = 0, n - 1 do
            local ev = r.lItem:Call(list, i)
            local t = r.eType:Get(ev, nil)
            if all or KEY[t] then
                local id, i1, f2 = r.eId:Get(ev, nil), r.eI1:Get(ev, nil), r.eF2:Get(ev, nil)
                if t == 28 then
                    self.loserGroup = id
                end
                if all and t ~= 6 then
                    local p = r.ePos:Get(ev, nil)
                    local x = p and r.vx:Get(p, nil) or 0
                    local z = p and r.vz:Get(p, nil) or 0
                    self.events[#self.events + 1] = { self.frame, t, id, i1, f2,
                        math.floor(x * 100) / 100, math.floor(z * 100) / 100, r.eS3:Get(ev, nil) }
                end
            end
        end
    end
    r.clear:Call(self.sync)
end

function SimMT:Step()
    local r = refl()
    if self.preStep then self.preStep(self, self.frame) end
    r.update:Call(self.bt, INTERVAL)
    self:drain()
    self.frame = self.frame + 1
    if r.pEnd:Get(self.bt, nil) then self.ended = true end
    return self.ended
end

function SimMT:Round() return refl().round:Call(self.bt) end
function SimMT:Winner() return refl().pWinner:Get(self.bt, nil) end
-- 战神剩余血量比例（pid 0 = 左边）
function SimMT:GodRate(pid)
    local r = refl()
    self.godAttri = self.godAttri or {}
    local a = self.godAttri[pid]
    if a == nil then
        local ok, v = pcall(function()
            return attriOf((pid == 0 and r.pLeftGOW or r.pRightGOW):Get(self.bt, nil))
        end)
        a = ok and v or false
        self.godAttri[pid] = a
    end
    if not a then return 1 end
    local cur, max = r.attriGet:Call(a, r.curHp), r.attriGet:Call(a, r.maxHp)
    if not max or max <= 0 then return 1 end
    return cur / max
end

-------------------------------------------------------------------------------
-- 跑一局：opts.bots = { [0] = {level=3, params={...}}, [1] = {...} }
-- 没给 bots[1] 时对手用 opts.controller（native = 原版 AI）
-------------------------------------------------------------------------------
local function ruleSide(opts)
    local me = opts.me or {}
    if opts.bots and opts.bots[0] then
        me.buildings = me.buildings or S.Boot.AllBuildings()
        me.skills = me.skills or S.Boot.AllSkills()
        me.king = me.king or 101
        me.runes = me.runes or ""
    end
    return me
end

function Sim.Match(opts)
    local t0 = os.clock()
    opts.me = ruleSide(opts)
    if opts.bots and opts.bots[1] then opts.controller = "rule" end
    local sim = Sim.New(opts)
    local ctxs = {}
    for pid = 0, 1 do
        local bo = opts.bots and opts.bots[pid]
        if bo then
            ctxs[pid] = S.Bot.NewHeadless(sim, pid, bo.level or 3, bo.params, (opts.seed or sim.seed) + pid * 7919, opts.trace)
        end
    end
    local maxFrames = opts.maxFrames or 12000
    -- opts.budget（秒）：在协程里跑时，每用掉这么多 CPU 时间就让出一帧，游戏不卡死
    local budget = opts.budget
    local sliceStart = os.clock()
    while not sim.ended and sim.frame < maxFrames do
        -- 固定 0、1 的顺序（同一步里先后操作会影响结果）
        for pid = 0, 1 do if ctxs[pid] then S.Bot.Tick(ctxs[pid]) end end
        sim:Step()
        if budget and os.clock() - sliceStart > budget then
            coroutine.step()
            sliceStart = os.clock()
        end
    end
    local winner = sim.ended and sim:Winner() or -1
    local res = {
        seed = sim.seed, frames = sim.frame, ended = sim.ended, winner = winner,
        loserGroup = sim.loserGroup, round = sim:Round(),
        god = { sim:GodRate(0), sim:GodRate(1) },
        sec = os.clock() - t0,
        bots = {},
    }
    for pid, ctx in pairs(ctxs) do
        res.bots[pid + 1] = { built = ctx.built, upgraded = ctx.upgraded, heroes = ctx.heroes or 0,
            errors = ctx.errors or 0, lastError = ctx.lastError, trace = ctx.trace }
    end
    if opts.keepSim then res.sim = sim end
    return res
end

-------------------------------------------------------------------------------
-- 确定性校验：战斗记录 → 无画面重放 → 和原局 Lua 收到的事件对比
-- 原局事件经过画面层，只有画面转给 Lua 的类型；这里只比原局里出现过的类型。
-------------------------------------------------------------------------------
local IGNORE = { [25] = true, [6] = true }

-- 画面层转给 Lua 之前会改写个别事件的参数顺序/坐标（对比时还原成同一形式）。
-- 用 Sim.LearnViewMap 从记录里推出来的（逻辑层 → Lua 收到的）：
--   1  单位死亡：  (id, iArg1) 对调
--   33 击杀飘字：  (id, iArg1, fArg2) = 逻辑层的 (iArg1, fArg2, id)
--   27 突破：      坐标被改写，不比坐标
Sim.VIEW_PERM = { [1] = { 4, 3, 5 }, [33] = { 4, 5, 3 } }   -- 新的第 3/4/5 位取逻辑层的第几位
Sim.VIEW_NOPOS = { [27] = true }

local function key(e, fromSim)
    local t = e[2]
    local id, i1, f2, x, z = e[3], e[4], e[5], e[6], e[7]
    local perm = fromSim and Sim.VIEW_PERM[t]
    if perm then id, i1, f2 = e[perm[1]], e[perm[2]], e[perm[3]] end
    if Sim.VIEW_NOPOS[t] then x, z = 0, 0 end
    return string.format("%s|%s|%s|%.3f|%.2f|%.2f|%s", tostring(t), tostring(id), tostring(i1),
        tonumber(f2) or 0, tonumber(x) or 0, tonumber(z) or 0, (e[8] == nil or e[8] == "") and "" or tostring(e[8]))
end

-- 对齐好的两条序列里，按类型找能对上的参数排列（只用于分析画面层改写了什么）
local PERMS = { { 3, 4, 5 }, { 4, 3, 5 }, { 3, 5, 4 }, { 5, 4, 3 }, { 4, 5, 3 }, { 5, 3, 4 } }
function Sim.LearnViewMap(orig, mine)
    local votes = {}
    for i = 1, math.min(#orig, #mine) do
        local o, m = orig[i], mine[i]
        if o[2] == m[2] then
            local t = o[2]
            votes[t] = votes[t] or { n = 0 }
            votes[t].n = votes[t].n + 1
            for pi, p in ipairs(PERMS) do
                if tostring(m[p[1]]) == tostring(o[3]) and tostring(m[p[2]]) == tostring(o[4])
                    and string.format("%.3f", tonumber(m[p[3]]) or 0) == string.format("%.3f", tonumber(o[5]) or 0) then
                    votes[t][pi] = (votes[t][pi] or 0) + 1
                end
            end
        end
    end
    local out = {}
    for t, v in pairs(votes) do
        local best, bestN = nil, -1
        for pi = 1, #PERMS do if (v[pi] or 0) > bestN then best, bestN = pi, v[pi] or 0 end end
        if best ~= 1 or bestN < v.n then out[tostring(t)] = { perm = PERMS[best], hits = bestN, n = v.n } end
    end
    return out
end

function Sim.CheckReplay(id, extraFrames)
    local out_learn = nil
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
    local sim = Sim.New({ cfg = h.cfg, seed = h.seed, events = "all",
        me = { uid = me.uid, king = me.king, runes = me.runes, buildings = me.buildings, skills = me.skills },
        controller = opp.controller or "native", aiGold = opp.gold or 3, aiStrategy = opp.strategy or 1,
        aiKing = opp.king or 101, aiRunes = opp.runes or "" })
    local st = { unhandled = {}, applied = 0 }
    local nextI = 1
    sim.preStep = function(s, frame)
        while nextI <= #rec.inputs and rec.inputs[nextI].f <= frame do
            local inp = rec.inputs[nextI]
            nextI = nextI + 1
            local ok, e = pcall(S.Replay.Apply, inp, st, s.bt)
            if ok then st.applied = st.applied + 1 else st.unhandled[#st.unhandled + 1] = "err:" .. tostring(e) end
        end
    end
    local limit = ((rec.result and rec.result.frames) or 0) + (extraFrames or 600)
    while not sim.ended and sim.frame < limit do sim:Step() end

    -- 对比
    local types = {}
    for _, e in ipairs(rec.events) do if not IGNORE[e[2]] then types[e[2]] = true end end
    local orig, mine = {}, {}
    for _, e in ipairs(rec.events) do if types[e[2]] then orig[#orig + 1] = e end end
    local extraTypes = {}
    for _, e in ipairs(sim.events) do
        if types[e[2]] then mine[#mine + 1] = e
        elseif not IGNORE[e[2]] then extraTypes[tostring(e[2])] = (extraTypes[tostring(e[2])] or 0) + 1 end
    end
    local n, mismatch = math.min(#orig, #mine), nil
    local matched = n
    for i = 1, n do
        if key(orig[i]) ~= key(mine[i], true) then
            matched = i - 1
            mismatch = { index = i, orig = key(orig[i]), sim = key(mine[i], true), origFrame = orig[i][1], simFrame = mine[i][1] }
            break
        end
    end
    if Sim.learn then out_learn = Sim.LearnViewMap(orig, mine) end
    local origWin = rec.result and rec.result.win
    local myID = h.playerID or 0
    local simWin = nil
    if sim.loserGroup then simWin = (sim.loserGroup ~= myID + 1) end
    local out = {
        id = id, origEvents = #orig, simEvents = #mine, matchedPrefix = matched, firstMismatch = mismatch,
        origFrames = rec.result and rec.result.frames, simFrames = sim.frame,
        origWin = origWin, simWin = simWin, winner = sim:Winner(), loserGroup = sim.loserGroup,
        applied = st.applied, inputs = #rec.inputs, unhandled = st.unhandled,
        simOnlyTypes = extraTypes, sec = os.clock() - t0,
        stepsPerSec = sim.frame / math.max(0.001, os.clock() - t0),
        identical = (mismatch == nil and #orig == #mine and simWin == origWin),
        viewMap = out_learn,
        modHash = h.modHash or "vanilla", currentModHash = S.Mods and S.Mods.hash or "vanilla",
    }
    local f = io.open(OUT_DIR .. "/offline_simcheck.json", "w")
    if f then f:write(json.encode(out)); f:close() end
    return out
end

-- 批量：每帧跑一段，避免卡死主线程太久；结果写 files/offline_sim.json
function Sim.Batch(list, outName)
    local state = { total = #list, done = 0, results = {}, running = true }
    Sim.batchState = state
    local function write()
        local f = io.open(OUT_DIR .. "/" .. (outName or "offline_sim.json"), "w")
        if f then f:write(json.encode(state)); f:close() end
    end
    write()
    coroutine.start(function()
        for i, job in ipairs(list) do
            coroutine.step()
            local ok, res = pcall(job.fn or Sim.Match, job.opts or job)
            state.results[i] = ok and res or { error = tostring(res) }
            state.done = i
            write()
        end
        state.running = false
        write()
    end)
    return state
end

return Sim
