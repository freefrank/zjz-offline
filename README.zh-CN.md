# 战就战 离线版

[English](README.md)

《战就战》（com.dygame.fight）停运后的单机版：原版客户端加内置本地服务器，打开就能玩，不需要账号和网络。

## 安装
1. 卸载原版（签名不同，不能覆盖安装）。
2. 安装 `zjz-offline-release.apk`（完整包，约 720 MB）。
3. 打开游戏，点「开始游戏」直接进入。首次启动会解压资源，要等一会儿。

以后更新时，覆盖安装新版的 `zjz-offline-release-update.apk`（约 85 MB）即可。更新包只有游戏代码，不带原版资源，所以要先装过 v0.3.0 或更新的完整包（装在更旧的版本上不会生效，也不会弄坏）。哪个版本需要重新装完整包，发布说明里会写。

## 玩法
- 主界面「1对1」：排位赛，匹配到和你分数相当的机器人。分数越高机器人越强（1800 分以上换成规则机器人，并逐档加符文、随机战神、经济加成），输赢按原版天梯规则加减分，有连胜加成、胜利金币和每日三胜宝箱。
- 「训练场 → 第 4 关 → 训练」：自选 **普通 / 中等 / 困难 / 大师 / 王者** 机器人练习，不计分。普通、中等是原版 AI，困难起是新写的规则机器人（会看你的兵种针对出兵、升级、出英雄、屯兵冲锋），大师和王者还带符文和经济加成。
- 看录像：点左上角头像 → 历史战绩 → 展开一局 → 点相机图标。最近 20 局都能完整重看，支持倍速、暂停、退出（原版录像界面）。
- 每局都会自动保存战斗记录到 `/sdcard/Android/data/com.dygame.fight/files/replays/`（最近 200 局），记录里有随机种子、双方配置和每一步操作。
- 你选的战神、符文页、卡池禁用都会带进对战。
- **成长模式**（新存档）：和官服新号一样，从 1 级起步，只有人族 7 个兵种、矮人王和 1 号战神。打仗涨经验，升级后开放原版按等级开放的功能（2 级兵种和商城，3 级法术，4 级战神，5 级每日任务……）。兵种用金币或战币解锁，整个种族按原版的 8 折（战币）/5 折（钻石）一键解锁，战神按原版价格解锁和升阶。每日胜利宝箱按原版配置掉落。5 级开放任务面板：每日任务（每天 6 个，从原版任务池里挑离线能完成的：天梯胜场、连胜、战斗获得的金币和经验、建造、升级、出英雄、用法术、解锁兵种……）、两条成长任务链（需要好友、公会、2v2 的直接算完成）和等级奖励。商城可用：用战币买宝箱；「夺宝」里的国王宝藏单抽 30 钻、五连 135 钻（国王礼券可抵抽数），按原版保底表出国王皇冠，皇冠在国王商店兑换酒馆英雄。原版钻石只能充值获得，所以成长模式每赢一局天梯送 50 钻石。
- 旧版本的存档保持全解锁。控制面板「存档」页可以选成长模式或全解锁重新开始（会先备份当前存档）。
- 存档在 `/sdcard/Android/data/com.dygame.fight/files/offline_save.json`，卸载游戏会一起删掉，需要的话先备份。
- **控制面板**：点屏幕边上的「离线」竖条（对局中也有；「状态」页可以把它挪到 6 个位置之一）。「状态」显示代码和资源版本、战斗引擎、模组、排位分和战绩；「对战」切换战斗引擎（C# 移植版或原版）、改排位分、调本局速度（1/2/4 倍）；「模组」列出 `files/mods/` 并重新加载；「存档」备份到 `files/backups/`（留最近 20 份）、恢复备份、重置存档，恢复前会先备份当前存档。
- **诊断日志**：启动约 15 秒后，游戏会把一份报告传到开发者的服务器（`zjz-log.zkx.ca`）：手机型号、安卓版本、游戏版本，以及上次上传之后游戏自己的日志。报告保留 30 天。每局结束后还会上传这局的战斗记录（随机种子、双方配置和每一步操作；除匿名安装 ID 和手机型号外不含个人信息）。两者都可以在控制面板「状态」页关掉，或者手动上传。

