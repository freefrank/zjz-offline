-------------------------------------------------------------------------------
-- 重放 / 确定性校验
-- Replay.Check(id)：按记录的种子和双方配置重建战斗，按步号注入记录里的所有操作，
-- 收集事件序列，与原记录逐条对比，结果写 files/offline_replaycheck.json。
-- 事件送到 Lua 的时机受渲染影响，所以只比顺序和内容，不比步号。
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local Replay = {}
S.Replay = Replay
Replay.active = false

local DIR = "/sdcard/Android/data/com.dygame.fight/files/replays"
pcall(function() DIR = UnityEngine.Application.persistentDataPath .. "/replays" end)
local OUT = "/sdcard/Android/data/com.dygame.fight/files/offline_replaycheck.json"
local EXTRA_FRAMES = 600     -- 原记录结束后最多再跑这么多步

local function load(id)
    local f = io.open(DIR .. "/" .. id .. ".json", "r")
    if not f then return nil, "no file" end
    local rec = json.decode(f:read("*a"))
    f:close()
    return rec
end

-------------------------------------------------------------------------------
-- 注入
-------------------------------------------------------------------------------
local R
local function refl()
    if R then return R end
    local b = S.Boot.refl()
    local I = typeof("System.Int32")
    local F = typeof("System.Single")
    local r = { b = b }
    r.add = tolua.getmethod(b.tBattle, "AddStructureWithID", I, I, I)
    r.upgrade = tolua.getmethod(b.tBattle, "UpgradeStructure", I, I, I)
    r.sell = tolua.getmethod(b.tBattle, "SellBuilding", I, I, typeof("System.Boolean"))
    r.getCard = tolua.getmethod(b.tBattle, "GetUnitCard", I)
    r.predict = tolua.getmethod(b.tBattle, "Prediction", I)
    r.buySkill = tolua.getmethod(b.tBattle, "BuySkill", I, I, F, F)
    r.upSkill = tolua.getmethod(b.tBattle, "UpgradeSkill", I, I)
    r.tV3 = tolua.findtype("BattleManager.Vector3")
    r.useSkill = tolua.getmethod(b.tBattle, "UseSkill", I, I, r.tV3, I)
    r.tGold = tolua.findtype("BattleManager.eGoldChange")
    r.changeGold = tolua.getmethod(b.tPlayer, "ChangeMyGold", I, r.tGold)
    local toEnum = tolua.getmethod(tolua.findtype("System.Enum"), "ToObject", typeof("System.Type"), I)
    r.salary = toEnum:Call(r.tGold, 2)
    local fx = tolua.getfield(r.tV3, "x", b.BF.Instance + b.BF.Public)
    local fy = tolua.getfield(r.tV3, "y", b.BF.Instance + b.BF.Public)
    local fz = tolua.getfield(r.tV3, "z", b.BF.Instance + b.BF.Public)
    r.v3 = function(p)
        local v = tolua.createinstance(r.tV3)
        if p then
            if fx then fx:Set(v, p.x or 0) end
            if fy then fy:Set(v, p.y or 0) end
            if fz then fz:Set(v, p.z or 0) end
        end
        return v
    end
    R = r
    return r
end

local function battle()
    local b = S.Boot.refl()
    return b.fBM:Get(b.inst:Get(nil, nil))
end

