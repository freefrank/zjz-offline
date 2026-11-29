-------------------------------------------------------------------------------
-- 训练任务接口（开发用，不进正式包）
-- PC 端（tools/train）把任务写到 files/train/job.json：
--   { "id": "...", "matches": [ { "cfg": 40007, "seed": 123, "maxFrames": 12000,
--       "bots": { "0": { "level": 3, "params": {...} }, "1": { "level": 3 } } }, ... ] }
--   bots 里没有 "1" 时，对手是原版 AI（controller/aiGold/aiStrategy 同 Sim.Match）
-- 这里轮询任务，按时间片跑无画面对局，结果写 files/train/<id>.out.json（每局写一次进度）。
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local Train = {}
S.Train = Train

local DIR = "/sdcard/Android/data/com.dygame.fight/files/train"
pcall(function() DIR = UnityEngine.Application.persistentDataPath .. "/train" end)
Train.BUDGET = 0.04        -- 每帧最多占用的 CPU 秒数

local function readAll(path)
    local f = io.open(path, "r")
    if not f then return nil end
    local s = f:read("*a")
    f:close()
    return s
end

local function writeAll(path, s)
    local tmp = path .. ".tmp"
    local f = io.open(tmp, "w")
    if not f then return false end
    f:write(s)
    f:close()
    os.remove(path)
    os.rename(tmp, path)
    os.execute("chmod 666 " .. path)      -- adb shell 要能读
    return true
end

local function scene() return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name end

-- json 里的键是字符串："0"/"1" → 0/1
local function normBots(bots)
    if type(bots) ~= "table" then return nil end
    local out = {}
    for k, v in pairs(bots) do out[tonumber(k)] = v end
    return out
end

local function runJob(job)
    local out = { id = job.id, total = #job.matches, done = 0, results = {}, running = true, started = os.time() }
    local path = DIR .. "/" .. tostring(job.id) .. ".out.json"
    writeAll(path, json.encode(out))
    for i, m in ipairs(job.matches) do
        m.bots = normBots(m.bots)
        m.budget = m.budget or Train.BUDGET
        local ok, res = pcall(S.Sim.Match, m)
        if ok then
            res.sim = nil
            res.tag = m.tag
            out.results[i] = res
        else
            out.results[i] = { error = tostring(res), tag = m.tag }
        end
        out.done = i
        writeAll(path, json.encode(out))
        coroutine.step()
    end
    out.running = false
    out.finished = os.time()
    writeAll(path, json.encode(out))
end

function Train.Start()
    if Train.loop then return end
    Train.loop = true
    os.execute("mkdir -p " .. DIR .. " && chmod 777 " .. DIR)   -- adb shell 要能读写
    coroutine.start(function()
        while Train.loop do
            coroutine.wait(1)
            -- 只在主界面跑：Battle 有静态字段，不能和正在进行的对战同时跑
            if scene() == "MainScene" then
                local s = readAll(DIR .. "/job.json")
                if s then
                    os.remove(DIR .. "/job.json")
                    local ok, job = pcall(json.decode, s)
                    if ok and type(job) == "table" and type(job.matches) == "table" then
                        Train.current = job.id
                        S.Sim.EnsureWarm()
                        local okr, err = pcall(runJob, job)
                        if not okr then
                            writeAll(DIR .. "/" .. tostring(job.id) .. ".out.json",
                                json.encode({ id = job.id, error = tostring(err), running = false }))
                        end
                        Train.current = nil
                    end
                end
            end
        end
    end)
end

function Train.Stop() Train.loop = false end

Train.Start()
return Train
