-------------------------------------------------------------------------------
-- 离线版界面调整
-------------------------------------------------------------------------------
local S = OfflineServer
local funcs = require "Common/commonFuncs"

-- 登录后不自动弹首充、登录奖励、活动公告
MainUIPanelCtrl.showLoginReward = false
MainUIPanelCtrl.showFirstRecharge = false
MainUIPanelCtrl.showActicty = false
MainUIPanelCtrl.InitFirstRechargeReward = function() end

-- 「1对1」走原版排位匹配（由 Offline/Ranked 处理）；训练场第 4 关是自选难度练习
S.openBotPicker = false

local TrainingMediator = require "DYGame.TrainingFacade.Mediator.TrainingMediator"
local _initToggle = TrainingMediator.InitToggle
TrainingMediator.InitToggle = function(self, ...)
    local r = _initToggle(self, ...)
    if S.openBotPicker then
        S.openBotPicker = false
        pcall(function()
            self.elements.TogStage4:GetComponent("Toggle").isOn = true
        end)
        self:StartStage4()
    end
    return r
end

-- 训练关卡全部解锁
TrainingMediator.CheckUnlock = function() return true end

-- 训练场难度框：原版 3 个按钮扩成 5 个（普通/中等/困难/大师/王者）
local EXTRA = { { label = "大师", diff = 4 }, { label = "王者", diff = 5 } }
-- 原版按钮的文字是烤在图片里的：盖一条同色底，再放一行新字（借用面板里现成的文字样式）
local function setLabel(self, go, text)
    pcall(function()
        local rt = go:GetComponent(typeof(UnityEngine.RectTransform))
        local w, h = rt.sizeDelta.x, rt.sizeDelta.y
        local strip = UnityEngine.GameObject("ExtraLabel")
        strip.transform:SetParent(go.transform, false)
        local img = strip:AddComponent(typeof(UnityEngine.UI.Image))
        img.color = Color.New(0.40, 0.11, 0.42, 1)
        img.raycastTarget = false
        local srt = strip:GetComponent(typeof(UnityEngine.RectTransform))
        srt.sizeDelta = Vector2.New(w * 0.78, h * 0.27)
        srt.anchoredPosition = Vector2.New(0, -h * 0.30)
        local tgo = newObject(self.elements.TxtTips.Text.gameObject)
        tgo.transform:SetParent(strip.transform, false)
        local t = tgo:GetComponent(typeof(UnityEngine.UI.Text))
        t.text = text
        t.raycastTarget = false
        -- TextAnchor.MiddleCenter = 4，FontStyle.Bold = 1（这两个枚举没导出到 Lua，用反射按数值设置）
        pcall(function()
            require "tolua.reflection"
            for _, asm in ipairs({ "UnityEngine.UI", "UnityEngine.TextRenderingModule", "UnityEngine.CoreModule" }) do
                pcall(tolua.loadassembly, asm)
            end
            local BF = require "System.Reflection.BindingFlags"
            local tt = tolua.findtype("UnityEngine.UI.Text")
            local toEnum = tolua.getmethod(tolua.findtype("System.Enum"), "ToObject", typeof("System.Type"), typeof("System.Int32"))
            local pa = tolua.getproperty(tt, "alignment", BF.Instance + BF.Public)
            pa:Set(t, toEnum:Call(tolua.findtype("UnityEngine.TextAnchor"), 4), nil)
            local pf = tolua.getproperty(tt, "fontStyle", BF.Instance + BF.Public)
            pf:Set(t, toEnum:Call(tolua.findtype("UnityEngine.FontStyle"), 1), nil)
        end)
        pcall(function()
            local sh = tgo:AddComponent(typeof(UnityEngine.UI.Shadow))
            sh.effectColor = Color.New(0, 0, 0, 0.8)
        end)
        t.fontSize = math.floor(h * 0.2)
        t.color = Color.New(1, 1, 1, 1)
        local trt = tgo:GetComponent(typeof(UnityEngine.RectTransform))
        trt.anchorMin = Vector2.New(0, 0)
        trt.anchorMax = Vector2.New(1, 1)
        trt.offsetMin = Vector2.New(0, 0)
        trt.offsetMax = Vector2.New(0, 0)
        trt.anchoredPosition = Vector2.New(0, 0)
    end)
