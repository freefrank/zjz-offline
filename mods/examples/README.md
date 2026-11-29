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
- 合并规则（RFC 7386）：对象逐字段合并，数组整体替换，写 `null` 删除字段或整条记录。
- 加新记录：写一个新 ID，用 `"$extends": "<已有ID>"` 复制已有记录再改字段（见 `new_unit.json`：复制步兵做出 777 血的新单位，再复制兵营让它出这个新单位）。新单位沿用原记录的模型和图标。不写 `$extends` 就得给出完整记录。
- 新加的兵营不会自动出现在卡组里，要另外改卡池或机器人的兵种表。
- 多个模组按文件名顺序叠加。
- 用了模组的对局，战斗记录里会记下模组 hash。模组不同时看录像会提示，结果可能和原局对不上。
