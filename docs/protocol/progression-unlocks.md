# Heroes, unlocks, shops, lottery

Paths are relative to `device_baseline/luaframework/lua/` (`L/`). Shapes are inferred from the client; no server capture exists. Most unlock and buy handlers do not subtract currency on the client: the server sends `item_change_notify` (802) with absolute counts.

## Ownership
- Units, heroes and skins: `UserData.train_data.building_list` (`{["611110"] = true}`); spells: `train_data.skill_list`; war gods: `train_data.king_list`; equipped skin: `train_data.skin_list[baseId] = skinId`.
- `SoldierMediator.setOneCard` (`DYGame/SoldierFacade/Mediator/SoldierMediator.lua:~895`): not owned shows a price; `IfUnlock == 0` shows 敬请期待 (13 buildings). In battle an unowned card can still be dealt as a free/trial card (`UnitPanelMediator.lua:1483`).

## Heroes
A hero is a building with `IfHero = 1` (hand: 7 soldiers + 3 heroes; heroes only in slots 24/25). War gods are separate (WarBoss.json).

| Kind | Examples | Obtained |
|---|---|---|
| Race hero (`IfBaseBuild = 1`, `TavernHero = 0`) | 611810 矮人王 (free), 612810 (Lv2, 1800 gold / 180 战币), 613810 (Lv5), 614810 (Lv7), 615810 (Lv9), 616810/617810 (Lv11/13), 618810/691810 (Lv12) | Same as soldiers (`CostLv`, `CostGold`, `CostZB`) |
| Tavern hero (`TavernHero = 1`) | 619110 极地剑士 … 651210 敛魂者 (26 in `Pub.json`) | Pub, mostly for 国王皇冠 |
| Hero skin | 629110, 622810 … (`CostDia` 480-3000) | Skin shop |

Pub (`DYGame/SoldierFacade/Mediator/PubMediator.lua`): `Pub.json` row `{SceneID, ID, GetType1, consume_item, consume_count}`; `GetType1` 1 crowns (10011, via the lottery exchange), 2 gems, 3 战币, 4 gold, 5 top-up only. `buy_pub_hero` 1619 `{buy_id = SceneID}` → 1620 (`ret_code` only); the client sets `building_list` itself (`:101`). Ad trial `get_hero_card` 2372.

## Lottery 国王宝藏 (`DYGame/MarketFacade/Mediator/LuckyMediator.lua`)
| Message (id) | Request | Response |
|---|---|---|
| `get_lottery_data` 1611 | `{}` | 1612 `{week_time, week_reward, time_open_item = {exchangeID = 1}}` (MarketDataProxy:570-628) |
| `draw_lottery_reward` 1613 | `{draw_type = 1|2, is_advert?}`; client-side cost 30 gems / 135 for five (`:317-318`) | 1614 `{item_list = {{itemId, count}, ...}}`; one entry = single draw, five = 5-draw (`:1075-1085`) |
| `get_lottery_reawrd` 1615 | `{}` | 1616 `{drop_list = {id = n}}` (weekly progress box) |
| `buy_lottery_item` 1617 | `{buy_type = exchange.json ID}` | 1618 `{item_list = {id = n}}`; BuildingCfg keys become owned (`:1465`) |

Configs: `luck.json` (37 rows `{DropType, Num, Weight, Level 1-4}`; jackpot = 1 国王皇冠, weight 1, level 4; the rest 战币, gold, 法尘, spell cards, 符石, 信仰); `LuckyWeight.json` (7 rows `{Level, Count, CountLevel, Weight}`, apparently pity by draw count; unverified, the roll was server-side); `kingbox.json` (weekly boxes at 5/15/35/65/100 draws → ItemBag 20010-20014); `exchange.json` (72 rows `{Item, Exchange = 10011, NeedNum, BuyNum, Level}`, e.g. 619110 for 30 crowns, 619210 for 5).

