-- 开发用：轮询 persistentDataPath/offline_cmd.lua，执行后删除，结果写 offline_cmd.out
local dir = "/sdcard/Android/data/com.dygame.fight/files"
coroutine.start(function()
    while true do
        coroutine.wait(1)
        local f = io.open(dir .. "/offline_cmd.lua", "r")
        if f then
            local code = f:read("*a")
            f:close()
            os.remove(dir .. "/offline_cmd.lua")
            local out = {}
            local env_print = function(...)
                local t = {}
                for i = 1, select("#", ...) do t[#t + 1] = tostring(select(i, ...)) end
                out[#out + 1] = table.concat(t, "\t")
            end
            local fn, err = loadstring(code)
            if fn then
                local _print = print
                print = env_print
                local ok, e = pcall(fn)
                print = _print
                if not ok then out[#out + 1] = "ERROR: " .. tostring(e) end
            else
                out[#out + 1] = "SYNTAX: " .. tostring(err)
            end
            local o = io.open(dir .. "/offline_cmd.out", "w")
            o:write(table.concat(out, "\n"))
            o:close()
        end
    end
end)
