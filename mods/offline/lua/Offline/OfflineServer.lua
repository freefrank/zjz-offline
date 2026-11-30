-------------------------------------------------------------------------------
-- 战就战 离线服务器
-- 接管 Network.SendMsg，在本地生成回包后调用 Network.OnMsg。
-- 存档写在 persistentDataPath/offline_save.json。
-------------------------------------------------------------------------------
local json = require "cjson"
local battleData = require "Data/BattleData"
pcall(function() json.encode_sparse_array(true) end)

OfflineServer = {}
local this = OfflineServer

local handlers = {}
this.loginPushes = {}   -- 登录时在 push_user_data 之前推送的消息
this.handlers = handlers
this.save = nil
this.verbose = true

local SAVE_VERSION = 4

local function now_ms()
    return os.time() * 1000
end

local function log(msg)
    logWarn("[Offline] " .. tostring(msg))
end
this.log = log

-------------------------------------------------------------------------------
-- 存档
-------------------------------------------------------------------------------
local function save_path()
    local base = "/sdcard/Android/data/com.dygame.fight/files"
    pcall(function() base = UnityEngine.Application.persistentDataPath end)
    return base .. "/offline_save.json"
end

function this.Persist()
    local ok, err = pcall(function()
        local f = io.open(save_path(), "w")
        f:write(json.encode(this.save))
        f:close()
    end)
    if not ok then log("save failed: " .. tostring(err)) end
end

local function cfg(name)
    if not battleData.configs or not battleData.configs[name] then
        battleData.GetBattleData()
    end
    return battleData.configs[name] or {}
end
this.cfg = cfg

local function all_keys(t, filter)
    local r = {}
    for k, v in pairs(t) do
        if not filter or filter(v) then r[tostring(k)] = true end
    end
    return r
end

function this.NewSave()
    local buildings = all_keys(cfg("BuildingCfg"))
    local skills = all_keys(cfg("MagicCfg"))
    local kings = {}
    for k, _ in pairs(cfg("WarBossCfg")) do kings[tostring(k)] = 1 end

    local s = {
        _version = SAVE_VERSION,
        basic_data = {
            uid = 10001,
            name = "离线玩家",
            level = 30,
            exp = 0,
            icon = "21021",
            icon_frame = "22001",
            fight_count = 100,
            create_time = now_ms(),
            clan_id = 0,
            active_time = now_ms(),
        },
        item_data = {
            ["10001"] = 9999999,   -- 金币
            ["10002"] = 999999,    -- 钻石
        },
        train_data = {
            building_list = buildings,
            skill_list = skills,
            skin_list = {},
            king_list = kings,
            talent_list = {},
            now_gate_id = 0,
            m_map = 17001,
            cur_king_id = 101,
            free_card_data = { pick_group = 1, card_group = { ["1"] = {}, ["2"] = {}, ["3"] = {}, ["4"] = {} } },
        },
        common_data = {
            tutorial_step = 1000000,
            achieve_data = {},
        },
        guide_data = {},
        day_data = {
            prize_1v1 = 0, prize_2v2 = 0, prize_mid = 0, prize_champion = 0,
            total_prize_1v1 = 0, total_prize_2v2 = 0, total_prize_mid = 0, total_prize_champion = 0,
            max_prize_1v1 = 99, max_prize_2v2 = 99, max_prize_mid = 99, max_champion = 99,
            red_bag = 0, apple = 0, MainUIReward = 0,
        },
        week_data = { ClanReward = 0 },
        ranking_data = { ["0"] = { score = 0, global_ranking = 0, region_ranking = 0 },
                         ["1"] = { score = 0, global_ranking = 0, region_ranking = 0 }, hero_stat = {} },
        history_ranking_data = {},
        stat_data = { win_count = 0, lose_count = 0 },
        task = {
            daily_task = { task_state = {}, task_reward = {} },
            level_task = {},
            season_daily_task = { task_list = {} },
            season_challenge_task = { task_list = {} },
            task_reward = 0, now = now_ms(),
        },
        friend_data = { friend_list = {}, msg_list = {}, apply_list = {}, is_forbiden = 0 },
        email_list = {},
        fight_record_list = {},
        special_reward = {},
        new_config_data = {},
        recharge_count = 0,
        is_open_bag = 1,
        first_flag = 1073741823,   -- 各种首次提示都当作已看过
        season_pass_data = { season_id = 69, season_exp = 0, season_cutoff = 0,
            reward = {}, pay_reward = {}, pay_check = 0 },
    }
    return s
