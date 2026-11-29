-------------------------------------------------------------------------------
-- 符文：全部符文满级解锁，符文页可编辑，并转换成战斗用的 rune_list
-- 服务器格式 rune_data = {
--   config_data = { [页] = { [槽位] = 基础符文ID } },
--   level_data  = { [基础符文ID] = 等级 },
--   config_name = { [页] = 名字（含 * 表示默认名） },
--   default_config = 页, free_box_time = 毫秒 }
-- 战斗 rune_list = {"default_config": 页, "页": {"实际符文ID": 个数}}，实际ID = 基础ID + 等级 - 1
-------------------------------------------------------------------------------
local S = OfflineServer
local D = Network.msgDef
local json = require "cjson"
local battleData = require "Data/BattleData"

local PAGES = 3

local function newRuneData()
    local cfg = battleData.configs["NewRuneConfig"] or {}
    local level, maxLv = {}, {}
    for _, v in pairs(cfg) do
        local base = tostring(v.BaseID)
        maxLv[base] = math.max(maxLv[base] or 0, tonumber(v.Level) or 1)
    end
    for base, lv in pairs(maxLv) do level[base] = lv end

    local pages, names = {}, {}
    for p = 1, PAGES do
        pages[tostring(p)] = {}
        names[tostring(p)] = "*"
    end
    -- 第一页用推荐符文页 1
    local rec = (battleData.configs["RunePage"] or {})["1"]
    if rec and rec.rune_contain then
        for i, id in ipairs(rec.rune_contain) do
            local base = tostring((cfg[tostring(id)] or {}).BaseID or id)
            if level[base] then pages["1"][tostring(i)] = tonumber(base) end
        end
    end
    return { config_data = pages, level_data = level, config_name = names,
        default_config = 1, free_box_time = 0 }
end

local function runeData()
    if type(S.save.rune_data) ~= "table" or not S.save.rune_data.config_data then
        S.save.rune_data = newRuneData()
        S.Persist()
    end
    return S.save.rune_data
end

-- 战斗用 JSON
function S.RuneListJson()
    local rd = runeData()
    local out = { default_config = tonumber(rd.default_config) or 1 }
    local any = false
    for page, slots in pairs(rd.config_data) do
        local counts = {}
        for _, base in pairs(slots) do
            base = tonumber(base)
            if base and base > 0 then
                local lv = tonumber(rd.level_data[tostring(base)]) or 1
                local real = tostring(base + lv - 1)
                counts[real] = (counts[real] or 0) + 1
                any = true
            end
        end
        out[tostring(page)] = counts
    end
    if not any then return "" end
    return json.encode(out)
end

local function copy(t)
    local r = {}
    for k, v in pairs(t) do r[k] = type(v) == "table" and copy(v) or v end
    return r
end

S.On("get_rune_info", function()
    S.Push(D.get_rune_info_res, { ret_code = 0, rune_data = copy(runeData()) })
end)

S.On("set_rune_pos", function(b)
    local rd = runeData()
    local page = tostring(b.config_id or rd.default_config)
    rd.config_data[page] = rd.config_data[page] or {}
    if b.rune_pos_list == nil then
        rd.config_data[page] = {}
    else
        for slot, base in pairs(b.rune_pos_list) do
            rd.config_data[page][tostring(slot)] = tonumber(base)
        end
    end
    S.Persist()
    S.Push(D.set_rune_pos_res, { ret_code = 0, rune_pos_list = b.rune_pos_list, config_id = b.config_id })
end)

S.On("set_default_config", function(b)
    local rd = runeData()
    rd.default_config = tonumber(b.config_id) or rd.default_config
    S.Persist()
    S.Push(D.set_default_config_res, { ret_code = 0, config_id = b.config_id })
end)

S.On("set_config_name", function(b)
    local rd = runeData()
    rd.config_name[tostring(b.config_id)] = b.name
    S.Persist()
    S.Push(D.set_config_name_res, { ret_code = 0, config_id = b.config_id, name = b.name, config_name = b.name })
end)

S.On("open_rune_config", function(b)
    local rd = runeData()
    local n = 0
    for _ in pairs(rd.config_data) do n = n + 1 end
    rd.config_data[tostring(n + 1)] = {}
    rd.config_name[tostring(n + 1)] = "*"
    S.Persist()
    S.Push(D.open_rune_config_res, { ret_code = 0, config_name = "*", open_type = b.open_type })
end)

-- 机器人用：随机一个推荐符文页（满级），返回 rune_list JSON
function S.RandomRunePageJson()
    local pages = battleData.configs["RunePage"] or {}
    local keys = {}
    for k, v in pairs(pages) do if v.rune_contain then keys[#keys + 1] = k end end
    if #keys == 0 then return "" end
    local rec = pages[keys[math.random(#keys)]]
    local cfg = battleData.configs["NewRuneConfig"] or {}
    local maxLv = {}
    for _, v in pairs(cfg) do
        local base = tostring(v.BaseID)
        maxLv[base] = math.max(maxLv[base] or 0, tonumber(v.Level) or 1)
    end
    local counts = {}
    for _, id in ipairs(rec.rune_contain) do
        local base = tonumber((cfg[tostring(id)] or {}).BaseID or id)
        local real = tostring(base + (maxLv[tostring(base)] or 1) - 1)
        counts[real] = (counts[real] or 0) + 1
    end
    return json.encode({ default_config = 1, ["1"] = counts })
end
