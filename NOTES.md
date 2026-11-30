# 战就战 (com.dygame.fight) 本地化笔记

## 客户端结构
- Unity 2018.4.16f1, IL2CPP (arm64 + armv7), tolua/LuaJIT。
- 业务逻辑全是明文 Lua（`asset2.zip` → `lua/`），战斗模拟在 C#（`BattleManager` 命名空间）。
- 首次启动把 `assets/asset1.zip`、`asset2.zip` 解压到
  `/sdcard/Android/data/com.dygame.fight/files/luaframework/`（外部存储，adb 可读写）。
- Lua 直接从 `luaframework/lua/*.lua` 加载。本地 `version.txt` 已是最新版时，服务器返回 `ver:""`，不触发更新，改过的 Lua 不会被覆盖。

## 服务器与 CDN
- 更新检查: `http://ftf.platform.dayukeji.com/check_update?&gameVer=<ver>&plat=android&channel=300007&deviceUID=<id>`
  - 返回 `data.ver`（最新资源版本）、`data.host`（CDN），以及 `game_entrance`（登录服 / 回放服）。
- CDN: `http://<host>/hotfix/2501/<ver>/<plat>/<variant>/<file>`，清单是 `files.txt`（`name|md5|size|flag`）。
  - 国内 host `xxxy.dayukeji.com`，ver `1.0.0.26102301`；海外 host `foreign.xxxy.dayukeji.com`，ver `1.0.0.24042801`。
  - variant: android `filesNew64`（arm64，与本 APK 对应）/`files`/`filesNew`，ios `files`，windows `files`。
- 游戏服: `ftf.login{1..8,13}.dayukeji.com:1000N`（TCP，protobuf `MsgPacket`；Lua 业务消息走 `CommonMsg` 包 JSON）。
- 回放服: `ftf.replay.dayukeji.com:10000`（`/get_fight_data?fight_id=`）。
- 2026-11-29 时以上服务都还能连上。

## 协议
- Lua 层: `Network.SendMsg(msgID, table)` → `CustomHelper.SendMsg(msgID, json)`；回包走 `Network.OnMsg(msgID, jsonString)`。
- 消息号表在 `lua/Logic/Network.lua` 的 `this.msgDef`。
- 抓包钩子: `mods/capture/Network.lua`，推到设备后把收发 JSON 写到 `files/netlog.txt`。

## 本地 AI
- C# `AIPlayer(mygroup, enemyGroup, AIGold, AIIndex)`，策略表 `AIstrategy`（Difficulty 1/2/3/4/11/12/13）。
- `BattleConfig`: 40005/40006/40007 = 训练营 普通/中等/困难（AIStrategy 11/12/13）。
- Lua 本地对战入口: `FightManager.set_single_fight(...)` / `set_ai_mode(true)` + `Loading.LoadFightScene(1, LoadSceneType._1v1)`。
- 隐藏测试入口: `define.common.TestOpen = true` 会显示主界面 `btn_fightAI`（打电脑）。
- 2v2 AI 加载路径在 Lua 里被注释掉了，第一版只做 1v1。

## 离线版实现（mods/offline/lua）
- `Logic/Game.lua`：在 `UserData.Init()` 之后加载 `Offline/OfflineServer`。
- `Offline/OfflineServer.lua`：接管 `Network.SendMsg`；点「开始游戏」直接本地登录；存档 `files/offline_save.json`（全兵种、全法术、全战神解锁）。
- `Offline/Handlers.lua`：各消息的本地回包；`begin_train_fight(difficulty)` 走本地 AI（40005/40006/40007）。
- `Offline/UIPatches.lua`：「1对1」直接弹难度选择；关掉首充/公告自动弹窗；联网玩法给提示；战斗结束记战绩。
- `Offline/Deck.lua`：机器人对战手牌。原版本地 AI 模式只给固定 7 张人族卡；这里按原版规则重抽：1~7 号位各从 `SoldierMediator.posNumUnit[pos]` 里抽一个已拥有、未在卡池禁用的兵种，8~10 位抽 3 个英雄；C# 的 `GetRandomUnitReq` 时重抽，`SyncBattleCard` 时保持。C# 按 `PreparePlacement(兵种ID)` 建造，所以换手牌后照样能放。
- 存档在登录后直接引用 `UserData` 里的表，卡池、战神、地图等界面修改会一起保存。
- `Offline/DevConsole.lua`：开发用，`tools/lua.sh '<lua>'` 在游戏里执行代码；`--release` 构建时去掉。
- 已在模拟器验证（release 包）：
  - 完全断网（飞行模式）能启动、登录、开打机器人；
  - 普通、困难各完整打完一局（10 倍速）；1 倍速真实时长约 10 分钟一局，中途切后台再回来，没有重连或踢下线；
  - 「1对1」弹难度框；登录后无首充/公告弹窗；
  - 手牌随机、刷新重抽、混合种族的卡能正常建造；卡池禁用在抽牌里生效（用代码设置验证，没走卡池界面）；
  - 胜负都会记进存档（胜利是直接调用 BattleEnd 触发的，没有真打赢一局）。
- 没验证：三个难度实际强度差异（只按配置映射）；卡池/战神界面的保存流程；非主用户或 /sdcard 路径不同的手机。
- 已知限制：战神、符文在机器人对战里不生效（原版本地 AI 模式由 C# 决定，PvP 时由服务器下发）；只有 1v1。

