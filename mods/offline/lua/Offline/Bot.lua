-------------------------------------------------------------------------------
-- 规则机器人：通过反射直接调 C# Battle 的玩家操作，替代原版 AIPlayer
--   造兵   Battle.AddStructureWithID(槽位, 玩家, 建筑ID)
--   升级   Battle.UpgradeStructure(槽位, 分支, 玩家)
--   发牌   Battle.GetUnitCard(玩家) / 刷新 Battle.Prediction(玩家)
-- 决策依据：
--   * 兵种性价比：单位 HP、护甲、伤害、攻速、溅射（Unit 配置）/ 金币
--   * 克制：C# Caculate.Coefficient 攻击×护甲系数表，对照对手已有兵营
--   * 社区战术（research/tactics.md）：开局先放便宜兵试探再针对；前排放肉、后排放输出；
--     后期中排能抗能打的单位最值钱、魔法/穿刺伤害为主；先到二级英雄占优
-- 难度：思考间隔、保留金币、随机误差、是否看克制、是否升级/出英雄、额外金币
-------------------------------------------------------------------------------
local S = OfflineServer
local battleData = require "Data/BattleData"

local Bot = {}
S.Bot = Bot

-- 攻击类型 × 护甲类型（C# Caculate.Coefficient 实测值）
-- 攻击 1普通 2穿刺 3魔法 4攻城 5英雄 6混乱；护甲 1重 2中 3轻 4城 5英雄 6无甲
local COEF = {
    [1] = { 0.9, 1.3, 0.8, 0.9, 1.0, 0.85 },
    [2] = { 0.8, 1.0, 1.3, 0.8, 1.0, 0.85 },
    [3] = { 1.3, 0.8, 1.1, 0.7, 1.0, 0.85 },
    [4] = { 0.9, 0.9, 0.8, 1.3, 1.0, 0.85 },
    [5] = { 1.0, 1.0, 1.0, 1.0, 1.0, 1.0 },
    [6] = { 1.1, 1.1, 1.1, 1.1, 1.1, 1.1 },
    [7] = { 1.0, 1.0, 1.0, 1.0, 1.0, 0.85 },
}
Bot.COEF = COEF

-- 难度档
Bot.LEVELS = {
    [1] = { name = "入门", think = 4.0, reserve = 200, noise = 0.8, counter = 0.0, upgrade = false, heroes = false, extraGold = 0, tactics = false },
    [2] = { name = "普通", think = 2.5, reserve = 100, noise = 0.45, counter = 0.4, upgrade = true, heroes = false, extraGold = 0, tactics = true },
    [3] = { name = "困难", think = 1.5, reserve = 40, noise = 0.2, counter = 0.8, upgrade = true, heroes = true, extraGold = 0, tactics = true },
    [4] = { name = "大师", think = 0.8, reserve = 0, noise = 0.08, counter = 1.0, upgrade = true, heroes = true, extraGold = 15, tactics = true },
    [5] = { name = "王者", think = 0.5, reserve = 0, noise = 0.03, counter = 1.0, upgrade = true, heroes = true, extraGold = 35, tactics = true },
}

