-------------------------------------------------------------------------------
-- 1v1 排位（对机器人）
-- 规则取自 HighLadder 配置：段位按分数，赢 +KNum，输 -RNum，连胜按 Ratio 加成（上限 RatioMax）。
-- 机器人强度跟玩家分数走（AI 策略档位 + 经济等级 + 高段位给 AI 符文和随机战神）。
-- 结算走原版 PvP 结算界面（BattleField.BattleEnd_ + FightResultPanel）。
-------------------------------------------------------------------------------
local S = OfflineServer
local D = Network.msgDef
local battleData = require "Data/BattleData"
local json = require "cjson"

local R = {}
S.Ranked = R

local MATCH_DELAY = { 2, 5 }        -- 匹配等待秒数
local WIN_GOLD_BONUS = 1            -- 金币倍率

local function now_ms() return os.time() * 1000 end

-------------------------------------------------------------------------------
-- 存档
-------------------------------------------------------------------------------
local function ladder()
    local s = S.save
    local rd = UserData.ranking_data
    if type(rd) ~= "table" or type(rd["0"]) ~= "table" then
        rd = { ["0"] = { score = 0, global_ranking = 0, region_ranking = 0 },
               ["1"] = { score = 0, global_ranking = 0, region_ranking = 0 },
               hero_stat = {} }
        UserData.ranking_data = rd
        s.ranking_data = rd
    end
    s.ladder = s.ladder or { streak = 0, best = 0, wins = 0, losses = 0, day = os.date("%Y%m%d") }
    -- 跨天重置三胜宝箱
    local today = os.date("%Y%m%d")
    if s.ladder.day ~= today then
        s.ladder.day = today
        UserData.day_data.prize_1v1 = 0
        UserData.day_data.total_prize_1v1 = 0
    end
    return rd["0"], s.ladder
end
R.ladder = ladder

local function tierOf(score)
    local best
    for _, v in pairs(battleData.configs["HighLadderCfg"]) do
        if score >= v.RankNumMin and score <= v.RankNumMax then return v end
        if not best or v.RankNumMin > best.RankNumMin then best = v end
    end
    return best
end
R.tierOf = tierOf

-------------------------------------------------------------------------------
-- 机器人强度
-------------------------------------------------------------------------------
-- 分数段 -> BattleConfig（决定 AI 策略档位）、经济等级、是否给 AI 符文/随机战神
local BOT_TIERS = {
    -- 低分段：原版 AI（BattleConfig 决定策略档）；评测里规则「入门」1:2 输给原版困难，所以排在它前面
    { max = 599,  cfg = 40005, gold = 2, label = "新兵" },
    { max = 1199, cfg = 40006, gold = 3, label = "老兵" },
    { max = 1799, cfg = 40007, rule = 1, runes = false, label = "入门" },
    { max = 2399, cfg = 40007, gold = 3, label = "精英" },
    -- 高分段：规则机器人（Offline/Bot），带符文和随机战神
    { max = 2999, cfg = 40007, rule = 2, runes = true,  label = "普通" },
    { max = 3599, cfg = 40007, rule = 3, runes = true,  label = "困难" },
    { max = 4199, cfg = 40007, rule = 4, runes = true,  label = "大师" },
    { max = 1e9,  cfg = 40007, rule = 5, runes = true,  label = "王者" },
}
R.BOT_TIERS = BOT_TIERS

