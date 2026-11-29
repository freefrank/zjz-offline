-------------------------------------------------------------------------------
-- 开发用：自动连打评测。结果写 files/offline_eval.json
-- 例：OfflineServer.Eval.Run(6, { cfg = 40007, controller = "native", aiGold = 3, selfBot = 3 })
--     本方由规则机器人(3档)操作，对手是原版 AI(困难)
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"

local Eval = {}
S.Eval = Eval

local OUT = "/sdcard/Android/data/com.dygame.fight/files/offline_eval.json"

local function scene() return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name end

local function write(state)
    local f = io.open(OUT, "w")
    if f then f:write(json.encode(state)); f:close() end
end

function Eval.Run(n, opts, speed)
    local state = { opts = opts, total = n, done = 0, wins = 0, games = {}, running = true }
    Eval.state = state
    write(state)
    coroutine.start(function()
        for i = 1, n do
            while scene() ~= "MainScene" do coroutine.wait(0.5) end
            coroutine.wait(1)
            local before = S.save.replays and S.save.replays[1] and S.save.replays[1].id
            opts.mode = opts.mode or "eval"
            S.StartMatch(opts)
            -- 等开打
            local t = 0
            while not S.bootOK and t < 60 do coroutine.wait(0.5); t = t + 0.5 end
            UnityEngine.Time.timeScale = speed or 10
            -- 等结束（产生新战斗记录）
            t = 0
            while t < 3600 do
                local cur = S.save.replays and S.save.replays[1]
                if cur and cur.id ~= before then
                    state.done = state.done + 1
                    if cur.win then state.wins = state.wins + 1 end
                    state.games[#state.games + 1] = { win = cur.win, frames = cur.frames, id = cur.id,
                        built = S.Bot.selfCtx and S.Bot.selfCtx.built, upgraded = S.Bot.selfCtx and S.Bot.selfCtx.upgraded,
                        heroes = S.Bot.selfCtx and S.Bot.selfCtx.heroes,
                        oppBuilt = S.Bot.ctx and S.Bot.ctx.built, oppUpgraded = S.Bot.ctx and S.Bot.ctx.upgraded,
                        oppHeroes = S.Bot.ctx and S.Bot.ctx.heroes }
                    write(state)
                    break
                end
                coroutine.wait(0.5)
                t = t + 0.5
            end
        end
        UnityEngine.Time.timeScale = 1
        state.running = false
        write(state)
    end)
end

return Eval
