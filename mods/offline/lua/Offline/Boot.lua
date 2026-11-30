-------------------------------------------------------------------------------
-- 代码更新：每个 APK 的 assets/zjz/ 里不压缩地带着一份离线版 Lua（tools/build_apk.py）。
-- 启动时和已解压的版本比较，不同就覆盖进 luaframework/lua。这样不带 asset1/asset2.zip 的
-- 更新包（约 85 MB）覆盖安装后，代码也会换新，不用重新解压 600 多 MB 的原版资源。
--
-- 在 Logic/Game.lua 里于 OfflineServer 之前加载，所以离线服务器的模块读到的都是新文件；
-- Game.lua 本身已经加载过，它变了要下次启动才生效（Boot.restartNeeded）。
-- 这个文件要保持简单稳定：更新包第一次启动时跑的是旧版的它。
-------------------------------------------------------------------------------
local Boot = { code = nil, updated = 0, restartNeeded = false, error = nil }
OfflineBoot = Boot

local PREFIX = "assets/zjz/"

local function u16(s, i) local a, b = s:byte(i, i + 1); return a + b * 256 end
local function u32(s, i) local a, b, c, d = s:byte(i, i + 3); return a + b * 256 + c * 65536 + d * 16777216 end

-- APK 中央目录里 assets/zjz/ 下的条目：name -> {offset, size}（只认不压缩的）
local function listEntries(f)
    local size = f:seek("end")
    local tail = math.min(size, 65557)
    f:seek("set", size - tail)
    local buf = f:read(tail)
    local eocd
    for i = #buf - 21, 1, -1 do
        if buf:byte(i) == 0x50 and buf:sub(i, i + 3) == "PK\5\6" then eocd = i; break end
    end
    if not eocd then return nil, "no end of central directory" end
    local count, cdSize, cdOff = u16(buf, eocd + 10), u32(buf, eocd + 12), u32(buf, eocd + 16)
    f:seek("set", cdOff)
    local cd = f:read(cdSize)
    local out, p = {}, 1
    for _ = 1, count do
        if cd:sub(p, p + 3) ~= "PK\1\2" then return nil, "bad central directory" end
        local method, csize = u16(cd, p + 10), u32(cd, p + 20)
        local nlen, elen, clen = u16(cd, p + 28), u16(cd, p + 30), u16(cd, p + 32)
        local off = u32(cd, p + 42)
        local name = cd:sub(p + 46, p + 45 + nlen)
        if name:sub(1, #PREFIX) == PREFIX and name:sub(-1) ~= "/" then
            if method ~= 0 then return nil, "compressed entry " .. name end
            out[name:sub(#PREFIX + 1)] = { off = off, size = csize }
        end
        p = p + 46 + nlen + elen + clen
    end
    return out
end

local function readEntry(f, e)
    f:seek("set", e.off)
    local h = f:read(30)
    if not h or h:sub(1, 4) ~= "PK\3\4" then return nil end
    f:seek("cur", u16(h, 27) + u16(h, 29))
    return f:read(e.size)
end

local function readFile(path)
    local f = io.open(path, "rb")
    if not f then return nil end
    local s = f:read("*a")
    f:close()
    return s
end

local function run()
    local apk = UnityEngine.Application.dataPath
    local data = LuaFramework.Util.DataPath            -- .../files/luaframework/
    local f = assert(io.open(apk, "rb"), "cannot open " .. tostring(apk))
    local entries, err = listEntries(f)
    if not entries then f:close(); error(err) end
    local code = entries["code.txt"] and readEntry(f, entries["code.txt"])
    if not code then f:close(); return end              -- 旧版 APK：没有内嵌代码
    code = code:gsub("%s+$", "")
    Boot.code = code
    local marker = data .. "zjz_code.txt"
    if readFile(marker) == code then f:close(); return end
    local dirs = {}
    for rel, e in pairs(entries) do
        if rel:sub(1, 4) == "lua/" then
            local body = readEntry(f, e)
            if body and readFile(data .. rel) ~= body then
                local dir = (data .. rel):match("^(.*)/[^/]+$")
                if not dirs[dir] then os.execute("mkdir -p '" .. dir .. "'"); dirs[dir] = true end
                local o = assert(io.open(data .. rel, "wb"), "cannot write " .. rel)
                o:write(body)
                o:close()
                Boot.updated = Boot.updated + 1
                if rel == "lua/Logic/Game.lua" then Boot.restartNeeded = true end
            end
        end
    end
    f:close()
    local o = io.open(marker, "w")
    if o then o:write(code); o:close() end
end

local ok, err = pcall(run)
if not ok then Boot.error = tostring(err) end
logWarn("[Offline] boot code=" .. tostring(Boot.code) .. " updated=" .. Boot.updated
    .. (Boot.restartNeeded and " (restart needed)" or "") .. (Boot.error and (" error: " .. Boot.error) or ""))
return Boot
