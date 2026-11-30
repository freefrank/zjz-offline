# Client protocol notes

What the client sends and expects for the systems the shut-down server ran, reconstructed from the client Lua (`device_baseline/luaframework/lua/`, written `L/` below) and the configs. The server half never shipped with the client, so these notes are the spec for our Lua server in `mods/offline/lua/Offline/`.

- Configs: TextAssets in `device_baseline/luaframework/config.unity3d`, loaded by `L/Data/BattleData.lua:31-81` (`CustomHelper.ReadConfig("Task.json")` …). Extract them with `python -I tools/re/extract_configs.py` to `data/re/config/<name>.json` (not in git).
- Message table: `L/Logic/Network.lua:22-580` (`this.msgDef`, name ↔ id). A response is usually `req + 1`. Typos in the table are real: `get_shop_date_res` (1602), `free_buiding_res` (878), `get_lottery_reawrd` (1615).
- A response with `ret_code ~= 0` goes to the fail handler and shows an error tip (`Network.lua:583`: 3 not enough items, 4 count limit, 6 level too low, 22 shop changed). A message our server has no handler for is dropped, and the UI waiting for its response hangs.
- Inventory changes only through `item_change_notify` (802) `{item_list = {["<id>"] = <absolute new count>}}` (`L/Logic/UserData.lua:427`); response handlers never add items themselves.

Files:
- [progression-tasks.md](progression-tasks.md): level/exp, daily/level/growth tasks, achievements, reward popups, mail, season tasks.
- [progression-unlocks.md](progression-unlocks.md): heroes, unit/spell/war-god unlock, shops, lottery, chests.
