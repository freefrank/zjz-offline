-------------------------------------------------------------------------------
-- 离线服务器控制面板：屏幕右侧的「离线」悬浮按钮，点开是游戏内面板。
-- 全部用 Lua 建 UGUI（挂在当前场景的 Canvas 下），不需要改 Java 或开悬浮窗权限。
-- 不用浏览器/WebView：游戏切到后台时 Unity 暂停，Lua 里的服务器就不响应了。
--
-- 页面：状态（含诊断日志上传）/ 对战（战斗引擎、排位分、本局速度）/ 模组（列表、重新加载）/ 存档（备份、恢复、重置）
-------------------------------------------------------------------------------
local S = OfflineServer
local P = { tab = "status", pos = 2, open = false, msg = nil }
S.Panel = P

local GO, V2 = UnityEngine.GameObject, Vector2
local CH = LuaFramework.CustomHelper
local W, H = 1280, 720                  -- 游戏 Canvas 的参考分辨率

local BASE = "/sdcard/Android/data/com.dygame.fight/files"
pcall(function() BASE = UnityEngine.Application.persistentDataPath end)
local SAVE = BASE .. "/offline_save.json"
local BACKUPS = BASE .. "/backups"

local COLOR = {
    btn = Color.New(0.16, 0.2, 0.28, 0.95), on = Color.New(0.85, 0.55, 0.12, 1), danger = Color.New(0.6, 0.16, 0.14, 1),
    win = Color.New(0.07, 0.08, 0.11, 1), dim = Color.New(0, 0, 0, 0.55), text = Color.New(1, 1, 1, 1),
    sub = Color.New(0.72, 0.75, 0.8, 1), warn = Color.New(1, 0.55, 0.45, 1), fab = Color.New(0, 0, 0, 0.55),
}

-------------------------------------------------------------------------------
-- UGUI 小工具
-------------------------------------------------------------------------------
local font, anchors
local function enum(typeName, v) return System.Enum.ToObject(tolua.findtype(typeName), v) end

local function canvas()
    local c = GO.Find("Canvas")
    if c then return c end
    local all = UnityEngine.Object.FindObjectsOfType(typeof(UnityEngine.Canvas))
    for i = 0, all.Length - 1 do
        if all[i].isRootCanvas and all[i].name ~= "Console" then return all[i].gameObject end
    end
end

local function node(name, parent)
    local go = GO.New(name)
    go:AddComponent(typeof(UnityEngine.RectTransform))
    go.transform:SetParent(parent.transform, false)
    go.layer = parent.layer
    return go, go:GetComponent("RectTransform")
end

-- 以父节点左上角为原点、向下为正的坐标放置
local function place(rt, x, y, w, h)
    rt.anchorMin = V2.New(0, 1); rt.anchorMax = V2.New(0, 1); rt.pivot = V2.New(0, 1)
    rt.sizeDelta = V2.New(w, h); rt.anchoredPosition = V2.New(x, -y)
end

-- 自己的子 Canvas 置顶：战斗界面等有更高层级的子 Canvas，只靠 SetAsLastSibling 会被盖住
local function onTop(go)
    local c = go:AddComponent(typeof(UnityEngine.Canvas))
    c.overrideSorting = true
    c.sortingOrder = 32000
    go:AddComponent(typeof(UnityEngine.UI.GraphicRaycaster))
end

local function fill(rt)
    rt.anchorMin = V2.New(0, 0); rt.anchorMax = V2.New(1, 1); rt.sizeDelta = V2.New(0, 0); rt.anchoredPosition = V2.New(0, 0)
end

local function image(go, color)
    local img = go:AddComponent(typeof(UnityEngine.UI.Image))
    img.color = color
    return img
end

local function label(parent, text, x, y, w, h, size, color, align)
    local go, rt = node("Text", parent)
    place(rt, x, y, w, h)
    local t = go:AddComponent(typeof(UnityEngine.UI.Text))
    t.font = font
    t.fontSize = size or 22
    t.color = color or COLOR.text
    t.alignment = anchors[align or "left"]
    t.raycastTarget = false
    t.text = text
    return t
