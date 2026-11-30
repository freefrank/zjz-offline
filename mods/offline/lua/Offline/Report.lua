-------------------------------------------------------------------------------
-- 诊断日志上传：启动后把本机信息和游戏进程自己的 logcat（应用不需要权限就能读自己的日志，
-- 包括之前几次启动的，比如卡在检查更新、Lua 还没加载的那次）发到 zjz-log.zkx.ca（tools/logsink）。
-- 只发上次上传之后的新行；没网就下次启动再试。控制面板「状态」页可以关掉或手动上传。
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local R = { enabled = true, last = nil, lastId = nil, status = "未上传", busy = false }
S.Report = R

local URL = "https://zjz-log.zkx.ca/v1/log?k=aYBE1-EMaXB4oS9TCG5Xa233"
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
    end
end

local function saveState()
    pcall(function()
        local f = io.open(STATE, "w")
        f:write(json.encode({ enabled = R.enabled, last = R.last, lastId = R.lastId }))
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
        local id = (not err) and www.text and www.text:match('"id":"([%w%-]+)"')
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

function R.SetEnabled(v)
    R.enabled = v and true or false
    saveState()
end

loadState()
-- 启动 15 秒后上传一次（主界面已经出来，前面几次失败的启动也在日志里）
local delay = Timer.New(function() pcall(R.Upload, "startup") end, 15, 1, true)
delay:Start()
return R
