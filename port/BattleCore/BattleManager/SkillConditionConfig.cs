using System.Collections.Generic;

namespace BattleManager;

public class SkillConditionConfig : DataBaseConfig<SkillConditionConfig>
{
	private Dictionary<int, DataSkillCondition> _data;

	// RVA 0x1130AC8
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataSkillCondition>>(Config.PATH.SKILL_CONDITION_CONFIG);
	}

	// RVA 0x1130B4C
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataSkillCondition>>(Config.PATH.SKILL_CONDITION_CONFIG);
	}

	// RVA 0x1130BD0
	public Dictionary<int, DataSkillCondition> GetAllData()
	{
		// PORT-CHECK: original round-trips _data through BinaryFormatter (Utils.DeepCopy); relies on Utils.DeepCopy being implemented
		return Utils.DeepCopy(_data);
	}

	// RVA 0x11297BC
	public DataSkillCondition GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x1130C20
	public SkillConditionConfig()
	{
		_data = new Dictionary<int, DataSkillCondition>();
		Init();
	}
}
