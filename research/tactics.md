# 战就战 community tactics research

Collected 2026-11-29. Sources are thin: almost all usable content is a handful of TapTap forum posts (app 44764, not 36716) from 2017-2024. Tieba, NGA, Zhihu and bilibili were searched but yielded nothing usable (bilibili returned a captcha page; no Tieba/NGA/Zhihu hits).

Labels: **[SRC]** = stated by the source (paraphrased; some via search-engine summaries of the page, noted). **[INF]** = my inference. All posts are single-author opinion; versions vary 2017-2024.

Fit caveats:
- Sources talk about rounds, 开局兵 (opening unit), 冲/屯, 战神 lane, 符文页, 法术, heroes. None uses "兵营" wording; mapping to our barracks model is [INF].
- Ignored as other games / not matching: 3dmgame guide 32281 (小精灵/生产力/守营), TapTap moments 435041984617382284, 287978574722370589, 437190168894508092, 15201810419551517, 481550058995581443, 682345474740455514 (card/RPG/SLG games). Challenge-mode (PvE) posts 15205363657736367, 15205742600521236 are PvE only.

## 1. Core mechanics that matter for decisions

- Opening decides much of the match; goal is first blood (一血) so you reach a level-2 hero first. [SRC] https://www.taptap.cn/moment/15229318179326492 ; https://www.taptap.cn/moment/15203700351961756 (gold matters most early; first to L2 hero often wins)
- Do not spend all opening gold at once: cheap unit first to scout, then pick a counter. [SRC via summary] https://www.taptap.cn/app/44764/strategy/entity/38334696
- Stages: rounds 1-10 early, 10-20 mid, 20+ late. [SRC via summary] same entity page.
- Late game: front rows die fast, fights become mid/back-row ranged trades; mid-row units that tank and deal damage are most valuable. [SRC] https://www.taptap.cn/moment/15223065168317057
- Lane control (控线) repeatedly stressed. [SRC via search summary] TapTap reviews.
- Early-strong openers (大鱼人, 电棍, 傀儡) are weak late and need a late pivot; early-weak ones (飞机, 重机枪, 咆哮) can be useful later. Do not overbuild early units. [SRC] https://www.taptap.cn/moment/15229318179326492
- 冲/屯: only rune evidence. 战争技巧 rune lengthens 冲 or 屯 by 0.6 s. 屯兵流 and 枯骨留尾 are the playstyle of spell heroes (冰女, 火女). 强突流 (剑圣, 女海盗, 熊猫) garrisons at the enemy gate and risks 留尾反屯. [SRC] https://www.taptap.cn/moment/15203700351961756. No numeric rule on when to switch.
- Economy-related runes [SRC, same URL]: 金币源泉 +5 gold per round; 财神的馈赠 +30 gold if no gold gained for over 5 rounds; 突破掠夺 ~10% double breakthrough reward; 反转之机 12.5% chance of breakthrough bounty when breached; 赏金猎人 25% kill-gold from 战神 kills; 法力研究 spell buy/upgrade cost -20. [INF] breakthroughs (突破) pay gold, and the 战神 kills units that reach it.
- 战神 lane: 战斗冲击 and 守护者 runes do not apply on the 战神 lane. [SRC] same URL.
- Types [SRC via search summary of https://www.9game.cn/zhanjiuzhan/1810880.html and https://www.taptap.cn/moment/15225740572231479]: 5 attack types (普通, 穿刺, 魔法, 攻城, 混乱) and 5 armor types (轻甲, 中甲, 重甲, 城甲, 英雄). The multiplier table in the post is an image and was not readable. An older site snippet (pc6/hackhome, unverified) gives 130% for 魔法 vs 重甲, 普通 vs 中甲, 穿刺 vs 轻甲, 攻城 vs 城甲; an unverified page possibly about another game said 魔法 vs 城甲 70%. [INF] Likely WC3-like table; use our own game data as authority.
- 穿刺 struggles against 重甲 and 城甲 (author statement, PvE post). https://www.taptap.cn/moment/15205363657736367
- 骑兵 is 中甲 (1000+ HP, 格挡). 大神牧 has 英雄甲, only non-hero unit with it. [SRC via search summary] 9game URL above.
- Armor runes: 8% damage reduction each (level-5 value; game then opened to level 4). 生命复苏 +3 HP/s all units. [SRC] rune guide.
- Heroes: 小黑 (暗黑游侠) is a cheap gold-buyable early hero; early meta heroes 小黑, 恶魔, 小Y. [SRC] entity page + rune guide. Ranking (some version): 敛魂 strongest; 血魔 next but countered by 绿魔 and 梦魇; 双子 countered by 敛魂; 曙光 countered by 血魔; 圣骑士 only hero with damage+control+heal+aura. [SRC via summary] entity page 38334696.

## 2. Opening build orders

No round-by-round order exists in any source. Best material is the opening taxonomy at https://www.taptap.cn/moment/15229318179326492 (all [SRC], paraphrased; "tier-1" = a 一阶 unit):

Class 1: 近战普攻 + 重甲/城甲 rune
- 熊 + tier-1: balanced. Weak to 生化人; weak to 大鱼人 unless tier-1 is 城甲.
- 傀儡 + tier-1: build one 傀儡 first, then stockpile and push. Good vs most heavy openers; weak to 虚空幽灵(电棍), sometimes 大鱼人; vs 飞机 switch to heavy/medium armor in round 2.
- 重机枪 + 霍乱: stable; weak to 电棍 (add back-row 穿刺 or 魔法 cube units) and 生化人 (add small 霍乱); pairs with hero 小Y.
- 大发条 + 小发条 + tier-2: very tanky; counters 生化人 and 羊族长老; weak to 飞机, 大鱼人, sometimes 电棍.

Class 2: 近战普攻 + 重甲/中甲
- 大鱼人 + tier-1: counters high-front openers; weak to scattered cheap units (use 闪电链); weak late.
- 骑兵 + tier-1: high damage, tanky; weak to 大鱼人 (stun) and 电棍.
- 嗜血恶魔 alone, add tier-1 in round 2; works with 霍乱; weak to 大鱼人, 电棍.
- 尖牙咆哮 + tier-1: burst, must survive to snowball.
- 羊族首领 + tier-1: good vs scattered units, low damage.
- 飞龙/变色龙: niche. 三猴: not recommended.

Class 3: 近战普攻 + 重甲/轻甲
- 电棍 + tier-1: counters many openers; weak to 大鱼人; use 城甲 tier-1 to dodge 生化人.
- 猫女: fallback only.

Class 4: 近战魔法 + 中甲/城甲
- 生化人 + tier-3 城甲 (山岭巨人, 冰乌龟, or 傀儡): counters many heavy and light openers; weak to 大鱼人 and 傀儡.
- 霍乱 + 火焰核心 or 痛苦少女: niche.
- 虾皇: strong into scattered units, weak to 飞机, 大鱼人, 傀儡.

Class 5: 远程攻城 + 重甲/城甲
- 飞机 + tier-1 (ideally 城甲): counters all heavy-armor openers; stockpile two to take first blood; weak to 生化人 if tier-1 not 城甲; add scatter vs 大鱼人, big units vs 电棍; use the hammer to transfer damage.
- 狼骑: nerfed, not recommended.

Alternative tiering [SRC via summary] https://www.taptap.cn/app/44764/strategy/entity/38334696: tier 1 虚空幽灵, 鱼人暴徒, 牛头人酋长, 大地狱火; tier 2 飞机, 伐木机, 灵猫, 霜冻幽灵; tier 3 轻机枪. 牛头 also called the strongest opener in a 2017-era human/orc post (https://www.taptap.cn/moment/15203179557817660).

[INF] rough triangle: 大鱼人 beats 傀儡/heavy fronts; 电棍 beats many heavy openers but loses to 大鱼人; 生化人 beats heavy/light but loses to 大鱼人 and 傀儡; 飞机 beats heavy openers but loses to 生化人 and scatter. Cheap scatter units (散肉) are the general answer to single-target punishers.

## 3. Unit combos per race (names as in sources)

人族 [SRC] https://www.taptap.cn/moment/15203179557817660 and https://www.9game.cn/zhanjiuzhan/1810880.html (latter via summary)
- 步兵: scatter front, short range; counters 小鹿, 火枪; countered by area damage (破法, 电鸟, 毁灭), 影魔, 大地狱火, 恶魔猎手, 大长老; not for early game without 队长.
- 破法: crit, area, true damage; second-to-last row guarded by scatter; fears 牛头, 科多.
- 骑兵: early probe; 吸血 branch vs low-damage openers, do not evolve vs 牛头.
- 牧师/大牧师/神牧: strong late support; 大牧师 gives magic attack, armor, cooldown aura.
- 火枪手: stun + true damage chance; counters 牛头-like half-tanks, countered by scatter.
- 冰女: near-zero damage, strong slow/stockpile; counters 暴徒 and 牛头 with enough damage behind.
- 女巫: slow/stun support. 狮鹫: 凤凰 branch high damage but fragile (fears 蜘蛛, 老鹰); 老鹰 branch controls air units.
- 凤凰: top single-target damage, countered by 屠夫, 大鱼人, 小小, especially 地狱火.
- 山丘 (hero armor, slow/stun) counters 暴徒 and 海牛头; 天神 is its L2.
- 中甲骑兵: reliable opener, weak to PA, 狂兽人, 灰熊, 拍拍熊; pair with 小鱼人. 船长: heavy tank, poor value.

兽族 [SRC] same posts
- 牛头: strongest opener, last row, scatter in front, support behind (牧师, 萨满, 娜迦法师); countered by 小鹿, 火枪, 娜迦法师冰盾, 霜冻幽灵. 灵魂牛 branch shares damage.
- 科多: green/red stack attack buffs; counter it with units over 1500 max HP (it swallows <=1500 HP).
- 萨满: attack-speed buff, group healing at L2, pairs with 牛头. 狼骑 usually evolves into 复活狼. 巨魔射手: all-round second slot. 双足飞龙: 灵魂龙 better; 毒龙 beats heavy tanks but dies to 蜘蛛 and 龙鹰.

暗夜 [SRC] https://www.taptap.cn/moment/15223065168317057
- 山岭巨人: key front, counters melee damage, weak to ranged and armor reduction. 幽鬼: late armor-reduction aura with DoT. 双头龙 countered by 龙鹰.

亡灵 [SRC] same post
- 死灵法师: only unit that generates unlimited meat; two of them (大死灵法 and 绞肉车). 红色憎恶 splits on death. 骷髅将军 aura +80 max HP helps dodge 蛮荒猛兽 swallow. 毁灭灾星 counters summon builds.

海洋/娜迦 [SRC] same post
- 龙龟 (龙甲龟) reflects ranged damage, good vs 骨弓. 潮汐女妖 strong support. 飞龙/飞蛇 counter big meat. 三头蛇 steady AoE.

冥界/燃烧军团 [SRC] same post
- 护甲地狱火: 600 gold front, one of few that counters 山岭. 恐惧之王 vampiric aura fixes 鱼人暴徒 sustain. 冥界黑龙 strong high-cost comeback. 痛苦少女 needs a strong front such as 流浪剑客.

机械 [SRC] same post
- Strength is mid row: 蒸汽机车, 生化战士, 机械飞龙, 机枪兵. Late meat named in rune guide: 大雪人, 山岭巨人, 紫色地狱火, 红胖子; mid row 机械飞龙, 大坦克, 科多兽.

Cross-race (rune guide, [SRC]): late damage is 魔法 or 穿刺, so use those attack runes and 中甲/城甲 defense runes; 枯骨 留尾 and 屯兵 are standard.

部落, 山海, 异形: no tactical content found (only a mention of new 霜火部落 unit 独眼侍从, 585 gold, AoE stun every 4th hit, entity page 38334696).

## 4. Counters

See sections 2-3. Condensed [SRC]: 大鱼人 < scatter/闪电链; 电棍 loses to 大鱼人; 生化人 loses to 大鱼人, 傀儡; 飞机 loses to 生化人, scatter; 步兵 loses to 破法/电鸟/毁灭/影魔; 牛头 loses to 小鹿, 火枪, 娜迦法师冰盾, 霜冻幽灵; 山岭 loses to ranged, armor reduction, 地狱火; 凤凰 loses to 屠夫, 大鱼人, 小小, 地狱火; 双头龙 loses to 龙鹰; 毒龙 loses to 蜘蛛, 龙鹰. Heroes: 敛魂 > most; 血魔 loses to 绿魔, 梦魇; 双子 loses to 敛魂; 曙光 loses to 血魔.

## 5. War gods and rune pages

- No war god ranking found. Only: new accounts should not buy war gods, upgrade them last. [SRC] https://www.taptap.cn/review/40619031
- Rune system [SRC] https://www.taptap.cn/moment/15203700351961756: 6 hero runes (CD reduction, attack, damage reduction, attack speed, skill lifesteal, crit), 18 unit runes, 9 essence runes (缓速陷阱, 致命打击, 战斗冲击, 法术旋涡, 守护者, 死亡游戏, 赏金猎人, 反转之机, 财神的馈赠). Two free rune pages, one mid-game swap. Author's four pages (actual picks were images, unreadable):
  1. Early all-round (for 小黑, 恶魔, 小Y): gold priority.
  2. Late all-round: 穿刺 + 魔法 attack, 中甲 + 城甲 (or 重甲 + 城甲), longer 冲/屯, faster troop pickup.
  3. 强突流 (剑圣, 女海盗, 熊猫): extreme speed/damage/toughness.
  4. Spell heroes (冰女, 火女): own-half defense, 屯兵 and 枯骨留尾.
- Review [SRC] https://www.taptap.cn/review/40619031: prioritize 重甲/城甲 armor runes; full max ~105,600 rune stones; in rune league 骷髅弓箭手 opener works vs weak players but loses to group-damage heroes.

## 6. Ladder / meta notes

- Thin. 2017 community polls asked whether 人海流 is too strong and which unit is most imbalanced; answers not read: https://www.taptap.cn/moment/15219899592871671 , https://www.taptap.cn/moment/15220813938557025 .
- Stuck rank is described as a build problem rather than execution. [SRC via summary]
- Pro commentary (人皇SKY, 2017 战神争霸赛) exists but unread: https://www.taptap.cn/moment/45827436570479630 , https://www.taptap.cn/moment/15211628702205428 .

## Reliability and gaps

- Moderately reliable: opening taxonomy (one author, consistent), rune effect list (level-5 values, ~2018), race unit notes (2017).
- Missing: round-by-round build orders, upgrade-vs-build thresholds, charge/garrison timing, attack-vs-armor multiplier table (image), war god ranking, 2v2 tips, top-player ladder behaviour, 部落/山海/异形 races.
- Follow-up: view the image tables in TapTap posts 15225740572231479 and 15229318179326492 directly (needs image viewing).