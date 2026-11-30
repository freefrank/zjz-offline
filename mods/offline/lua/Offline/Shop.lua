-------------------------------------------------------------------------------
-- 商城（仿官服）：商店数据、宝箱、国王宝藏（抽奖 → 国王皇冠 → 兑换酒馆英雄）、酒馆直接买英雄。
-- 价格、掉落、保底都取原版配置：NewShop.json、ItemBag.json、luck.json、LuckyWeight.json、kingbox.json、
-- exchange.json、Pub.json。协议见 docs/protocol/progression-unlocks.md。全解锁存档也能用。
-------------------------------------------------------------------------------
local S = OfflineServer
local battleData = require "Data/BattleData"
local D = Network.msgDef

local SH = {}
S.Shop = SH

local CROWN, TICKET, GEMS = "10011", "10014", "10002"   -- 国王皇冠、国王礼券、钻石
local DRAW_COST = { [1] = 30, [2] = 135 }                -- 单抽 / 五连（客户端 LuckyMediator 写死）
local DRAW_COUNT = { [1] = 1, [2] = 5 }

local function cfg(name) return battleData.configs[name] or {} end
-- 客户端不加载的配置（原版只有服务器用）：自己从 config.unity3d 读
local function serverCfg(name, file)
    if not battleData.configs[name] then
        local ok, c = pcall(function() return require("cjson").decode(CustomHelper.ReadConfig(file)) end)
        battleData.configs[name] = ok and c or {}
        if not ok then S.log(file .. ": " .. tostring(c)) end
    end
    return battleData.configs[name]
end
local function G() return S.Growth end
local function now_ms() return math.floor(os.time() * 1000) end
local function reply(name, body) G().Reply(name, body) end

-- 抽奖的存档状态：每周（周一）清零的次数和已领宝箱、距上次皇冠的抽数、已兑换次数
local function lottery()
    S.save.lottery = S.save.lottery or {}
    local L = S.save.lottery
    local week = os.date("%Y-%W")
    if L.week ~= week then
        L.week, L.week_time, L.week_reward = week, 0, 0
    end
    L.since = L.since or 0
    L.crowns = L.crowns or 0
    L.bought = L.bought or {}
    return L
end

-------------------------------------------------------------------------------
-- 商店
-------------------------------------------------------------------------------
-- 每日充值奖励栏：原版服务器发的是 DailyCharge.json 的一行（HotMediator 读 Name/ID/Condition/Drop），
-- Condition 在表里是数组，客户端按数字用，取第一个。离线不能充值，这栏一直是未完成
local function rechargeTask()
    local row = cfg("DailyChargeCfg")["1"] or {}
    local r = {}
    for k, v in pairs(row) do r[k] = v end
    r.Condition = type(row.Condition) == "table" and row.Condition[1] or (row.Condition or 6)
    r.daily_recharge_count, r.is_get_prize = 0, false
    r.Drop = row.Drop or 12001
    return r
end

-- 客户端 on_get_shop_date_res 要 now_time 和 recharge_task（不然报错）
S.On("get_shop_data", function()
    reply("get_shop_data", {
        now_time = now_ms(), is_open_bag = 1, is_open = 1,
        recommend_list = {}, buy_info = {}, skin_shop = {},
        recharge_task = rechargeTask(),
        left_day7 = 0, left_day8 = 0, left_day9 = 0,
    })                                                   -- 回包 1602（客户端表里写成 get_shop_date_res）
end)

-- 宝箱：type 1/2/3 = NewShop.json 的 21/22/23（木质/神奇/皇家），花战币，掉 ItemBag 13001~13003
S.On("buy_bag_shop", function(b)
    local row = cfg("Market")[tostring(20 + (tonumber(b.type) or 0))]
    if not row then return reply("buy_bag_shop", { ret_code = 1 }) end
    local costs = {}
    for i, it in ipairs(row.consume_item or {}) do costs[tostring(it)] = (row.consume_count or {})[i] or 0 end
    if not G().Spend(costs) then return reply("buy_bag_shop", { ret_code = 3 }) end
    local drop = {}
    for _ = 1, row.ItemCount or 1 do G().RollBag(row.ItemID, drop) end
    G().Give(drop)
    reply("buy_bag_shop", { drop_list = drop })
end)

-------------------------------------------------------------------------------
-- 国王宝藏
-------------------------------------------------------------------------------
S.On("get_lottery_data", function()
    local L = lottery()
    reply("get_lottery_data", { week_time = L.week_time, week_reward = L.week_reward, time_open_item = {} })
end)