end

function this.Load()
    local data
    pcall(function()
        local f = io.open(save_path(), "r")
        if f then
            data = json.decode(f:read("*a"))
            f:close()
        end
    end)
    if type(data) ~= "table" or data._version ~= SAVE_VERSION then
        log("creating new save")
        data = this.NewSave()
        this.save = data
        this.Persist()
    end
    this.save = data
    return data
end

-------------------------------------------------------------------------------
-- 消息收发
-------------------------------------------------------------------------------
-- 发回包给 Lua 层（下一帧执行，模拟网络异步）
function this.Push(msgID, body)
    local payload = json.encode(body or {})
    coroutine.start(function()
        coroutine.step()
        if this.verbose then log("<< " .. msgID .. " " .. string.sub(payload, 1, 300)) end
        local ok, err = pcall(Network.OnMsg, msgID, payload)
        if not ok then logError("[Offline] OnMsg " .. msgID .. " failed: " .. tostring(err)) end
    end)
end

function this.Handle(msgID, body)
    if this.verbose then
        local ok, s = pcall(json.encode, body or {})
        log(">> " .. tostring(msgID) .. " " .. string.sub(ok and s or "?", 1, 300))
    end
    local h = handlers[msgID]
    if not h then
        log("unhandled msgID " .. tostring(msgID))
        return
    end
    local ok, err = pcall(h, body or {}, msgID)
    if not ok then logError("[Offline] handler " .. msgID .. " failed: " .. tostring(err)) end
end

function this.On(name, fn)
    local id = Network.msgDef[name]
    if not id then
        log("unknown msg name " .. name)
        return
    end
    handlers[id] = fn
end

-- 回包 = 请求内容 + ret_code=0
function this.Echo(name, resName, fn)
    this.On(name, function(body)
        local r = { ret_code = 0 }
        for k, v in pairs(body or {}) do r[k] = v end
        if fn then fn(body, r) end
        this.Push(Network.msgDef[resName], r)
        this.Persist()
    end)
end

-- 只回一个成功包
function this.Ack(name, resName, extra)
    this.On(name, function(body)
        local r = { ret_code = 0 }
        for k, v in pairs(extra or {}) do r[k] = v end
        this.Push(Network.msgDef[resName], r)
    end)
end

-------------------------------------------------------------------------------
-- 登录
-------------------------------------------------------------------------------
function this.Login()
    local s = this.Load()
    s.basic_data.active_time = now_ms()
    s.first_flag = s.first_flag or 1073741823
    -- 旧存档迁移：ranking_data 改成原版 {"0"={score..}, "1"={score..}}
    if type(s.ranking_data) ~= "table" or type(s.ranking_data["0"]) ~= "table" then
        local old = s.ranking_data or {}
        s.ranking_data = { ["0"] = { score = tonumber(old._1v1_score) or 0, global_ranking = 0, region_ranking = 0 },
                           ["1"] = { score = tonumber(old._2v2_score) or 0, global_ranking = 0, region_ranking = 0 },
                           hero_stat = old.hero_stat or {} }
    end
    UserData.accountID = "offline"
    for _, fn in ipairs(this.loginPushes) do pcall(fn) end
    this.Push(Network.msgDef.push_user_data, s)
    -- 登录完成后让存档直接引用 UserData 里的表，界面里的修改会一起存下来
    coroutine.start(function()
        while not (UserData.basic_data and UserData.train_data) do coroutine.wait(0.2) end
        for k, _ in pairs(s) do
            if type(UserData[k]) == "table" then s[k] = UserData[k] end
        end
        if this.RefreshRecordList then pcall(this.RefreshRecordList) end
    end)
