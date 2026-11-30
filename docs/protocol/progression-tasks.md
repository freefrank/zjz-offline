# Level, tasks, achievements, rewards

Paths are relative to `device_baseline/luaframework/lua/` (`L/`). Shapes are inferred from how the client reads them; no server capture exists.

## Level and exp
- `UserData.basic_data.level` / `.exp`. `exp` is exp inside the current level, not cumulative: the bar is `exp / (ExpMax - ExpMin)` (`Controller/MainUIPanelCtrl.lua:2238`, `PlayerInfoPanelMediator.lua:263`).
- `LevelExp.json`: 30 rows `{ID, ExpMin, ExpMax, ExpGet, IconName[], Discrption[]}`. Level 1 spans 0-199, level 2 200-400 … level 30 376628-436628. `IconName` lists the features that unlock at that level.
- Feature gates `BattleData.UnLockLevel` (`Data/BattleData.lua:395-414`), applied by `MainUIUnlock` (`MainUIPanelCtrl.lua:1203`):

  | Level | Unlocks |
  |---|---|
  | 1 | BattlePass |
  | 2 | Shop, soldiers |
  | 3 | Spells, spectating, ranking list |
  | 4 | War god |
  | 5 | Daily task, career |
  | 6 | Limited task, rune |
  | 7 | Guild |
  | 8 | Mid-fight |
  | 9 | 2v2 |
  | 10 | Master/apprentice |
  | 11 | Tournament |

- There is no level-up message. The fight-result popup copies `myInfo.basic_data.exp/level` from the `end_fight_notify` entry (`FightResultPanelMediator.lua:206-209`); when the level rose it sets `UserData.guide_data[tostring(level)] = true` and `FightManager.is_levelUp` (`:743-747`), and the main UI then plays the unlock animation (`MainUIPanelCtrl.lua:1083-1085`, `:1292-1350`). So the server puts the new `basic_data.level`/`exp` (exp within the new level) and `add_exp` into the fight result.
- Pushes: `data_change_notify` (811) copies every top-level key of the body into `UserData` and refreshes the head (`UserData.lua:976`); `push_user_data` (801) at login.

## Tasks
`push_task_data` (883) delivers the whole table: `UserData.task = msg.task; UserData.task.now = msg.now`, then `MainUIPanelCtrl.FreshDailyTask()` (`UserData.lua:415`).

```
{ now = ms, task = {
  daily_task = { task_state = {["<id>"] = n}, task_reward = {["<id>"] = 0|1} },   -- nil before level 5
  time_task  = { task_id, task_state, task_reward = 0|1, time_limit = ms },     -- limited task, optional
  task_reward = 0|1,                                                           -- weekly badge reward
  level_task = { task_id_list = {[id] = ...}, task_state = {[id] = n}, task_reward = {[id] = 0|1},
                 level_id = n, level_reward = {["<taskId>"] = 0|1} },
  season_daily_task     = { day_no, task_list = {[id] = {state, reward}} },
  season_challenge_task = { ranking_season, task_list = {[id] = {state, reward}} } } }
```
Readers: daily `DailyTaskMediator.lua:323-335, 417-445`; limited `:802-960`; level/growth `:1009-1135`; season `BattlePassMediator.lua:334-380`, `BattlePassDataProxy.lua:155, 229`.

`Task.json` (268 rows) `{ID, TaskType, IconType, Type, Target, Desc_desc, AfterTaskID, drop_item[], drop_count[], Badge, Jump, OpenLevel}`. `TaskType` is the statistic counted (server side only; no client Lua reads it), `Target` the goal.

| `Type` | IDs | Meaning |
|---|---|---|
| 0-3 | 1-36, 114-151 | Daily tasks, four reward tiers |
| 5 | 37 | Weekly: collect 130 badges (item 10013) |
| 6 | 38-63 | Growth chains linked by `AfterTaskID` (two chains start at 38 and 39) |
| 7 | 64-92 | Level rewards: ID = level + 62, `Target` = level (2-30) |
| 8 | 93-113 | Master/apprentice |
| 10-14 | 1001-1117 | Season tasks (`drop_count[1]` = BattlePass exp) |
| 15 | 1118 | Ad task (hidden unless ads are on) |

`Task_random.json` (not read by the client) has 6 daily slots, each a pool of ids plus `Spare_Task`, presumably how the server picked one task per slot; `OpenLevel` gates a task.