end

local function button(parent, text, x, y, w, h, fn, color)
    local go, rt = node("Btn", parent)
    place(rt, x, y, w, h)
    image(go, color or COLOR.btn)
    local t = label(go, text, 0, 0, w, h, 22, COLOR.text, "center")
    CH.AddClickHandler(go, function()
        local ok, err = pcall(fn, t)
        if not ok then P.msg = "出错：" .. tostring(err); S.log("panel: " .. tostring(err)) end
        if P.open then P.Render() end
    end)
    return go, t
end

-- 危险操作：第一次点变成「再点一次确认」，3 秒内再点才执行
local armed = {}
local function confirmButton(parent, key, text, x, y, w, h, fn)
    local live = armed[key] and os.time() - armed[key] <= 3
    return button(parent, live and "再点一次确认" or text, x, y, w, h, function()
        if live then armed[key] = nil; fn() else armed[key] = os.time() end
    end, COLOR.danger)
end

-------------------------------------------------------------------------------
-- 数据
-------------------------------------------------------------------------------
local function readFile(path)
    local f = io.open(path, "rb")
    if not f then return nil end
    local s = f:read("*a")
    f:close()
    return s
end

local function writeFile(path, s)
    local f = assert(io.open(path, "wb"))
    f:write(s)
    f:close()
end

