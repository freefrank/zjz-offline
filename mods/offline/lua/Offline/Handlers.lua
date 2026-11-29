-------------------------------------------------------------------------------
-- 离线服务器消息处理
-------------------------------------------------------------------------------
local S = OfflineServer
local On, Push, Ack = S.On, S.Push, S.Ack
local D = Network.msgDef
local battleData = require "Data/BattleData"

local function now_ms() return os.time() * 1000 end

-- 服务器时间
On("get_server_time", function()
    Push(D.get_server_time_res, { ret_code = 0, time = now_ms(), server_time = now_ms() })
end)

-- 新手引导步骤：记下来，永不回头
On("upload_tutorial_step", function(b)
    if b.step then S.save.common_data.tutorial_step = math.max(S.save.common_data.tutorial_step, b.step) end
    S.Persist()
end)
On("update_guide_data", function(b)
    Push(D.update_guide_data_res, { ret_code = 0 })
end)

-- 登录时服务器会先推的消息
table.insert(S.loginPushes, function()
    local t = os.date("*t")
    Push(D.get_week_reward_res, { ret_code = 0, one_week = 1, week_day = (t.wday + 5) % 7 + 1,
        state = 0, begin_day = now_ms(), item = {}, is_pick = 1 })
end)

-- 师徒（空）
On("master_info", function()
    Push(D.master_info_res, { ret_code = 0, data = {
        master_id = 0, master_exp = 0, is_master = 0, is_forbiden = 0, out_master = 0,
        apply_list = {}, class_mate_list = {}, now_student_list = {}, old_student_list = {},
        master_info = {},
    } })
end)

-- 周免兵种：全部已拥有，不需要周免
On("free_building", function()
    Push(D.free_buiding_res, { ret_code = 0, building_id = {} })
end)

-- 活动：全部关闭
On("check_activity_open", function()
    Push(D.check_activity_open_res, { ret_code = 0, ret = {},
        discount_gift = { buy_state = 1, bag_id = 0 },
        info = { puzzle_info = { chance = 0, buy_times = 0, opened = {}, reward = {} }, puzzle_task = {} } })
end)

On("get_season_pass_info", function()
    Push(D.get_season_pass_info_res, { ret_code = 0, info = S.save.season_pass_data })
end)

-------------------------------------------------------------------------------
-- 机器人对战
-------------------------------------------------------------------------------
-- 难度 -> BattleConfig（训练营 普通/中等/困难）
-- 训练场难度：1~2 原版 AI，3~5 规则机器人（评测：规则「困难」4:0 原版困难）
S.botLevels = {
    { cfg = 40005, name = "机器人·普通", level = 10 },
    { cfg = 40007, name = "机器人·中等", level = 20 },
    { cfg = 40007, name = "机器人·困难", level = 30, rule = 3 },
    { cfg = 40007, name = "机器人·大师", level = 30, rule = 4, runes = true },
    { cfg = 40007, name = "机器人·王者", level = 30, rule = 5, runes = true },
}

function S.StartBotFight(difficulty)
    local lv = S.botLevels[difficulty] or S.botLevels[1]
    local b = S.save.basic_data
    S.currentBot = difficulty
    S.bootOK = false
    S.botOpts = { cfg = lv.cfg, aiGold = lv.aiGold or 3, aiStrategy = 1,
        aiKing = lv.aiKing or tonumber((battleData.configs["BattleCfg"][tostring(lv.cfg)] or {}).AIGodID) or 101,
        controller = lv.rule and "rule" or "native", botLevel = lv.rule,
        aiRunes = lv.runes and S.RandomRunePageJson and S.RandomRunePageJson() or "" }
    FightManager.set_single_fight(false, lv.cfg, lv.name, lv.level, b.name, b.level, b.icon, b.icon_frame)
    Loading.LoadFightScene(1, LoadSceneType._1v1)
end

On("begin_train_fight", function(b)
    Push(D.begin_train_fight_res, { ret_code = 0 })
    S.StartBotFight(tonumber(b.difficulty) or 1)
end)

-------------------------------------------------------------------------------
-- 卡池 / 战神 / 地图：本地保存
-------------------------------------------------------------------------------
S.Echo("change_card_pool_data", "change_card_pool_data_res")   -- 界面自己改 UserData，存档引用同一张表
S.Echo("change_card_pool_available", "change_card_pool_available_res")
S.Echo("use_king", "use_king_res", function(b)
    if b.king_id then UserData.train_data.cur_king_id = b.king_id end
end)
S.Echo("change_map", "change_map_res", function(b)
    local id = b.map_id or b.id
    if id then UserData.train_data.m_map = id end
end)

-- 通用开局：opts = { cfg, controller="native"|"rule", botLevel, aiGold, aiKing, aiRunes, selfBot, name, mode }
function S.StartMatch(opts)
    local b = S.save.basic_data
    S.currentBot = opts.mode or "custom"
    S.bootOK = false
    S.botOpts = { cfg = opts.cfg or 40007, aiGold = opts.aiGold or 3, aiStrategy = 1,
        aiKing = opts.aiKing or 101, aiRunes = opts.aiRunes or "",
        controller = opts.controller or "native", botLevel = opts.botLevel or 3, selfBot = opts.selfBot }
    FightManager.set_single_fight(false, S.botOpts.cfg, opts.name or "机器人", 30, b.name, b.level, b.icon, b.icon_frame)
    Loading.LoadFightScene(1, LoadSceneType._1v1)
end
