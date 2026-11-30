# Zhan Jiu Zhan Offline

[简体中文](README.zh-CN.md)

A single-player build of *Zhan Jiu Zhan* (com.dygame.fight), which has shut down. It is the original client with a local server built in. It needs no account and no network.

## Install
1. Uninstall the original game. The signature differs, so it can't be installed over it.
2. Install `zjz-offline-release.apk` (full APK, about 720 MB).
3. Open the game and tap Start. The first launch unpacks resources and takes a while.

To update, install the newer `zjz-offline-release-update.apk` (about 85 MB) over it. It carries the game code but not the original game resources, so it only takes effect on top of a full install of v0.3.0 or later (over an older version it changes nothing). The release notes say when a version needs the full APK again.

## Play
- **1v1 (main screen):** ranked play against a bot near your score. Bots get stronger as you climb. From 1800 points they are rule-based bots with runes, random war gods and an economy bonus. Points follow the original ladder rules, with streak bonus, win gold and a daily three-win chest.
- **Training → Stage 4 → Train:** practice against Normal / Medium / Hard / Master / King bots with no score. Normal and Medium are the original AI. Hard and up are a new rule-based bot that counters your units, upgrades, builds heroes and runs garrison/charge cycles. Master and King also get runes and an economy bonus.
- **Replays:** avatar (top left) → match history → expand a match → camera icon. The last 20 matches replay in full with the original replay screen: speed, pause, exit and the progress bar.
- Every match is saved to `/sdcard/Android/data/com.dygame.fight/files/replays/` (last 200). Each record holds the seed, both sides' setup and every input.
- Your war god, rune page and card bans carry into battle.
- **Growth mode** (new saves): you start at level 1 with the 7 human soldiers, the Dwarf King and the first war god, like a new account on the official server. Matches give exp; levels open the features the original game gated by level (soldiers and shop at 2, spells at 3, war gods at 4, daily tasks at 5 …). Unlock units with gold or battle coins, whole races at the original 20%/50% discount, and war gods with their original prices. The daily win chest drops what the original config lists. From level 5 the task panel has daily tasks (six a day from the original pools, picked from the ones that can be done offline: ranked wins, streaks, gold and exp from battles, builds, upgrades, heroes, spells, unlocks …), the two growth task chains (tasks that need friends, guilds or 2v2 count as done) and the level rewards. The shop works: chests for battle coins, and the King's Treasure draw (30 gems, 135 for five; King tickets count as draws) gives crowns with the original pity table, which buy tavern heroes in the King Shop. Gems were bought with real money in the original game, so growth mode pays 50 gems per ranked win.
- Saves from older versions keep everything unlocked. Start over in either mode on the Save page of the control panel (the old save is backed up first).
- The save is `/sdcard/Android/data/com.dygame.fight/files/offline_save.json`. Uninstalling the game deletes it, so back it up first.
- **Control panel:** tap the narrow 「离线」 tab on the edge of the screen (also during battles; the Status page moves it to one of six spots). Status shows the code and resource versions, the battle engine, mods, ranked score and record. Battle switches the battle engine (C# port or original), changes your ranked score, and sets the speed of the current match (1×/2×/4×). Mods lists `files/mods/` and reloads it. Save backs up the save to `files/backups/` (last 20), restores a backup and resets the save; a restore backs up the current save first.
- **Diagnostic logs:** about 15 seconds after start the game uploads a report to the developer's server (`zjz-log.zkx.ca`): phone model, Android version, game versions and the game's own log since the last upload. Reports are kept 30 days. After every match it also uploads the match record (seed, both sides' setup and every input; no personal data beyond an anonymous install id and the phone model). Turn both off, or upload by hand, on the Status page of the control panel.

## Mods (battle numbers)
Put mod JSON files in `/sdcard/Android/data/com.dygame.fight/files/mods/` and restart the game. Mods can change the numbers of units, buildings, skills, buffs, runes and war gods, and clone existing records into new units or buildings (reusing their models). See [mods/examples](mods/examples/README.md) for the format. JSON mods can't add new skill logic; that takes C# code in the battle core port and a rebuilt APK (see below).

## Limits
- 1v1 against bots only. 2v2, tournaments, guilds, friends and leaderboards show a "not available" tip.
- No season rewards, rank protection or rank-drop chests.
- Shop, top-up and pass screens may show errors. Battles are not affected.
- Resource paths are fixed to `/sdcard/Android/data/...`. Tested only on the main user of an emulator.

## Build
```
python tools/build_apk.py --release
```
Needs Python 3, Java and `port/BattleNative/out/android/libzjzbattle.so`, built first with `bash tools/port/build_native.sh android` (needs Docker). Put the original APK in the repo root, the runtime resources in `device_baseline/luaframework/`, and [uber-apk-signer 1.3.0](https://github.com/patrickfav/uber-apk-signer/releases/tag/v1.3.0) in `tools/bin/`. None of these are in git.

The `Build APK` GitHub Actions workflow downloads the original APK and resources from the private `build-inputs` release, builds the battle core and the APK, and uploads the APK to the release for that version. It runs on `v*` tags or by hand. Pull requests that touch the build run it without publishing. Release notes come from the matching [CHANGELOG.md](CHANGELOG.md) entry.

## Training the bot
`tools/train/tune.py` tunes the rule bot's parameters with headless matches. By default it runs on the PC: the C# battle core with a C# copy of the rule bot (`port/BattleBot`), one worker process per CPU core, about 11 matches per second on 8 cores. Needs the .NET 10 SDK.
```
python tools/train/tune.py --level 3 --gens 8 --pop 8 --seeds 4
python tools/train/tune.py --level 3 --eval tools/train/runs/<run>/best.json --seeds 20 --apply
```
`--apply` writes the parameters into `mods/offline/lua/Offline/BotParams.lua`. Rebuild and the in-game bot uses them.

`--backend device` runs the same matches in the game on the emulator instead (dev build from `python tools/build_apk.py` without `--release`, sitting on the main screen), about 3 seconds per match. `python tools/train/compare.py --seeds 20` plays the same seeds on both and compares winners, lengths and every bot action.

Single matches and batches from the command line:
```
dotnet run --project port/BattleCli -c Release -- match --seed 123 --p0 3 --p1 native
dotnet run --project port/BattleCli -c Release -- batch job.json -j 8
```

## Battle core port
`port/` holds a C# port of the battle logic. Replays of five recorded phone battles match the phone frame by frame: RNG state, unit positions and HP, and winners. Needs the .NET 10 SDK.

The APK runs battles on this port. `tools/port/build_native.sh android` (Docker) compiles it with NativeAOT into `libzjzbattle.so`, which `tools/build_apk.py` puts in the APK and the game loads through LuaJIT ffi. New battle mechanics written in C# in `port/BattleCore` therefore show up in the game. The original battle logic is still there as a fallback. It is used when the library fails to load, on 32-bit devices, and when the save sets `"engine": "il2cpp"`.
```
dotnet build port/BattleCore
dotnet run --project port/BattleCli -- leaf data/oracle/leaf.json
dotnet run --project port/BattleCli -- replay data/oracle/<record-id>.json
```
The oracle files are written by a dev build on the phone (`Oracle.Dump`) and are not in git. Pipeline, determinism notes and results are in [NOTES.md](NOTES.md) (Chinese); translation rules are in [port/PORTING.md](port/PORTING.md).

Implementation notes are in [NOTES.md](NOTES.md) (Chinese).
