-------------------------------------------------------------------------------
-- 机器人对战改走原版 PvP 初始化：Battle.Init(user_list, ...)
-- 这样玩家的战神、符文、法术、兵种和 AI 的策略/经济等级都能传进 C# 战斗。
--
-- C# BattleField.Start 先调 Lua BattleField.Start，再 new Battle() 并 Init(null)，
-- 然后 InvokeRepeating("run")。实测下一帧 run 还没跑（0 单位、0 帧），
-- 所以在下一帧用反射换成我们初始化的 Battle。失败就保留原来的。
-------------------------------------------------------------------------------
local S = OfflineServer
local battleData = require "Data/BattleData"

local Boot = {}
S.Boot = Boot
Boot.enabled = true

local R          -- 反射缓存
local function refl()
    if R then return R end
    require "tolua.reflection"
    tolua.loadassembly("Assembly-CSharp")
    local BF = require "System.Reflection.BindingFlags"
    local F = BF.Instance + BF.NonPublic + BF.Public
    local r = { BF = BF, F = F }
    r.tBF = tolua.findtype("BattleField")
    r.tBattle = tolua.findtype("BattleManager.Battle")
    r.tPlayer = tolua.findtype("BattleManager.Player")
    r.tNF = tolua.findtype("MsgDef.NewFight")
    r.tUD = tolua.findtype("MsgDef.UserData")
    r.inst = tolua.getproperty(r.tBF, "Instance", BF.Static + BF.Public)
    r.fBM = tolua.getfield(r.tBF, "_battleManager", F)
    r.fIdx = tolua.getfield(r.tBF, "_syncFrameIndex", F)
    r.fUnits = tolua.getfield(r.tBF, "_battleUnits", F)
    r.pPlayerID = tolua.getproperty(r.tBF, "PlayerID", BF.Instance + BF.Public)
    r.pUserList = tolua.getproperty(r.tNF, "user_list", BF.Instance + BF.Public)
    r.gp = tolua.getmethod(r.tBattle, "GetPlayer", typeof("System.Int32"))
    r.pGod = tolua.getproperty(r.tPlayer, "GodID", BF.Instance + BF.Public)
    r.fGod = tolua.getfield(r.tPlayer, "_godID", F)
    R = r
    return r
end
Boot.refl = refl

local function count(o)
    local r = refl()
    return tolua.getproperty(o:GetType(), "Count", r.BF.Instance + r.BF.Public):Get(o, nil)
end

local function setProp(obj, t, name, value)
    local r = refl()
    tolua.getproperty(t, name, r.BF.Instance + r.BF.Public):Set(obj, value, nil)
end

local function addAll(list, values)
    local add = tolua.getmethod(list:GetType(), "Add", typeof("System.Int32"))
    for _, v in ipairs(values) do add:Call(list, tonumber(v)) end
end

local function getList(obj, t, name)
    local r = refl()
    return tolua.getproperty(t, name, r.BF.Instance + r.BF.Public):Get(obj, nil)
end

