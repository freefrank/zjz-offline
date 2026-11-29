-- 规则机器人调好的参数（tools/train/tune.py --apply 生成，按难度档覆盖 Bot.PARAMS）
--[[json
{"3": {"counterGain": 2.7638, "earlyCheap": 1.2038, "earlyRound": 3, "heroMul": 2.2099, "heroProd": 1042, "heroSaveRatio": 1.4601, "holdTime": 67, "lateMagic": 1.0869, "lateRound": 8, "lateTank": 1.0947, "reserve": 11, "tacticCycle": 592, "tacticMinCount": 3, "upgradeCrowd": 0.1996, "upgradeMinCount": 4, "zhushouAt": 0.4083}}
]]
return {
    [3] = { counterGain = 2.7638, earlyCheap = 1.2038, earlyRound = 3, heroMul = 2.2099, heroProd = 1042, heroSaveRatio = 1.4601, holdTime = 67, lateMagic = 1.0869, lateRound = 8, lateTank = 1.0947, reserve = 11, tacticCycle = 592, tacticMinCount = 3, upgradeCrowd = 0.1996, upgradeMinCount = 4, zhushouAt = 0.4083 }
}
