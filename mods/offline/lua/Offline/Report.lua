-------------------------------------------------------------------------------
-- 诊断日志上传：启动后把本机信息和游戏进程自己的 logcat（应用不需要权限就能读自己的日志，
-- 包括之前几次启动的，比如卡在检查更新、Lua 还没加载的那次）发到 zjz-log.zkx.ca（tools/logsink）。
-- 只发上次上传之后的新行；没网就下次启动再试。控制面板「状态」页可以关掉或手动上传。
-- 每局结束后也把这局的战斗记录（去掉逐帧事件：种子 + 操作就能重放）排进队列上传，同一个开关。
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local R = { enabled = true, last = nil, lastId = nil, status = "未上传", busy = false,
    install = nil, queue = {}, matches = 0, matchStatus = "" }
S.Report = R

local HOST = "https://zjz-log.zkx.ca"
local URL = HOST .. "/v1/log?k=aYBE1-EMaXB4oS9TCG5Xa233"
local MAX_BYTES = 400 * 1024

local BASE = "/sdcard/Android/data/com.dygame.fight/files"
pcall(function() BASE = UnityEngine.Application.persistentDataPath end)
local STATE = BASE .. "/report.json"

local function loadState()
    local f = io.open(STATE, "r")
    if not f then return end
    local ok, t = pcall(json.decode, f:read("*a"))
    f:close()
    if ok and type(t) == "table" then
        if t.enabled == false then R.enabled = false end
        R.last, R.lastId = t.last, t.lastId
        R.install, R.queue, R.matches = t.install, type(t.queue) == "table" and t.queue or {}, t.matches or 0
    end
end

local function saveState()
    pcall(function()
        local f = io.open(STATE, "w")
        f:write(json.encode({ enabled = R.enabled, last = R.last, lastId = R.lastId,
            install = R.install, queue = R.queue, matches = R.matches }))
        f:close()
    end)
end

