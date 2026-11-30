-------------------------------------------------------------------------------
-- 成长模式（仿官服）：新存档从 1 级、人族 7 个兵种 + 矮人王、1 号战神起步，
-- 打仗涨经验升级，用金币/战币/钻石解锁兵种、种族、战神。老存档（save.growth 为空）照旧全解锁。
-- 协议见 docs/protocol/progression-*.md；价格、经验、奖励都取原版配置表。
--
-- 等级经验、等级奖励（任务 Type 7）、兵种/种族/战神解锁与战神升阶、每日胜利宝箱。
-- 每日任务在 Offline/Tasks.lua；国王宝藏抽英雄、商店宝箱、法术合成在后续阶段。
-------------------------------------------------------------------------------
local S = OfflineServer
local battleData = require "Data/BattleData"
local D = Network.msgDef

local G = {}
S.Growth = G

local START_ITEMS = { ["10001"] = 1000, ["10002"] = 100, ["10016"] = 100 }
-- 原版钻石只能充值得到；离线给天梯胜利发一点，国王宝藏才抽得动（约 24 胜一个皇冠）。不是原版规则
G.WIN_GEMS = 50
local RACE_ZB_DISCOUNT, RACE_DIA_DISCOUNT = 0.8, 0.5     -- 整族解锁的折扣（客户端 SoldierMediator 写死）
-- 种族礼包：和客户端 SoldierMediator.raceUnit 同序（unit_ID 是这里的下标）
local RACE_UNITS = {
    { 1111, 1121, 1131, 1141, 1151, 1161, 1171, 1181 }, { 1211, 1221, 1231, 1241, 1251, 1261, 1271, 1281 },
    { 1311, 1321, 1331, 1341, 1351, 1361, 1371, 1381 }, { 1411, 1421, 1431, 1441, 1451, 1461, 1471, 1481 },
    { 1511, 1521, 1531, 1541, 1551, 1561, 1571, 1581 }, { 1611, 1621, 1631, 1641, 1651, 1661, 1671, 1681 },
    { 1711, 1721, 1731, 1741, 1751, 1761, 1771, 1781 }, { 1811, 1821, 1831, 1841, 1851, 1861, 1871, 1881 },
    { 9111, 9121, 9131, 9141, 9151, 9161, 9171, 9181 }, { 9211, 9221, 9231, 9241, 9251, 9261, 9271, 9281 },
}
local LEVEL_REWARD_OFFSET = 62                           -- 等级奖励任务 ID = 等级 + 62（Task.json Type 7）

local function cfg(name) return battleData.configs[name] or {} end
local function now_ms() return math.floor(os.time() * 1000) end

function G.Active() return S.save ~= nil and S.save.growth == true end

-------------------------------------------------------------------------------
-- 道具
-------------------------------------------------------------------------------
local function count(id) return tonumber(UserData.item_data and UserData.item_data[tostring(id)]) or 0 end
G.Count = count

-- items: {["id"] = n}；兵种 id 进 building_list，其余进背包。推 item_change_notify（绝对值）
function G.Give(items)
    local changed, any = {}, false
    for id, n in pairs(items or {}) do
        id, n = tostring(id), tonumber(n) or 0
        if cfg("BuildingCfg")[id] then
            UserData.train_data.building_list[id] = true
        elseif n ~= 0 then
            UserData.item_data[id] = count(id) + n
            changed[id] = UserData.item_data[id]
            any = true
        end
    end
    if any then S.Push(D.item_change_notify, { item_list = changed }) end
    S.Persist()
end

-- costs: {["id"] = n}，全够才扣；返回 true/false
function G.Spend(costs)
    for id, n in pairs(costs) do
        if n > 0 and count(id) < n then return false end
    end
    local neg = {}
    for id, n in pairs(costs) do if n > 0 then neg[id] = -n end end
    G.Give(neg)
    return true
end

