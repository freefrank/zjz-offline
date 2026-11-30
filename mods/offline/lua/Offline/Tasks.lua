-------------------------------------------------------------------------------
-- 每日任务（仿官服）：每天按 Task_random.json 的 6 个槽位各抽 1 个任务，对局结束和解锁兵种时累计进度，
-- 任务面板领取（get_task_reward level = 任务 Type）发 Task.json 的 drop_item/drop_count 和 Badge 个徽章（10013）。
-- 原版任务池里很多任务离线做不了（公会、好友、2v2、锦标赛、评论……），只从下面能统计的任务里抽；
-- 槽位的池子里一个都没有时，换成同一档（Type）里能统计的任务。协议见 docs/protocol/progression-tasks.md。
-- 成长任务（Type 6，level = 99）：两条链，从 38 和 39 开始，领取后接 AfterTaskID；离线做不了的直接算完成。
-------------------------------------------------------------------------------
local S = OfflineServer
local battleData = require "Data/BattleData"

local T = {}
S.Tasks = T

local function cfg(name) return battleData.configs[name] or {} end
local function today() return os.date("%Y-%m-%d") end

-- 能统计的 TaskType（Task.json 的 TaskType 字段）
local K = {
    RANKED_WIN = { [21] = true, [83] = true, [36] = true }, -- 天梯胜利（1v1）
    RANKED_PLAY = { [34] = true },                     -- 进行天梯 1v1
    GOD_LEVEL = { [37] = true },                       -- 战神升到 N 级：记最高阶
    TACTIC = { [44] = true },                          -- 天梯 1v1 中使用冲屯
    STREAK = { [28] = true, [81] = true },             -- 天梯连胜：记今天达到的最高连胜
    FIRST_BLOOD = { [15] = true, [77] = true },        -- 首战告捷
    GOLD = { [30] = true, [86] = true },               -- 天梯战斗结算获得金币
    EXP = { [87] = true },                             -- 天梯战斗获得经验
    UPGRADE_HERO = { [27] = true },
    UPGRADE = { [72] = true },                         -- 天梯中升级兵种次数
    BUILD = { [74] = true },                           -- 天梯中建造兵种次数
    HERO_OUT = { [60] = true },                        -- 天梯中出场英雄次数
    WIN_DWARF = { [20] = true },                       -- 用矮人王获胜
    WIN_RACE5_HERO = { [82] = true },                  -- 用前五个种族的英雄获胜
    SPELL = { [10] = true },                           -- 天梯中使用法术次数
    TRAIN_WIN = { [57] = true },                       -- 挑战模式或训练场胜利
    UNLOCK = { [61] = true },                          -- 解锁任意兵种
}
local COUNTABLE = {}
for _, set in pairs(K) do for tt in pairs(set) do COUNTABLE[tt] = true end end
local CHAIN_STARTS = { 38, 39 }

local function countable(row) return row and COUNTABLE[row.TaskType] and row.Type >= 0 and row.Type <= 5 end

-------------------------------------------------------------------------------
-- 每天抽任务
-------------------------------------------------------------------------------
-- Task_random.json 客户端不加载（原版只有服务器用），自己从 config.unity3d 读
local function randomSlots()
    if not battleData.configs["Task_random"] then
        local ok, c = pcall(function() return require("cjson").decode(CustomHelper.ReadConfig("Task_random.json")) end)
        battleData.configs["Task_random"] = ok and c or {}
        if not ok then S.log("Task_random.json: " .. tostring(c)) end
    end
    return battleData.configs["Task_random"]
end
-- 登录后存档和 UserData 引用同一批表；登录推送前 UserData 还是空的，所以一律读写 S.save
local function level() return tonumber(S.save and S.save.basic_data and S.save.basic_data.level) or 1 end
local function taskTable() return S.save and S.save.task end