-- 保底：皇冠（Level 4）的权重按 LuckyWeight.json 随「距上次皇冠的抽数」提高；
-- CountLevel 0 是第一个皇冠前，1 是之后（原版服务器的规则没留下，这是按表的字段推的）
local function crownWeight(L, base)
    local best, bestCount = nil, -1
    local tier = (L.crowns > 0) and 1 or 0
    for _, r in pairs(serverCfg("LuckyWeight", "LuckyWeight.json")) do
        if r.Level == 4 and r.CountLevel == tier and L.since >= r.Count and r.Count > bestCount then
            best, bestCount = r.Weight, r.Count
        end
    end
    return best or base
end

local luckRows
local function drawOne(L)
    if not luckRows then
        luckRows = {}
        for _, r in pairs(serverCfg("LuckyDraw", "luck.json")) do luckRows[#luckRows + 1] = r end
        table.sort(luckRows, function(a, b) return a.ID < b.ID end)
    end
    local total, weights = 0, {}
    for i, r in ipairs(luckRows) do
        local w = (r.Level == 4) and crownWeight(L, r.Weight) or r.Weight
        weights[i] = w
        total = total + w
    end
    local x = math.random() * total
    local pick = luckRows[#luckRows]
    for i, r in ipairs(luckRows) do
        x = x - weights[i]
        if x < 0 then pick = r; break end
    end
    if pick.Level == 4 then L.since = 0; L.crowns = L.crowns + 1 else L.since = L.since + 1 end
    return pick.DropType, pick.Num
end

-- 先用国王礼券（每张抵一抽），不够的付钻石：单抽 30、五连 135（客户端 LuckyMediator:990-1051 同样算）
S.On("draw_lottery_reward", function(b)
    local t = tonumber(b.draw_type) == 2 and 2 or 1
    if b.is_advert then return reply("draw_lottery_reward", { ret_code = 1 }) end   -- 离线没有广告
    local n = DRAW_COUNT[t]
    local tickets = math.min(n, G().Count(TICKET))
    local gems = math.max(0, DRAW_COST[t] - tickets * DRAW_COST[1])
    if G().Count(GEMS) < gems then return reply("draw_lottery_reward", { ret_code = 3 }) end
    G().Spend({ [TICKET] = tickets, [GEMS] = gems })
    local L = lottery()
    local list, give = {}, {}
    for _ = 1, n do
        local id, num = drawOne(L)
        list[#list + 1] = { id, num }
        give[tostring(id)] = (give[tostring(id)] or 0) + num
    end
    L.week_time = L.week_time + n
    G().Give(give)
    reply("draw_lottery_reward", { item_list = list })
end)

-- 每周进度宝箱（kingbox.json：5/15/35/65/100 抽）
S.On("get_lottery_reawrd", function()
    local L = lottery()
    local box = cfg("LuckyBox")[tostring(L.week_reward + 1)]
    if not box or L.week_time < box.NeedCount then return reply("get_lottery_reawrd", { ret_code = 1 }) end
    L.week_reward = L.week_reward + 1
    local drop = G().RollBag(box.KingBox)
    G().Give(drop)
    reply("get_lottery_reawrd", { drop_list = drop })
end)

-- 皇冠兑换（exchange.json）：英雄进 building_list，其余（头像、边框、场景）进背包
S.On("buy_lottery_item", function(b)
    local row = cfg("LuckyShop")[tostring(b.buy_type)]
    local L = lottery()
    if not row then return reply("buy_lottery_item", { ret_code = 1 }) end
    local id = tostring(b.buy_type)
    if (row.BuyNum or 0) > 0 and (L.bought[id] or 0) >= row.BuyNum then return reply("buy_lottery_item", { ret_code = 4 }) end
    if not G().Spend({ [tostring(row.Exchange)] = row.NeedNum }) then return reply("buy_lottery_item", { ret_code = 3 }) end
    L.bought[id] = (L.bought[id] or 0) + 1
    local item = { [tostring(row.Item)] = 1 }
    G().Give(item)
    reply("buy_lottery_item", { item_list = item })
end)

-------------------------------------------------------------------------------
-- 酒馆：Pub.json 的 GetType1 2 钻石 / 3 战币 / 4 金币 可以直接买；1 要去国王宝藏兑换，5 是充值
-------------------------------------------------------------------------------
S.On("buy_pub_hero", function(b)
    local row
    for _, r in pairs(cfg("PubCfg")) do if tonumber(r.SceneID) == tonumber(b.buy_id) then row = r end end
    if not row or not (row.GetType1 == 2 or row.GetType1 == 3 or row.GetType1 == 4) then
        return reply("buy_pub_hero", { ret_code = 1 })
    end
    if not G().Spend({ [tostring(row.consume_item)] = tonumber(row.consume_count) or 0 }) then
        return reply("buy_pub_hero", { ret_code = 3 })
    end
    G().Give({ [tostring(row.ID)] = 1 })
    reply("buy_pub_hero", {})
end)

return SH