-- 玩家可用兵种：拥有、非皮肤、已上线，按卡池禁用过滤
function Boot.PlayerBuildings()
    local cfg = battleData.configs["BuildingCfg"]
    local sm = require("DYGame/SoldierFacade/Mediator/SoldierMediator")
    local bl = UserData.train_data.building_list or {}
    local cp = UserData.train_data.card_pool_data or {}
    local banned = {}
    for _, list in pairs(cp) do
        if type(list) == "table" then for id, _ in pairs(list) do banned[tostring(id)] = true end end
    end
    local out = {}
    for id, b in pairs(cfg) do
        id = tostring(id)
        if bl[id] and not banned[id] and tonumber(b.IfUnlock) == 1 and tonumber(b.IfBaseBuild) == 1
            and tostring(b.BaseSkin) == id and b.CostLv < 100 and b.UnitRace ~= 9 then
            out[#out + 1] = id
        end
    end
    table.sort(out)
    return out
end

-- 机器人用：全部基础兵种 / 全部法术
function Boot.AllBuildings()
    local out = {}
    for id, b in pairs(battleData.configs["BuildingCfg"]) do
        id = tostring(id)
        if tonumber(b.IfUnlock) == 1 and tonumber(b.IfBaseBuild) == 1 and tostring(b.BaseSkin) == id
            and b.CostLv < 100 and b.UnitRace ~= 9 then out[#out + 1] = id end
    end
    table.sort(out)
    return out
end

function Boot.AllSkills()
    local out = {}
    for id, _ in pairs(battleData.configs["MagicCfg"] or {}) do out[#out + 1] = tostring(id) end
    table.sort(out)
    return out
end

function Boot.PlayerSkills()
    local out = {}
    for id, _ in pairs(UserData.train_data.skill_list or {}) do out[#out + 1] = tostring(id) end
    table.sort(out)
    return out
end

-- 当前符文页 -> rune_list JSON；没有符文数据就给空串
function Boot.RuneList()
    if S.RuneListJson then
        local ok, s = pcall(S.RuneListJson)
        if ok and s then return s end
    end
    return ""
end

-- opts: { cfg=BattleConfigID, aiGold=3, aiKing=101 }
function Boot.BuildUserList(opts)
    local r = refl()
    local nf = tolua.createinstance(r.tNF)
    local list = r.pUserList:Get(nf, nil)

    -- opts.me：重放时用记录里的玩家配置
    local mo = opts.me or {}
    local myKing = mo.king or tonumber(UserData.train_data.cur_king_id) or 101
    local myRunes = mo.runes or Boot.RuneList()
    local myBuildings = mo.buildings or Boot.PlayerBuildings()
    local mySkills = mo.skills or Boot.PlayerSkills()
    local me = tolua.createinstance(r.tUD)
    setProp(me, r.tUD, "uid", mo.uid or UserData.basic_data.uid or 10001)
    setProp(me, r.tUD, "order", 0)
    setProp(me, r.tUD, "king_id", myKing)
    setProp(me, r.tUD, "is_ai_mode", 0)
    setProp(me, r.tUD, "ai_gold_level", 3)
    setProp(me, r.tUD, "rune_list", myRunes)
    setProp(me, r.tUD, "free_card_data", "")
    addAll(getList(me, r.tUD, "building_list"), myBuildings)
    addAll(getList(me, r.tUD, "skill_list"), mySkills)

    local ai = tolua.createinstance(r.tUD)
    setProp(ai, r.tUD, "uid", 2)
    setProp(ai, r.tUD, "order", 1)
    setProp(ai, r.tUD, "king_id", opts.aiKing or 101)
    setProp(ai, r.tUD, "rune_list", opts.aiRunes or "")
    setProp(ai, r.tUD, "free_card_data", "")
    if opts.controller == "rule" then
        -- 规则机器人：普通玩家身份，全兵种全法术，由 Offline/Bot 操作
        setProp(ai, r.tUD, "is_ai_mode", 0)
        setProp(ai, r.tUD, "ai_gold_level", 3)
        addAll(getList(ai, r.tUD, "building_list"), Boot.AllBuildings())
        addAll(getList(ai, r.tUD, "skill_list"), Boot.AllSkills())
    else
        setProp(ai, r.tUD, "is_ai_mode", 1)
        setProp(ai, r.tUD, "ai_gold_level", opts.aiGold or 3)
        setProp(ai, r.tUD, "ai_strategy", opts.aiStrategy or 1)
    end

    local add = tolua.getmethod(list:GetType(), "Add", r.tUD)
    add:Call(list, me)
    add:Call(list, ai)
    Boot.lastDesc = {
        [1] = { uid = mo.uid or UserData.basic_data.uid, name = UserData.basic_data.name, ai = false,
            king = myKing, runes = myRunes, buildings = myBuildings, skills = mySkills },
        [2] = { uid = 2, ai = true, king = opts.aiKing or 101, gold = opts.aiGold or 3,
            strategy = opts.aiStrategy or 1, runes = opts.aiRunes or "", controller = opts.controller or "native" },
    }
    return list
end

-- 阵营与玩家 ID（C# Start 的 AI 分支做的第一件事），返回传给 Init 的 ai 参数
function Boot.SetupGroup(bf)
    local r = refl()
    local pub = r.BF.Instance + r.BF.Public
    local testGroup = tolua.getfield(r.tBF, "testGroup", pub):Get(bf)
    tolua.getproperty(r.tBF, "Mygroup", pub):Set(bf, testGroup, nil)
    local toInt = tolua.getmethod(tolua.findtype("System.Convert"), "ToInt32", typeof("System.Object"))
    if toInt:Call(testGroup) == 2 then
        r.pPlayerID:Set(bf, 1, nil)
        return 1
    end
    r.pPlayerID:Set(bf, 0, nil)
    return 2
end

-- C# BattleField.Start 在 AImode=true 时做的事，这里照做，只是 Init 传入 user_list
-- plain=true：不传玩家数据，Init(null) 走原版 initLocalBattle（兜底用）
function Boot.Start(opts, plain)
    if Boot.forceFail == "early" and not plain then error("forced failure (early)") end
    local r = refl()
    local BF = r.BF
    local bf = r.inst:Get(nil, nil)
    if not bf then return false, "no BattleField" end
    if r.fBM:Get(bf) then return false, "battle already created" end
    local pub = BF.Instance + BF.Public

    local ai = Boot.SetupGroup(bf)

    -- 胜负条件
    local list = (not plain) and Boot.BuildUserList(opts) or nil
    local listType = r.pUserList:Get(tolua.createinstance(r.tNF), nil):GetType()
    local intListType = getList(tolua.createinstance(r.tUD), r.tUD, "building_list"):GetType()
    local cfg = battleData.configs["BattleCfg"][tostring(opts.cfg)] or {}
    local function intList(values)
        local l = tolua.createinstance(intListType)
        addAll(l, values or {})
        return l
    end
    tolua.getfield(r.tBF, "winTypes", r.F):Set(bf, intList(cfg.WinType or { 1 }))
    tolua.getfield(r.tBF, "loseTypes", r.F):Set(bf, intList(cfg.LoseType or { 1 }))

    -- 战斗
    local b = tolua.createinstance(r.tBattle)
    local init = tolua.getmethod(r.tBattle, "Init", listType, typeof("System.Int32"),
        typeof("System.Int32"), typeof("System.Int32"), typeof("System.Int32"))
    local seed = opts.seed or math.random(1, 2000000000)
    init:Call(b, list, seed, plain and ai or 0, opts.cfg, 1)
    r.fBM:Set(bf, b)
    tolua.getfield(r.tBF, "AImode", pub):Set(bf, true)
    -- 移植版（Offline/Port）：同一份 user_list、种子、配置在 .so 里再建一局，之后由它推进；
    -- 原版 Battle 留在 _battleManager 不推进（Port.shadow 时同步推进做比对）。失败就用原版。
    if S.Port then S.Port.End("new battle") end
    if S.Port and not plain and S.Port.Enabled() then
        local okp, errp = pcall(S.Port.Begin, list, seed, opts.cfg, opts)
        if not okp then
            S.Port.active = false
            logError("[Offline] battle core unavailable, using il2cpp: " .. tostring(errp))
        end
    end
    if S.Recorder and not opts.replay then
        pcall(S.Recorder.Start, { mode = tostring(S.currentBot), cfg = opts.cfg, seed = seed, gameMode = 1,
            players = (not plain) and Boot.lastDesc or nil, plain = plain or nil, playerID = r.pPlayerID:Get(bf, nil),
            engine = (S.Port and S.Port.active) and "port" or "il2cpp" })
    end
    tolua.getfield(r.tBF, "BattleDataID", pub):Set(bf, opts.cfg)

    if Boot.forceFail == "late" and not plain then error("forced failure (late)") end
    local interval = tolua.getfield(r.tBF, "_serverUpdateInterval", r.F):Get(bf)
    -- 不用 C# 的 InvokeRepeating("run")：由 Lua 逐步调用 run()（Offline/Lockstep），
    -- 每一步都有确定的步号，操作记在步号上，重放时在同一步之前注入（联机帧同步也用这个）
    if S.Lockstep then
        S.Lockstep.Start(bf, interval)
    else
        tolua.getmethod(r.tBF, "InvokeRepeating", typeof("System.String"), typeof("System.Single"), typeof("System.Single"))
            :Call(bf, "run", 0, interval)
    end
    tolua.gettypemethod(r.tBF, "Init", r.F):Call(bf)
    return true
end

-- 战斗统计（结算界面和战斗记录用）
function Boot.PlayerStats(id)
    local st = { productivity = 0, killGetGold = 0, breakoutGetGold = 0, skillUseGold = 0, IsFirstBlood = 0 }
    if S.Port and S.Port.active then
        local ok, ps = pcall(S.Port.PlayerState, id)
        if ok then
            for _, k in ipairs({ "productivity", "killGetGold", "breakoutGetGold", "skillUseGold", "IsFirstBlood", "gold" }) do
                st[k] = ps[k]
            end
            return st
        end
    end
    pcall(function()
        local r = refl()
        local bf = r.inst:Get(nil, nil)
        local p = r.gp:Call(r.fBM:Get(bf), id)
        local function f(name) return tolua.getfield(r.tPlayer, name, r.F):Get(p) end
        st.productivity = f("_productivity")
        st.killGetGold = f("_killGetGold")
        st.breakoutGetGold = f("_breakoutGetGold")
        st.skillUseGold = f("_skillUseGold")
        st.IsFirstBlood = f("_isFirstBlood")
        st.gold = f("_myGold")
    end)
    return st
end

-- 结束记录
function S.RecordEnd(win, extra)
    if not (S.Recorder and S.Recorder.Active()) then return end
    local myID = BattleField.playerID or 0
    local res = { win = win, round = BattleField.curRound, players = { [1] = Boot.PlayerStats(myID), [2] = Boot.PlayerStats(1 - myID) } }
    for k, v in pairs(extra or {}) do res[k] = v end
    return S.Recorder.Finish(res)
end

-- 读回来核对
function Boot.Describe()
    local r = refl()
    local bf = r.inst:Get(nil, nil)
    local b = r.fBM:Get(bf)
    local out = { "playerID=" .. tostring(r.pPlayerID:Get(bf, nil)) }
    for i = 0, 1 do
        local p = r.gp:Call(b, i)
        out[#out + 1] = string.format("p%d=%s god=%s", i, tostring(p and p:GetType()), tostring(p and r.fGod:Get(p)))
    end
    return table.concat(out, " ")
end

-- 包装 Lua BattleField.Start：机器人对战时让 C# Start 走"不建战斗"分支，下一帧由我们建
local _start = BattleField.Start
BattleField.Start = function(...)
    local res = _start(...)
    if Boot.enabled and FightManager.is_ai_mode and S.currentBot and S.botOpts then
        local opts = S.botOpts
        local ok, err = pcall(function()
            local r = refl()
            local bf = r.inst:Get(nil, nil)
            tolua.getfield(r.tBF, "AImode", r.BF.Instance + r.BF.Public):Set(bf, false)
            Boot.SetupGroup(bf)   -- 界面初始化会马上读玩家 ID，这里先设好
        end)
        if not ok then
            logError("[Offline] battle boot disabled: " .. tostring(err))
            return res
        end
        coroutine.start(function()
            coroutine.step()
            local ok2, started, why = pcall(Boot.Start, opts)
            S.bootOK = ok2 and started or false
            if S.bootOK then
                S.log("battle boot ok: " .. tostring(select(2, pcall(Boot.Describe))))
                if S.Bot then
                    local myID = refl().pPlayerID:Get(refl().inst:Get(nil, nil), nil)
                    if not opts.replay then
                        if opts.controller == "rule" then S.Bot.Start(1 - myID, opts.botLevel or 3) end
                        if opts.selfBot then S.Bot.StartSelf(myID, opts.selfBot) end
                    end
                end
            else
                logError("[Offline] battle boot failed: " .. tostring(ok2 and why or started))
                -- 兜底：清掉半成品，用原版本地战斗（Init(null) → initLocalBattle，原版 AI）
                local okf, errf = pcall(function()
                    local r = refl()
                    local bf = r.inst:Get(nil, nil)
                    pcall(function() tolua.getmethod(r.tBF, "CancelInvoke", typeof("System.String")):Call(bf, "run") end)
                    r.fBM:Set(bf, nil)
                    local started2, why2 = Boot.Start(opts, true)
                    if not started2 then error(why2) end
                end)
                S.bootFallback = okf
                if okf then S.log("battle boot fallback to native local battle") else logError("[Offline] fallback failed: " .. tostring(errf)) end
            end
        end)
    end
    return res
end

return Boot