-- 可调参数（训练调的就是这些）。档位里没写的用这里的默认值。
Bot.PARAMS = {
    heroMul = 2.2,          -- 英雄打分倍率（先到二级英雄占优）
    heroProd = 1000,        -- 生产力到多少开始考虑英雄
    heroSaveRatio = 1.5,    -- 攒钱出英雄：别的选项要比英雄好这么多倍才不攒
    counterGain = 2.0,      -- 克制系数放大
    upgradeMinCount = 4,    -- 兵营数到多少开始升级
    upgradeCrowd = 0.15,    -- 兵营每多 1 个（超过 6），升级权重加多少
    lateRound = 12,         -- 后期从第几回合算
    lateMagic = 1.12,       -- 后期魔法/穿刺加成
    lateTank = 1.1,         -- 后期中远程能抗能打加成
    earlyRound = 3,         -- 开局到第几回合
    earlyCheap = 1.15,      -- 开局便宜兵加成
    tacticCycle = 560,      -- 屯兵→冲锋周期（逻辑帧）
    holdTime = 60,          -- 屯兵后多少帧冲锋
    tacticMinCount = 4,     -- 兵营数到多少开始用战术
    zhushouAt = 0.6,        -- 战神血量低于多少放驻守
}
Bot.PARAM_KEYS = {}
for k in pairs(Bot.PARAMS) do Bot.PARAM_KEYS[#Bot.PARAM_KEYS + 1] = k end
table.sort(Bot.PARAM_KEYS)

-- 档位 + 参数覆盖 → 一张表
local function makeLevel(levelNo, params)
    local base = Bot.LEVELS[levelNo] or Bot.LEVELS[3]
    local L = {}
    for k, v in pairs(Bot.PARAMS) do L[k] = v end
    -- 档位表可能是带 __index 的变体，逐个键取
    for _, k in ipairs({ "name", "think", "reserve", "noise", "counter", "upgrade", "heroes", "extraGold", "tactics" }) do
        L[k] = base[k]
    end
    for k, v in pairs(base) do L[k] = v end
    for k, v in pairs(params or {}) do L[k] = v end
    return L
end
Bot.makeLevel = makeLevel

-- 训练出来的参数（Offline/BotParams.lua），按档位覆盖
do
    local ok, t = pcall(require, "Offline/BotParams")
    Bot.overrides = (ok and type(t) == "table") and t or {}
end

-- 可复现的随机数（Park-Miller），无画面模拟和训练用
local function newRand(seed)
    local state = (math.floor(tonumber(seed) or 1) % 2147483646) + 1
    return function()
        state = (state * 16807) % 2147483647
        return state / 2147483647
    end
end
Bot.newRand = newRand

-- 评测用变体：30 = 困难但不用战术技能
Bot.LEVELS[30] = setmetatable({ tactics = false, name = "困难(无战术)" }, { __index = Bot.LEVELS[3] })

-------------------------------------------------------------------------------
-- 反射
-------------------------------------------------------------------------------
local R
local function refl()
    if R then return R end
    local b = S.Boot.refl()
    local BF, F = b.BF, b.F
    local pub = BF.Instance + BF.Public
    local I = typeof("System.Int32")
    local r = { base = b }
    r.add = tolua.getmethod(b.tBattle, "AddStructureWithID", I, I, I)
    r.upgrade = tolua.getmethod(b.tBattle, "UpgradeStructure", I, I, I)
    r.sell = tolua.getmethod(b.tBattle, "SellBuilding", I, I, typeof("System.Boolean"))
    r.getCard = tolua.getmethod(b.tBattle, "GetUnitCard", I)
    r.predict = tolua.getmethod(b.tBattle, "Prediction", I)
    r.gold = tolua.getproperty(b.tPlayer, "MyGold", pub)
    r.rtn = tolua.getproperty(b.tPlayer, "CurrentRtnString", pub)
    r.buildings = tolua.getfield(b.tPlayer, "_buildings", F)
    r.productivity = tolua.getfield(b.tPlayer, "_productivity", F)
    r.tGoldChange = tolua.findtype("BattleManager.eGoldChange")
    r.changeGold = tolua.getmethod(b.tPlayer, "ChangeMyGold", I, r.tGoldChange)
    local toEnum = tolua.getmethod(tolua.findtype("System.Enum"), "ToObject", typeof("System.Type"), I)
    r.goldSalary = toEnum:Call(r.tGoldChange, 2)   -- eGoldChange.Salary
    r.tV3 = tolua.findtype("BattleManager.Vector3")
    r.useSkill = tolua.getmethod(b.tBattle, "UseSkill", I, I, r.tV3, I)
    r.tActor = tolua.findtype("BattleManager.Actor")
    r.dataID = tolua.getfield(r.tActor, "_dataID", F)
    R = r
    S.BotPortWrap(r)
    return r
end

local function realBattle()
    local b = S.Boot.refl()
    local bf = b.inst:Get(nil, nil)
    return bf and b.fBM:Get(bf)
end

-------------------------------------------------------------------------------
-- 战场在移植版上时（Offline/Port）：battle()/player() 返回代理，refl() 的读写入口按参数分派——
-- 代理走 .so，原版对象走反射（无画面模拟仍是原版对象）。比对模式下操作同时做在原版 Battle 上。
-------------------------------------------------------------------------------
local PortBattle = { port = true }
local function portActive() return S.Port and S.Port.active end

local function battle()
    if portActive() then return PortBattle end
    return realBattle()
end

local function player(bt, id)
    if type(bt) == "table" and bt.port then return { port = true, pid = id } end
    return S.Boot.refl().gp:Call(bt, id)
end

local function isPort(o) return type(o) == "table" and o.port end

function S.BotPortWrap(r)
    local P = function() return S.Port end
    local function read(real, field)
        return { Get = function(_, p, ...)
            if isPort(p) then return P().PlayerState(p.pid)[field] end
            return real:Get(p, ...)
        end }
    end
    -- toInput(args...) -> Recorder 格式操作；shadow(...) 在原版上照做
    local function act(real, toInput, shadow)
        return { Call = function(_, o, ...)
            if not isPort(o) then return real:Call(o, ...) end
            local inp = toInput(o, ...)
            local ok = P().Input(inp) > 0
            if P().shadowOn then pcall(shadow, o, ...) end
            return ok or nil
        end }
    end
    local function gp(pid) return S.Boot.refl().gp:Call(realBattle(), pid) end
    local add, upgrade, sell, getCard, predict, changeGold, useSkill =
        r.add, r.upgrade, r.sell, r.getCard, r.predict, r.changeGold, r.useSkill
    r.gold = read(r.gold, "gold")
    r.rtn = read(r.rtn, "rtn")
    r.productivity = read(r.productivity, "productivity")
    r.add = act(add, function(_, slot, pid, id) return { t = "build", p = pid, a = { slot = slot, id = id } } end,
        function(_, slot, pid, id) add:Call(realBattle(), slot, pid, id) end)
    r.upgrade = act(upgrade, function(_, slot, idx, pid) return { t = "upgrade", p = pid, a = { slot = slot, branch = idx } } end,
        function(_, slot, idx, pid) upgrade:Call(realBattle(), slot, idx, pid) end)
    r.sell = act(sell, function(_, slot, pid) return { t = "bot_sell", p = pid, a = { slot = slot } } end,
        function(_, slot, pid, all) sell:Call(realBattle(), slot, pid, all or false) end)
    r.getCard = act(getCard, function(_, pid)
            -- 发牌消耗战斗随机数：记成和界面同样的请求，重放才能对上
            if S.Recorder then S.Recorder.Input(pid, "msg", { e = 17 }) end
            return { t = "msg", p = pid, a = { e = 17 } }
        end,
        function(_, pid) getCard:Call(realBattle(), pid) end)
    r.predict = act(predict, function(_, pid) return { t = "msg", p = pid, a = { e = 5 } } end,
        function(_, pid) predict:Call(realBattle(), pid) end)
    r.changeGold = act(changeGold, function(p, v) return { t = "bot_gold", p = p.pid, a = { v = v } } end,
        function(p, v, kind) changeGold:Call(gp(p.pid), v, kind) end)
    r.useSkill = act(useSkill, function(_, id, pid) return { t = "bot_skill", p = pid, a = { id = id } } end,
        function(_, id, pid, v, flag) useSkill:Call(realBattle(), id, pid, v, flag) end)
end

-- 按槽位排序的槽位列表（pairs 顺序不确定；排好后随机数的消耗顺序固定，C# 版 port/BattleBot 也这样走）
local function sortedSlots(t)
    local keys = {}
    for k in pairs(t) do keys[#keys + 1] = k end
    table.sort(keys)
    return keys
end

-- 槽位 -> 单位ID
local function readBuildings(p)
    local r = refl()
    local out = {}
    if isPort(p) then
        for k, v in pairs(S.Port.PlayerState(p.pid).buildings or {}) do out[tonumber(k)] = tonumber(v) end
        return out
    end
    local d = r.buildings:Get(p)
    if not d then return out end
    local dt = d:GetType()
    local keys = tolua.getproperty(dt, "Keys", r.base.BF.Instance + r.base.BF.Public):Get(d, nil)
    local item = tolua.getmethod(dt, "get_Item", typeof("System.Int32"))
    local en = keys:GetEnumerator()
    while en:MoveNext() do
        local k = en.Current
        local a = item:Call(d, k)
        if a then out[k] = r.dataID:Get(a) end
    end
    return out
end
Bot.readBuildings = readBuildings

-------------------------------------------------------------------------------
-- 兵种评估
-------------------------------------------------------------------------------
local unitCache = {}
local function unitOfBuilding(bid)
    bid = tostring(bid)
    if unitCache[bid] ~= nil then return unitCache[bid] end
    local b = battleData.configs["BuildingCfg"][bid]
    local u = b and battleData.configs["UnitCfg"][tostring(b.UnitGo)]
    local info = false
    if b and u then
        local dmg = ((tonumber(u.DmgMin) or 0) + (tonumber(u.DmgMax) or 0)) / 2
        local dps = dmg / math.max(0.3, tonumber(u.AtkCool) or 1)
        if (tonumber(u.Harea) or 0) > 0 or (tonumber(u.Qarea) or 0) > 0 then dps = dps * 1.4 end
        local ehp = (tonumber(u.HP) or 0) * (1 + (tonumber(u.DefNum) or 0) * 0.06)
        local count = math.max(1, tonumber(b.PoBulid) or 1)
        info = {
            bid = bid, unit = tostring(b.UnitGo), cost = tonumber(b.GoldCost) or 999,
            atk = tonumber(u.AtkType) or 1, def = tonumber(u.DefType) or 1,
            range = tonumber(u.RangeN) or 100, dps = dps, ehp = ehp, hero = b.IfHero == 1,
            power = math.sqrt(math.max(1, dps * ehp)) * math.sqrt(count),
            upgrade = b.Upgrade,
        }
    end
    unitCache[bid] = info
    return info
end
Bot.unitOfBuilding = unitOfBuilding

local function unitInfoByUnitID(uid)
    return unitOfBuilding("6" .. tostring(uid) .. "0")
end

-- 克制倍率：我打它 / 它打我
local function counterFactor(me, enemies)
    if #enemies == 0 then return 1 end
    local off, def = 0, 0
    for _, e in ipairs(enemies) do
        off = off + ((COEF[me.atk] or COEF[1])[e.def] or 1)
        def = def + ((COEF[e.atk] or COEF[1])[me.def] or 1)
    end
    return (off / #enemies) / (def / #enemies)
end

-- 后期偏好魔法/穿刺、中远程能抗能打（社区战术）
local function phaseFactor(info, round, L)
    L = L or Bot.PARAMS
    local f = 1
    if round >= L.lateRound then
        if info.atk == 2 or info.atk == 3 then f = f * L.lateMagic end
        if info.range >= 300 and info.ehp >= 700 then f = f * L.lateTank end
    elseif round <= L.earlyRound then
        -- 开局：便宜的先放，留钱针对
        if info.cost <= 150 then f = f * L.earlyCheap end
    end
    return f
end

-------------------------------------------------------------------------------
-- 槽位：0~23 为兵营位（24/25 留空），按离前线距离分前中后
-------------------------------------------------------------------------------
local FRONT, MID, BACK = {}, {}, {}
do
    -- 名字 1..26 → 索引 0..25；x 越靠中线越前（实测布局）
    local cols = { -- 每列的槽位索引（左右两边相同编号）
        front = { 23, 22, 21, 17, 16, 15, 9, 8, 7 },     -- |x| 11~14
        mid   = { 14, 13, 6, 5, 4, 3 },                  -- |x| 16~17
        back  = { 12, 11, 10, 20, 19, 18, 2, 1, 0 },     -- |x| 19~21
    }
    FRONT, MID, BACK = cols.front, cols.mid, cols.back
end

local function pickSlot(info, mine)
    local order
    if info.range <= 160 and info.ehp >= 600 then
        order = { FRONT, MID, BACK }
    elseif info.range >= 300 then
        order = { BACK, MID, FRONT }
    else
        order = { MID, FRONT, BACK }
    end
    for _, group in ipairs(order) do
        for _, slot in ipairs(group) do
            if mine[slot] == nil then return slot end
        end
    end
    return nil
end

-------------------------------------------------------------------------------
-- 战术技能：屯兵(700001) 让己方阵地内士兵停下几秒；冲锋(700002) 全速前进；52 秒冷却
-- 驻守(700003) 清空范围内敌人，只能用一次
-------------------------------------------------------------------------------
local function nowFrame(ctx)
    if ctx.sim then return ctx.sim.frame end
    return S.Recorder and S.Recorder.frame() or 0
end

local SK_TUN, SK_CHONG, SK_ZHUSHOU = 700001, 700002, 700003
local TACTIC_CYCLE = 560       -- 逻辑帧（约 10 帧/秒，冷却 52 秒）
local HOLD_TIME = 60

local function useSkill(ctx, bt, id)
    local r = refl()
    local ok = pcall(function() r.useSkill:Call(bt, id, ctx.pid, tolua.createinstance(r.tV3), 0) end)
    if ok and ctx.trace then ctx.trace[#ctx.trace + 1] = { nowFrame(ctx), "bot_skill", -1, id, 0 } end
    if ok and S.Recorder and not ctx.sim then S.Recorder.Input(ctx.pid, "bot_skill", { id = id }) end
    return ok
end

local function godHpRate(pid)
    local ok, v = pcall(function()
        local bar = (pid == 0) and FightPanel.elements.LeftGodBar or FightPanel.elements.RightGodBar
        return bar.fillAmount
    end)
    return ok and tonumber(v) or 1
end

local function tactics(ctx, bt, myCount)
    local L = ctx.level
    local now = nowFrame(ctx)
    -- 紧急驻守
    local rate = ctx.sim and ctx.sim:GodRate(ctx.pid) or godHpRate(ctx.pid)
    if not ctx.zhushouUsed and rate < (L.zhushouAt or 0.6) then
        if useSkill(ctx, bt, SK_ZHUSHOU) then ctx.zhushouUsed = true end
    end
    if myCount < (L.tacticMinCount or 4) then return end
    -- 屯兵攒一波，再冲锋
    if not ctx.nextTun or now >= ctx.nextTun then
        if useSkill(ctx, bt, SK_TUN) then
            ctx.chongAt = now + (L.holdTime or HOLD_TIME)
            ctx.nextTun = now + (L.tacticCycle or TACTIC_CYCLE)
        end
    elseif ctx.chongAt and now >= ctx.chongAt then
        useSkill(ctx, bt, SK_CHONG)
        ctx.chongAt = nil
    end
end

-------------------------------------------------------------------------------
-- 一次思考
-------------------------------------------------------------------------------
local function think(ctx)
    local r = refl()
    local bt = ctx.bt or battle()
    if not bt then return false end
    local me = player(bt, ctx.pid)
    local foe = player(bt, 1 - ctx.pid)
    local L = ctx.level
    local rand = ctx.rand or math.random
    local record = function(pid, kind, a)
        -- ctx.trace（开发用）：无画面对局记下每个操作，和 C# 版逐条对比
        if ctx.trace then ctx.trace[#ctx.trace + 1] = { nowFrame(ctx), kind, a.slot or -1, a.id or a.v or 0, a.branch or 0 } end
        if not ctx.sim and S.Recorder then S.Recorder.Input(pid, kind, a) end
    end
    local round
    if ctx.sim then round = tonumber(ctx.sim:Round()) or 0 else round = tonumber(BattleField.curRound) or 0 end
    ctx.round = round

    -- 额外经济（高难度）
    if L.extraGold > 0 and round ~= ctx.lastRound then
        ctx.lastRound = round
        if round > 0 then
            local ok = pcall(function() r.changeGold:Call(me, L.extraGold, r.goldSalary) end)
            if ok then record(ctx.pid, "bot_gold", { v = L.extraGold, round = round }) end
        end
    end

    local gold = r.gold:Get(me, nil)
    local rtn = r.rtn:Get(me, nil)
    if not rtn or rtn == "" then
        r.getCard:Call(bt, ctx.pid)
        if ctx.trace then ctx.trace[#ctx.trace + 1] = { nowFrame(ctx), "card", -1, 0, 0 } end
        return true
    end
    local hand = {}
    for id in string.gmatch(rtn, "%d+") do hand[#hand + 1] = id end

    local mine = readBuildings(me)
    local enemies = {}
    local foeB = readBuildings(foe)
    for _, slot in ipairs(sortedSlots(foeB)) do
        local info = unitInfoByUnitID(foeB[slot])
        if info then enemies[#enemies + 1] = info end
    end
    local myCount = 0
    for _ in pairs(mine) do myCount = myCount + 1 end
    local productivity = r.productivity:Get(me) or 0
    if L.tactics then pcall(tactics, ctx, bt, myCount) end

    -- 候选：兵营（0~23）、英雄（24/25）、升级，统一按"每金币带来的战力"比较
    local heroSlot = nil
    for _, hs in ipairs({ 24, 25 }) do if mine[hs] == nil then heroSlot = hs break end end
    local wantHero = L.heroes and heroSlot and productivity >= L.heroProd
    local options = {}
    local heroSave = nil
    for _, bid in ipairs(hand) do
        local info = unitOfBuilding(bid)
        if info and (not info.hero or wantHero) then
            local score = info.power / info.cost
            score = score * (1 + L.counter * (counterFactor(info, enemies) - 1) * L.counterGain)
            score = score * phaseFactor(info, round, L)
            if info.hero then score = score * L.heroMul end      -- 先到二级英雄占优（社区共识）
            score = score * (1 + (rand() * 2 - 1) * L.noise)
            if info.cost <= gold - L.reserve then
                options[#options + 1] = { kind = info.hero and "hero" or "build", info = info, score = score }
            elseif info.hero and (not heroSave or score > heroSave.score) then
                heroSave = { info = info, score = score }
            end
        end
    end
    if L.upgrade and myCount >= L.upgradeMinCount then
        for _, slot in ipairs(sortedSlots(mine)) do
            local cur = unitInfoByUnitID(mine[slot])
            if cur and not cur.hero and type(cur.upgrade) == "table" then
                for idx, nid in ipairs(cur.upgrade) do
                    local nxt = unitOfBuilding(nid)
                    if nxt and nxt.cost > 0 and nxt.cost <= gold - L.reserve then
                        local gain = math.max(0, nxt.power - cur.power) / nxt.cost
                        gain = gain * (1 + L.counter * (counterFactor(nxt, enemies) - 1) * L.counterGain)
                        gain = gain * (1 + (rand() * 2 - 1) * L.noise)
                        -- 兵营越多越该升级而不是再铺便宜兵（"不要早期铺太多"）
                        gain = gain * (1 + math.max(0, myCount - 6) * L.upgradeCrowd)
                        options[#options + 1] = { kind = "upgrade", info = nxt, score = gain, slot = slot, idx = idx - 1 }
                    end
                end
            end
        end
    end
    -- 想出英雄但钱不够：攒钱（高档）
    if heroSave and L.heroes and L.counter >= 0.8 then
        local cheaperBetter = false
        for _, o in ipairs(options) do if o.score > heroSave.score * L.heroSaveRatio then cheaperBetter = true end end
        if not cheaperBetter then return true end
    end
    table.sort(options, function(a, b) return a.score > b.score end)
    for _, o in ipairs(options) do
        if o.kind == "upgrade" then
            r.upgrade:Call(bt, o.slot, o.idx, ctx.pid)
            ctx.upgraded = ctx.upgraded + 1
            record(ctx.pid, "bot_upgrade", { slot = o.slot, branch = o.idx, id = tonumber(o.info.bid) })
            return true
        end
        local slot = (o.kind == "hero") and heroSlot or pickSlot(o.info, mine)
        if slot then
            local actor = r.add:Call(bt, slot, ctx.pid, tonumber(o.info.bid))
            if actor ~= nil then
                if o.kind == "hero" then ctx.heroes = (ctx.heroes or 0) + 1 else ctx.built = ctx.built + 1 end
                record(ctx.pid, "bot_" .. o.kind, { slot = slot, id = tonumber(o.info.bid) })
                return true
            end
        end
    end
    return true
end

-------------------------------------------------------------------------------
-- 运行
-------------------------------------------------------------------------------
local tokens = {}

local function run(slotName, pid, levelNo)
    local level = makeLevel(levelNo, Bot.overrides and Bot.overrides[levelNo])
    local token = {}
    tokens[slotName] = token
    local runToken = token
    local ctx = { pid = pid, level = level, levelNo = levelNo, built = 0, upgraded = 0, lastRound = -1 }
    coroutine.start(function()
        coroutine.wait(1)
        while tokens[slotName] == token do
            local ok, alive = pcall(think, ctx)
            if not ok then
                logError("[Offline] bot think: " .. tostring(alive))
                ctx.errors = (ctx.errors or 0) + 1
                if ctx.errors > 20 then break end
            elseif alive == false then
                break
            end
            coroutine.wait(level.think)
        end
    end)
    S.log(string.format("rule bot started: player %d level %s", pid, level.name))
    return ctx
end

-- 控制对手
function Bot.Start(pid, levelNo) Bot.ctx = run("opp", pid, levelNo) end
-- 控制本方（评测用：规则机器人 vs 原版 AI）
function Bot.StartSelf(pid, levelNo) Bot.selfCtx = run("self", pid, levelNo) end

function Bot.Stop()
    tokens = {}
end

-- 无画面模拟：sim 来自 Offline/Sim，按逻辑帧思考（level.think 秒 = think*10 帧）
function Bot.NewHeadless(sim, pid, levelNo, params, seed, trace)
    -- 和游戏里一样先套 BotParams 的档位覆盖，再套这次给的参数
    local merged = {}
    for k, v in pairs(Bot.overrides and Bot.overrides[levelNo] or {}) do merged[k] = v end
    for k, v in pairs(params or {}) do merged[k] = v end
    local level = makeLevel(levelNo, merged)
    return { pid = pid, level = level, levelNo = levelNo, built = 0, upgraded = 0, lastRound = -1,
        sim = sim, bt = sim.bt, rand = newRand(seed), nextThink = 10, trace = trace and {} or nil }
end

function Bot.Tick(ctx)
    if ctx.dead or ctx.sim.frame < ctx.nextThink then return end
    ctx.nextThink = ctx.sim.frame + math.max(1, math.floor(ctx.level.think * 10 + 0.5))
    local ok, alive = pcall(think, ctx)
    if not ok then
        ctx.errors = (ctx.errors or 0) + 1
        ctx.lastError = tostring(alive)
        if ctx.errors > 20 then ctx.dead = true end
    elseif alive == false then
        ctx.dead = true
    end
end

-- 离开战场时停掉
local _restart = BattleField.restart
BattleField.restart = function(...)
    Bot.Stop()
    return _restart(...)
end

return Bot