end
local _stage4 = TrainingMediator.StartStage4
TrainingMediator.StartStage4 = function(self, ...)
    local r = _stage4(self, ...)
    if not self.__extraButtons then
        self.__extraButtons = true
        pcall(function()
            local easy = self.elements.BtnEasy.transform
            local normal = self.elements.BtnNormal.transform
            local hard = self.elements.BtnHard.transform
            local dx = normal.localPosition.x - easy.localPosition.x
            local all = { easy, normal, hard }
            for i, e in ipairs(EXTRA) do
                local go = newObject(hard.gameObject)
                go.transform:SetParent(hard.parent, false)
                local p = hard.localPosition
                go.transform.localPosition = Vector3.New(p.x + dx * i, p.y, p.z)
                setLabel(self, go, e.label)
                local diff = e.diff
                CustomHelper.AddClickHandler(go, function()
                    CustomHelper.ReadyPlaySound("ButtonClick")
                    self:onBeginAITrain(diff)
                end)
                all[#all + 1] = go.transform
            end
            -- 整体居中，必要时缩小
            local n = #all
            local scale = math.min(1, 900 / (math.abs(dx) * n + 1))
            for i, t in ipairs(all) do
                local p = t.localPosition
                t.localPosition = Vector3.New((i - (n + 1) / 2) * dx * scale, p.y, p.z)
                t.localScale = Vector3.one * scale
            end
        end)
    end
    return r
end

-------------------------------------------------------------------------------
-- 联网玩法提示不可用
-------------------------------------------------------------------------------
local unsupported = {
    "begin_2v2_ranking", "begin_midfight_ranking", "begin_crazymode_ranking", "begin_double_hero",
    "join_champion", "champion_match", "begin_clan_league", "register_clan_league",
    "enter_2v2_team_panel", "enter_midfight_panel", "friendly_fight_apply", "new_1v1_challenge",
    "watch_fight_live", "watcher_recommend_record", "create_clan", "search_clan", "apply_clan",
    "friend_apply", "search_user", "submit_gift_code", "get_top_data",
}
local function tip()
    funcs.ShowTips("离线版不支持联网玩法，请从「1对1」排位或训练场挑战机器人")
end
for _, name in ipairs(unsupported) do
    S.On(name, tip)
end
local _click2v2 = MainUIPanelCtrl.click2V2Match
MainUIPanelCtrl.click2V2Match = function() tip() end

-------------------------------------------------------------------------------
-- 战斗结束：记录战绩，发少量奖励
-------------------------------------------------------------------------------
local _battleEnd = BattleField.BattleEnd
BattleField.BattleEnd = function(self, mygroup, eventType, id, ...)
    local ok, err = pcall(function()
        if FightManager.is_ai_mode and S.currentBot and S.currentBot ~= "ranked" and not FightManager.is_view_mode then
            local win = mygroup ~= id
            local s = S.save
            s.stat_data = s.stat_data or { win_count = 0, lose_count = 0 }
            s.bot_stats = s.bot_stats or {}
            local key = tostring(S.currentBot)
            local bs = s.bot_stats[key] or { win = 0, lose = 0 }
            if win then
                s.stat_data.win_count = (s.stat_data.win_count or 0) + 1
                bs.win = bs.win + 1
            else
                s.stat_data.lose_count = (s.stat_data.lose_count or 0) + 1
                bs.lose = bs.lose + 1
            end
            s.bot_stats[key] = bs
            s.basic_data.fight_count = (s.basic_data.fight_count or 0) + 1
            pcall(S.RecordEnd, win, { difficulty = key })
            S.currentBot = nil
            S.Persist()
        end
    end)
    if not ok then logError("[Offline] BattleEnd hook: " .. tostring(err)) end
    return _battleEnd(self, mygroup, eventType, id, ...)
end