## Units and spells
- `CostLv` (account level) per race, base soldiers: race 1 → 0 (7 free soldiers), 2 → 2, 3 → 5, 4 → 7, 5 → 9, 6 → 11, 7 → 13, 8/11/12 → 12; 999 = not for sale. Races below 8 need the previous race; race 8 needs level 12; race 11 needs race 8 complete (`SoldierMediator.lua:745-780`). Prices `CostGold`, `CostZB`, `CostDia`, `Discount` (orc soldiers 360 gold / 36 战币).
- No per-unit card levels.

| Message (id) | Request | Response |
|---|---|---|
| `get_building_price` 879 | `{}` (MainUIPanelCtrl:768) | 880 `{price_list = {buildID = {gold, zb, dia, discount}}, activity_building}`; without it the UI uses config prices |
| `open_new_building` 1201 | `{type, building_id}`; type 1 gold, 2 战币 (gem top-up for the shortfall), 3 战币 (skin flow), 4 skin fragments, 7 ad | 1202 `{building_id}`; client sets `building_list` and shows the unlock UI (`MainUIPanelCtrl.lua:~314`) |
| `open_unit_building` 1209 | `{unit_ID = race index, type = 1 战币 | 2 gems}` | 1210 `{building_list = {ids}}` (SoldierDataProxy:117) |
| `change_skin` 871 | `{building_id}` | 872 `{building_id}` |
| `free_building` 877 | `{}` at login | `free_buiding_res` 878 `{building_id = {ids}}` |

Spells (`MagicCfg`, 33 rows): `consume_item = [fragmentId, 10001]`, `consume_count = [60, gold]` (701011: fragment 10101 ×60 + 100 gold). `compose_new_skill` 1301 `{skill_id}` → 1302; `buy_skill_fragment` 1511 `{fragment_id}`; `buy_skill_card` 1507 `{card_id}` → 1508 `{item_id?}`; `convert_skill_fragment` 1509 `{fragment_id, count}`; `get_skill_shop_data` 1609 → 1610 `{skill_shop_time, skill_shop_id}` (`shop_refresh.json`, `Shop_Spell.json` priced in 法尘).

War gods (WarBoss.json, 242 rows): `GodType` 1 unlocked by default (1000 gold), 2-4 cost 18888 gold / 1888 gems / 2888 gems. `open_new_king` 1501 `{king_id}`, `upgrade_king` 1503 `{king_id}` → `{is_double?}` (double = +2 levels), `use_king` 1505.

## Shop and chests
- `get_shop_data` 1601 → `get_shop_date_res` 1602 `{now_time, is_open_bag, recommend_list = {ID = {ItemID, DropType, Num, consume_item, consume_count, DescID}}, recharge_task, buy_info = {shopID = times}, left_day7/8/9, skin_shop, is_open}` (MarketDataProxy:97-200); template `NewShop.json` (66 rows).
- Chests `buy_bag_shop` 1603 `{type = 1|2|3}` (木质/神奇/皇家, 480/1280/2480 战币; ItemBag 13001-13003) → 1604 `{drop_list, add_exp, add_gold}`; any BuildingCfg key in `drop_list` becomes owned. They drop gold, 法尘, 信仰, 国王礼券, spell fragments and unit/spell trial cards, no buildings.
- Wandering vendor `buy_businessman` 1605 `{buy_id, buy_count}` (`Shop_StreetVendor.json`) → 1606 `{drop_list}`.
- Real-money gems (`ShopDiamonds.json`) are not reachable offline.

## Battle rewards
- The fight result reads only `add_gold`, `add_exp`, `cur_box_count` from `end_fight_notify` (`FightResultPanelMediator.lua:215-411`); no unit drops at battle end.
- Rank tiers (`HighLadder.json`, 21 rows) carry `Drop1v1` (ItemBag 18001-18041), `FreeChest 12001`, `GoldReward 200`. Career levels (`CareerConfig.json`) drop gold and unit trial cards.