local function roll()
    local tasks = cfg("TaskCfg")
    local chosen, used = {}, {}
    local slots = {}
    for _, s in pairs(randomSlots()) do slots[#slots + 1] = s end
    table.sort(slots, function(a, b) return a.ID < b.ID end)
    for _, slot in ipairs(slots) do
        local cand = {}
        for _, id in ipairs(slot.RandomID_Range or {}) do
            local row = tasks[tostring(id)]
            if countable(row) and (row.OpenLevel or 0) <= level() and not used[id] then cand[#cand + 1] = id end
        end
        if #cand == 0 then                               -- 池子里没有离线能做的：同一档里换一个
            for id, row in pairs(tasks) do
                id = tonumber(id)
                if countable(row) and row.Type == slot.Type and (row.OpenLevel or 0) <= level() and not used[id] then
                    cand[#cand + 1] = id
                end
            end
            table.sort(cand)
        end
        if #cand > 0 then
            local id = cand[math.random(#cand)]
            used[id] = true
            chosen[#chosen + 1] = id
        end
    end
    local dt = { task_state = {}, task_reward = {} }
    for _, id in ipairs(chosen) do
        dt.task_state[tostring(id)] = 0
        dt.task_reward[tostring(id)] = 0
    end
    return dt
end

-- 跨天就重抽；返回是否变了
function T.EnsureToday()
    local task = taskTable()
    if not task then return false end
    if S.save.daily_task_day == today() and next(task.daily_task and task.daily_task.task_state or {}) then
        return false
    end
    task.daily_task = roll()
    S.save.daily_task_day = today()
    S.Persist()
    return true
end

local function push()
    if S.Growth then S.Growth.PushTasks() end
end

-------------------------------------------------------------------------------
-- 成长任务链（客户端 InitLevelGrowupPanel 要求 task_id_list 里恰好两条）
-------------------------------------------------------------------------------
local function godLevel()
    local best = 0
    for id in pairs(S.save.train_data and S.save.train_data.king_list or {}) do
        local row = cfg("WarBossCfg")[tostring(id)]
        if row and row.GodLevel then best = math.max(best, row.GodLevel) end
    end
    return best
end

local function activate(lt, id)
    local row = cfg("TaskCfg")[tostring(id)]
    if not row then return end
    id = tostring(id)
    lt.task_id_list[id] = 1
    lt.task_reward[id] = 0
    if not COUNTABLE[row.TaskType] then
        lt.task_state[id] = row.Target                   -- 离线做不了（好友、公会、2v2、徒弟……）：直接算完成
    elseif K.GOD_LEVEL[row.TaskType] then
        lt.task_state[id] = math.min(row.Target, godLevel())
    else
        lt.task_state[id] = 0
    end
end

function T.EnsureChains()
    local task = taskTable()
    if not task then return false end
    task.level_task = task.level_task or {}
    local lt = task.level_task
    lt.task_id_list = lt.task_id_list or {}
    lt.task_state = lt.task_state or {}
    lt.task_reward = lt.task_reward or {}
    lt.level_reward = lt.level_reward or {}
    lt.level_id = lt.level_id or 0
    if next(lt.task_id_list) then return false end
    for _, id in ipairs(CHAIN_STARTS) do activate(lt, id) end
    S.Persist()
    return true
end

-- 进度：kind 是 K 里的一组 TaskType；mode "add" 累加，"max" 取最大。每日任务和成长链一起算
function T.Progress(kind, n, mode)
    if not (n and n > 0 and taskTable()) then return end
    if T.EnsureToday() then push() end
    T.EnsureChains()
    local tasks = cfg("TaskCfg")
    local changed = false
    local function apply(list, states, rewards)
        for id in pairs(list) do
            local row, st = tasks[id], states[id] or 0
            if row and kind[row.TaskType] and rewards[id] ~= 1 then
                local v = (mode == "max") and math.max(st, n) or (st + n)
                v = math.min(v, row.Target)
                if v ~= st then states[id] = v; changed = true end
            end
        end
    end
    local dt = taskTable().daily_task
    apply(dt.task_state, dt.task_state, dt.task_reward)
    local lt = taskTable().level_task
    apply(lt.task_id_list, lt.task_state, lt.task_reward)
    if changed then S.Persist() end
    return changed
end

-------------------------------------------------------------------------------
-- 对局结束统计
-------------------------------------------------------------------------------
-- 天梯结算（Ranked.Finish 调用）：输赢、连胜、首杀、金币、经验
function T.OnRankedEnd(r)
    local ch = T.Progress(K.RANKED_PLAY, 1) or false
    if r.win then ch = T.Progress(K.RANKED_WIN, 1) or ch end
    ch = T.Progress(K.STREAK, r.streak or 0, "max") or ch
    if tonumber(r.firstBlood) == 1 then ch = T.Progress(K.FIRST_BLOOD, 1) or ch end
    ch = T.Progress(K.GOLD, r.gold or 0) or ch
    ch = T.Progress(K.EXP, r.exp or 0) or ch
    if ch then push() end
end

-- 战斗记录（Recorder.onFinish）：建造、升级、出英雄、法术、用某些英雄获胜、训练场胜利
local function onRecord(rec)
    local h, res = rec.header or {}, rec.result or {}
    local me = h.playerID or 0
    local ranked = h.mode == "ranked"
    local training = tonumber(h.mode) ~= nil
    if not (ranked or training) then return end
    local ch = false
    if training then
        if res.win then ch = T.Progress(K.TRAIN_WIN, 1) or ch end
        if ch then push() end
        return
    end
    local bcfg, mcfg = cfg("BuildingCfg"), cfg("MagicCfg")
    local builds, upgrades, heroUp, heroOut, spells, tactics = 0, 0, 0, 0, 0, 0
    local heroSlots, usedHero = {}, {}
    for _, inp in ipairs(rec.inputs or {}) do
        local a = inp.a or {}
        if inp.p == me then
            if inp.t == "build" and a.id then
                local b = bcfg[tostring(a.id)]
                if b and b.IfHero == 1 then
                    heroOut = heroOut + 1
                    heroSlots[a.slot or -1] = true
                    usedHero[tostring(a.id)] = b
                else
                    builds = builds + 1
                end
            elseif inp.t == "upgrade" then
                if heroSlots[a.slot or -2] then heroUp = heroUp + 1 else upgrades = upgrades + 1 end
            elseif inp.t == "msg" and a.e == 14 and mcfg[tostring(a.id)] then
                spells = spells + 1
            elseif inp.t == "msg" and a.e == 14 and (a.id == 700001 or a.id == 700002) then
                tactics = tactics + 1                    -- 屯兵 700001 / 冲锋 700002
            end
        end
    end
    ch = T.Progress(K.BUILD, builds) or ch
    ch = T.Progress(K.UPGRADE, upgrades) or ch
    ch = T.Progress(K.UPGRADE_HERO, heroUp) or ch
    ch = T.Progress(K.HERO_OUT, heroOut) or ch
    ch = T.Progress(K.SPELL, spells) or ch
    ch = T.Progress(K.TACTIC, tactics) or ch
    if res.win then
        if usedHero["611810"] then ch = T.Progress(K.WIN_DWARF, 1) or ch end
        for _, b in pairs(usedHero) do
            if (b.UnitRace or 99) <= 5 then ch = T.Progress(K.WIN_RACE5_HERO, 1) or ch; break end
        end
    end
    if ch then push() end
end

if S.Recorder then
    S.Recorder.onFinish = S.Recorder.onFinish or {}
    table.insert(S.Recorder.onFinish, onRecord)
end

function T.OnUnlock(n)
    if T.Progress(K.UNLOCK, n or 1) then push() end
end

function T.OnGodUpgrade()
    if T.Progress(K.GOD_LEVEL, godLevel(), "max") then push() end
end

-------------------------------------------------------------------------------
-- 领取（Growth 的 get_task_reward 处理不了 level 98 以外的，交给这里）
-------------------------------------------------------------------------------
function T.Claim(b, row, reply)
    local id = tostring(b.task_id)
    if tonumber(b.level) == 99 then                      -- 成长链
        T.EnsureChains()
        local lt = taskTable().level_task
        local st = lt.task_state[id]
        if not lt.task_id_list[id] or lt.task_reward[id] == 1 or (st or 0) < row.Target then return reply({ ret_code = 1 }) end
        S.Growth.Give(S.Growth.TaskDrops(row))
        if (row.AfterTaskID or 0) ~= 0 and cfg("TaskCfg")[tostring(row.AfterTaskID)] then
            lt.task_id_list[id], lt.task_state[id], lt.task_reward[id] = nil, nil, nil
            activate(lt, row.AfterTaskID)
        else
            lt.task_reward[id] = 1                       -- 链的最后一个：留着显示已领取
        end
        S.Persist()
        push()                                           -- 先推再回包（见 Growth 的等级奖励）
        reply({})
        return
    end
    local dt = taskTable().daily_task or {}
    local st = dt.task_state and dt.task_state[id]
    if not st or dt.task_reward[id] == 1 or st < row.Target then return reply({ ret_code = 1 }) end
    dt.task_reward[id] = 1
    local drops = S.Growth.TaskDrops(row)
    if (row.Badge or 0) > 0 then drops["10013"] = (drops["10013"] or 0) + row.Badge end
    S.Growth.Give(drops)
    reply({})
end

-- 登录时：跨天重抽（push_user_data 里带着 task）
table.insert(S.loginPushes, function() pcall(T.EnsureToday); pcall(T.EnsureChains) end)

if S.Growth then
    S.Growth.ClaimTask = function(b, row)
        T.Claim(b, row, function(body) S.Growth.Reply("get_task_reward", body) end)
    end
end

-- 打开任务面板：客户端只发 refresh_time_task + get_server_time，自己不刷新列表，
-- 要等 push_task_data（MainUIPanelCtrl.FreshDailyTask → OnRefresh 带消息体）才填任务。原版服务器应该也是这样推的。
S.On("refresh_time_task", function()
    T.EnsureToday()
    T.EnsureChains()
    push()
    S.Push(Network.msgDef.refresh_time_task_res, { ret_code = 0 })
end)

-- 打开任务面板时客户端会要服务器时间：顺便检查跨天
local timeHandler = S.handlers and S.handlers[Network.msgDef.get_server_time]
if timeHandler then
    S.handlers[Network.msgDef.get_server_time] = function(b, id)
        if T.EnsureToday() then push() end
        return timeHandler(b, id)
    end
end

return T
