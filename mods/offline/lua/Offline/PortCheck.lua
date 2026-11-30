-------------------------------------------------------------------------------
-- 移植版校验（开发用，不进正式包）：同一局战斗记录，原版 IL2CPP Battle 和 libzjzbattle.so 并排无画面重放，
-- 每帧逐条比对逻辑层原始事件（类型、id、iArg1、fArg2、坐标、sArg3，浮点按 float 精确比较）。
--
--   PortCheck.Run({ "<记录ID>", ... })   协程里跑，结果写 files/port_check.json
-------------------------------------------------------------------------------
local S = OfflineServer
local json = require "cjson"
local ffi = require "ffi"

local PC = {}
S.PortCheck = PC

local OUT = "/sdcard/Android/data/com.dygame.fight/files/port_check.json"
pcall(function() OUT = UnityEngine.Application.persistentDataPath .. "/port_check.json" end)

function PC.One(id)
    local Sim, Port = S.Sim, S.Port
    local rec = assert(S.Replay.Load(id), "no record " .. tostring(id))
    local h = rec.header
    assert(h.seed and type(h.players) == "table", "record has no seed/players")
    local me, opp = h.players[1], h.players[2]
    for i, inp in ipairs(rec.inputs) do inp._i = i end
    table.sort(rec.inputs, function(x, y)
        if x.f ~= y.f then return x.f < y.f end
        return x._i < y._i
    end)
    local bopts = { cfg = h.cfg, seed = h.seed, events = "none",
        me = { uid = me.uid, king = me.king, runes = me.runes, buildings = me.buildings, skills = me.skills },
        controller = opp.controller or "native", aiGold = opp.gold or 3, aiStrategy = opp.strategy or 1,
        aiKing = opp.king or 101, aiRunes = opp.runes or "" }
    local sim = Sim.New(bopts)
    Port.Begin(S.Boot.BuildUserList(bopts), h.seed, h.cfg, { noShadow = true })
    Port.report = { frames = 0, events = 0, mismatches = 0, first = {}, inputs = {} }
    local lib = Port.lib
    local st = { unhandled = {} }
    local nxt, f, t0 = 1, 0, os.clock()
    local maxF = (rec.result and rec.result.frames or 20000) + 200
    local portEnd, simEnd
    while f < maxF do
        while nxt <= #rec.inputs and rec.inputs[nxt].f <= f do
            local inp = rec.inputs[nxt]
            local copy = { t = inp.t, p = inp.p, a = inp.a }
            S.Replay.Apply(copy, st, sim.bt)
            Port.Input(copy)
            nxt = nxt + 1
        end
        local n = lib.zjz_step(Sim.INTERVAL)
        if n < 0 then error("zjz_step: " .. ffi.string(lib.zjz_last_error())) end
        Port._shadowStep(sim.bt, lib.zjz_events(), n, lib.zjz_strings(), Sim.INTERVAL)
        Port.frame = Port.frame + 1
        f = f + 1
        local ps = Port.BattleState()
        portEnd = ps.ended and ps.winner or nil
        simEnd = Sim.refl().pEnd:Get(sim.bt, nil) and sim:Winner() or nil
        if portEnd or simEnd then break end
        if f % 200 == 0 then coroutine.step() end
    end
    local rep = Port.report
    Port.End("check")
    local res = { id = id, frames = f, events = rep.events, mismatches = rep.mismatches, first = rep.first,
        winnerPort = portEnd, winnerIl2cpp = simEnd, inputs = #rec.inputs, unhandled = st.unhandled,
        sec = os.clock() - t0 }
    res.identical = rep.mismatches == 0 and portEnd == simEnd
    S.log(string.format("port check %s: %s frames %d events %d mismatches %d winner %s/%s", id,
        res.identical and "IDENTICAL" or "DIVERGED", f, rep.events, rep.mismatches, tostring(portEnd), tostring(simEnd)))
    return res
end

function PC.Run(ids)
    coroutine.start(function()
        local out = { done = false, results = {} }
        local function save()
            local fh = io.open(OUT, "w")
            fh:write(json.encode(out))
            fh:close()
        end
        save()
        if not S.Sim.EnsureWarm() then out.error = "sim not warm"; out.done = true; save(); return end
        for _, id in ipairs(ids) do
            local ok, r = pcall(PC.One, id)
            if not ok then r = { id = id, error = tostring(r) }; pcall(S.Port.End, "error") end
            out.results[#out.results + 1] = r
            save()
            coroutine.step()
        end
        out.done = true
        save()
    end)
end

return PC
