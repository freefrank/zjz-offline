# Changelog

## Unreleased

- Battles now run on the C# battle core port. The APK ships it as `libzjzbattle.so` (NativeAOT, arm64), so new mechanics written in C# play in the game. On the emulator it matched the original battle logic event for event: the five recorded battles replayed side by side in the game process, plus a full ranked match checked live. The original logic is still the fallback. It runs if the library fails to load, on 32-bit devices, or when the save sets `"engine": "il2cpp"`.
- Match records note which battle engine ran (`engine`). Replays and the rule bot work with both engines.
- The CI release build compiles the battle core with .NET 10 and NDK r27d before packaging.

- Battle mods: JSON patches in `files/mods/` change unit, building, skill, buff, rune and war god numbers. `$extends` clones an existing record into a new unit or building. Replays record the mod hash and warn when it differs.
- Headless battle simulator for dev builds. It runs the original battle logic without rendering and matches recorded games event for event.
- Bot training: `tools/train/tune.py` tunes the rule bot's parameters with headless matches. Tuned values live in `Offline/BotParams.lua`.
- The Hard bot (level 3) uses tuned parameters. It won 60% of 120 headless games against the old Hard bot and 88% (was 75%) against the original Hard AI. Master is still stronger.
- Rule bot parameters are now tunable, and the bot can run inside headless matches with seeded randomness.
- Release builds are byte-identical across operating systems.
- Battle core port: a C# version of the battle logic in `port/`. It replays the five recorded phone battles bit for bit (20,461 frames, 182,329 events): RNG state, every unit's position and HP on every frame, and the winners all match. Runs about 15,000–22,000 steps per second on a PC core. The Lua rule bot still runs only in the game.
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
