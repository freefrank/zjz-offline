-------------------------------------------------------------------------------
-- 战斗配置覆盖（模组）
-- files/mods/*.json，按文件名顺序应用。每个文件：
--   { "name": "示例", "patches": { "Unit.json": { "1101": { "HP": 900 } } } }
-- patches 的键是配置文件名，值是 RFC 7386 合并补丁：对象递归合并，数组整体替换，null 删除，
-- 新 ID 直接加新记录。只改动过的记录重新编码，其余保持原文。
--
-- 两边都要生效：
--   C#  GameConfig._configContentCache[文件名] = 改过的 JSON，再让对应配置类 ReloadData()
--   Lua BattleData.configs[键] 原地合并（别的模块拿着这张表的引用）
-- 战斗记录里写 modHash；重放时 hash 不同就提示（数值不同，结果会对不上）。
-------------------------------------------------------------------------------
local S = OfflineServer
local cjson = require "cjson"
local J = require "Offline/Json"
local battleData = require "Data/BattleData"

local Mods = {}
S.Mods = Mods
Mods.hash = "vanilla"
Mods.applied = {}
Mods.errors = {}

local DIR = "/sdcard/Android/data/com.dygame.fight/files/mods"
pcall(function() DIR = UnityEngine.Application.persistentDataPath .. "/mods" end)
Mods.DIR = DIR

-- 配置文件 → C# 配置类、Lua 键
Mods.FILES = {
    ["Unit.json"] = { cs = "BattleManager.UnitConfig", lua = "UnitCfg" },
    ["Building.json"] = { cs = "BattleManager.BuildingDataConfig", lua = "BuildingCfg" },
    ["SkillCfg.json"] = { cs = "BattleManager.SkillConfig", lua = "SkillCfg" },
    ["BuffCfg.json"] = { cs = "BattleManager.BuffConfig", lua = "BuffCfg" },
    ["ProjectileCfg.json"] = { cs = "BattleManager.ProjectileConfig", lua = "ProjectileCfg" },
    ["TargetCfg.json"] = { cs = "BattleManager.TargetConfig", lua = "TargetCfg" },
    ["TriggerConditionCfg.json"] = { cs = "BattleManager.SkillConditionConfig", lua = "SkillConditionCfg" },
    ["BattleConfig.json"] = { cs = "BattleManager.BattleDataConfig", lua = "BattleCfg" },
    ["RuneConfig.json"] = { cs = "BattleManager.RuneConfig", lua = "RuneCfg" },
    ["MagicCfg.json"] = { cs = "BattleManager.MagicConfig", lua = "MagicCfg" },
    ["EffectConfig.json"] = { cs = "BattleManager.EffectConfig", lua = "EffectCfg" },
    ["WarBoss.json"] = { cs = "BattleManager.WarBossConfig", lua = "WarBossCfg" },
    ["AIstrategy.json"] = { cs = "BattleManager.AIstrategyConfig" },
    ["const_def.json"] = { cs = "BattleManager.ConstConfig", lua = "ConstDef" },
    ["Title.json"] = { cs = "BattleManager.TitleConfig", lua = "TitleCfg" },
}

-------------------------------------------------------------------------------
-- 工具
-------------------------------------------------------------------------------
local function readFile(path)
    local f = io.open(path, "rb")
    if not f then return nil end
    local s = f:read("*a")
    f:close()
    return s
end

local function listMods()
    local out = {}
    local p = io.popen('ls "' .. DIR .. '" 2>/dev/null')
    if p then
        for name in p:lines() do
            if name:match("%.json$") then out[#out + 1] = name end
        end
        p:close()
    end
    table.sort(out)
    return out
end

-- FNV-1a 32 位
local function fnv(s, h)
    h = h or 2166136261
    for i = 1, #s do
        h = bit.bxor(h, string.byte(s, i))
        h = bit.tobit(bit.lshift(h, 24) + h * 403 + 0)   -- * 16777619 (= 2^24 + 403)，按 32 位取模
    end
    return h
end
Mods.fnv = fnv

local R
local function refl()
    if R then return R end
    -- 比 BattleBoot 先加载，反射自己准备
    require "tolua.reflection"
    tolua.loadassembly("Assembly-CSharp")
    local BF = require "System.Reflection.BindingFlags"
    local r = {}
    r.tGC = tolua.findtype("GameConfig")
    r.fCache = tolua.getfield(r.tGC, "_configContentCache", BF.Static + BF.NonPublic)
    r.F = BF.Instance + BF.Public + BF.NonPublic
    r.SF = BF.Static + BF.Public + BF.FlattenHierarchy
    R = r
    return r
end

local function cacheDict()
    local r = refl()
    return r.fCache:Get(nil)
end

local function setCache(name, text)
    local r = refl()
    local d = cacheDict()
    local set = tolua.getmethod(d:GetType(), "set_Item", typeof("System.String"), typeof("System.String"))
    set:Call(d, name, text)
end

-- C# 配置类重新读
local function reloadCS(clsName)
    local r = refl()
    local t = tolua.findtype(clsName)
    if not t then return false, "no type " .. clsName end
    local inst = tolua.getproperty(t, "Instance", r.SF):Get(nil, nil)
    local m = tolua.gettypemethod(t, "ReloadData", r.F) or tolua.gettypemethod(t, "Init", r.F)
    if not m then return false, "no ReloadData/Init on " .. clsName end
    m:Call(inst)
    return true
end
Mods.reloadCS = reloadCS

-------------------------------------------------------------------------------
-- 原版文本（第一次读时保存，之后都从这份改）
-------------------------------------------------------------------------------
Mods.vanilla = Mods.vanilla or {}
local function vanillaText(name)
    if not Mods.vanilla[name] then
        Mods.vanilla[name] = CustomHelper.ReadConfig(name)
    end
    return Mods.vanilla[name]
end

-- 把补丁应用到一份配置文本：只重编码改动过的顶层记录
function Mods.PatchText(text, patch)
    local spans, order, closeAt = J.topLevelSpans(text)
    if not spans then
        -- 顶层不是对象：整体解码合并
        return J.encode(J.merge(J.decode(text), patch))
    end
    local replaced, added = {}, {}
    local cjsonNull = cjson.null
    for k, pv in pairs(patch) do
        k = tostring(k)
        if spans[k] then
            if pv == cjsonNull then
                replaced[k] = false
            else
                local rec = J.decode(string.sub(text, spans[k].s, spans[k].e))
                local p2 = pv
                if type(pv) == "table" and pv["$extends"] ~= nil then
                    p2 = {}
                    for kk, vv in pairs(pv) do if kk ~= "$extends" then p2[kk] = vv end end
                end
                replaced[k] = J.encode(J.merge(rec, p2))
            end
        elseif pv ~= cjsonNull then
            added[#added + 1] = k
        end
    end
    table.sort(added)
    local out = {}
    local first = true
    -- 逐条重写（被删的记录连同逗号一起去掉）
    out[#out + 1] = string.sub(text, 1, string.find(text, "{", 1, true))
    for _, k in ipairs(order) do
        local v = replaced[k]
        if v ~= false then
            if not first then out[#out + 1] = "," end
            first = false
            out[#out + 1] = cjson.encode(k) .. ":" .. (v or string.sub(text, spans[k].s, spans[k].e))
        end
    end
    for _, k in ipairs(added) do
        if not first then out[#out + 1] = "," end
        first = false
        local pv = patch[k]
        local base = type(pv) == "table" and pv["$extends"]
        local rec
        if base and spans[tostring(base)] then
            -- "$extends": 复制已有记录（保留原文里的数组/数字写法），再合并其余字段
            local sp = spans[tostring(base)]
            local p2 = {}
            for kk, vv in pairs(pv) do if kk ~= "$extends" then p2[kk] = vv end end
            rec = J.merge(J.decode(string.sub(text, sp.s, sp.e)), p2)
        else
            if base then error("$extends: no record " .. tostring(base)) end
            rec = J.toTyped(pv)
        end
        out[#out + 1] = cjson.encode(k) .. ":" .. J.encode(rec)
    end
    out[#out + 1] = string.sub(text, closeAt)
    return table.concat(out)
end

local function deepCopy(v)
    if type(v) ~= "table" then return v end
    local o = {}
    for k, x in pairs(v) do o[k] = deepCopy(x) end
    return o
end

-- Lua 端原地合并（cjson 解码出来的普通表）
local function luaMerge(t, patch, top)
    for k, pv in pairs(patch) do
        -- 新记录 "$extends"：先复制基础记录
        if top and type(pv) == "table" and pv["$extends"] then
            local b = t[tostring(pv["$extends"])] or t[tonumber(pv["$extends"])]
            local key = (t[tostring(k)] ~= nil or type(next(t)) == "string") and tostring(k) or (tonumber(k) or k)
            if t[key] == nil and b then
                t[key] = deepCopy(b)
                local p2 = {}
                for kk, vv in pairs(pv) do if kk ~= "$extends" then p2[kk] = vv end end
                luaMerge(t[key], p2)
            end
            pv = nil
        end
        if pv == nil then
            -- 已处理
        else
        local key = k
        if t[key] == nil and tonumber(k) and t[tonumber(k)] ~= nil then key = tonumber(k) end
        if pv == cjson.null then
            t[key] = nil
        elseif type(pv) == "table" and type(t[key]) == "table" and next(pv) ~= nil and pv[1] == nil then
            luaMerge(t[key], pv)
        else
            t[key] = pv
        end
        end
    end
end

-------------------------------------------------------------------------------
-- 应用
-------------------------------------------------------------------------------
-- mods: { {name=, patches={file={...}}} ... }；默认读 files/mods/*.json
function Mods.Apply(mods)
    Mods.errors = {}
    if not mods then
        mods = {}
        for _, fn in ipairs(listMods()) do
            local s = readFile(DIR .. "/" .. fn)
            local ok, m = pcall(cjson.decode, s or "")
            if ok and type(m) == "table" and type(m.patches) == "table" then
                m.file = fn
                m.raw = s
                mods[#mods + 1] = m
            else
                Mods.errors[#Mods.errors + 1] = fn .. ": " .. tostring(ok and "no patches" or m)
            end
        end
    end
    -- 按配置文件汇总
    local perFile, fileOrder = {}, {}
    local h = 2166136261
    for _, m in ipairs(mods) do
        h = fnv(m.raw or cjson.encode(m.patches), h)
        for file, p in pairs(m.patches) do
            if not perFile[file] then perFile[file] = {}; fileOrder[#fileOrder + 1] = file end
            table.insert(perFile[file], p)
        end
    end
    table.sort(fileOrder)
    Mods.applied = {}
    for _, file in ipairs(fileOrder) do
        local ok, err = pcall(function()
            local text = vanillaText(file)
            assert(text and #text > 0, "config not found")
            for _, p in ipairs(perFile[file]) do text = Mods.PatchText(text, p) end
            setCache(file, text)
            local info = Mods.FILES[file]
            if info and info.cs then
                local okc, errc = reloadCS(info.cs)
                if not okc then error(errc) end
            end
            if info and info.lua and battleData.configs[info.lua] then
                for _, p in ipairs(perFile[file]) do luaMerge(battleData.configs[info.lua], p, true) end
            end
            Mods.applied[#Mods.applied + 1] = file
        end)
        if not ok then Mods.errors[#Mods.errors + 1] = file .. ": " .. tostring(err) end
    end
    Mods.list = {}
    for _, m in ipairs(mods) do Mods.list[#Mods.list + 1] = m.name or m.file end
    Mods.hash = (#mods == 0) and "vanilla" or string.format("%08x", h % 4294967296)
    if #mods > 0 then
        S.log(string.format("mods: %s hash=%s files=%s errors=%d", table.concat(Mods.list, ","), Mods.hash,
            table.concat(Mods.applied, ","), #Mods.errors))
    end
    for _, e in ipairs(Mods.errors) do logError("[Offline] mod: " .. e) end
    return Mods.hash, Mods.errors
end

-- 恢复原版（开发用）
function Mods.Reset()
    for file, text in pairs(Mods.vanilla) do
        pcall(setCache, file, text)
        local info = Mods.FILES[file]
        if info and info.cs then pcall(reloadCS, info.cs) end
        local t = info and info.lua and battleData.configs[info.lua]
        if t then
            -- 原地换回原版内容（别的模块拿着这张表）
            local fresh = cjson.decode(text)
            for k in pairs(t) do t[k] = nil end
            for k, v in pairs(fresh) do t[k] = v end
        end
    end
    Mods.hash = "vanilla"
    Mods.applied = {}
end

-- 启动时应用（没有模组就什么都不做）
local ok, err = pcall(function()
    if #listMods() > 0 then Mods.Apply() end
end)
if not ok then logError("[Offline] mods: " .. tostring(err)) end

return Mods