-- 战币不够时差额用钻石 1:1 补（客户端 lackFightBTip 的规则）
local function spendZB(n)
    n = math.floor(n + 0.5)
    local zb = count(10016)
    if zb >= n then return G.Spend({ ["10016"] = n }) end
    return G.Spend({ ["10016"] = zb, ["10002"] = n - zb })
end

-------------------------------------------------------------------------------
-- 掉落包（ItemBag.json）：Weight 为 0 的行全给；有 Weight 的行按权重选一行。
-- 行的 DropType 也是掉落包时，从那个包里按权重挑一种道具，给本行的数量。
-------------------------------------------------------------------------------
local bagIndex
local function bag(id)
    if not bagIndex then
        bagIndex = {}
        for _, r in pairs(cfg("ItemBagCfg")) do
            local list = bagIndex[r.ID] or {}
            list[#list + 1] = r
            bagIndex[r.ID] = list
        end
        for _, list in pairs(bagIndex) do table.sort(list, function(a, b) return a.UID < b.UID end) end
    end
    return bagIndex[tonumber(id)]
end

local function weighted(rows)
    local total = 0
    for _, r in ipairs(rows) do total = total + (r.Weight or 0) end
    if total <= 0 then return rows[1] end
    local x = math.random() * total
    for _, r in ipairs(rows) do
        x = x - (r.Weight or 0)
        if x < 0 then return r end
    end
    return rows[#rows]
end

local function pickItem(id, depth)
    local rows = bag(id)
    if not rows or depth > 4 then return id end
    return pickItem(weighted(rows).DropType, depth + 1)
end

function G.RollBag(id, out, depth)
    out, depth = out or {}, depth or 0
    local rows = bag(id)
    if not rows or depth > 4 then return out end
    local fixed, pool = {}, {}
    for _, r in ipairs(rows) do
        if (r.Weight or 0) > 0 then pool[#pool + 1] = r else fixed[#fixed + 1] = r end
    end
    if #pool > 0 then fixed[#fixed + 1] = weighted(pool) end
    for _, r in ipairs(fixed) do
        local n = math.random(r.DropNumMin or 1, math.max(r.DropNumMin or 1, r.DropNumMax or 1))
        local item = bag(r.DropType) and pickItem(r.DropType, depth + 1) or r.DropType
        local key = tostring(item)
        out[key] = (out[key] or 0) + n
    end
    return out
end

-------------------------------------------------------------------------------
-- 等级经验：basic_data.exp 是当前等级内的经验（LevelExp.json 的 ExpMin~ExpMax 区间）
-------------------------------------------------------------------------------
function G.AddExp(n)
    local b = UserData.basic_data
    local lv = cfg("LevelExpCfg")
    b.level = tonumber(b.level) or 1
    b.exp = (tonumber(b.exp) or 0) + (n or 0)
    local ups = 0
    while true do
        local row, nxt = lv[tostring(b.level)], lv[tostring(b.level + 1)]
        if not row or not nxt then break end
        local span = row.ExpMax - row.ExpMin + 1
        if b.exp < span then break end
        b.exp = b.exp - span
        b.level = b.level + 1
        ups = ups + 1
    end
    if ups > 0 then S.log("level up -> " .. b.level) end
    S.Persist()
    return ups
end

-------------------------------------------------------------------------------
-- 任务表：等级奖励（Type 7，get_task_reward level=98）
-------------------------------------------------------------------------------
local function pushTasks()
    S.Push(D.push_task_data, { now = now_ms(), task = S.save.task })
    -- 客户端收到后 UserData.task = 解码出来的新表，存档要改为引用它（否则界面上的领取标记存不下来，
    -- 服务器改的进度界面也看不到）。S.Push 的协程走一步后处理消息，这里走两步，排在它后面
    coroutine.start(function()
        coroutine.step()
        coroutine.step()
        if type(UserData.task) == "table" then S.save.task = UserData.task end
    end)
end
G.PushTasks = pushTasks

local function ensureLevelTask()
    local t = S.save.task
    t.level_task = t.level_task or {}
    local lt = t.level_task
    lt.task_id_list = lt.task_id_list or {}
    lt.task_state = lt.task_state or {}
    lt.task_reward = lt.task_reward or {}
    lt.level_reward = lt.level_reward or {}
    lt.level_id = lt.level_id or 0
    return lt
end

local function taskDrops(row)
    local out = {}
    for i, id in ipairs(row.drop_item or {}) do
        if id ~= 0 then out[tostring(id)] = (out[tostring(id)] or 0) + (row.drop_count[i] or 0) end
    end
    return out
end
G.TaskDrops = taskDrops

local function reply(name, body)
    body = body or {}
    body.ret_code = body.ret_code or 0
    S.Push(D[name .. "_res"] or (D[name] + 1), body)
end
G.Reply = reply

S.On("get_task_reward", function(b)
    local id = tostring(b.task_id)
    local row = cfg("TaskCfg")[id]
    if not row then return reply("get_task_reward", { ret_code = 1 }) end
    if tonumber(b.level) == 98 and row.Type == 7 then
        local lt = ensureLevelTask()
        if lt.level_reward[id] == 1 or (UserData.basic_data.level or 1) < row.Target then
            return reply("get_task_reward", { ret_code = 1 })
        end
        lt.level_reward[id] = 1
        G.Give(taskDrops(row))
        -- 先推任务表再回包：客户端回包处理里用全局 msg 异步开奖励弹窗，之后再来的 push_task_data 会把 msg 覆盖掉
        pushTasks()
        reply("get_task_reward", {})
        return
    end
    if G.ClaimTask then return G.ClaimTask(b, row) end   -- 每日任务等（后续阶段）
    reply("get_task_reward", { ret_code = 1 })
end)

-------------------------------------------------------------------------------
-- 兵种 / 种族 / 战神
-------------------------------------------------------------------------------
local function owned(id) return UserData.train_data.building_list[tostring(id)] == true end

-- 价格表留空：客户端回落到配置价格（CostGold / CostZB）
S.On("get_building_price", function()
    reply("get_building_price", { price_list = {}, activity_building = {} })
end)

-- type 1 金币；2/3 战币（不够用钻石 1:1 补）；4 皮肤碎片；7 广告（离线没有）
S.On("open_new_building", function(b)
    local id = tostring(b.building_id)
    local row = cfg("BuildingCfg")[id]
    local t = tonumber(b.type)
    local fail = function(code) reply("open_new_building", { ret_code = code, building_id = b.building_id }) end
    if not row or row.IfUnlock ~= 1 then return fail(1) end
    if owned(id) then return reply("open_new_building", { building_id = b.building_id }) end
    if (UserData.basic_data.level or 1) < (row.CostLv or 0) then return fail(6) end
    local ok
    if t == 1 then
        ok = G.Spend({ ["10001"] = row.CostGold or 0 })
    elseif t == 2 or t == 3 then
        ok = spendZB(row.CostZB or 0)
    elseif t == 4 then
        ok = G.Spend({ ["10025"] = row.CostDia or 0 })
    end
    if not ok then return fail(3) end
    UserData.train_data.building_list[id] = true
    S.Persist()
    reply("open_new_building", { building_id = b.building_id })
    if S.Tasks then S.Tasks.OnUnlock(1) end
end)

-- 整族解锁：没拥有的兵种 CostZB 之和，战币 ×0.8（差额钻石补）或钻石 ×0.5
S.On("open_unit_building", function(b)
    local units = RACE_UNITS[tonumber(b.unit_ID) or 0]
    local fail = function(code) reply("open_unit_building", { ret_code = code, building_list = {} }) end
    if not units then return fail(1) end
    local ids, cost = {}, 0
    for _, u in ipairs(units) do
        local id = "6" .. u .. "0"
        local row = cfg("BuildingCfg")[id]
        if row and row.IfUnlock == 1 and not owned(id) then
            ids[#ids + 1] = id
            cost = cost + (row.CostZB or 0)
        end
    end
    if #ids == 0 then return reply("open_unit_building", { building_list = {} }) end
    local ok
    if tonumber(b.type) == 2 then ok = G.Spend({ ["10002"] = math.floor(cost * RACE_DIA_DISCOUNT + 0.5) })
    else ok = spendZB(cost * RACE_ZB_DISCOUNT) end
    if not ok then return fail(3) end
    for _, id in ipairs(ids) do UserData.train_data.building_list[id] = true end
    S.Persist()
    reply("open_unit_building", { building_list = ids })
    if S.Tasks then S.Tasks.OnUnlock(#ids) end
end)

-- 战神：king_list 的键是 WarBoss.json 的 ID（类型 .. 阶数，如 101、203、110）
local function kingRow(id) return cfg("WarBossCfg")[tostring(id)] end

local function costOf(items, counts)
    local c = {}
    for i, it in ipairs(items or {}) do
        if it ~= 0 then c[tostring(it)] = (c[tostring(it)] or 0) + (counts[i] or 0) end
    end
    return c
end

S.On("open_new_king", function(b)
    local row = kingRow(b.king_id)
    if not row then return reply("open_new_king", { ret_code = 1 }) end
    if not G.Spend(costOf(row.UnlockedType, row.UnlockedCost)) then return reply("open_new_king", { ret_code = 3 }) end
    UserData.train_data.king_list[tostring(b.king_id)] = 1
    S.Persist()
    reply("open_new_king", { king_id = b.king_id })
end)

S.On("upgrade_king", function(b)
    local row = kingRow(b.king_id)
    local nextId = row and tostring(row.GodType) .. tostring(row.GodLevel + 1)
    if not row or not kingRow(nextId) then return reply("upgrade_king", { ret_code = 1 }) end
    if not G.Spend(costOf(row.consume_item, row.consume_count)) then return reply("upgrade_king", { ret_code = 3 }) end
    UserData.train_data.king_list[nextId] = 1
    if tostring(UserData.train_data.cur_king_id) == tostring(b.king_id) then UserData.train_data.cur_king_id = tonumber(nextId) end
    S.Persist()
    reply("upgrade_king", { king_id = nextId, is_double = 0 })
    if S.Tasks then S.Tasks.OnGodUpgrade() end
end)

-------------------------------------------------------------------------------
-- 新存档
-------------------------------------------------------------------------------
function G.MakeSave(s)
    s.growth = true
    s.basic_data.level = 1
    s.basic_data.exp = 0
    s.basic_data.fight_count = 0
    s.item_data = {}
    for k, v in pairs(START_ITEMS) do s.item_data[k] = v end
    local bl = {}
    for id, row in pairs(cfg("BuildingCfg")) do
        if row.UnitRace == 1 and row.IfBaseBuild == 1 and row.IfUnlock == 1 and (row.CostLv or 0) == 0 then
            bl[tostring(id)] = true
        end
    end
    s.train_data.building_list = bl
    s.train_data.skill_list = {}
    s.train_data.king_list = { ["101"] = 1 }
    s.train_data.cur_king_id = 101
    s.task.level_task = { task_id_list = {}, task_state = {}, task_reward = {}, level_id = 0, level_reward = {} }
    return s
end

-- 新玩家默认成长模式；S.NewFullSave 留给控制面板的「全解锁」
if not S.NewFullSave then
    S.NewFullSave = S.NewSave
    S.NewSave = function() return G.MakeSave(S.NewFullSave()) end
end

-- 登录：成长存档补全 level_task（旧版本建的成长存档、或缺字段）
table.insert(S.loginPushes, function()
    if G.Active() then
        local t = S.save.task
        t.level_task = t.level_task or { task_id_list = {}, task_state = {}, task_reward = {}, level_id = 0, level_reward = {} }
    end
end)

return G