-- 游戏进程（同一 UID）的日志，上次上传之后的部分；返回行列表和最后一行的时间戳
local function collectLog()
    local p = io.popen("logcat -d -v threadtime -t 6000 2>&1")
    if not p then return {}, nil end
    local lines, newest = {}, nil
    for line in p:lines() do
        local ts = line:match("^(%d%d%-%d%d %d%d:%d%d:%d%d%.%d%d%d)")
        if ts then
            if not R.last or ts > R.last then
                lines[#lines + 1] = line
                newest = ts
            end
        elseif #lines > 0 then
            lines[#lines + 1] = line
        end
    end
    p:close()
    local size, from = 0, #lines + 1                  -- 太长就只留最后的部分
    for i = #lines, 1, -1 do
        size = size + #lines[i] + 1
        if size > MAX_BYTES then break end
        from = i
    end
    local out = {}
    for i = from, #lines do out[#out + 1] = lines[i] end
    return out, newest
end

local function info()
    local t = {}
    pcall(function()
        local si = UnityEngine.SystemInfo
        t.device = si.deviceModel
        t.os = si.operatingSystem
        t.memory = si.systemMemorySize
    end)
    t.install = R.install
    t.code = OfflineBoot and OfflineBoot.code
    t.bootError = OfflineBoot and OfflineBoot.error
    pcall(function()
        local f = io.open(LuaFramework.Util.DataPath .. "version.txt", "r")
        if f then t.res = f:read("*a"); f:close() end
    end)
    t.persistentDataPath = BASE
    pcall(function() t.dataPath = UnityEngine.Application.dataPath end)
    pcall(function() t.scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name end)
    if S.Port then t.engine = { enabled = S.Port.Enabled(), source = S.Port.source, error = S.Port.loadError } end
    if S.Mods then t.mods = { hash = S.Mods.hash, errors = S.Mods.errors } end
    t.time = os.date("%Y-%m-%d %H:%M:%S")
    return t
end

-- reason: "startup" / "manual"；manual 时不管开关
function R.Upload(reason, done)
    if R.busy then return false end
    if reason ~= "manual" and not R.enabled then return false end
    local lines, newest = collectLog()
    local body = info()
    body.reason = reason
    body.lines = lines
    local ok, payload = pcall(json.encode, body)
    if not ok then R.status = "打包失败：" .. tostring(payload); return false end
    R.busy = true
    R.status = "上传中…"
    local www = UnityEngine.WWW.New(URL, payload)
    local waited = 0
    local timer
    timer = Timer.New(function()
        waited = waited + 1
        if not www.isDone and waited < 60 then return end
        timer:Stop()
        R.busy = false
        local err = (not www.isDone) and "超时" or www.error
        local id = (not err) and www.text and www.text:match('"id":"([%w%-_]+)"')
        if id then
            R.lastId = id
            if newest then R.last = newest end
            saveState()
            R.status = "已上传（" .. #lines .. " 行）"
        else
            R.status = "上传失败：" .. tostring(err or www.text)
        end
        S.log("report " .. reason .. ": " .. R.status)
        if done then pcall(done, id ~= nil) end
    end, 1, -1, true)
    timer:Start()
    return true
end

-------------------------------------------------------------------------------
-- 对战记录
-------------------------------------------------------------------------------
local REPLAYS = BASE .. "/replays"

local function post(url, payload, done)
    local www = UnityEngine.WWW.New(url, payload)
    local waited, timer = 0, nil
    timer = Timer.New(function()
        waited = waited + 1
        if not www.isDone and waited < 60 then return end
        timer:Stop()
        local err = (not www.isDone) and "超时" or www.error
        local id = (not err) and www.text and www.text:match('"id":"([%w%-_]+)"')
        done(id, err or www.text)
    end, 1, -1, true)
    timer:Start()
end

local sending = false
local function pumpMatches()
    if sending or not R.enabled or #R.queue == 0 then return end
    local mid = R.queue[1]
    local f = io.open(REPLAYS .. "/" .. mid .. ".json", "r")
    local okd, rec = pcall(function() return f and json.decode(f:read("*a")) end)
    if f then f:close() end
    if not okd or type(rec) ~= "table" then table.remove(R.queue, 1); saveState(); return pumpMatches() end
    local body = { install = R.install, code = OfflineBoot and OfflineBoot.code, record = rec }
    pcall(function() body.summary = S.Recorder.Summary(rec) end)
    rec.events = nil                                   -- 逐帧事件太大，种子 + 操作就能重放
    pcall(function() body.device = UnityEngine.SystemInfo.deviceModel end)
    local ok, payload = pcall(json.encode, body)
    if not ok then table.remove(R.queue, 1); saveState(); return pumpMatches() end
    sending = true
    post(HOST .. "/v1/match?k=" .. URL:match("k=(.*)$"), payload, function(id, err)
        sending = false
        if id then
            table.remove(R.queue, 1)
            R.matches = R.matches + 1
            R.matchStatus = "已上传 " .. R.matches .. " 局"
            saveState()
            pumpMatches()
        else
            R.matchStatus = "对战记录上传失败（" .. tostring(err) .. "），下次启动再试"
        end
    end)
end
R.PumpMatches = pumpMatches

function R.QueueMatch(id)
    if not id then return end
    table.insert(R.queue, id)
    while #R.queue > 200 do table.remove(R.queue, 1) end
    saveState()
    pumpMatches()
end

if S.Recorder and not S.Recorder._reportWrapped then
    S.Recorder._reportWrapped = true
    local finish = S.Recorder.Finish
    S.Recorder.Finish = function(...)
        local id = finish(...)
        pcall(R.QueueMatch, id)
        return id
    end
end

function R.SetEnabled(v)
    R.enabled = v and true or false
    saveState()
end

loadState()
if not R.install then                                -- 匿名安装 ID：把同一台设备的记录归在一起
    math.randomseed(os.time())
    R.install = string.format("%08x%04x", math.random(0, 0x7fffffff), math.random(0, 0xffff))
    saveState()
end
-- 启动 15 秒后上传一次（主界面已经出来，前面几次失败的启动也在日志里）
local delay = Timer.New(function() pcall(R.Upload, "startup"); pcall(pumpMatches) end, 15, 1, true)
delay:Start()
return R
