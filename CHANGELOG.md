# Changelog

## v0.4.1 - 2026-11-30

- Growth mode pays 50 gems per ranked win (was 20), about one King's Treasure crown every 24 wins.

## v0.4.0 - 2026-11-30

Growth mode: start like a new official account and level up, with daily tasks, unit unlocks and hero draws. Older saves stay fully unlocked.

- Shop: the shop opens (it used to wait forever for the server). Chests (wooden/magic/royal for 480/1280/2480 battle coins) drop by `ItemBag.json`. King's Treasure: single draw 30 gems, five for 135, King tickets used first; drops by `luck.json` with the crown pity from `LuckyWeight.json` (first crown within about 16 draws, then every 30-48); weekly progress boxes at 5/15/35/65/100 draws; crowns buy heroes, maps, avatars and frames in the King Shop (`exchange.json`). Tavern heroes sold for gold, battle coins or gems can be bought directly.
- Growth mode pays 20 gems per ranked win, since gems were only sold for real money in the original game.
- Growth mode, first part: new saves start like a new official account (level 1, the 7 human soldiers, Dwarf King, first war god, 1000 gold, 100 gems, 100 battle coins). Exp now rolls over into levels by `LevelExp.json`, so the level-up unlock animations play. Unit unlocks (gold, or battle coins topped up 1:1 with gems), whole-race unlocks (80% battle coins / 50% gems, the client's own prices), war god unlocks and upgrades, level rewards (task type 7) and the daily win chest (DailyBox → ItemBag drops) are handled. Older saves stay fully unlocked; the control panel can start over in growth or fully unlocked mode.
- Daily tasks: six a day from the original `Task_random.json` slots, limited to tasks that can be counted offline (ranked wins and streaks, first blood, gold and exp from battles, builds, upgrades, hero plays and upgrades, spells, wins with given heroes, training wins, unlocks). Progress comes from the match record and the ranked result; rewards and badges follow `Task.json`. They reset at midnight.
- Growth task chains (the two chains starting at tasks 38 and 39) with claim and follow-up tasks; tasks that need friends, guilds, 2v2 or apprentices count as done.
- The control panel button is now a narrow tab on the screen edge, so it no longer covers task buttons; the Status page moves it between six spots.
- Battle hand: your own heroes come first; missing hero slots are filled with heroes you don't own (as trial cards), instead of replacing all three when you own fewer than three.
- Match history collection: after every match the game uploads the match record (seed, setups and inputs, without the per-frame events, about 4 KB) to `zjz-log.zkx.ca`, with an anonymous install id. Matches that fail to upload wait in a queue for the next start. Same switch as the diagnostic logs.
- Protocol notes for the official progression systems (levels, tasks, achievements, heroes, unit unlocks, shops, lottery) in `docs/protocol/`, and `tools/re/extract_configs.py` to extract the game's configs.

## v0.3.2 - 2026-11-30

- Diagnostic logs: about 15 seconds after start the game uploads a report (phone model, Android version, game versions, its own log since the last upload) to `zjz-log.zkx.ca`, so problems on phones that can't be connected to a computer can still be looked at. Reports are kept 30 days. The Status page of the control panel shows the upload state, uploads by hand and turns automatic upload off.

## v0.3.1 - 2026-11-30

- Fixed the update APK on top of an older version: it deleted the unpacked game files, and the game then hung at 正在校验游戏版本 with 无法连接到更新服务器. The update APK no longer triggers unpacking at all. Over a version older than v0.3.0 it now changes nothing; install the full APK there. If you hit this with v0.3.0, install the full v0.3.0 or v0.3.1 APK once.

## v0.3.0 - 2026-11-30

Install the full APK once; later versions can come as the much smaller update APK.

- Control panel: a small 「离线」 button on the right edge of the screen, in menus and in battle, opens an in-game panel. It shows the code and resource versions, battle engine, mods, ranked score and record; switches the battle engine; changes the ranked score; sets the speed of the current match (reset to 1× when the match ends); lists and reloads mods; and backs up, restores and resets the save.
- Update APK: each release also ships `zjz-offline-release-update.apk` (about 85 MB) next to the full APK. It leaves out the 635 MB of original game resources and installs over a full install of v0.3.0 or later. On start, `Offline/Boot.lua` copies the newer Lua carried in the APK into the unpacked folder, so the update takes effect without unpacking the resources again.
- The resource version now changes only when the original game resources change (`1.0.0.26102301.000300` from this version on). Installing v0.3.0 over v0.2.1 unpacks the resources once more.

## v0.2.1 - 2026-11-30

- Fixed "无法连接到更新服务器" on first start when the phone still had game files from the original game or an older offline build. The game only unpacks its files when the APK's resource version is newer than the unpacked one, and every build used the original game's last version, so old files stayed and the local update check file was missing. Each release now has a newer resource version (`1.0.0.26102301.000201` for v0.2.1), so installing it unpacks fresh files once. Saves, replays and mods are kept; they live outside the unpacked folder.
- Upgrading over an older offline build now replaces its Lua code. Before, v0.2.0 installed over v0.1.0 kept running the v0.1.0 code.

## v0.2.0 - 2026-11-30

Battles run on the C# port of the battle core, and the rule bot trains on the PC.

- Battles now run on the C# battle core port. The APK ships it as `libzjzbattle.so` (NativeAOT, arm64), so new mechanics written in C# play in the game. On the emulator it matched the original battle logic event for event: the five recorded battles replayed side by side in the game process, plus a full ranked match checked live. The original logic is still the fallback. It runs if the library fails to load, on 32-bit devices, or when the save sets `"engine": "il2cpp"`.
- Match records note which battle engine ran (`engine`). Replays and the rule bot work with both engines.
- The CI release build compiles the battle core with .NET 10 and NDK r27d before packaging. Pull request builds keep the APK as a workflow artifact for testing.
- Battle mods: JSON patches in `files/mods/` change unit, building, skill, buff, rune and war god numbers. `$extends` clones an existing record into a new unit or building. Replays record the mod hash and warn when it differs.
- Headless battle simulator for dev builds. It runs the original battle logic without rendering and matches recorded games event for event.
- Bot training: `tools/train/tune.py` tunes the rule bot's parameters with headless matches. Tuned values live in `Offline/BotParams.lua`.
- The Hard bot (level 3) uses tuned parameters. It won 60% of 120 headless games against the old Hard bot and 88% (was 75%) against the original Hard AI. Master is still stronger.
- Rule bot parameters are now tunable, and the bot can run inside headless matches with seeded randomness.
- Release builds are byte-identical across operating systems.
- Battle core port: a C# version of the battle logic in `port/`. It replays the five recorded phone battles bit for bit (20,461 frames, 182,329 events): RNG state, every unit's position and HP on every frame, and the winners all match. Runs about 15,000–22,000 steps per second on a PC core.
- PC bot training: `port/BattleBot` is a C# copy of the rule bot that plays on the C# battle core. `tools/train/tune.py` now runs on the PC by default, one worker process per core, about 11 matches per second on 8 cores; the emulator took 220 seconds for 80 matches that the PC ran in 7. `--backend device` still uses the emulator. `BattleCli match` and `BattleCli batch` run single matches and job files.
- PC and emulator give identical results: on 80 matches over 40 seeds (Hard vs the original AI, Hard vs Master), the winner, the match length and every bot action were the same on both. `tools/train/compare.py` repeats the check.
- The rule bot now goes through its barracks in slot order instead of Lua table order, so its random draws happen in a fixed order and PC and emulator can make the same choices. Its play style is the same.
- Battle core port fix: the original AI's random build list was missing one building (617810), so it picked a different building than the phone on some draws. Found by replaying a PC match on the phone; all oracle replays still match.
- Oracle dump (dev only, excluded from release builds): `Offline/Oracle.lua` writes a recorded battle's inputs, events and per-frame state to `files/oracle/<id>.json`, so the PC port can find the first frame where it differs from the phone.
- Fixed replayed skill casts at a position: the replay code passed `x/y/z` to a vector type whose fields are `X/Y/Z`, so human skill casts replayed at (0,0,0). The recorded replays still check identical after the fix.

## v0.1.0 - 2026-11-29

First offline build.

- Local Lua server replaces the shut-down game server. Login is skipped and the save is stored on the device.
- Ranked 1v1 against bots matched to your score, with the original ladder scoring, rewards and result screens.
- Five practice bot levels. Hard, Master and King are a new rule-based bot.
- War gods and runes work in battle. All runes are unlocked at level 7 with 3 pages.
- Every match is recorded with seed and inputs, and replays are deterministic.
- Match history and replay viewer use the original screens, including speed, pause and the progress bar.
