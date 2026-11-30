-------------------------------------------------------------------------------
-- 战斗记录
-- 每局写一个 files/replays/<id>.json：
--   header : 版本、时间、模式、BattleConfig、随机种子、双方完整配置（战神/符文/兵种/法术/AI 参数）
--   inputs : 玩家操作 {f=逻辑帧, p=玩家ID, t=类型, a=参数}（人和规则机器人都记）
--   events : Lua 收到的战场事件 {f, t, id, i, v, x, z, s}
--   result : 胜负、时长、双方统计
-- 有种子 + 配置 + 操作，就能重放或做联机的帧同步；events 用来做分析和训练数据。
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local Rec = {}
S.Recorder = Rec

local MAX_INDEX = 200
local DIR = "/sdcard/Android/data/com.dygame.fight/files/replays"
pcall(function() DIR = UnityEngine.Application.persistentDataPath .. "/replays" end)

local cur = nil
local pendingPlace = nil

-- 重放时：不记操作，事件另存一份用来对比
Rec.compare = nil

local function frame()
    if S.Lockstep and S.Lockstep.active then return S.Lockstep.frame end
    local f = 0
    pcall(function()
        local r = S.Boot.refl()
        f = r.fIdx:Get(r.inst:Get(nil, nil))
    end)
    return f
end
Rec.frame = frame

local function v3(p)
    if type(p) == "table" or type(p) == "userdata" then
        local ok, x, y, z = pcall(function() return p.x, p.y, p.z end)
        if ok then return { x = x, y = y, z = z } end
    end
    return nil
end

-- v2：逐步推进 + 记录发牌请求，之后的记录可以完整重放
function Rec.Start(header)
    -- 双方显示信息（战绩列表、观看时的名字头像）
    header.names = {}
    for i, u in ipairs(FightManager.user_list or {}) do
        header.names[i] = { name = u.name, icon = u.icon, icon_frame = u.icon_frame, level = u.level,
            score = u._1v1_score }
    end
    header.fightType = FightManager.fightData and FightManager.fightData.fight_type
    header.modHash = S.Mods and S.Mods.hash or "vanilla"   -- 用了模组的局，重放时要同样的模组
    cur = { v = 2, header = header, inputs = {}, events = {} }
    cur.header.id = os.date("%Y%m%d_%H%M%S") .. "_" .. math.random(1000, 9999)
    cur.header.time = os.time()
end

function Rec.Active() return cur ~= nil end