| Message (id) | Request | Response | Client |
|---|---|---|---|
| `get_task_reward` 884 | `{level, task_id}`: `level` = `Type` for daily/limited, 99 growth, 98 level reward | 885: only `ret_code` read | `DailyTaskMediator.lua:498, 947, 1075, 1413`; handler `:275` |
| `refresh_time_task` 892 | `{}` | 893: body ignored | `:243, 851, 962` |
| `get_server_time` 869 | `{}` | 870 `{time = ms}` | `MainUIPanelCtrl.lua:2862` |

- The claim popup is built from the config (`drop_item[i] -> drop_count[i]`, `:280-288`), so the server must grant exactly what `Task.json` lists and send `item_change_notify`. On success the client marks daily `task_reward[id] = 1` itself; growth and level rewards re-read `task.level_task`, so push `push_task_data` after them.
- Daily list buttons: claim when `task_reward[id] == 0` and `state >= Target`; go-to (`DailyTaskJump(cfg.Jump)`) when not reached.
- Level tab hidden when `task.level_task == nil` (`:104`); row claimed when `level_reward[tostring(level + 62)] == 1`. Red dot `level - count(level_reward) - 1` (`MainUIPanelCtrl.lua:2145-2157`). `InitDailyTask` (`:2099`) dereferences `level_task.level_reward` without a nil check once `daily_task` exists, and `InitLevelGrowupPanel` iterates `level_task.task_id_list`, so `level_task` must be complete or nil.
- Daily reset: no message. `MainUIPanelCtrl.AddTimeDaily` (`:2895-2911`) clears `UserData.day_data` and resets win boxes at local midnight; tasks need a fresh `push_task_data` from the server.

Daily win boxes: `get_fight_box_prize` 1111 `{type = 0 1v1 | 1 2v2 | 2 mid-fight | 3 tournament}` → 1112 `{type, drop_list = {["itemId"] = n}}` (`DailyTaskMediator.lua:701-720`, `MainUIPanelCtrl.lua:2476-2501`). `DailyBox.json` rows 0-3 (`Count` 1, `Award` = ItemBag 12001-12004); `initDailyWinBox` (`MainUIPanelCtrl.lua:1387`) overwrites `day_data.max_*` from it. ItemBag 12001 = 200 gold + 10 战币 + 10 符石.

## Achievements
- `get_achievement_prize` 822 `{type, Order, is_advert?}` → 823 `{cur_count?}` (type 25 only). Rewards come from the config; the client marks the claim locally (`DailyTaskMediator.lua:1506-1549, 1729-1760`).
- `get_stat_data` 809 → `{achieve_data, ranking_data, history_ranking_data, clan_data, fight_record_list}`; replaces `UserData.common_data.achieve_data` (`:1554-1562`).
- `achieve_data = {["<type>"] = {cur_count = n, ["<Target>"] = true}}` (type 25 keys by `Order`). Claimable when `cur_count >= Target` and the key is nil. `Achievement.json`: 81 rows `{ID, Type 1-26, Target, Order, Desc, drop_item[], drop_count[]}`.

## Reward popup, mail, items
- Popup: `TreasureFacade` "Create" `{obj, itemList = {["itemId"] = count}, NotStopBlurUI, source?}` (`TreasureMediator.lua:32-75`); ids must exist in `Item.json`.
- Mail: `push_mail_data` 831 `{mail_list = {[id] = mail}, keep_time}`; mail `{id, title = {zh_cn, en, zh_tw}, content, attachment = {["itemId"] = n}, add_time, used, type, uid}` (`MailPanelMediator.lua:127-170`). `new_email_notify` 825 (one mail), `get_email_attachment` 826 `{id}` → 827 `{drop_list}`, `clear_email` 867 `{mail_id}` → 868.
- `show_tips` 9999 `{msg, time}` toast; `red_point_notify` 2331 `{show_type}`.
- Items: 10001 gold, 10002 gems, 10003 exp, 10008 信仰, 10009 法尘, 10011 国王皇冠, 10013 badge, 10014 国王礼券, 10016 战币, 10020 符石, 10025 skin fragment.

## Season tasks and BattlePass
| Message (id) | Request | Response |
|---|---|---|
| `get_season_pass_info` 2354 | `{}` | 2355 `{info = {season_id, season_exp, reward, pay_reward, pay_check}, max_arena_level}` |
| `get_season_challenge_reward` 2350 | `{task_id}` | 2351 `{task_id, now_exp}` |
| `get_season_daily_reward` 2352 | `{task_id}` | 2353 `{task_id, now_exp}` |
| `get_season_pass_reward` 2356 | `{type = 1|2, id = level}` | 2357 `{type, id, reward_item[], reward_num[]}` |
| `push_season_pass` 2358 | — | `{info, max_arena_level}` |
