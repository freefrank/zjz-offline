# 模组示例

把 `.json` 放到设备的 `/sdcard/Android/data/com.dygame.fight/files/mods/`，重启游戏生效；删掉文件再重启恢复原版。

```json
{
  "name": "显示名",
  "patches": {
    "<配置文件名>": { "<记录 ID>": { "<字段>": <新值> } }
  }
}
```

- 配置文件名：`Unit.json`、`Building.json`、`SkillCfg.json`、`BuffCfg.json`、`ProjectileCfg.json`、`TargetCfg.json`、`TriggerConditionCfg.json`、`BattleConfig.json`、`RuneConfig.json`、`MagicCfg.json`、`EffectConfig.json`、`WarBoss.json`、`AIstrategy.json`、`const_def.json`、`Title.json`。
- 合并规则（RFC 7386）：对象逐字段合并，数组整体替换，写 `null` 删除字段或整条记录，新 ID 直接加一条新记录。
- 多个模组按文件名顺序叠加。
- 用了模组的对局，战斗记录里会记下模组 hash。模组不同时看录像会提示，结果可能和原局对不上。