function Rec.Input(playerID, t, args)
    if Rec.compare or not cur then return end
    cur.inputs[#cur.inputs + 1] = { f = frame(), p = playerID, t = t, a = args }
end

local SKIP = { [6] = true }   -- BattleUpdateEnd：每帧一条，帧号已经在每条事件里
function Rec.Event(eventType, id, iArg1, fArg2, pos, sArg3)
    if SKIP[eventType] then return end
    local target = Rec.compare or (cur and cur.events)
    if not target then return end
    local p = v3(pos)
    target[#target + 1] = { frame(), eventType, id, iArg1, fArg2,
        p and math.floor(p.x * 100) / 100 or 0, p and math.floor(p.z * 100) / 100 or 0, sArg3 }
end

-- 战绩列表用的摘要
function Rec.Summary(rec)
    local h, res = rec.header, rec.result or {}
    local built = { [0] = {}, [1] = {} }
    local seen = { [0] = {}, [1] = {} }
    local hero = {}
    local cfg = (require "Data/BattleData").configs["BuildingCfg"] or {}
    for _, inp in ipairs(rec.inputs) do
        local a = inp.a or {}
        if (inp.t == "build" or inp.t == "bot_build" or inp.t == "bot_hero") and a.id and built[inp.p] then
            local b = cfg[tostring(a.id)]
            if b and b.IfHero == 1 then
                hero[inp.p] = hero[inp.p] or a.id
            elseif not seen[inp.p][a.id] and #built[inp.p] < 7 then
                seen[inp.p][a.id] = true
                table.insert(built[inp.p], a.id)
            end
        end
    end
    return { id = h.id, time = h.time, mode = h.mode, v = rec.v, replayable = (rec.v or 1) >= 2 and h.seed ~= nil,
        win = res.win, frames = res.frames, inputs = #rec.inputs, events = #rec.events,
        fightType = h.fightType, names = h.names, playerID = h.playerID or 0,
        built = { built[0], built[1] }, hero = { hero[0], hero[1] },
        scoreBefore = res.scoreBefore, scoreAfter = res.scoreAfter }
end

function Rec.Finish(result)
    if not cur then return end
    local rec = cur
    cur = nil
    rec.result = result
    rec.result.frames = frame()
    local ok, err = pcall(function()
        os.execute("mkdir -p '" .. DIR .. "'; chmod 777 '" .. DIR .. "'")
        local path = DIR .. "/" .. rec.header.id .. ".json"
        local f = io.open(path, "w")
        if not f then error("cannot open " .. path) end
        f:write(json.encode(rec))
        f:close()
        os.execute("chmod 666 '" .. path .. "'")
        S.save.replays = S.save.replays or {}
        table.insert(S.save.replays, 1, Rec.Summary(rec))
        if S.RefreshRecordList then pcall(S.RefreshRecordList) end
        while #S.save.replays > MAX_INDEX do
            local old = table.remove(S.save.replays)
            if old and old.id then os.remove(DIR .. "/" .. old.id .. ".json") end
        end
        S.Persist()
    end)
    if not ok then logError("[Offline] replay save failed: " .. tostring(err)) end
    for _, fn in ipairs(Rec.onFinish or {}) do              -- 每日任务等统计（Offline/Tasks）
        local okf, errf = pcall(fn, rec)
        if not okf then logError("[Offline] onFinish: " .. tostring(errf)) end
    end
    return rec.header.id
end

-------------------------------------------------------------------------------
-- 采集玩家操作（本机玩家通过这几个 CustomHelper 调用进入 C#）
-------------------------------------------------------------------------------
local function me() return BattleField.playerID or 0 end

local _prepare = CustomHelper.PreparePlacement
CustomHelper.PreparePlacement = function(id, ready, ...)
    if ready then pendingPlace = id end
    return _prepare(id, ready, ...)
end

-- 战斗在移植版上时（Offline/Port），操作交给 .so，不进原版 BattleField 的处理函数
local function port() return S.Port and S.Port.active and S.Port end

local _place = CustomHelper.PlaceBuilding
CustomHelper.PlaceBuilding = function(index, pos, ...)
    local a = { slot = index, id = tonumber(pendingPlace), pos = v3(pos) }
    Rec.Input(me(), "build", a)
    local P = port()
    if P then return P.FromUI({ t = "build", p = me(), a = a }, _place, index, pos, ...) end
    return _place(index, pos, ...)
end

local _upgrade = CustomHelper.UpgradeBuilding
-- 界面传的是 (槽位, 升级分支 0/1)，见 BuildingPanelMediator：arg1 = 选中建筑 id(槽位)，arg2 = upgradeIndex-1
CustomHelper.UpgradeBuilding = function(slot, branch, ...)
    local a = { slot = tonumber(slot), branch = tonumber(branch) }
    Rec.Input(me(), "upgrade", a)
    local P = port()
    if P then return P.FromUI({ t = "upgrade", p = me(), a = a }, _upgrade, slot, branch, ...) end
    return _upgrade(slot, branch, ...)
end

local _send = CustomHelper.SendFightMsg
CustomHelper.SendFightMsg = function(eventType, id, flag, pos, ...)
    -- 发牌请求(17)也记：发牌会消耗战斗随机数，重放必须在同一步请求
    local a = { e = eventType, id = id, flag = flag, pos = v3(pos) }
    Rec.Input(me(), "msg", a)
    local P = port()
    if P then return P.FromUI({ t = "msg", p = me(), a = a }, _send, eventType, id, flag, pos, ...) end
    return _send(eventType, id, flag, pos, ...)
end

-- 战场事件
local _syncing = BattleField.Syncing
BattleField.Syncing = function(mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...)
    if cur or Rec.compare then pcall(Rec.Event, eventType, id, iArg1, fArg2, pos, sArg3) end
    return _syncing(mygroup, eventType, id, iArg1, fArg2, pos, unit, sArg3, ...)
end

return Rec