## 模组（改战斗数值）
把模组 JSON 放到 `/sdcard/Android/data/com.dygame.fight/files/mods/`，重启游戏生效，可以改单位、建筑、技能、Buff、符文、战神等配置的数值，也能复制已有记录做新单位、新兵营（沿用原模型）。格式和示例见 [mods/examples](mods/examples/README.md)。JSON 模组加不了新的技能逻辑，那要在战斗核心移植版里写 C# 代码再重新打包（见下文）。

## 限制
- 只支持 1v1 对机器人。2v2、锦标赛、公会、好友、排行榜等联网玩法会提示不可用。
- 没有赛季结算、段位保护和段位掉落包。
- 商城、充值、通行证等界面可能报错，不影响对战。
- 资源路径按 `/sdcard/Android/data/...` 写死，只在模拟器主用户上测过；手机首次启动卡住的话请反馈。

## 自己构建
```
python tools/build_apk.py --release
```
需要 Python 3、Java，以及先用 `bash tools/port/build_native.sh android`（需要 Docker）编出的 `port/BattleNative/out/android/libzjzbattle.so`。原版 APK 放在仓库根目录，运行资源放在 `device_baseline/luaframework/`，签名工具 [uber-apk-signer 1.3.0](https://github.com/patrickfav/uber-apk-signer/releases/tag/v1.3.0) 放在 `tools/bin/`。这些都不进仓库。

GitHub Actions 的 `Build APK` 工作流从私有 release `build-inputs` 下载原版 APK 和运行资源，编出战斗核心和 APK 后把 APK 发到对应版本的 release。推送 `v*` 标签或手动运行都会触发；改动构建相关文件的 PR 也会跑一遍，但不发布。发布说明取自 [CHANGELOG.md](CHANGELOG.md) 的同版本条目。

## 训练机器人
`tools/train/tune.py` 用无画面对局调规则机器人的参数。默认在 PC 上跑：C# 战斗核心加 C# 版规则机器人（`port/BattleBot`），每个 CPU 核一个工作进程，8 核约每秒 11 局。需要 .NET 10 SDK。
```
python tools/train/tune.py --level 3 --gens 8 --pop 8 --seeds 4
python tools/train/tune.py --level 3 --eval tools/train/runs/<时间>/best.json --seeds 20 --apply
```
`--apply` 把参数写进 `mods/offline/lua/Offline/BotParams.lua`，重新打包后游戏里的机器人就用新参数。

加 `--backend device` 改在模拟器的游戏里跑同样的对局（需要开发包，即 `python tools/build_apk.py` 不加 `--release`，停在主界面），一局约 3 秒。`python tools/train/compare.py --seeds 20` 在两边跑同一批种子，对比胜负、局长和机器人的每个操作。

命令行跑单局或一批：
```
dotnet run --project port/BattleCli -c Release -- match --seed 123 --p0 3 --p1 native
dotnet run --project port/BattleCli -c Release -- batch job.json -j 8
```

## 战斗核心移植
`port/` 是战斗逻辑的 C# 移植版。5 局手机录像逐帧重放结果一致：随机数状态、单位位置和血量、胜负都相同。需要 .NET 10 SDK。

APK 里的对战跑在这个移植版上：`tools/port/build_native.sh android`（Docker）用 NativeAOT 编出 `libzjzbattle.so`，`tools/build_apk.py` 把它打进 APK，游戏经 LuaJIT ffi 加载。所以在 `port/BattleCore` 里用 C# 写的新战斗机制能在游戏里玩到。原版战斗逻辑保留为后备：库加载失败、32 位设备、存档里 `"engine": "il2cpp"` 时使用。
```
dotnet build port/BattleCore
dotnet run --project port/BattleCli -- leaf data/oracle/leaf.json
dotnet run --project port/BattleCli -- replay data/oracle/<记录ID>.json
```
oracle 文件由开发包在手机上生成（`Oracle.Dump`），不进 git。流水线、确定性说明和结果见 [NOTES.md](NOTES.md)；翻译规则见 [port/PORTING.md](port/PORTING.md)。

实现细节见 [NOTES.md](NOTES.md)。
