# Changelog

## Unreleased

- Battle mods: JSON patches in `files/mods/` change unit, building, skill, buff, rune and war god numbers. `$extends` clones an existing record into a new unit or building. Replays record the mod hash and warn when it differs.
- Headless battle simulator for dev builds. It runs the original battle logic without rendering and matches recorded games event for event.
- Bot training: `tools/train/tune.py` tunes the rule bot's parameters with headless matches. Tuned values live in `Offline/BotParams.lua`.
- The Hard bot (level 3) uses tuned parameters. It won 60% of 120 headless games against the old Hard bot and 88% (was 75%) against the original Hard AI. Master is still stronger.
- Rule bot parameters are now tunable, and the bot can run inside headless matches with seeded randomness.
- Release builds are byte-identical across operating systems.

## v0.1.0 - 2026-11-29

First offline build.

- Local Lua server replaces the shut-down game server. Login is skipped and the save is stored on the device.
- Ranked 1v1 against bots matched to your score, with the original ladder scoring, rewards and result screens.
- Five practice bot levels. Hard, Master and King are a new rule-based bot.
- War gods and runes work in battle. All runes are unlocked at level 7 with 3 pages.
- Every match is recorded with seed and inputs, and replays are deterministic.
- Match history and replay viewer use the original screens, including speed, pause and the progress bar.
