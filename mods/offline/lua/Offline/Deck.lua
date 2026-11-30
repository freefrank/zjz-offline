-------------------------------------------------------------------------------
-- 机器人对战的手牌：按原版规则从玩家拥有、未在卡池中禁用的兵种里随机
-- 1~7 号位各抽一个兵种，8~10 位抽 3 个英雄。刷新时重抽。
-------------------------------------------------------------------------------
local S = OfflineServer
local battleData = require "Data/BattleData"

math.randomseed(os.time())

local HERO_POS = 8

local function owned(id)
    local bl = UserData.train_data and UserData.train_data.building_list
    return bl and bl[id]
end

local function disabled(pos, id)
    local cp = UserData.train_data and UserData.train_data.card_pool_data
    local list = type(cp) == "table" and cp[tostring(pos)]
    return type(list) == "table" and list[id] ~= nil
end

local function pick(list, n)
    local copy = {}
    for i, v in ipairs(list) do copy[i] = v end
    local out = {}
    for _ = 1, math.min(n, #copy) do
        out[#out + 1] = table.remove(copy, math.random(#copy))
    end
    return out
end

function S.RollHand()
    local cfg = battleData.configs["BuildingCfg"]
    local sm = require("DYGame/SoldierFacade/Mediator/SoldierMediator")
    local hand = {}
    for pos = 1, 7 do
        local all, usable = {}, {}
        for _, u in ipairs(sm.posNumUnit[pos].Units) do
            local id = "6" .. tostring(u) .. "0"
            local b = cfg[id]
            if b and tonumber(b.IfUnlock) == 1 then
                all[#all + 1] = id
                if owned(id) and not disabled(pos, id) then usable[#usable + 1] = id end
            end
        end
        local src = #usable > 0 and usable or all
        hand[pos] = src[math.random(#src)]
    end
    local heroes, usableHeroes = {}, {}
    for id, b in pairs(cfg) do
        id = tostring(id)
        if b.IfHero == 1 and b.UnitRace ~= 9 and b.IfBaseBuild == 1 and b.CostLv < 100 and b.IfUnlock == 1 then
            heroes[#heroes + 1] = id
            if owned(id) and not disabled(HERO_POS, id) then usableHeroes[#usableHeroes + 1] = id end
        end
    end
    -- 自己的英雄优先，不够 3 个用没拥有的英雄补（原版按体验卡发）
    local chosen = pick(usableHeroes, 3)
    if #chosen < 3 then
        local have, rest = {}, {}
        for _, id in ipairs(chosen) do have[id] = true end
        for _, id in ipairs(heroes) do if not have[id] then rest[#rest + 1] = id end end
        for _, id in ipairs(pick(rest, 3 - #chosen)) do chosen[#chosen + 1] = id end
    end
    for _, id in ipairs(chosen) do
        hand[#hand + 1] = id
    end
    S.hand = hand
    return hand
end

local function inBotFight(id)
    -- PvP 式初始化成功时由 C# 按 building_list 发牌，这里不再替换
    return FightManager.is_ai_mode and S.currentBot and not S.bootOK and id == BattleField.playerID
end

-- C# 发来新手牌（开局、刷新）：重抽
local _getRandom = BattleField.GetRandomUnitReq
BattleField.GetRandomUnitReq = function(self, mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...)
    if inBotFight(id) then
        local ok, hand = pcall(S.RollHand)
        if ok then sArg3 = table.concat(hand, ",") else logError("[Offline] RollHand: " .. tostring(hand)) end
    end
    return _getRandom(self, mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...)
end

-- C# 同步手牌：保持当前这手
local _sync = BattleField.SyncBattleCard
BattleField.SyncBattleCard = function(self, mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...)
    if inBotFight(id) then
        if not S.hand then pcall(S.RollHand) end
        if S.hand then sArg3 = table.concat(S.hand, ",") end
    end
    return _sync(self, mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...)
end