end

-------------------------------------------------------------------------------
-- 安装
-------------------------------------------------------------------------------
function this.Install()
    if this.installed then return end
    this.installed = true

    Network.SendMsg = function(msgID, msgBody)
        this.Handle(msgID, msgBody)
    end

    -- 登录按钮直接走本地登录
    local loginMediator = require "DYGame.LoginFacade.Mediator.LoginMediator"
    loginMediator.sendLoginMsg = function(self)
        if self.isLoginIn then return end
        self.isLoginIn = true
        this.Login()
    end

    require "Offline/Handlers"
    local okg, errg = pcall(require, "Offline/Growth")     -- 成长模式（等级、解锁、等级奖励）
    if not okg then logError("[Offline] Growth: " .. tostring(errg)) end
    local okd, errd = pcall(require, "Offline/Deck")
    if not okd then logError("[Offline] Deck: " .. tostring(errd)) end
    local okr, errr = pcall(require, "Offline/Runes")
    if not okr then logError("[Offline] Runes: " .. tostring(errr)) end
    local okl, errl = pcall(require, "Offline/Lockstep")
    if not okl then logError("[Offline] Lockstep: " .. tostring(errl)) end
    local okc, errc = pcall(require, "Offline/Recorder")
    if not okc then logError("[Offline] Recorder: " .. tostring(errc)) end
    local okbt, errbt = pcall(require, "Offline/Bot")
    if not okbt then logError("[Offline] Bot: " .. tostring(errbt)) end
    local okm, errm = pcall(require, "Offline/Mods")        -- 战斗配置覆盖（files/mods/*.json）
    if not okm then logError("[Offline] mods: " .. tostring(errm)) end
    local okpt, errpt = pcall(require, "Offline/Port")      -- 战斗跑在 C# 移植版（libzjzbattle.so）
    if not okpt then logError("[Offline] Port: " .. tostring(errpt)) end
    local okb, errb = pcall(require, "Offline/BattleBoot")
    if not okb then logError("[Offline] BattleBoot: " .. tostring(errb)) end
    local ok, err = pcall(require, "Offline/UIPatches")
    if not ok then logError("[Offline] UIPatches: " .. tostring(err)) end
    local okk, errk = pcall(require, "Offline/Ranked")      -- 最后加载：它的 BattleEnd 包装在最外层
    if not okk then logError("[Offline] Ranked: " .. tostring(errk)) end
    local okp, errp = pcall(require, "Offline/Replay")      -- 最后：BattleEnd 和界面屏蔽在最外层
    if not okp then logError("[Offline] Replay: " .. tostring(errp)) end
    local oks, errs = pcall(require, "Offline/Shop")         -- 商城、宝箱、国王宝藏、酒馆
    if not oks then logError("[Offline] Shop: " .. tostring(errs)) end
    local okt, errt = pcall(require, "Offline/Tasks")        -- 每日任务（要在 Recorder、Growth 之后）
    if not okt then logError("[Offline] Tasks: " .. tostring(errt)) end
    local okpn, errpn = pcall(require, "Offline/Panel")       -- 控制面板（右侧「离线」按钮）
    if not okpn then log("Panel: " .. tostring(errpn)) end
    local okrp, errrp = pcall(require, "Offline/Report")     -- 诊断日志上传（zjz-log.zkx.ca）
    if not okrp then log("Report: " .. tostring(errrp)) end
    pcall(require, "Offline/DevConsole")
    pcall(require, "Offline/Eval")
    pcall(require, "Offline/Sim")          -- 开发用：无画面模拟 / 训练（正式包不带）
    pcall(require, "Offline/Train")
    pcall(require, "Offline/Oracle")       -- 开发用：给 PC 端移植版出标准答案
    pcall(require, "Offline/PortCheck")    -- 开发用：移植版和原版并排重放比对
    log("installed")
end

return OfflineServer
