-------------------------------------------------------------------------------
-- 保真 JSON：解码时记住数组/对象和数字原文，编码时原样写回。
-- 给配置覆盖用：cjson 会把空数组 [] 写成 {}，C# 端 Newtonsoft 读 int[] 时就会报错。
--   J.decode(text)          → Lua 值；表带元表标记 array/object，对象保留键顺序
--   J.encode(v)             → 紧凑 JSON
--   J.merge(target, patch)  → RFC 7386 合并补丁（对象递归合并，数组整体替换，null 删除键）
--   J.topLevelSpans(text)   → 顶层对象每个键的值在原文里的起止位置（只改动过的记录才重新编码）
-------------------------------------------------------------------------------
local J = {}

local ARRAY = { __jsontype = "array" }
local OBJECT = { __jsontype = "object" }
ARRAY.__index = nil
J.null = setmetatable({}, { __tostring = function() return "null" end })

local function newArray() return setmetatable({ n = 0 }, ARRAY) end
local function newObject() return setmetatable({ __keys = {} }, OBJECT) end
J.newArray, J.newObject = newArray, newObject

function J.isArray(t) return getmetatable(t) == ARRAY end
function J.isObject(t) return getmetatable(t) == OBJECT end

-- 数字保留原文（避免 0.1 → 0.10000000000000001 之类的改写）
local NUM = {}
NUM.__index = NUM
local function newNum(raw) return setmetatable({ raw = raw, v = tonumber(raw) }, NUM) end
function J.isNum(v) return getmetatable(v) == NUM end
function J.value(v)      -- 取 Lua 原生值
    if getmetatable(v) == NUM then return v.v end
    return v
end

-------------------------------------------------------------------------------
-- 解码
-------------------------------------------------------------------------------
local byte, sub, find, char = string.byte, string.sub, string.find, string.char

local function skip(s, i)
    local _, e = find(s, "^[ \t\r\n]*", i)
    return e + 1
end

local ESC = { [34] = '"', [92] = "\\", [47] = "/", [98] = "\b", [102] = "\f", [110] = "\n", [114] = "\r", [116] = "\t" }

local function utf8(cp)
    if cp < 0x80 then return char(cp) end
    if cp < 0x800 then return char(0xC0 + math.floor(cp / 64), 0x80 + cp % 64) end
    if cp < 0x10000 then
        return char(0xE0 + math.floor(cp / 4096), 0x80 + math.floor(cp / 64) % 64, 0x80 + cp % 64)
    end
    return char(0xF0 + math.floor(cp / 262144), 0x80 + math.floor(cp / 4096) % 64,
        0x80 + math.floor(cp / 64) % 64, 0x80 + cp % 64)
end