## 打包
- `python tools/build_apk.py [--release]` → `dist/zjz-offline.apk`（debug 签名，需先卸载原版）。
- 资源：用 `device_baseline/luaframework`（26102301）重建 asset1/asset2.zip，叠加 mods；`assets/version.txt` 写 `build_apk.py` 里的 `RES_VERSION`（现在是 `1.0.0.26102301.000300`）。
  - 客户端 `GameManager._CheckLocalResVersion`：只有 APK 的 version.txt 比已解压的 `luaframework/version.txt` 大（`compareVersionString`：`.` 换成空格后按区域设置比较字符串）才**删掉整个 luaframework/** 重新解压（解压源是 APK 里的 asset1/asset2.zip，经 WWW 读 streamingAssets；`_PrepareObbResource` 是空的，不支持 OBB）。v0.2.0 及以前固定写 26102301：手机上留有原版资源时不解压，`c.j` 不存在，启动报「无法连接到更新服务器」（模拟器上删掉 `c.j` 可复现）；覆盖升级也沿用旧 Lua。
  - `RES_VERSION` 只在解压出来的资源要变时才调大（必须大于 26102301 和 v0.2.1 的 `.000201`），调大的版本发布说明要写明需要完整包。
  - 更新包的 version.txt 写 `0`，永远不比已解压的大，客户端不会为它删目录。v0.3.0 的更新包写的是 RES_VERSION：装在 v0.2.x 上会删光 luaframework/ 又没有 zip 可解（日志「无法获取asset1资源文件：404」），`c.j` 没了，卡在「正在校验游戏版本」并弹「无法连接到更新服务器」。模拟器复现过；v0.3.1 起装在旧版上不改动任何东西（旧版没有 Boot.lua，代码不更新）。
- 代码更新：每个 APK 都在 `assets/zjz/` 里不压缩地放一份离线版 Lua 和 `code.txt`（`<版本> <内容哈希>`）。`Offline/Boot.lua`（`Logic/Game.lua` 里在 OfflineServer 之前加载）每次启动读 APK 的 zip 中央目录，`code.txt` 和 `luaframework/zjz_code.txt` 不同就把有变化的文件写进 `luaframework/lua/`。`Game.lua` 自己变了要下次启动才生效（`OfflineBoot.restartNeeded`）。开发时 `tools/deploy.sh` 推上去的 Lua 不会被覆盖，除非装了代码不同的新 APK。
- 更新包：`build_apk.py --lite` 不带 asset1/asset2.zip（约 84 MB，完整包约 720 MB），要装在 v0.3.0 及以后的完整包上才生效。模拟器实测：装完整包后改一个 Lua 文件、只装更新包，启动不解压，`boot updated=1`，新代码当次生效。
- 更新检查：把 `global-metadata.dat` 里的 check_update URL 字面量改成
  `file:///sdcard/Android/data/com.dygame.fight/files/luaframework/c.j`，`c.j` 随 asset2.zip 解压，服务器关了也能启动（已断网实测）。路径写死为主用户的 `/sdcard`，换设备要看首启是否正常。

## 开发工具
- `tools/deploy.sh`：推 mods 到模拟器、重启、自动点开始、抓 Lua 报错。
- `tools/lua.sh '<lua>'`：在运行中的游戏里执行 Lua（开发包的 DevConsole）。
- `tools/re/il2cpp_dis.py`：按方法名/地址反汇编 libil2cpp.so，标出调用目标和字符串（原名 dis.py，和标准库 dis 重名导致 capstone 导入失败）。
- 开发专用模块（DevConsole、Eval、Sim、Train）在 `build_apk.py --release` 时排除。
- 注意：雷电模拟器开飞行模式会断 adb。

## 战斗初始化改走 PvP 路径（Offline/BattleBoot.lua）
- C# 本地 AI 模式 `BattleField.Start` 里 `new Battle().Init(null, 0, ai, BattleDataID, 1)` → `initLocalBattle`，玩家是空白 `Player`，战神/符文/卡组都丢了。
- PvP 路径 `addPlayerToBattle(user_list)` 读 `MsgDef.UserData`：`king_id`、`rune_list`（JSON：`{"default_config":页,"页":{"实际符文ID":个数}}`）、`talent_list`、`skill_list`、`building_list`、`free_card_data`；AI 方 `is_ai_mode=1`、`ai_gold_level`（经济）、`ai_strategy`。AI 的策略组来自 BattleConfig.AIStrategy。
- 做法：Lua `BattleField.Start` 返回后把 C# `AImode` 设回 false（C# Start 走"不建战斗"分支），同步设好 Mygroup/PlayerID；下一帧用 tolua 反射（`tolua.reflection`）照 C# Start 的 AI 分支重做：winTypes/loseTypes、`new Battle` + `Init(user_list…)`、`_battleManager`、`AImode=true`、`InvokeRepeating("run")`、`BattleField.Init`。失败则恢复原版本地战斗。
- 反射要点：静态方法 `m:Call(args)` 不带实例；私有方法用 `tolua.gettypemethod(t, name, flags)`；属性 `p:Get(obj, nil)`。
- 已验证：战神（104）生效；C# 按 building_list 发混合种族手牌、价格正确；符文页加载（CanUseRune=true、10 个符文）、符文选择阶段不卡；完整对局能打完。
- 发牌：PvP 路径成功时由 C# 发牌，`Deck.lua` 只在兜底路径生效。

## 符文（Offline/Runes.lua）
- 35 种符文全部 7 级；3 页，第 1 页预置推荐符文页 1；`get_rune_info`/`set_rune_pos`/`set_default_config`/`set_config_name`/`open_rune_config` 本地处理并存档（符文界面没逐项点过）。

## 排位（Offline/Ranked.lua）
- 「1对1」= 原版匹配界面，2~5 秒后匹配到机器人。分数段决定机器人：BattleConfig 40005/40006/40007（AI 策略档）× 经济等级 2~6；2400 分以上 AI 带符文，3000 分以上随机战神。
- 计分按 HighLadder：赢 +KNum（连胜按 Ratio% 加成，上限 RatioMax），输 -RNum；胜利金币 GoldReward；每日三胜宝箱（1000 金币 + 50 钻）。
- 结算走原版 PvP 结算：AI 模式 BattleEnd 被替换为拼 `end_fight_notify` 格式消息调 `BattleField.BattleEnd_`，弹 FightResultPanel（升段动画、加减分、奖励），返回大厅 `end_fight_confirm`。
- 经济等级 A/B（困难策略、玩家不操作、10 倍速）：等级 1 第 12 回合输，等级 6 第 10 回合输——影响有限，难度主要靠策略档。
- 未做：赛季结算/段位保护、Drop1v1 掉落包、2v2 排位。

## 规则机器人（Offline/Bot.lua）
- 操作接口（反射调 C# Battle，和本地 AI 模式里玩家操作走的同一套）：`AddStructureWithID(槽位, 玩家, 建筑ID)`（会扣钱、钱不够返回 nil）、`UpgradeStructure(槽位, 分支, 玩家)`、`SellBuilding`、`GetUnitCard`、`Prediction`（刷新）、`UseSkill(技能, 玩家, BattleManager.Vector3, flag)`。
- 状态：`Player.MyGold`、`CurrentRtnString`（10 张手牌：7 兵 + 3 英雄）、`_buildings`（槽位→Actor，`Actor._dataID` 是单位 ID，建筑 ID = "6"+单位ID+"0"）、`_productivity`（≥1000 才能出英雄）。
- 槽位 0~25（名字-1）：前排 9 个 {23,22,21,17,16,15,9,8,7}、中排 6 个 {14,13,6,5,4,3}、后排 9 个 {12,11,10,20,19,18,2,1,0}；**24/25 是英雄位**（实测英雄只能放这两格，0~23 拒绝）。`Unit.UnitLocation` 是地面/空中，不是行。
- 额外金币：`Player.ChangeMyGold(int, eGoldChange)`，第二个参数是枚举（用 `System.Enum.ToObject` 造，取 Salary=2）。之前按两个 int 调用一直被 pcall 吞掉、没生效，已修。
- 界面升级 `CustomHelper.UpgradeBuilding(槽位, 分支0/1)`（参数名误导，见 BuildingPanelMediator）。
- 克制表 `Caculate.Coefficient[攻击][护甲]`（实测）：普通打中甲 1.3、穿刺打轻甲 1.3、魔法打重甲 1.3、攻城打城甲 1.3，混乱全 1.1；护甲编号 1重 2中 3轻 4城 5英雄 6无甲。
- 决策：造兵、出英雄、升级三类候选统一按"每金币战力"比较——性价比（√(dps×有效血量)×√产兵数 / 价格）× 克制（对手已有兵营）× 阶段偏好（开局便宜兵、后期魔法/穿刺和能抗能打的远程）× 随机误差；兵营超过 6 个后升级加权（"不要早期铺太多"）；生产力 ≥1000 且有英雄位时英雄加权，高档会为英雄攒钱。肉放前排、远程放后排。
- 战术技能：屯兵 700001 / 冲锋 700002（52 秒冷却）按逻辑帧计时，每 560 帧先屯、60 帧后冲；基地血量 < 60% 用一次驻守 700003。
- 动作是否真的生效（看战斗记录里的成功事件）：
  - 造兵：扣钱、钱不够被拒；
  - 升级：每次都有 UpgradeBuilding(22) 事件对应；
  - 屯/冲：本方有 UseSkillSucc(37) 事件，但旧计时下只有约 4/11 次成功（改为按帧计时）。C# 不把对手的技能成功事件转给 Lua，对手侧无法从事件确认；
  - 英雄：修复前 678 次建造里 0 次英雄（当时只试 0~23 格）。
- 兜底：强制在"建玩家数据时"和"建好战斗之后"各失败一次，都退回原版本地战斗（Init(null) → initLocalBattle），对局正常进行、能放兵。
- 难度 1~5（入门/普通/困难/大师/王者）：思考间隔 4→0.5 秒、保留金币 200→0、误差 0.8→0.03、克制权重 0→1、升级/英雄/战术开关、每回合额外金币 0/0/0/15/35。
- 评测（`Offline/Eval.lua` + `tools/eval_suite.sh`，10 倍速，左边是本方由机器人操作；样本都很小，只能看趋势）：
  - 第一版（铺满 24 个便宜兵、不出英雄）：
    - 困难 vs 原版困难 4:0
    - 入门 vs 原版困难 1:2
    - 王者 vs 困难 3:1
    - 困难带战术 vs 不带 4:2
  - 修正经济/英雄后（2026-11-29）：
    - 困难 vs 原版困难 4:0，造 9~13 个兵营，每局 1 个英雄，升级 0~4 次
    - 普通 vs 原版困难 3:0，铺满 24 个，不出英雄
    - 王者(左) vs 困难 3:1；换边后困难(左) vs 王者 1:3，没看出明显的边位偏差
    - 大师 vs 困难 2:1
  - 难度顺序：原版普通 < 原版中等 < 规则入门 < 原版困难 < 规则普通 < 困难 < 大师 < 王者
- 接入：
  - 排位分段：0~599 原版普通；600~1199 原版中等；1200~1799 规则入门；1800~2399 原版困难。规则入门 1:2 输给原版困难，所以排在原版困难前面。2400 分起依次是规则普通/困难/大师/王者，带推荐符文页和随机战神。
  - 训练场难度框扩成 5 个：普通/中等是原版，困难/大师/王者是规则 3/4/5。原版按钮的字烤在图里，新按钮盖了同色底条再写字。

## 战斗记录（Offline/Recorder.lua）
- 人的操作经 `CustomHelper.PreparePlacement/PlaceBuilding/UpgradeBuilding/SendFightMsg` 包装记录。已在规则对局里逐项实测：造兵、升级、屯、冲、刷新、买法术都被记下，没有 Lua 报错，升级生效（1411→1412，扣 190）。
- 每局写 `files/replays/<日期_时间_随机>.json`：header（种子、BattleConfig、双方完整配置）、inputs（玩家和机器人操作，带逻辑帧号）、events（Lua 收到的战场事件，去掉每帧一条的 BattleUpdateEnd）、result（胜负、回合、帧数、双方统计）。约 100KB/局，保留最近 200 局（超出的文件会删掉）。机器人的额外金币也记为 `bot_gold` 输入。
- 目标：种子 + 配置 + 操作 → 可重放、可做联机帧同步；events 做分析和训练数据。

## 逐步推进与确定性重放（Offline/Lockstep.lua、Offline/Replay.lua）
- C# `run()` 用固定步长 `Battle.Update(_serverUpdateInterval=0.1)`。战斗用自己的 `BattleManager.Random`，在 `Init` 里用种子初始化，所以模拟本身可以是确定性的。
- 但原版用 `InvokeRepeating("run")` 推进，和 Lua 的帧循环不同步；10 倍速时两次渲染之间会跑好几步，操作落在哪一步不可控。
- 现在不再用 InvokeRepeating，由 Lua 协程按 deltaTime 累积、逐步调私有 `run()`（反射），自己维护步号 `Lockstep.frame`（和 C# `_syncFrameIndex` 一致）。
  - 操作在两步之间发生，记为当前步号；
  - 重放时在执行该步之前注入；
  - 每次 Update 最多补 12 步，防止切后台回来卡死。
- 记录里包含发牌请求（SendFightMsg 17），因为发牌消耗战斗随机数。
- 重放（`Replay.Check(id)`，`tools/replaycheck.sh <id|latest> [倍速]`）：
  - 用记录里的种子和双方配置重建战斗，不启动机器人；
  - 屏蔽界面操作，按步号直接调 Battle 方法注入记录里的所有操作；
  - 收集事件序列和原记录比较，结果写 `files/offline_replaycheck.json`。
- 比较方式：
  - 事件送到 Lua 的时机受渲染影响，只比顺序和内容，不比步号；
  - 忽略 25（失败操作产生的"资源不足"提示，失败尝试不进记录，不影响战斗状态）。
- 结果（2026-11-29，全部完全一致：事件序列逐条相同、各类事件计数相同、胜负相同，结束步号相差 2~6 步，那是结束检测落在渲染帧上的误差）：

| 对局 | 操作 | 事件 | 结果 |
|---|---|---|---|
| 规则困难(本方) vs 原版困难，10 倍速录、10 倍速放 | 28 | 3873 | 一致 |
| 同一局 3 倍速放 | 28 | 3873 | 一致 |
| 规则王者 vs 规则困难（两边都注入机器人操作） | 88 | 7440 | 一致 |
| 真人滑动放兵 3 次、点屯/冲、升级 vs 原版困难 | 8 | 2813 | 一致 |
| 真人刷新、买法术、卖建筑 + 规则普通对手 | 40 | 1763 | 一致 |
| 断网 1 倍速排位（规则大师），中途切后台再回来，正式包录制 | 31 | 1451 | 一致 |

- 踩过的坑：
  - 记录器的事件钩子原来只在录制时生效，重放收不到事件，已修；
  - 同一步内两边的操作顺序被 `table.sort`（不稳定）打乱，导致早期就分叉，改成"步号+原顺序"排序后一致。
- 意义：一局只要存种子 + 双方配置 + 带步号的操作，就能完整重现。联机可以走帧同步：两台各自跑同一个确定性的 Battle，只交换操作。
- 旧记录（逐步推进之前录的，没有发牌请求）不能可靠重放。
- 逐步推进上线后重新跑了断网回归：正式包、规则大师排位、1 倍速约 6 分钟、中途切后台再回来，结算正常，无报错。
- `tools/replays.py pull|stats`：拉到 `data/replays/` 并统计各模式胜率、常用兵种胜率。

## 录像观看（Offline/Replay.lua）
- 入口用原版界面：头像 → 玩家信息 → 历史战绩。
  - 列表来自本地战斗记录索引（最近 20 局），由 `get_stat_data`(809) 返回，字段为 `fight_record_list`（JSON 字符串数组）、`ranking_data`（含 win_count/lose_count）等；
  - 原版界面从数组末尾往前显示，所以按旧→新排；
  - 标签按模式改写：排位是"1对1排位"，其余是"训练赛"。
- 每条记录的摘要在结束时写进索引：双方名字/头像/等级（录制开始时从 FightManager.user_list 取）、各自前 7 个兵种和英雄、分数变化、时长、是否可重放。v2 起的记录可重放；更早的索引条目点开时临时读文件判断（有种子 + 发牌请求即可）。
- 点「观看录像」→ 原版 `FightManager.get_replay_data` 被接管为 `Replay.Watch(id)`：
  - 确定性重放 + 原版观战模式（`is_view_mode`、`view_tag=1`）；
  - 原版录像面板自动出现，倍速/暂停用 `Time.timeScale`，逐步推进按缩放后的时间累积，所以直接生效；
  - 退出走原版 `RecoverSetting + restart`；
  - 结束后回到大厅并自动打开历史战绩（原版行为）。
- 离开战场时（包括录像面板自己的退出）清掉重放状态，否则会一直屏蔽界面操作。
- 进度条：原版按每步通知累加 deltaTime，总长取 fightData.duration。观看时改为直接用已执行步数 × 步长，总长 = 原记录步数 × 步长，不会因为切后台或丢通知漂移。实测和期望值逐点一致（0.0621 / 0.4972 / 0.9166）。对局结束时原版会隐藏录像面板。
- 观看时同样做事件对比：一局 57 个操作、3418 条事件，看完逐条一致。

## 无画面模拟（Offline/Sim.lua，开发包专用）
- `BattleField.run()` 反汇编：`Battle.Update(0.1)` → `SyncSystem.GetBattleEvents()` → 复制成新的 SyncFrameEvent → `ClearBattleEvent()` → `ServerStateManager.receiveFrameEvent`。画面只吃这条事件流（和原版联机同一个入口）。
- 所以直接 `new Battle()` + `Init(user_list, seed, 0, cfg, 1)`，自己循环 `Update` + 取事件 + 清空，不建 BattleField、不渲染。
- 进程里没进过战斗场景时 `Battle.Init` 会抛异常（连 `Init(null)` 也是），`CustomHelper.InitBattleConfig()` 不够；进过一次战斗场景（哪怕马上退出）之后就正常。`Sim.EnsureWarm()` 自动进一局训练赛再退。原因未查（推测是战神 Actor 创建时依赖场景留下的静态状态）。
- `Battle` 有静态字段（地图尺寸等），模拟只能在主界面一局一局跑，不能和正在进行的对战并行。
- 确定性：4 局 v2 记录（原版 AI 对规则机器人、正式包录的排位）无画面重放，14207 条事件逐条一致、胜负一致。
- 画面层转给 Lua 前改写了个别事件（`Sim.LearnViewMap` 从记录里推出来）：事件 1（单位死亡）对调 id/iArg1；事件 33（击杀飘字）(id, iArg1, fArg2) = 逻辑层 (iArg1, fArg2, id)；事件 27（突破）改了坐标。逻辑层不发事件 49（战神血条），战神血量直接读 `Battle.LeftGOW/RightGOW` 的 `AttriComponent.Get(curHp/maxHp)`。
- 速度：收集全部事件约 2000–4700 步/秒；两个规则机器人对打一整局 1.5–3 秒（雷电模拟器）。

## 训练（Offline/Train.lua + tools/train）
- 游戏里 `Train` 轮询 `files/train/job.json`，按时间片（每帧最多 40 ms）跑 `Sim.Match`，结果写 `files/train/<id>.out.json`。目录和结果文件要 chmod，adb shell 才能读写；推任务用 `adb exec-in` 写 stdin（`adb push` 进应用目录会因为 chown 失败报错）。
- `tools/train/tune.py`：交叉熵法调 `Bot.PARAMS`（16 个参数）。每个候选和基线在同一批种子上各打一次、交换左右。同一种子下多数局由发牌运气决定输赢（换边后还是同一侧输），配对后运气抵消，赢下同一种子的两边才算真的更强。`--apply` 把结果写进 `Offline/BotParams.lua`，游戏里的机器人按档位读取。
- `Bot.NewHeadless/Tick`：机器人在无画面对局里按逻辑帧思考（think 秒 × 10 帧），随机数用带种子的 Park-Miller，同一种子结果可复现；和游戏里一样先套 `BotParams.lua` 的档位覆盖。
- 调参的基线默认是当前发布的参数（`--baseline shipped`），起点也从 `BotParams.lua` 开始，重跑 `--apply` 不会倒退。
- 第一轮结果：3 档调后对旧 3 档，120 局胜率 60.4%（95% CI 0.515–0.687）；对 4 档（大师）31.7%（60 局，大师仍更强，难度梯度没倒挂）；同样 40 个种子对原版困难 AI（40007）：调后 87.5%，旧参数 75%。
- 战术技能确实生效：无画面对局里屯兵 700001、冲锋 700002 都有成功事件 37（双方每局 2–4 次）。驻守 700003 调用不报错但没有成功事件，`zhushouAt` 可能是无效参数。

## PC 训练（port/BattleBot + tools/train/pc.py）
2026-11-30 完成。`tune.py` 默认在 PC 上跑，`--backend device` 还走模拟器。
- `port/BattleBot/`：`Offline/Bot.lua` 无画面版的逐行移植。直接读 C# `Battle`/`Player`/`Actor`，操作和 Lua 版一样调 `AddStructureWithID`、`UpgradeStructure`、`UseSkill`、`GetUnitCard`、`Player.ChangeMyGold`。档位、`Bot.PARAMS`、`BotParams.lua` 覆盖的合并顺序和 `Bot.NewHeadless` 相同（档位 → `BotParams.lua` → 本局参数）。兵种数据经 `ConfigSource` 读 `Building.json`/`Unit.json`，和战斗核心同源，模组会同时作用于两者。
- 对局搭建照 `Sim.Match` + `Boot.BuildUserList`：机器人一方 uid 10001、战神 101、无符文、全部基础兵种和法术（`Boot.AllBuildings/AllSkills`，与 oracle 里的列表逐项一致）；原版 AI 一方 uid 2、`is_ai_mode=1`；`Init(list, seed, 0, cfg, 1)`；每步先让 0 号、再让 1 号机器人思考，再 `Update(0.1f)`。
- 为了两边逐操作一致，`Bot.lua` 改为按槽位顺序遍历己方/敌方兵营（原来是 `pairs`，顺序不确定，影响随机数消耗顺序和克制系数的求和顺序），`Sim.Match` 固定先 0 后 1。行为上等价，只是顺序固定了。
- `BattleCli match`（单局，参数在命令行）、`BattleCli batch <job.json|-> -j N`（`Train.lua` 的任务格式，输出每局一行 JSON，字段同 `Sim.Match`）。`batch` 起 N 个 `worker` 子进程，每个进程同一时间只跑一局、顺序复用（配置只读一次）；同一局在新进程里跑和排在别的对局后面跑，结果逐字段相同，`-j 1` 和 `-j 16` 也相同。
- `tools/train/pc.py`：和 `device.Device` 同接口的后端。`tools/train/compare.py`：同一批对局在两边各跑一遍，逐局比胜负、帧数和操作序列（对局带 `"trace": true` 时 Lua 和 C# 都记下每个操作）。`tools/train/pc_oracle.py`：把 PC 对局的操作做成战斗记录推到手机，`Oracle.Dump` 导出逐帧标准答案，再用 `BattleCli replay` 找核心的第一处分歧，用来区分"机器人决策不同"和"战斗核心不同"。
- 结果（雷电模拟器 vs Ryzen 7 9800X3D 8 核）：
  - 40 个种子 × 2 种对局（3 档对原版 AI、3 档对 4 档）共 80 局，两边胜负、帧数、每个机器人操作全部一致（80/80）。胜率自然也一样：对原版 AI 29/40，对 4 档 12/40。
  - 速度：这 80 局 PC 6.9 秒（含编译检查和进程启动），模拟器 220.6 秒。PC 上 8–16 个进程约每秒 11–12 局，8 个物理核基本跑满；单进程约每局 0.45 秒（约 1.1 万步/秒，含机器人）。一轮默认调参（`--gens 6 --pop 8 --seeds 4`，384 局）PC 40 秒；按模拟器每局 2.76 秒算约 18 分钟（推算，模拟器上这轮没跑完：同一时间另一个会话重新部署了游戏，任务丢了）。
- 第一次对比时 3 局里有 1 局分歧，查出是战斗核心的移植错误：原版 AI 的 `_aiBuildingID` 少了 617810（见下面「确定性要点」）。修完后上面的结果全部一致。

## 战斗配置覆盖（Offline/Mods.lua）
- 配置是 `config.unity3d` 里的 JSON TextAsset。C# `GameConfig.ReadConfig(name)` 先查静态缓存 `_configContentCache`，没有才从 AssetBundle 读（反汇编确认）；`CustomHelper.ReadConfig` 直接转调它，所以 Lua 和 C# 读的是同一份。
- C# 配置类（`DataBaseConfig<T>` 单例，Newtonsoft 反序列化）：Unit/Building/Skill/Buff/Projectile/Target/SkillCondition/Battle/Rune/AIstrategy/Const/Title 有 `ReloadData()`；Magic/Effect/WarBoss 只有 `Init()`（反射调）。
- 模组 `files/mods/*.json`：`{"name":..., "patches": {"Unit.json": {"1101": {"HP": 900}}}}`，RFC 7386 合并补丁。只重编码改动过的顶层记录，其余保持原文（`Offline/Json.lua` 保留数组/对象和数字原文；cjson 会把 `[]` 写成 `{}`，Newtonsoft 读 int[] 会报错）。
- 注入缓存 → 对应 C# 配置类重载 → Lua `BattleData.configs` 原地合并。启动时自动应用。
- 战斗记录 header 写 `modHash`（FNV-1a）。重放时 hash 不同会提示：数值不同，结果对不上。
- 新记录：`"$extends": "<已有ID>"` 复制原文记录再合并。实测复制步兵 1111 → 1119（777 血）、兵营 611110 → 611190（UnitGo=1119）：无画面里造出来的单位最大血量 777；真实战斗里兵营和单位正常显示（沿用原模型）、正常出兵，没有异常。
- 能做到的：调整已有单位/建筑/技能/Buff/符文/战神的数值，组合已有技能类型，复制已有记录做新单位/建筑。做不到的：全新的技能逻辑（技能类在 C# 里，要等战斗核心移植）、新模型。

## 战斗核心移植评估（tools/re/fp_audit.py）
- 2026-11-29 状态：本节是移植前的评估，保留作历史记录。移植已完成并逐帧验证，见下一节「战斗核心移植（port/）」。
- 扫描 `BattleManager.*` 2622 个方法（只看这个命名空间和直接调用，没跟进被调用的其他命名空间代码）：没有融合乘加指令（fmadd 等 0 处），普通浮点运算移植后大概率能逐位一致；`sqrtf`/`fsqrt` 66 处（IEEE 精确）。
- 超越函数只有：`sin` 26、`cos` 16、`pow` 2、`tan` 2、`acos` 2（双精度，bionic libm = FreeBSD msun）、`fmodf` 2、`modf` 1，托管 `Math.Max/Min/IEEERemainder`。照搬 msun 的实现应能和手机端一致（移植前未验证；2026-11-29 更新：5 局手机对照逐帧一致，但没有对每个 libm 分支单独验证）。
- 移植目标：一个脱离 Unity 的战斗核心，产出同样的 SyncFrameEvent 事件流。客户端可以照原版联机的方式渲染它（入口 `ServerStateManager.receiveFrameEvent`），新技能逻辑也能写在里面。验证用现有战斗记录逐事件对比。（2026-11-29：纯战斗核心部分已达到，见下一节；2026-11-30 接入 APK，见「移植版接入游戏」。）

## 战斗核心移植（port/）
2026-11-29 完成并验证。2026-11-30 起 APK 的对战跑在它上面（见「移植版接入游戏」）。PC 上的 C# 版机器人见「PC 训练」。

### 布局
- `port/BattleCore/`：类库（.NET 10），命名空间 `BattleManager` / `MsgDef` / `Priority_Queue`，约 380 个类型，一类型一文件。骨架由 IL2CPP 元数据生成（`tools/port/make_skeleton.py`），每个成员带 `// RVA 0x...`，未翻译的方法体是 `throw null;`。
- `port/BattleCore/Shims/Compat.cs`：补偿原版运行时和 .NET 10 的差异（排序、`Math.Max/Min`、浮点转字符串）。
- `port/BattleCli/`：验证工具。`leaf <leaf.json>` 数学探针；`replay <oracle.json>...` 逐帧对比；`bench <oracle.json> [n]` 测速；`timers`、`mv` 是调试探针。
- `port/work/out/*.cs.txt`：翻译好的方法体；`port/work/batches.json` 是分批表。
- 翻译和维护规则见 [port/PORTING.md](port/PORTING.md)。

### 流水线
1. Ghidra 12.2 无界面反编译：`tools/re/decompile.py prep|import|run`，Java 脚本在 `tools/re/ghidra/`，需要 JDK 25。
2. 去噪：`tools/re/clean_c.py` 去掉 IL2CPP 运行时噪声，输出到 `data/re/clean/`（不进 git）。可达性：`tools/re/reach.py`、`tools/re/reach_methods.py`，只翻译战斗用到的方法。
3. 骨架：Il2CppDumper 的 DummyDll 经 ilspycmd 转成 C#（`tools/port/make_skeleton.py`）。
4. 翻译：`tools/port/batches.py` 分批；译文由 `tools/port/merge.py` 合并进骨架，同名重跑安全（后写的覆盖先写的）。
5. 一键重建：`tools/port/rebuild.sh [replay <oracle.json> ...]`，依次重新生成骨架、合并、构建，可选再跑重放。

### 验证方法
```
dotnet build port/BattleCore
dotnet run --project port/BattleCli -- leaf data/oracle/leaf.json
dotnet run --project port/BattleCli -- replay data/oracle/<记录ID>.json
dotnet run --project port/BattleCli -- bench data/oracle/<记录ID>.json 5
```
- oracle 文件（`data/oracle/<记录ID>.json`）由开发包在手机上生成：游戏里对已有战斗记录执行 `Oracle.Dump("<记录ID>")`（可用 `tools/lua.sh`），输出 `files/oracle/<id>.json`，用 adb 拉到 `data/oracle/`。`data/` 不进 git；大文件也可放在仓库外（当前在 `C:/Users/freefrank/tools/zjz-oracle/`）。
- `replay` 对比每帧的随机数内部状态、每个单位的位置和血量，以及每条事件，并打印第一处分歧。
- 手机端的 `Offline/Oracle.lua` 只在开发包加载（`OfflineServer.lua` 里 `pcall(require, ...)`，`tools/build_apk.py` 的 `DEV_ONLY` 排除），正式包不带。

### 结果（2026-11-29，PC 单线程）
| 检查 | 结果 |
|---|---|
| 5 局手机 oracle 逐帧重放 | 20,461 帧、182,329 条事件全部一致：每帧随机数状态、每个单位位置和血量，胜负一致 |
| 第 6 局（2026-11-30，C# 机器人 vs 原版 AI，`pc_oracle.py` 导出） | 6,938 帧、77,508 条事件一致（修 `_aiBuildingID` 之后） |
| `leaf` 数学探针 | 500/500 一致（System.Random 等价、Vector3 运算） |
| 速度 | 15,000–22,000 步/秒；每核 3.5–7.4 局/秒（对照：游戏内无画面模拟一局 1.5–3 秒，约 0.3–0.7 局/秒） |

- 战斗代码用了静态字段（地图尺寸等），一个进程同一时间只能跑一局，并行靠多进程。同一进程顺序跑多局结果不变（2026-11-30 验证），`BattleCli batch` 就是这样复用进程的。
- 这些结论只针对这 5 局和 500 个探针。没有覆盖的路径（例如未出现在这 5 局里的兵种、技能组合）还没有单独验证。

### 确定性要点（移植中踩过的坑）
- Ghidra 的 C 输出会丢掉连续 `+`、`*` 的括号（`a+(b+c)` 显示成 `a+b+c`）。`DecompileList.java` 从 P-code 生成 `FP-ORDER` 块，翻译时按它的分组写。
- 原版 `List.Sort` 是 referencesource 的 introsort（递归深度上限取决于数组容量），和 .NET 10 的实现不同，用 `Compat.Sort` 复刻。
- `Math.Max/Min` 对浮点的 NaN 和 ±0 处理与 .NET 10 不同，用 `Compat.cs` 里的版本。
- NaN 相关比较要照反汇编写：C# 的 `<=` 遇到 NaN 返回 false，而原版 `fcmp` 后的 `b.le`/`b.pl` 在无序时为真。`checkConnectivity` 和 AABB 的比较已按这个修正（2026-11-29）。
- 战斗代码里没有融合乘加（FMA），普通浮点运算可以直接移植。
- Ghidra 有时把空指针检查的分支也展开成整段代码：`if (list == null) { 对 null 调用 Add... }` 后面才是真正执行的那段。`AIPlayer` 构造函数里 `_aiBuildingID` 就是这样，空指针分支 55 项，真正的 56 项（多 617810）；翻译时抄成了前一段。原版 AI 随机建兵按 `_totalBuildingID[Range(0, Count)]` 取，少一项会让同一个随机数取到相邻的另一个兵营。修正在 `port/work/out/zai.cs.txt`（2026-11-30）。用同样模式扫了 `data/re/clean/`：`ClanTaskPlayer` 构造函数是对的 56 项；`Player` 构造、`GetRandomCards`、`getCurrentCards` 和 `AIPlayer` 的两个建造方法也有这种分支，已被 oracle 覆盖。
- `Offline/Replay.lua` 的旧问题（2026-11-29 已修，见 CHANGELOG）：把技能坐标用小写 `x/y/z` 传给 `BattleManager.Vector3`，字段是大写 `X/Y/Z`，回放的人类技能释放全在 (0,0,0)。

### 集成状态
- 2026-11-30 起游戏里的对战默认跑在移植版上，见下一节「移植版接入游戏」。
- C# 版规则机器人和 PC 并行训练已完成（2026-11-30，见「PC 训练」）。

## 移植版接入游戏（port/BattleNative、Offline/Port.lua）
2026-11-30。APK 里的对局（排位、训练、录像观看）由 C# 移植版推进，原版 IL2CPP 战斗逻辑只作后备。新机制写在 `port/BattleCore` 里，重编 `.so` 打进 APK 就能在游戏里玩到。

### 结构
- `port/BattleNative/`：引用 BattleCore 的 NativeAOT 共享库 `libzjzbattle.so`，导出 C 接口（`Exports.cs` 文件头有完整列表）：
  - `zjz_set_config` / `zjz_reset_configs`：配置文本，由游戏从自己的缓存传入（模组已合并）；
  - `zjz_begin`：`{users, seed, ai, cfg, gameMode}`，users 是传给原版 `Battle.Init` 的同一份 UserData 列表，逐字段转成 JSON；
  - `zjz_input`：Recorder 的操作格式 `{t, p, a}`，返回 1 生效 / 0 被拒（钱不够等）；
  - `zjz_step` + `zjz_events` / `zjz_strings`：走一步，事件放在结构体数组里，保留 `pos`、`sArg3` 是否为 null；
  - `zjz_query`：`{q:"battle"}`、`{q:"player",p}`，给结算统计和规则机器人读状态；
  - 每个导出都 try/catch，错误码为负，`zjz_last_error` 给原因（异常逃出导出函数会直接杀掉游戏进程）。
- `HostBattle`（`Battle` 的子类，不覆盖任何方法，只为访问 protected 字段）：移植了客户端 `BattleField.SendFightMsg` 在 AI 模式下自己处理的消息——表情 18、关注单位 21（原版只查表）、战神攻击方式 24、2v2 聊天 26、取消托管 27、符文页选择 28。2v2 的投降 22/23 和求助刷新 25 没移植（返回 -2）。原版 switch 之外的消息号（如投降 19）在 AI 模式下本来就不做事。反编译在 `data/re/decomp_client/BattleField.c`（`tools/re/decompile.py run` 的前缀可以是 `BattleField$$`，需临时脚本给没分析过的地址建函数，见下）。
- `Roots.g.cs`（`port/BattleNative/gen/GenRoots.cs` 生成）：BattleCore 用到的所有泛型集合类型。NativeAOT 默认会裁掉 `List<int>` 等实例的构造函数，Newtonsoft 反序列化配置时报 "Unable to find default constructor"。BattleCore 的类型变了要重跑 `dotnet run port/BattleNative/gen/GenRoots.cs`。
- 构建：`tools/port/build_native.sh [android] [linux-x64]`（Docker，.NET 10 SDK 镜像 + NDK r27d），输出 `port/BattleNative/out/<rid>/libzjzbattle.so`。`build_native_inner.sh` 在 Linux 上直接跑，CI 用它。

### 游戏侧（Offline/Port.lua）
- 原版 `BattleField.run()`（反编译确认）：若未暂停 → `Battle.Update(0.1)` → 把 SyncSystem 的事件复制到新的 `SyncFrameEvent` → `ClearBattleEvent` → 若 `_connected` 则 `ServerStateManager.receiveFrameEvent(复制品)`，队列非空置 `_startSync`。移植版模式下 Lockstep 每步改调 `Port.Step`，照这个顺序，用 `.so` 的事件拼 `MsgDef.SyncFrameEvent`。
- 原版 Battle 照样 `Init` 后放在 `_battleManager`（Lockstep 和界面代码要判空），但不推进。客户端 C# 只在 run、操作处理函数、引导关卡函数和 `syncBattleEvent` 的突破判定里用它。
- 操作入口：Recorder 包装的 `CustomHelper.PlaceBuilding/UpgradeBuilding/SendFightMsg` 在移植版模式下转成 `{t,p,a}` 交给 `.so`，不调原版（原版这几个函数只是发 GameEvent 给 BattleField 的处理函数，处理函数在 AI 模式下直接改 Battle）。`PreparePlacement` 照常放行（只改选中的兵种）。规则机器人：`Bot.lua` 的 `battle()/player()` 返回代理，`refl()` 里的读写入口按参数分派到 `.so` 或反射；`think()` 没改。重放注入：`Replay.lua apply()` 转给 `.so`。
- 突破胜负：原版 `syncBattleEvent` 在胜负条件含 2 时收到事件 27 会直接调 `_battleManager.BattleOver`。`Port.lua` 包装 `BattleField.Syncing`，在同一时刻给 `.so` 发 `{t:"over"}`。排位和训练的 BattleConfig 只有条件 1，没实测过这条路径。
- 加载：开发包优先用 `files/native/libzjzbattle.so`（复制到 `/data/data/com.dygame.fight/files/` 再 `ffi.load`，/sdcard 不能执行）；否则用 APK 的 `lib/arm64-v8a/libzjzbattle.so`（`ffi.load("zjzbattle")`，安装时解压到应用的 lib 目录）。加载后检查 ABI 版本和自检（空指针异常能捕获、普通异常、GC）。句柄不释放（NativeAOT 库不能卸载）。
- 开关：存档 `engine = "il2cpp"` 时用原版（`OfflineServer.Port.SetEngine("il2cpp")`）；`.so` 加载或 `zjz_begin` 失败自动用原版；中途 `zjz_step` 出错会退回原版继续（只有比对模式下原版和移植版同步，否则画面会跳）。32 位（armeabi-v7a）设备没有 `.so`，走原版。
- 比对模式 `Port.shadow = true`：原版 Battle 也同步推进，每帧逐条比较两边的逻辑事件（float 精确比较），界面操作同时走原版处理函数，机器人操作同时做在原版上。结果写 `files/port_shadow.json`。
- 战斗记录 header 多了 `engine`（`port` / `il2cpp`）。

### 验证（2026-11-30）
| 检查 | 结果 |
|---|---|
| PC：linux-x64 NativeAOT 版 + Python ctypes（`tools/port/native_test.sh`，同一 C 接口），5 局手机 oracle 连续跑在一次加载里，每局之间重传配置并重置 | 20,464 帧、182,329 条事件全部一致，胜负一致 |
| 设备：arm64 `.so` 和原版 IL2CPP 在同一进程里无画面并排重放同 5 局（`Offline/PortCheck.lua`） | 全部一致，每局 2–5 秒 |
| 合并 #5（AIPlayer 建兵表修正）后重编：PC 5 局；设备 5 局 + 今天的排位、规则对规则、手动局 3 局 | 全部一致（设备 8 局共 36,863 帧、352,033 条事件） |
| 设备：真实排位（原版 AI 40005，我方规则机器人 3 档），10 倍速，比对模式 | 6,086 帧、40,931 条事件、0 处不一致；结算界面、加分（0→200）、战斗记录正常 |
| 设备：规则机器人 4 档（对手，走 `Bot.lua` 代理）vs 我方规则机器人 3 档，40007，10 倍速，比对模式 | 7,449 帧、111,309 条事件、162 个操作、0 处不一致 |
| 设备：比对模式下从界面入口（`CustomHelper.SendFightMsg`）发战神攻击方式 24（两次）、符文页 28，之后 10 倍速打完 | 4,953 帧、49,448 条事件、0 处不一致（28 时 `CheckCanChangeRune` 多半为假，两边都没换页） |
| 设备：正式包配置（比对关闭）、1 倍速手动点屏幕：放兵 2 个、升级（1111→1112）、卖建筑、屯、刷新（技能 700014）；`.so` 状态和界面一致，放置界面正常收起 | 打完弹结算（输，200→180）；这局录像用移植版重放 2,015 条界面事件一致，10/10 个操作 |
| 设备：对局中途从设置「退出」 | 回大厅，`Port.active`、`Lockstep.active` 都变 false |
| 设备：装模组（步兵 1111 血量 4242），无画面并排重放上面那局 | 配置哈希 00c36fc9 传进 `.so`；对局在两边都改变（3,188 帧结束，原局约 4,170 帧），两边逐条一致 |
| 设备：移植版录的这局用移植版重放（`tools/replaycheck.sh`） | 4,926 条界面事件一致，31/31 个操作 |
| 设备：原版录的一局（72 个操作）用移植版重放 | 5,554 条界面事件一致 |
| 设备：安装 APK，从 `lib/arm64-v8a` 加载 | 成功（`battle core loaded (apk)`） |
- 速度：每步约 0.5 ms（含比对和反射拼事件），10 倍速约 100 步/秒没有压力。`.so` 约 21 MB。
- 没覆盖的：消息 28 真正换页的分支（需要 `CheckCanChangeRune` 为真）；驻守、买/升级法术、出英雄没在手动局里点到（规则机器人对打那局有 2 次出英雄、52 次战术技能、10 次升级、24 次额外金币，没有买法术）；突破胜负条件；2v2。界面上的城堡/交叉剑按钮不是战神攻击方式切换。
- 客户端 C# 里 `BattleField.get_TestBattleMgr` 只有测试组件 `TestPlayerAI` 调用（扫了 libil2cpp.so 里所有 `bl`），正常界面不读原版 Battle。

### 反编译客户端方法
- Ghidra 工程只给战斗相关地址建了函数；`DecompileList.java` 遇到没建过的地址会先反汇编再在内存里建函数（工程只读打开，不保存），所以 `decompile.py run 'BattleField$$' 'LuaFramework.GameManager' ...` 直接可用。输出在 `data/re/decomp/`（不进 git）。

## 控制面板（Offline/Panel.lua）
- 屏幕边上的「离线」竖条（6 个位置，存 `files/panel.json`）+ 游戏内面板，全部 Lua 建 UGUI，挂在当前场景名为 `Canvas` 的根 Canvas 下（参考分辨率 1280×720，字体借场景里已有 Text 的 DFYuanW7-GB2312）。场景切换会销毁它们，`Timer`（unscaled，每秒）检查并重建。
- 按钮和面板各加一个子 Canvas（`overrideSorting`、`sortingOrder = 32000`）+ `GraphicRaycaster`，否则对局里会被战斗界面的高层级子 Canvas 盖住。点击用 `CustomHelper.AddClickHandler`。`TextAnchor` 没导出给 Lua，用 `System.Enum.ToObject(tolua.findtype("UnityEngine.TextAnchor"), 4)`。
- 没用浏览器/WebView/常驻通知：游戏切到后台 Unity 就暂停，Lua 里的服务器不响应；常驻通知和悬浮窗要改 Java、要权限。tolua 里有 `socket.core`，以后可以加一个对局域网的 HTTP 接口给电脑控制（游戏在前台时）。
- 存档恢复/重置先自动备份当前存档，再 `S.Load()`；客户端 UserData 还是旧的，面板提示重启（「退出游戏」按钮调 `Application.Quit`）。本局速度改 `Time.timeScale`，离开对局时恢复 1。
- 模拟器实测：主界面和对局中都能打开；四个页面；备份、二次确认恢复；对局中 2 倍速，退出对局后回到 1；重新加载模组。

## 诊断日志（Offline/Report.lua、tools/logsink）
- 接收端：Cloudflare Worker `zjz-logs`，自定义域名 `zjz-log.zkx.ca`（workers.dev 在这个账号上不通），KV `zjz-logs` 存 30 天。`tools/logsink/`：`wrangler.toml`、`worker.js`；部署 `cd tools/logsink && npx wrangler deploy`。两个 secret：`INGEST_KEY`（写，嵌在 Report.lua 里，只防路人乱写）和 `READ_KEY`（读）；两个值都在本机 `~/.config/zjz/logsink.env`，不进 git。
- 读：`tools/logsink/read.sh`（列表）、`read.sh latest`、`read.sh <id>`。
- 游戏端：启动 15 秒后 `R.Upload("startup")`：`UnityEngine.SystemInfo` 设备信息、代码/资源版本、存储路径、引擎/模组状态，加上 `logcat -d -v threadtime -t 6000`（应用能读自己 UID 的日志，不需要权限；之前几次启动的日志还在缓冲区里的话也会带上），只发 `files/report.json` 记的时间戳之后的行，最多 400 KB。用 `UnityEngine.WWW` POST（Lua 加不了请求头，密钥放 `?k=`）。没网就下次再试。
- 限制：卡在 Lua 加载之前（比如检查更新失败）的那次启动当时传不了，要等之后某次 Lua 能跑起来，而且日志缓冲区还没被覆盖。
- 对战记录：`Recorder.Finish` 被包一层，每局的 id 进 `files/report.json` 的 `queue`（最多 200），逐个读 `replays/<id>.json`、去掉 `events`（约 4 KB）POST 到 `/v1/match`（KV `zjz-matches`，不过期，metadata 带 install/mode/win/frames/分数）。失败留在队列，下次启动再传。`report.json` 里还有匿名 `install` id。读：`read.sh matches`、`read.sh match <id>`。
- 注意：返回的 id 带下划线，Lua 匹配要用 `[%w%-_]+`（之前漏了 `_`，成功被当成失败）。

## 成长模式（Offline/Growth.lua）
- `save.growth = true` 才生效；`S.NewSave` 被包成成长存档，`S.NewFullSave` 是原来的全解锁。新存档：1 级、金币 1000 / 钻石 100 / 战币 100、人族 `CostLv == 0` 的 8 个（含矮人王 611810）、`king_list = {"101"}`、`skill_list = {}`、`task.level_task` 补全（客户端 `InitLevelGrowupPanel`/`InitDailyTask` 会解引用它）。
- 经验：`G.AddExp` 按 `LevelExp.json`（`ExpMax - ExpMin + 1` 一级）进位，`Ranked.Finish` 用它；结算条目带新 level/exp，客户端自己播升级解锁动画（没有升级消息）。
- 道具一律走 `G.Give/G.Spend`，推 `item_change_notify`（绝对值）；兵种 id 进 `building_list`。掉落包 `G.RollBag(id)`：同一包里 Weight 为 0 的行全给，有 Weight 的行按权重挑一行；行的 DropType 本身是包时从那个包按权重挑一种道具，数量取本行范围。
- 解锁：`open_new_building`（type 1 金币；2/3 战币，不够用钻石 1:1 补；4 皮肤碎片）、`open_unit_building`（没拥有的 CostZB 之和，战币 ×0.8 或钻石 ×0.5；种族顺序照抄客户端 `SoldierMediator.raceUnit`）、`get_building_price` 回空表（客户端用配置价格）、`open_new_king`（`UnlockedType/UnlockedCost`）、`upgrade_king`（当前阶 `consume_item/count`，king_list 加下一阶的 id）。失败码 3 资源不足、6 等级不够。
- 等级奖励：`get_task_reward` `level = 98`、任务 Type 7（ID = 等级 + 62），发 `drop_item/count`，记 `level_reward[id] = 1`，再推 `push_task_data`。任务面板 5 级才开放。
- 模拟器实测：新档 1 级界面大部分功能灰掉并有新手手指引导；1 级解锁 2 级兵种返回 6；升 2 级后 360 金币解锁兽人；输一局排位从 2 级升到 3 级，主界面解锁商城/兵种/法术；兽族一键解锁对话框显示 317 战币 / 198 钻石，和服务器算的一致，买完弹「获得新兵种」；2 号战神金币不够返回 3；每日宝箱掉 200 金币 + 10 战币 + 10 符石。

## 每日任务和成长链（Offline/Tasks.lua）
- 每天（`save.daily_task_day`）按 `Task_random.json` 的 6 个槽位各抽一个，只抽 `K` 表里能统计的 TaskType；槽位池子里没有就换同 `Type` 的。`Task_random.json` 客户端不加载，用 `CustomHelper.ReadConfig` 自己读。
- 进度来源：`Ranked.Finish` → `T.OnRankedEnd`（参战、胜场、连胜取最大、首战告捷 `IsFirstBlood`、结算金币/经验）；`Recorder.onFinish` → 读这局的 inputs（自己的 build/upgrade、英雄建造及其槽位上的升级、`msg` e=14 里 MagicCfg 的法术和 700001/700002 冲屯、用矮人王/前五族英雄获胜；训练场 mode 是数字，胜利算「训练场胜利」）；`open_new_building/open_unit_building` → 解锁；`upgrade_king` → 战神最高阶。击杀数、突破数、对战神伤害要判单位归属，没做，相关任务不抽。
- 成长链：`level_task.task_id_list` 恰好两条（客户端 `InitLevelGrowupPanel` 写死取 2 个），从 38、39 开始，领取（level 99）后换成 `AfterTaskID`；TaskType 离线做不了的激活时直接 `state = Target`。
- 客户端坑：
  - 打开任务面板只发 `refresh_time_task` + `get_server_time`，自己不填列表；要服务器推 `push_task_data` 才走 `OnRefresh(带消息体) → Refresh`。我们在 `refresh_time_task` 里先推再回 893。
  - `push_task_data` 的处理是 `UserData.task = 新表`，存档的引用会断：`G.PushTasks` 推完两帧后 `S.save.task = UserData.task`。任务模块一律读写 `S.save.task`。
  - 领奖回包处理用全局 `msg` 异步开弹窗，之后到的 `push_task_data` 会把它覆盖（弹窗空白、报 `attempt to index global 'msg'`）：等级奖励和成长链先推任务表、再回 885。每日任务客户端自己标记已领，不推。
  - 「每日任务倒计时」取限时任务（6 级）的结束时间，没有限时任务时显示界面默认的 090:00:00；限时任务没做。
- 模拟器实测：抽到 6 个可做的任务；模拟一局胜利后进度条正确、领取弹「获得物品」（金币 200 + 法尘 20，另加 10 徽章）；成长任务页等级奖励 3/4/5 级可领，两条链领取后接到 40，弹窗显示 300 金币。

## 商城和国王宝藏（Offline/Shop.lua）
- `get_shop_data` 回 1602（客户端表里叫 `get_shop_date_res`）：要 `now_time` 和 `recharge_task`；后者原版发的是 `DailyCharge.json` 的一行（`HotMediator` 读 `Name/ID`，`Condition` 按数字用，表里是数组取第一个），缺了会报错。热卖页的横幅商品（钻石买法术等）没做，点了会没反应。
- 宝箱 `buy_bag_shop {type}` → `NewShop.json` 21/22/23 的 `consume_*` 和 `ItemBag 13001~13003`。
- 国王宝藏：`luck.json`、`LuckyWeight.json` 客户端不加载，用 `CustomHelper.ReadConfig` 读。保底按「距上次皇冠的抽数」取 `LuckyWeight` 里 `Count` 不超过它的最大一行的 `Weight` 替换 Level 4 的权重，`CountLevel` 0 是第一个皇冠前、1 是之后（原版规则没留下，按字段推的）。实测：第一个皇冠在第 16 抽内，之后间隔 38–47 抽。存档 `save.lottery`：每周（`%Y-%W`）清零的 `week_time/week_reward`，`since`、`crowns`、`bought`。
- 扣费和客户端一致：先用国王礼券（10014），每张抵一抽，不够的付钻石（单 30、五连 135）。`is_advert` 回失败。
- 兑换 `buy_lottery_item {buy_type}`（`exchange.json`，`BuyNum` 限购）；酒馆 `buy_pub_hero {buy_id}` 只卖 `GetType1` 2/3/4（钻石/战币/金币）。
- 钻石：原版只有充值和礼包码，任务、成就、宝箱都不给。成长模式每赢一局天梯给 `Growth.WIN_GEMS`（50，v0.4.0 是 20）钻石，不是原版规则；约 24 胜一个皇冠。
- 模拟器实测：商城打开；木质宝箱掉金币/法尘/信仰/礼券/碎片/体验卡；五连抽用掉 1 张礼券、扣 105 钻；连抽 200 次出 5 个皇冠；界面单抽、领周宝箱（300 金币 + 10 战币）、国王商店 5 皇冠换「航海家」，弹「恭喜你获得奖励」。

## 联机评估（未实现）
- 原版 PvP 是服务器跑战斗、逐帧下发 SyncFrameEvent，客户端只渲染。本地 AI 模式 `BattleField.run()` 也把本地 Battle 的事件打包成 SyncFrameEvent 交给 `ServerStateManager.receiveFrameEvent`——渲染入口相同。
- 可行方案：一台当主机跑 Battle（对手是远程 Player），把帧事件经 luasocket 发给另一台，另一台用反射喂 `receiveFrameEvent` 渲染、把操作发回主机。待验证：luasocket 是否可用、远程玩家操作注入、主机帧流是否泄露迷雾信息。

## 回放服务器
- `ftf.replay.dayukeji.com:10000` HTTP 还在，但 `get_fight_data` 无论参数都挂 40 秒无响应，存储后端已经没了，拿不到原版录像。

## AI 研究资料
- `research/tactics.md`：社区攻略整理（开局分类、克制、各族组合、符文页思路），来源以 TapTap 为主，较薄。规则机器人的阶段偏好和前后排摆放取自这里。

## 目录
- `cdn_backup/` CDN 全量镜像，8 套共 6.0 GB（国内 26102301：android filesNew64/files/filesNew、ios、windows；海外 24042801：android、ios、windows）。CDN 上与清单 MD5 不符的文件按实际内容保存，记在各目录 `_failed.txt`；android filesNew 的 `lua.zip` CDN 上就是 404。
- `device_baseline/luaframework/` 设备上解压并更新到 26102301 后的完整运行目录
- `mods/` 改过的 Lua