local function listDir(dir, pattern)
    local out = {}
    local p = io.popen("ls '" .. dir .. "' 2>/dev/null")
    if p then
        for line in p:lines() do if line:match(pattern) then out[#out + 1] = line end end
        p:close()
    end
    table.sort(out)
    return out
end

local function rankScore()
    local rd = (UserData and UserData.ranking_data) or (S.save and S.save.ranking_data)
    return rd and rd["0"] and rd["0"].score or 0
end

local function setRankScore(v)
    v = math.max(0, math.floor(v))
    for _, rd in ipairs({ UserData and UserData.ranking_data, S.save and S.save.ranking_data }) do
        if rd and rd["0"] then rd["0"].score = v end
    end
    S.Persist()
end

local function inBattle()
    return (S.Lockstep and S.Lockstep.active) or (S.Port and S.Port.active) or false
end

function P.Backup()
    os.execute("mkdir -p '" .. BACKUPS .. "'; chmod 777 '" .. BACKUPS .. "'")
    S.Persist()
    local name = "save_" .. os.date("%Y%m%d_%H%M%S") .. ".json"
    writeFile(BACKUPS .. "/" .. name, assert(readFile(SAVE), "no save"))
    local all = listDir(BACKUPS, "^save_.*%.json$")
    for i = 1, #all - 20 do os.remove(BACKUPS .. "/" .. all[i]) end   -- 留最近 20 份
    return name
end

local function reloadSave()
    S.Load()
    P.restart = true
end

function P.Restore(name)
    local s = assert(readFile(BACKUPS .. "/" .. name), "backup missing")
    P.Backup()                                   -- 恢复前先把当前存档也备份一份
    writeFile(SAVE, s)
    reloadSave()
end

-- 重新开始：mode = "growth"（成长模式，默认）或 "full"（全解锁）
function P.NewGame(mode)
    P.Backup()
    local s = (mode == "full" and S.NewFullSave or S.NewSave)()
    if mode == "full" then s.growth = nil end
    S.save = s
    S.Persist()
    reloadSave()
end

-------------------------------------------------------------------------------
-- 页面
-------------------------------------------------------------------------------
local TABS = { { "status", "状态" }, { "battle", "对战" }, { "mods", "模组" }, { "save", "存档" } }
local CW = 760                                   -- 内容区宽度

local pages = {}

function pages.status(c)
    local Port, Boot, Mods = S.Port, OfflineBoot, S.Mods
    local res = (readFile(LuaFramework.Util.DataPath .. "version.txt") or "?"):gsub("%s+$", "")
    local engine
    if Port and Port.Enabled() then
        engine = "C# 移植版" .. (Port.lib and ("（已加载，" .. tostring(Port.source) .. "）")
            or (Port.loadError and ("（加载失败，用原版：" .. Port.loadError .. "）") or "（开战时加载）"))
    else
        engine = "原版"
    end
    local st = S.save and S.save.stat_data or {}
    local rows = {
        { "模式", (S.Growth and S.Growth.Active()) and ("成长模式，" .. (UserData.basic_data and UserData.basic_data.level or 1) .. " 级")
            or "全解锁" },
        { "代码版本", Boot and Boot.code or "?" },
        { "资源版本", res },
        { "战斗引擎", engine },
        { "模组", Mods and (Mods.hash == "vanilla" and "未使用" or (#(Mods.list or {}) .. " 个，哈希 " .. Mods.hash)) or "?" },
        { "排位分", tostring(rankScore()) },
        { "战绩", string.format("%d 胜 %d 负", st.win_count or 0, st.lose_count or 0) },
        { "录像", #(S.save and S.save.replays or {}) .. " 局" },
    }
    for i, r in ipairs(rows) do
        label(c, r[1], 0, (i - 1) * 42, 150, 38, 22, COLOR.sub)
        label(c, r[2], 160, (i - 1) * 42, CW - 160, 38, 22)
    end
    local y = #rows * 42 + 6
    if Boot and Boot.restartNeeded then
        label(c, "代码已更新，重启游戏后完全生效", 0, y, CW, 36, 22, COLOR.warn); y = y + 40
    end
    if Boot and Boot.error then label(c, "代码更新出错：" .. Boot.error, 0, y, CW, 36, 20, COLOR.warn); y = y + 40 end
    local Rp = S.Report
    if Rp then
        label(c, "日志与对战", 0, y, 150, 40, 22, COLOR.sub)
        label(c, (Rp.enabled and "自动上传，" or "不自动上传，") .. Rp.status
            .. (Rp.matchStatus ~= "" and ("；" .. Rp.matchStatus) or ""), 160, y, CW - 160, 40, 20)
        y = y + 46
        button(c, "立即上传", 0, y, 180, 48, function() Rp.Upload("manual", function() if P.open then P.Render() end end) end)
        button(c, Rp.enabled and "关闭自动上传" or "开启自动上传", 196, y, 220, 48, function() Rp.SetEnabled(not Rp.enabled) end)
        button(c, "按钮位置：" .. P.PositionName(), 432, y, 220, 48, function() P.NextPosition() end)
    end
end

function pages.battle(c)
    local Port = S.Port
    label(c, "战斗引擎（下一局生效）", 0, 0, CW, 36, 22, COLOR.sub)
    local port = Port and Port.Enabled()
    button(c, "C# 移植版", 0, 42, 200, 52, function() Port.SetEngine("port") end, port and COLOR.on or nil)
    button(c, "原版", 216, 42, 200, 52, function() Port.SetEngine("il2cpp") end, (not port) and COLOR.on or nil)

    label(c, "排位分：" .. rankScore() .. "（影响匹配到的机器人强度）", 0, 120, CW, 36, 22, COLOR.sub)
    local x = 0
    for _, d in ipairs({ -500, -100, 100, 500 }) do
        button(c, (d > 0 and "+" or "") .. d, x, 162, 130, 52, function() setRankScore(rankScore() + d) end)
        x = x + 146
    end
    button(c, "归零", x, 162, 130, 52, function() setRankScore(0) end)

    label(c, "本局速度" .. (inBattle() and "" or "（对局中才能调）"), 0, 240, CW, 36, 22, COLOR.sub)
    local cur = UnityEngine.Time.timeScale
    x = 0
    for _, s in ipairs({ 1, 2, 4 }) do
        button(c, s .. " 倍", x, 282, 130, 52, function()
            if not inBattle() then error("不在对局中") end
            UnityEngine.Time.timeScale = s
            P.speedSet = s ~= 1
        end, (inBattle() and math.abs(cur - s) < 0.01) and COLOR.on or nil)
        x = x + 146
    end
end

function pages.mods(c)
    local Mods = S.Mods
    label(c, "模组目录：files/mods/*.json，改完点重新加载，下一局生效", 0, 0, CW, 36, 20, COLOR.sub)
    local y = 46
    local files = listDir(BASE .. "/mods", "%.json$")
    if #files == 0 then label(c, "（没有模组）", 0, y, CW, 36); y = y + 42 end
    for i = 1, math.min(#files, 6) do label(c, files[i], 0, y, CW, 36); y = y + 40 end
    if #files > 6 then label(c, "……共 " .. #files .. " 个", 0, y, CW, 36, 20, COLOR.sub); y = y + 40 end
    for i = 1, math.min(#(Mods and Mods.errors or {}), 3) do
        label(c, Mods.errors[i], 0, y, CW, 36, 18, COLOR.warn); y = y + 36
    end
    button(c, "重新加载模组", 0, math.max(y + 10, 300), 240, 52, function()
        if inBattle() then error("对局中不能重新加载") end
        Mods.Reset()
        local hash, errs = Mods.Apply()
        P.msg = "已加载，哈希 " .. tostring(hash) .. (#errs > 0 and ("，" .. #errs .. " 个错误") or "")
    end)
end

function pages.save(c)
    label(c, "存档：files/offline_save.json，备份在 files/backups/（留最近 20 份）", 0, 0, CW, 36, 20, COLOR.sub)
    button(c, "备份当前存档", 0, 46, 240, 52, function() P.msg = "已备份：" .. P.Backup() end)
    local all = listDir(BACKUPS, "^save_.*%.json$")
    local y = 120
    label(c, #all == 0 and "还没有备份" or "最近的备份", 0, y, CW, 36, 22, COLOR.sub)
    y = y + 42
    for i = #all, math.max(1, #all - 3), -1 do
        local name = all[i]
        label(c, name, 0, y, 460, 52)
        confirmButton(c, "restore:" .. name, "恢复", 480, y, 140, 48, function()
            P.Restore(name); P.msg = "已恢复 " .. name
        end)
        y = y + 58
    end
    local yb = math.max(y + 10, 420)
    confirmButton(c, "new-growth", "成长模式重新开始", 0, yb, 260, 52, function()
        P.NewGame("growth"); P.msg = "已新建成长模式存档（原存档已备份）"
    end)
    confirmButton(c, "new-full", "全解锁重新开始", 276, yb, 260, 52, function()
        P.NewGame("full"); P.msg = "已新建全解锁存档（原存档已备份）"
    end)
end

-------------------------------------------------------------------------------
-- 面板与悬浮按钮
-------------------------------------------------------------------------------
local root

local function destroy(go) if go then pcall(function() UnityEngine.Object.Destroy(go) end) end end

function P.Close()
    destroy(root); root = nil; P.open = false
end

function P.Render()
    destroy(root)
    local cv = canvas()
    if not cv then return end
    local rrt
    root, rrt = node("ZjzPanel", cv)
    fill(rrt)
    onTop(root)
    image(root, COLOR.dim)
    CH.AddClickHandler(root, function() P.Close() end)      -- 点空白处关闭
    local win, wrt = node("Window", root)
    place(wrt, (W - 1000) / 2, (H - 620) / 2, 1000, 620)
    image(win, COLOR.win)
    CH.AddClickHandler(win, function() end)                 -- 吞掉窗口内的点击
    label(win, "离线服务器", 24, 14, 400, 44, 28)
    button(win, "关闭", 1000 - 124, 14, 100, 44, function() P.Close() end)
    for i, t in ipairs(TABS) do
        button(win, t[2], 24, 80 + (i - 1) * 64, 160, 54, function() P.tab = t[1]; P.msg = nil end,
            P.tab == t[1] and COLOR.on or nil)
    end
    local content, crt = node("Content", win)
    place(crt, 216, 80, CW, 470)
    local ok, err = pcall(pages[P.tab], content)
    if not ok then label(content, "页面出错：" .. tostring(err), 0, 0, CW, 80, 20, COLOR.warn) end
    local y = 620 - 56
    if P.restart then
        label(win, "存档已换，重启游戏后界面才会更新", 216, y, 520, 40, 20, COLOR.warn)
        button(win, "退出游戏", 1000 - 184, y - 4, 160, 46, function() UnityEngine.Application.Quit() end, COLOR.danger)
    elseif P.msg then
        label(win, P.msg, 216, y, CW, 40, 20, COLOR.sub)
    end
    P.open = true
end

-- 悬浮按钮的 6 个位置（右上/右中/右下/左上/左中/左下），面板「状态」页切换，存在 files/panel.json
local POSITIONS = { { 1, 200 }, { 1, -40 }, { 1, -250 }, { 0, 200 }, { 0, -40 }, { 0, -250 } }
local POS_NAMES = { "右上", "右中", "右下", "左上", "左中", "左下" }
local PREFS = BASE .. "/panel.json"

local function loadPrefs()
    local f = io.open(PREFS, "r")
    if not f then return end
    local ok, t = pcall(require("cjson").decode, f:read("*a"))
    f:close()
    if ok and type(t) == "table" and POSITIONS[tonumber(t.pos) or 0] then P.pos = tonumber(t.pos) end
end

local fab
function P.NextPosition()
    P.pos = P.pos % #POSITIONS + 1
    pcall(function()
        local f = io.open(PREFS, "w")
        f:write(require("cjson").encode({ pos = P.pos }))
        f:close()
    end)
    if fab and not fab:Equals(nil) then UnityEngine.Object.Destroy(fab) end
    fab = nil                                        -- ensure() 下一秒按新位置重建
    return POS_NAMES[P.pos]
end
P.PositionName = function() return POS_NAMES[P.pos] end

local function buildFab(cv)
    local go, rt = node("ZjzFab", cv)
    local p = POSITIONS[P.pos] or POSITIONS[2]
    rt.anchorMin = V2.New(p[1], 0.5); rt.anchorMax = rt.anchorMin; rt.pivot = rt.anchorMin
    rt.sizeDelta = V2.New(40, 76); rt.anchoredPosition = V2.New(0, p[2])
    onTop(go)
    image(go, COLOR.fab)
    label(go, "离\n线", 0, 0, 40, 76, 20, COLOR.text, "center")
    CH.AddClickHandler(go, function()
        if P.open then P.Close() else P.Render() end
    end)
    return go
end

-- 场景切换会销毁 Canvas 下的东西：每秒检查一次，按钮没了就重建，并保持在最上层
local function ensure()
    if not font then
        local cv = canvas()
        local t = cv and cv:GetComponentInChildren(typeof(UnityEngine.UI.Text), true)
        if not t then return end
        font = t.font
        anchors = { left = enum("UnityEngine.TextAnchor", 3), center = enum("UnityEngine.TextAnchor", 4) }
    end
    if fab == nil or fab:Equals(nil) then
        local cv = canvas()
        if not cv then return end
        P.open = false; root = nil
        fab = buildFab(cv)
    end
    if P.speedSet and not inBattle() then           -- 对局结束：倍速不带出对局
        P.speedSet = false
        UnityEngine.Time.timeScale = 1
    end
    fab.transform:SetAsLastSibling()
    if root and not root:Equals(nil) then root.transform:SetAsLastSibling() end
end

function P.Start()
    if P.started then return end
    P.started = true
    loadPrefs()
    -- 不受 timeScale 影响的计时器（暂停、倍速时也照常检查）
    P.timer = Timer.New(function()
        local ok, err = pcall(ensure)
        if not ok and not P.warned then P.warned = true; S.log("panel: " .. tostring(err)) end
    end, 1, -1, true)
    P.timer:Start()
end

P.Start()
return P