local function parseString(s, i)
    -- s[i] == '"'
    local parts, j = {}, i + 1
    while true do
        local a, b = find(s, '["\\]', j)
        if not a then error("unterminated string at " .. i) end
        parts[#parts + 1] = sub(s, j, a - 1)
        if byte(s, a) == 34 then return table.concat(parts), a + 1 end
        local c = byte(s, a + 1)
        if c == 117 then
            local cp = tonumber(sub(s, a + 2, a + 5), 16)
            if cp >= 0xD800 and cp <= 0xDBFF and sub(s, a + 6, a + 7) == "\\u" then
                local lo = tonumber(sub(s, a + 8, a + 11), 16)
                cp = 0x10000 + (cp - 0xD800) * 1024 + (lo - 0xDC00)
                j = a + 12
            else
                j = a + 6
            end
            parts[#parts + 1] = utf8(cp)
        else
            parts[#parts + 1] = ESC[c] or char(c)
            j = a + 2
        end
    end
end

local parseValue

local function parseArray(s, i)
    local arr = newArray()
    i = skip(s, i + 1)
    if byte(s, i) == 93 then return arr, i + 1 end
    while true do
        local v
        v, i = parseValue(s, i)
        arr.n = arr.n + 1
        arr[arr.n] = v
        i = skip(s, i)
        local c = byte(s, i)
        if c == 93 then return arr, i + 1 end
        if c ~= 44 then error("expected , or ] at " .. i) end
        i = skip(s, i + 1)
    end
end

local function parseObject(s, i)
    local obj = newObject()
    i = skip(s, i + 1)
    if byte(s, i) == 125 then return obj, i + 1 end
    while true do
        if byte(s, i) ~= 34 then error("expected key at " .. i) end
        local k
        k, i = parseString(s, i)
        i = skip(s, i)
        if byte(s, i) ~= 58 then error("expected : at " .. i) end
        local v
        v, i = parseValue(s, skip(s, i + 1))
        if obj[k] == nil then obj.__keys[#obj.__keys + 1] = k end
        obj[k] = v
        i = skip(s, i)
        local c = byte(s, i)
        if c == 125 then return obj, i + 1 end
        if c ~= 44 then error("expected , or } at " .. i) end
        i = skip(s, i + 1)
    end
end

parseValue = function(s, i)
    i = skip(s, i)
    local c = byte(s, i)
    if c == 123 then return parseObject(s, i) end
    if c == 91 then return parseArray(s, i) end
    if c == 34 then return parseString(s, i) end
    if c == 116 and sub(s, i, i + 3) == "true" then return true, i + 4 end
    if c == 102 and sub(s, i, i + 4) == "false" then return false, i + 5 end
    if c == 110 and sub(s, i, i + 3) == "null" then return J.null, i + 4 end
    local a, b = find(s, "^-?%d+%.?%d*[eE]?[-+]?%d*", i)
    if not a then error("bad value at " .. i .. ": " .. sub(s, i, i + 20)) end
    return newNum(sub(s, a, b)), b + 1
end

function J.decode(s)
    local v, i = parseValue(s, 1)
    return v
end

-------------------------------------------------------------------------------
-- 编码
-------------------------------------------------------------------------------
local ESCAPE = { ['"'] = '\\"', ["\\"] = "\\\\", ["\b"] = "\\b", ["\f"] = "\\f", ["\n"] = "\\n", ["\r"] = "\\r", ["\t"] = "\\t" }
local function encString(s)
    return '"' .. string.gsub(s, '[%c"\\]', function(c)
        return ESCAPE[c] or string.format("\\u%04x", byte(c))
    end) .. '"'
end

local function encNumber(n)
    if n ~= n or n == math.huge or n == -math.huge then return "null" end
    if math.floor(n) == n and math.abs(n) < 1e15 then return string.format("%d", n) end
    return string.format("%.9g", n)       -- C# 端是 float，9 位有效数字足够往返
end

local encode
local function isSeq(t)
    local n = 0
    for k in pairs(t) do
        if type(k) ~= "number" then return false end
        n = n + 1
    end
    for i = 1, n do if t[i] == nil then return false end end
    return n > 0
end

encode = function(v, out)
    local tv = type(v)
    if v == J.null or v == nil then out[#out + 1] = "null"
    elseif tv == "boolean" then out[#out + 1] = v and "true" or "false"
    elseif tv == "number" then out[#out + 1] = encNumber(v)
    elseif tv == "string" then out[#out + 1] = encString(v)
    elseif getmetatable(v) == NUM then out[#out + 1] = v.raw
    elseif tv == "table" then
        local mt = getmetatable(v)
        if mt == ARRAY or (mt == nil and isSeq(v)) then
            local n = (mt == ARRAY) and v.n or #v
            out[#out + 1] = "["
            for i = 1, n do
                if i > 1 then out[#out + 1] = "," end
                encode(v[i], out)
            end
            out[#out + 1] = "]"
        else
            out[#out + 1] = "{"
            local keys = (mt == OBJECT) and v.__keys or nil
            if not keys then
                keys = {}
                for k in pairs(v) do keys[#keys + 1] = tostring(k) end
                table.sort(keys)
            end
            local first = true
            for _, k in ipairs(keys) do
                local val = v[k]
                if val == nil then val = v[tonumber(k)] end
                if val ~= nil then
                    if not first then out[#out + 1] = "," end
                    first = false
                    out[#out + 1] = encString(k)
                    out[#out + 1] = ":"
                    encode(val, out)
                end
            end
            out[#out + 1] = "}"
        end
    else
        error("cannot encode " .. tv)
    end
end

function J.encode(v)
    local out = {}
    encode(v, out)
    return table.concat(out)
end

-------------------------------------------------------------------------------
-- 合并补丁（RFC 7386）。patch 来自 cjson.decode（普通 Lua 表，cjson.null 表示删除）。
-------------------------------------------------------------------------------
local cjsonNull = nil
pcall(function() cjsonNull = (require "cjson").null end)

local function isNull(v) return v == J.null or (cjsonNull ~= nil and v == cjsonNull) end

local function toTyped(v)
    -- 补丁里的普通表转成带标记的表（数组 / 对象）
    if type(v) ~= "table" or getmetatable(v) then return v end
    if isSeq(v) then
        local a = newArray()
        for i = 1, #v do a[i] = toTyped(v[i]) end
        a.n = #v
        return a
    end
    local o = newObject()
    local keys = {}
    for k in pairs(v) do keys[#keys + 1] = tostring(k) end
    table.sort(keys)
    for _, k in ipairs(keys) do
        o.__keys[#o.__keys + 1] = k
        o[k] = toTyped(v[k])
    end
    return o
end
J.toTyped = toTyped

function J.merge(target, patch)
    if type(patch) ~= "table" or getmetatable(patch) == ARRAY or isSeq(patch) then
        return toTyped(patch)
    end
    if getmetatable(target) ~= OBJECT then target = newObject() end
    for k, pv in pairs(patch) do
        k = tostring(k)
        if isNull(pv) then
            if target[k] ~= nil then
                target[k] = nil
                for i, kk in ipairs(target.__keys) do if kk == k then table.remove(target.__keys, i) break end end
            end
        else
            if target[k] == nil then target.__keys[#target.__keys + 1] = k end
            target[k] = J.merge(target[k], pv)
        end
    end
    return target
end

-------------------------------------------------------------------------------
-- 顶层对象的记录位置：{ key = { s = 值开始, e = 值结束 } }, 键顺序, 最后一个 } 的位置
-------------------------------------------------------------------------------
local function skipValue(s, i)
    local c = byte(s, i)
    if c == 34 then
        local _, e = parseString(s, i)
        return e
    end
    if c == 123 or c == 91 then
        local depth, j = 0, i
        while true do
            local a = find(s, '[%[%]{}"]', j)
            if not a then error("unbalanced at " .. i) end
            local ch = byte(s, a)
            if ch == 34 then
                local _, e = parseString(s, a)
                j = e
            else
                if ch == 123 or ch == 91 then depth = depth + 1 else depth = depth - 1 end
                j = a + 1
                if depth == 0 then return j end
            end
        end
    end
    local _, e = find(s, "^[^,}%]%s]*", i)
    return e + 1
end

function J.topLevelSpans(s)
    local i = skip(s, 1)
    if byte(s, i) ~= 123 then return nil end
    local spans, order = {}, {}
    i = skip(s, i + 1)
    if byte(s, i) == 125 then return spans, order, i end
    while true do
        local k
        k, i = parseString(s, i)
        i = skip(s, i)
        i = skip(s, i + 1)              -- ':'
        local e = skipValue(s, i)
        spans[k] = { s = i, e = e - 1 }
        order[#order + 1] = k
        i = skip(s, e)
        local c = byte(s, i)
        if c == 125 then return spans, order, i end
        i = skip(s, i + 1)              -- ','
    end
end

return J