-- bt：指定战斗（无画面模拟用），默认当前战场
local function apply(inp, st, bt)
    local r = refl()
    bt = bt or battle()
    local p, a, t = inp.p, inp.a or {}, inp.t
    if t == "build" or t == "bot_build" or t == "bot_hero" then
        r.add:Call(bt, a.slot, p, a.id)
    elseif t == "upgrade" or t == "bot_upgrade" then
        r.upgrade:Call(bt, a.slot, a.branch or 0, p)
    elseif t == "bot_skill" then
        r.useSkill:Call(bt, a.id, p, r.v3(nil), 0)
    elseif t == "bot_gold" then
        r.changeGold:Call(S.Boot.refl().gp:Call(bt, p), a.v, r.salary)
    elseif t == "msg" then
        local e = a.e
        if e == 17 then r.getCard:Call(bt, p)
        elseif e == 5 then r.predict:Call(bt, p)
        elseif e == 14 then r.useSkill:Call(bt, a.id, p, r.v3(a.pos), a.flag or 0)
        elseif e == 12 then r.buySkill:Call(bt, a.id, p, (a.pos and a.pos.x) or 0, (a.pos and a.pos.y) or 0)
        elseif e == 13 then r.upSkill:Call(bt, a.id, p)
        elseif e == 3 then r.sell:Call(bt, a.id, p, false)
        else
            st.unhandled[#st.unhandled + 1] = e
        end
    else
        st.unhandled[#st.unhandled + 1] = t
    end
end

-------------------------------------------------------------------------------
-- 回放期间屏蔽界面操作（只认注入的）
-------------------------------------------------------------------------------
for _, name in ipairs({ "PlaceBuilding", "UpgradeBuilding", "SendFightMsg" }) do
    local orig = CustomHelper[name]
    CustomHelper[name] = function(...)
        if Replay.active then return end
        return orig(...)
    end
end

-------------------------------------------------------------------------------
-- 对比
-------------------------------------------------------------------------------
local function key(e)
    -- {f, type, id, i1, f2, x, z, s}，不比 f
    return string.format("%s|%s|%s|%.3f|%.2f|%.2f|%s", tostring(e[2]), tostring(e[3]), tostring(e[4]),
        tonumber(e[5]) or 0, tonumber(e[6]) or 0, tonumber(e[7]) or 0, tostring(e[8]))
end

-- 只影响界面、不影响战斗状态的事件：失败操作产生的"资源不足"提示（失败的尝试不进记录）
local IGNORE = { [25] = true }
local function filtered(list)
    local out = {}
    for _, e in ipairs(list) do if not IGNORE[e[2]] then out[#out + 1] = e end end
    return out
end

local function countByType(list)
    local c = {}
    for _, e in ipairs(list) do local k = tostring(e[2]); c[k] = (c[k] or 0) + 1 end
    return c
end

local function compare(orig, mine)
    orig, mine = filtered(orig), filtered(mine)
    local n = math.min(#orig, #mine)
    for i = 1, n do
        if key(orig[i]) ~= key(mine[i]) then
            return i - 1, { index = i, orig = key(orig[i]), replay = key(mine[i]), origFrame = orig[i][1], replayFrame = mine[i][1] }
        end
    end
    return n, nil
end

local function finish(st, replayWin)
    if st.done then return end
    st.done = true
    Replay.active = false
    S.Lockstep.preStep = nil
    local mine = S.Recorder.compare or {}
    S.Recorder.compare = nil
    local matched, mismatch = compare(st.rec.events, mine)
    local fo, fm = filtered(st.rec.events), filtered(mine)
    local out = {
        id = st.id, seed = st.rec.header.seed, origEvents = #fo, replayEvents = #fm,
        origByType = countByType(fo), replayByType = countByType(fm),
        matchedPrefix = matched, firstMismatch = mismatch,
        origWin = st.rec.result and st.rec.result.win, replayWin = replayWin,
        origFrames = st.rec.result and st.rec.result.frames, replayFrames = S.Lockstep.frame,
        inputs = #st.rec.inputs, applied = st.applied, unhandled = st.unhandled,
        identical = (mismatch == nil and #fm == #fo and replayWin == (st.rec.result and st.rec.result.win)),
    }
    local f = io.open(OUT, "w")
    if f then f:write(json.encode(out)); f:close() end
    Replay.last = out
    S.log(string.format("replay check %s: matched %d/%d events, win %s/%s", st.id, matched, #fo,
        tostring(out.origWin), tostring(replayWin)))
end

-- 战斗结束：AI 模式 BattleEnd
local _battleEnd = BattleField.BattleEnd
BattleField.BattleEnd = function(self, mygroup, eventType, id, ...)
    if Replay.active and Replay.state then
        local st = Replay.state
        S.currentBot = nil      -- 不计入战绩
        finish(st, mygroup ~= id)
    end
    return _battleEnd(self, mygroup, eventType, id, ...)
end

-------------------------------------------------------------------------------
-- 入口
-------------------------------------------------------------------------------
-- mode = "check"：对比事件；"watch"：观看（原版录像界面，倍速/暂停/退出）
function Replay.Check(id, mode)
    mode = mode or "check"
    local rec, err = load(id)
    if not rec then error("replay " .. tostring(id) .. ": " .. tostring(err)) end
    local h = rec.header
    if not h.seed or type(h.players) ~= "table" then error("record has no seed/players (old or fallback record)") end
    local me, opp = h.players[1], h.players[2]
    -- 模组不同，数值不同，重放会和原局对不上
    local curHash = S.Mods and S.Mods.hash or "vanilla"
    if (h.modHash or "vanilla") ~= curHash then
        S.log("replay " .. tostring(id) .. ": mod hash " .. tostring(h.modHash or "vanilla") .. " ~= current " .. curHash)
        pcall(function() (require "Common/commonFuncs").ShowTips("这局用的模组和当前不同，录像可能和原局不一致") end)
    end

    -- 同一步内保持记录顺序（table.sort 不稳定，同步里两边的操作顺序会被打乱，随机数消耗顺序也会变）
    for i, inp in ipairs(rec.inputs) do inp._i = i end
    table.sort(rec.inputs, function(x, y)
        if x.f ~= y.f then return x.f < y.f end
        return x._i < y._i
    end)
    local st = { id = id, rec = rec, next = 1, applied = 0, unhandled = {}, mode = mode }
    Replay.state = st
    Replay.active = true
    S.Recorder.compare = {}      -- 观看时也对比，日志里能看到画面是否和原局一致

    S.Lockstep.preStep = function(frame)
        while st.next <= #rec.inputs and rec.inputs[st.next].f <= frame do
            local inp = rec.inputs[st.next]
            st.next = st.next + 1
            local ok, e = pcall(apply, inp, st)
            if ok then st.applied = st.applied + 1 else st.unhandled[#st.unhandled + 1] = "err:" .. tostring(e) end
        end
        local limit = ((rec.result and rec.result.frames) or 0) + EXTRA_FRAMES
        if frame > limit then finish(st, nil) end
    end

    local b = S.save.basic_data
    local names = h.names or {}
    local myName = names[1] or {}
    local oppName = names[2] or {}
    S.currentBot = "replay"
    S.bootOK = false
    S.botOpts = { cfg = h.cfg, seed = h.seed, replay = true,
        me = { uid = me.uid, king = me.king, runes = me.runes, buildings = me.buildings, skills = me.skills },
        controller = opp.controller or "native", botLevel = 3,
        aiGold = opp.gold or 3, aiStrategy = opp.strategy or 1, aiKing = opp.king or 101, aiRunes = opp.runes or "" }
    FightManager.set_single_fight(false, h.cfg, oppName.name or "对手", oppName.level or 30,
        myName.name or b.name, myName.level or b.level, myName.icon or b.icon, myName.icon_frame or b.icon_frame)
    if FightManager.user_list and FightManager.user_list[2] then
        FightManager.user_list[2].icon = oppName.icon or FightManager.user_list[2].icon
        FightManager.user_list[2].icon_frame = oppName.icon_frame or FightManager.user_list[2].icon_frame
    end
    if mode == "watch" then
        FightManager.fightData.fight_type = h.fightType or FightType.friendly
        FightManager.fightData.duration = math.floor(((rec.result and rec.result.frames) or 0) / 10)
        FightManager.view_tag = 1
        FightManager.fight_order = (h.playerID or 0) + 1
        FightManager.set_view_mode(true)
    end
    Loading.LoadFightScene(1, LoadSceneType._1v1)
    return true
end

Replay.Load = load
Replay.Apply = apply

function Replay.Watch(id)
    return Replay.Check(id, "watch")
end

-------------------------------------------------------------------------------
-- 战绩列表：用本地战斗记录填充原版「个人信息 → 战绩」
-------------------------------------------------------------------------------
local function toRecordEntry(sm)
    local myID = sm.playerID or 0
    local names = sm.names or {}
    local myUid = UserData.basic_data and UserData.basic_data.uid or 10001
    local function player(idx, order)
        local n = names[idx] or {}
        local uid = (idx == 1) and myUid or 2
        local isMe = (idx == 1)
        local win = (sm.win and isMe) or ((not sm.win) and not isMe)
        local built = (sm.built and sm.built[order + 1]) or {}
        local e = { uid = uid, order = order,
            basic_data = { uid = uid, name = n.name or (isMe and UserData.basic_data.name) or "对手",
                icon = n.icon or "21001", icon_frame = n.icon_frame or "22001", level = n.level or 1 },
            building_list = built, hero_id = sm.hero and sm.hero[order + 1] or nil,
            result_type = win and FightResultType.Shengli or FightResultType.Shibai,
            score = isMe and (sm.scoreAfter or 0) or (n.score or 0),
            last_score = isMe and (sm.scoreBefore or 0) or (n.score or 0) }
        return e
    end
    return {
        fight_id = sm.id, date = (sm.time or os.time()) * 1000, is_win = sm.win and true or false,
        fight_type = sm.fightType or FightType.friendly, scene_type = SceneType._1v1,
        duration = math.floor((sm.frames or 0) / 10),
        fight_data = { player(1, myID), player(2, 1 - myID) },
        replayable = sm.replayable,
        offline_label = (sm.mode == "ranked") and "1对1排位" or "训练赛",
    }
end

-- 原版只有联机模式，标签默认都是"排位"；离线记录按模式改写
local PIM = require "DYGame.PlayerInfoFacade.Mediator.PlayerInfoPanelMediator"
local _setRecord = PIM.SetRecordData
PIM.SetRecordData = function(self, icon, i, ...)
    local r = _setRecord(self, icon, i, ...)
    pcall(function()
        local rec = UserData.fight_record_list[i]
        if rec and rec.offline_label then icon:Find("Type"):GetComponent("Text").text = rec.offline_label end
    end)
    return r
end

function S.RefreshRecordList()
    -- 原版界面从数组末尾往前显示，所以按"旧→新"排，最新的显示在最上面
    local newest = {}
    for _, sm in ipairs(S.save.replays or {}) do
        if #newest >= 20 then break end
        newest[#newest + 1] = sm
    end
    local list = {}
    for i = #newest, 1, -1 do list[#list + 1] = toRecordEntry(newest[i]) end
    UserData.fight_record_list = list
end

-- 「观看」：原版会去录像服务器下载；这里改成本地重放
local _getReplay = FightManager.get_replay_data
FightManager.get_replay_data = function(param, id)
    for _, sm in ipairs(S.save.replays or {}) do
        if sm.id == id then
            if sm.replayable == nil then
                -- 旧索引没有这个字段：看记录里有没有种子和发牌请求（逐步推进之后的记录都有）
                local rec = load(id)
                local has17 = false
                for _, inp in ipairs((rec and rec.inputs) or {}) do
                    if inp.t == "msg" and inp.a and inp.a.e == 17 then has17 = true break end
                end
                sm.replayable = rec ~= nil and rec.header and rec.header.seed ~= nil and has17
            end
            if not sm.replayable then
                (require "Common/commonFuncs").ShowTips("这条记录是旧版本录的，无法回放")
                FightManager.view_tag = 0
                FightManager.fight_order = nil
                return
            end
            local ok, err = pcall(Replay.Watch, id)
            if not ok then
                logError("[Offline] watch failed: " .. tostring(err))
                Replay.active = false
                FightManager.set_view_mode(false)
            end
            return
        end
    end
    return _getReplay(param, id)
end

-- 录像进度条：原版按每步通知累加 deltaTime，观看时改为直接按已执行步数算，
-- 切后台、丢通知都不会漂；总长 = 原记录步数 × 步长
local RPM = require "DYGame.FightFacade.Mediator.ReplayPanelMediator"
local _onDelta = RPM.OnUpdateDeltaTime
RPM.OnUpdateDeltaTime = function(self, notification, ...)
    local st = Replay.state
    if Replay.active and st and st.mode == "watch" and self.isCreate and S.Lockstep then
        local interval = S.Lockstep.interval or 0.1
        local total = ((st.rec.result and st.rec.result.frames) or 0) * interval
        if total > 0 then self.mMaxTime = total end
        self.mcurTime = math.min(S.Lockstep.frame * interval, self.mMaxTime or total)
        self:ShowTimeBar()
        return
    end
    return _onDelta(self, notification, ...)
end

-- 离开战场（包括录像界面自己的退出）时清掉重放状态，免得继续屏蔽界面操作
local _restart = BattleField.restart
BattleField.restart = function(...)
    Replay.active = false
    Replay.state = nil
    if S.Lockstep then S.Lockstep.preStep = nil end
    if S.Recorder then S.Recorder.compare = nil end
    return _restart(...)
end

-- 录像界面「退出」走 exit_fight_live
S.On("exit_fight_live", function()
    Replay.active = false
    S.Lockstep.preStep = nil
    S.Push(Network.msgDef.exit_fight_live_res, { ret_code = 0 })
end)

return Replay