local function botTier(score)
    for _, t in ipairs(BOT_TIERS) do
        if score <= t.max then return t end
    end
    return BOT_TIERS[#BOT_TIERS]
end

local function randomKing()
    local ids = {}
    for k, v in pairs(battleData.configs["WarBossCfg"]) do
        local id = tonumber(k)
        if id and id >= 101 and id < 200 then ids[#ids + 1] = id end
    end
    return #ids > 0 and ids[math.random(#ids)] or 101
end

local function randomName()
    local cfg = battleData.configs["NameCfg"] or {}
    local function pick(field, offset)
        for _ = 1, 30 do
            local v = cfg[tostring(math.random(1, 300) + offset)]
            if v and v[field] and v[field] ~= "" then return v[field] end
        end
        return ""
    end
    local n = pick("name01", 900) .. pick("name02", 900) .. pick("name03", 900)
    if n == "" then n = "神秘对手" .. math.random(100, 999) end
    return n
end

local function randomIcon()
    local ids = {}
    for k, v in pairs(battleData.configs["HeadCfg"] or {}) do
        local id = tonumber(k)
        if id and id >= 21001 and id <= 21099 then ids[#ids + 1] = tostring(id) end
    end
    return #ids > 0 and ids[math.random(#ids)] or "21001"
end

-------------------------------------------------------------------------------
-- 匹配
-------------------------------------------------------------------------------
local matching = nil

function R.StartRanked()
    local me, lad = ladder()
    local bt = botTier(me.score)
    local b = UserData.basic_data
    local opp = {
        name = randomName(), icon = randomIcon(), icon_frame = "22001",
        level = math.min(30, math.max(1, b.level + math.random(-3, 3))),
        score = math.max(0, me.score + math.random(-120, 120)),
        king = (bt.rule and randomKing()) or tonumber((battleData.configs["BattleCfg"][tostring(bt.cfg)] or {}).AIGodID) or 101,
    }
    R.current = { startScore = me.score, opp = opp, tier = bt, startTime = os.time() }

    FightManager.fightData = { fight_type = FightType.ranking, scene_type = SceneType._1v1,
        load_scene_type = LoadSceneType._1v1, fight_id = os.time() }
    FightManager.game1v1Or2v2 = 1
    FightManager.set_ai_mode(true)
    FightManager.guide_stage = false
    FightManager.battleConfigID = bt.cfg
    FightManager.user_list = {
        { level = b.level, icon = b.icon, icon_frame = b.icon_frame, name = b.name, uid = b.uid,
          active_time = now_ms(), status = 0, exp = b.exp or 0, _1v1_score = me.score, _2v2_score = 0 },
        { level = opp.level, icon = opp.icon, icon_frame = opp.icon_frame, name = opp.name, uid = 2,
          active_time = now_ms(), status = 0, exp = 0, _1v1_score = opp.score, _2v2_score = 0 },
    }
    S.currentBot = "ranked"
    S.bootOK = false
    S.botOpts = { cfg = bt.cfg, aiGold = bt.gold or 3, aiStrategy = 1, aiKing = opp.king,
        aiRunes = bt.runes and S.RandomRunePageJson and S.RandomRunePageJson() or "",
        controller = bt.rule and "rule" or "native", botLevel = bt.rule }
    Loading.LoadFightScene(1, LoadSceneType._1v1)
end

S.On("begin_1v1_ranking", function()
    S.Push(D.begin_1v1_ranking_res, { ret_code = 0 })
    local token = {}
    matching = token
    coroutine.start(function()
        coroutine.wait(math.random(MATCH_DELAY[1], MATCH_DELAY[2]))
        if matching ~= token then return end
        matching = nil
        local ok, err = pcall(R.StartRanked)
        if not ok then logError("[Offline] StartRanked: " .. tostring(err)) end
    end)
end)

S.On("cancel_1v1_ranking", function()
    matching = nil
    S.Push(D.cancel_1v1_ranking_res, { ret_code = 0 })
end)

-- 三胜宝箱
S.On("get_fight_box_prize", function(b)
    local drop
    if S.Growth and S.Growth.Active() then              -- 成长模式：按 DailyBox.json → ItemBag 掉落
        local row = (battleData.configs["DailyBoxCfg"] or {})[tostring(b.type or 0)]
        drop = row and S.Growth.RollBag(row.Award) or {}
        S.Growth.Give(drop)
    else
        drop = { ["10001"] = 1000, ["10002"] = 50 }
        for id, n in pairs(drop) do
            UserData.item_data[id] = (UserData.item_data[id] or 0) + n
        end
    end
    S.Persist()
    S.Push(D.get_fight_box_prize_res, { ret_code = 0, type = b.type or 0, drop_list = drop })
end)

-- 个人信息面板：天梯数据 + 战绩列表（原版是 JSON 字符串数组）
S.On("get_stat_data", function()
    ladder()
    for _, k in ipairs({ "0", "1" }) do
        local d = UserData.ranking_data[k]
        d.win_count = d.win_count or 0
        d.lose_count = d.lose_count or 0
    end
    UserData.ranking_data.hero_stat = UserData.ranking_data.hero_stat or {}
    if S.RefreshRecordList then pcall(S.RefreshRecordList) end
    local records = {}
    for _, e in ipairs(UserData.fight_record_list or {}) do records[#records + 1] = json.encode(e) end
    S.Push(D.get_stat_data_res, { ret_code = 0, ranking_data = UserData.ranking_data,
        history_ranking_data = UserData.history_ranking_data or {},
        achieve_data = UserData.common_data.achieve_data or {}, clan_data = {},
        fight_record_list = records })
end)

S.On("end_fight_confirm", function()
    S.Push(D.end_fight_confirm_res, { ret_code = 0 })
end)

-------------------------------------------------------------------------------
-- 结算
-------------------------------------------------------------------------------
local function playerStats(id)
    local st = S.Boot.PlayerStats(id)
    st.gold = nil
    return st
end

-- 返回给 BattleField.BattleEnd_ 的消息（原版服务器 end_fight_notify 格式）
function R.Finish(win)
    local cur = R.current
    R.current = nil
    local me, lad = ladder()
    local tier = tierOf(me.score)
    local last = me.score
    local delta, ratio = 0, 0
    if win then
        lad.streak = math.max(0, lad.streak) + 1
        ratio = math.min(tier.RatioMax or 100, math.max(0, lad.streak - 1) * (tier.Ratio or 10))
        delta = math.floor((tier.KNum or 100) * (1 + ratio / 100) + 0.5)
        lad.wins = lad.wins + 1
    else
        lad.streak = 0
        delta = -(tier.RNum or 50)
        lad.losses = lad.losses + 1
    end
    me.score = math.max(0, me.score + delta)
    if win then me.win_count = (me.win_count or 0) + 1 else me.lose_count = (me.lose_count or 0) + 1 end
    pcall(S.RecordEnd, win, { scoreBefore = me.score - delta, scoreAfter = math.max(0, me.score), tier = cur and cur.tier and cur.tier.label })
    lad.best = math.max(lad.best or 0, me.score)

    local addGold = win and math.floor((tier.GoldReward or 200) * WIN_GOLD_BONUS) or 0
    local addExp = win and 30 or 10
    UserData.item_data["10001"] = (UserData.item_data["10001"] or 0) + addGold
    if win and S.Growth and S.Growth.Active() and (S.Growth.WIN_GEMS or 0) > 0 then
        S.Growth.Give({ ["10002"] = S.Growth.WIN_GEMS })     -- 离线的钻石来源（见 Growth.WIN_GEMS）
    end
    if S.Growth then S.Growth.AddExp(addExp)              -- 按等级经验表进位升级
    else UserData.basic_data.exp = (UserData.basic_data.exp or 0) + addExp end
    if win then
        UserData.day_data.total_prize_1v1 = (UserData.day_data.total_prize_1v1 or 0) + 1
    end
    UserData.basic_data.fight_count = (UserData.basic_data.fight_count or 0) + 1
    S.Persist()
    if S.Tasks then
        pcall(S.Tasks.OnRankedEnd, { win = win, streak = lad.streak, gold = addGold, exp = addExp,
            firstBlood = (S.Boot.PlayerStats(BattleField.playerID or 0) or {}).IsFirstBlood })
    end

    local b = UserData.basic_data
    local myID = BattleField.playerID or 0
    local enemyID = 1 - myID
    local mine = playerStats(myID)
    local theirs = playerStats(enemyID)
    local function entry(base, stats, isWin, score, lastScore)
        local e = { basic_data = base, is_win = isWin, result_type = isWin and FightResultType.Shengli or FightResultType.Shibai,
            score = score, last_score = lastScore }
        for k, v in pairs(stats) do e[k] = v end
        return e
    end
    local meEntry = entry({ uid = b.uid, name = b.name, icon = b.icon, icon_frame = b.icon_frame, level = b.level, exp = b.exp },
        mine, win, me.score, last)
    meEntry.add_gold = addGold
    meEntry.add_exp = addExp
    meEntry.adjust_ratio = ratio
    meEntry.win_streak_count = lad.streak
    meEntry.cur_box_count = UserData.day_data.prize_1v1 or 0
    meEntry.total_count = UserData.day_data.total_prize_1v1 or 0
    meEntry.season_maintain = 0
    meEntry.apple_today = 0
    meEntry.red_bag_today = 0
    local opp = cur and cur.opp or { name = "?", icon = "21001", icon_frame = "22001", level = 1, score = 0 }
    local oppEntry = entry({ uid = 2, name = opp.name, icon = opp.icon, icon_frame = opp.icon_frame, level = opp.level, exp = 0 },
        theirs, not win, opp.score, opp.score)

    local list = {}
    list[myID + 1] = meEntry
    list[enemyID + 1] = oppEntry
    return {
        fight_type = FightType.ranking,
        fight_id = os.time(),
        duration = cur and (os.time() - cur.startTime) or 0,
        winner = win and (myID + 1) or (enemyID + 1),
        FightDataList = list,
    }
end

-- AI 模式的 BattleEnd：排位改走 PvP 结算
local _battleEnd = BattleField.BattleEnd
BattleField.BattleEnd = function(self, mygroup, eventType, id, ...)
    if FightManager.is_ai_mode and S.currentBot == "ranked" and not FightManager.is_view_mode then
        S.currentBot = nil
        local ok, msg = pcall(R.Finish, mygroup ~= id)
        if ok then
            FightManager.is_ai_mode = false          -- BattleEnd_ 只在非 AI 模式弹结算面板
            FightManager.current_state = "idle"
            FightManager.is_fightingEnd = true
            local ok2, err = pcall(BattleField.BattleEnd_, msg)
            if ok2 then return end
            logError("[Offline] ranked BattleEnd_: " .. tostring(err))
            FightManager.is_ai_mode = true
        else
            logError("[Offline] ranked finish: " .. tostring(msg))
        end
    end
    return _battleEnd(self, mygroup, eventType, id, ...)
end

return R
