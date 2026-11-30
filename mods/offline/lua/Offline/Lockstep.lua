-------------------------------------------------------------------------------
-- 逐步推进战斗：代替 C# InvokeRepeating("run")
-- 每次 Update 按 deltaTime（受 timeScale 影响）累积，够一步就调一次 BattleField.run()。
-- frame = 已执行的步数；操作发生在两步之间，记为当前 frame，重放时在执行第 frame 步之前注入。
-------------------------------------------------------------------------------
local S = OfflineServer
local L = {}
S.Lockstep = L

local MAX_STEPS_PER_UPDATE = 12      -- 切后台回来时不一次补太多
L.frame = 0
L.active = false
L.preStep = nil                      -- function(frame)：重放注入 / 联机收帧

local token = nil

function L.Start(bf, interval)
    local b = S.Boot.refl()
    local run = tolua.gettypemethod(b.tBF, "run", b.F)
    L.frame = 0
    L.interval = interval
    L.active = true
    local my = {}
    token = my
    coroutine.start(function()
        local acc = 0
        while token == my do
            coroutine.step()
            local cur = b.inst:Get(nil, nil)
            if cur == nil or b.fBM:Get(cur) == nil then break end
            acc = acc + UnityEngine.Time.deltaTime
            local n = 0
            while acc >= interval and n < MAX_STEPS_PER_UPDATE and token == my do
                acc = acc - interval
                n = n + 1
                if L.preStep then
                    local ok, err = pcall(L.preStep, L.frame)
                    if not ok then logError("[Offline] lockstep preStep: " .. tostring(err)) end
                end
                local P = S.Port
                if P and P.active then
                    -- 移植版推进（Offline/Port），出错就停在原版上继续（只有比对模式下原版是同步的）
                    local ok, err = pcall(P.Step, cur, interval)
                    if not ok then
                        logError("[Offline] battle core step failed, back to il2cpp: " .. tostring(err))
                        P.End("step error")
                        run:Call(cur)
                    end
                else
                    run:Call(cur)
                end
                L.frame = L.frame + 1
            end
            if n >= MAX_STEPS_PER_UPDATE then acc = 0 end
        end
        if token == my then L.active = false end
    end)
end

function L.Stop()
    token = nil
    L.active = false
    if S.Port then S.Port.End("stop") end
end

local _restart = BattleField.restart
BattleField.restart = function(...)
    L.Stop()
    return _restart(...)
end

return L
