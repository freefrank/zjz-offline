using System.Collections.Generic;

namespace BattleManager;

public class SkillConfig : DataBaseConfig<SkillConfig>
{
	private Dictionary<int, DataSkill> _data;

	// RVA 0x1130C98
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataSkill>>(Config.PATH.SKILL_CONFIG);
	}

	// RVA 0x1130D1C
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataSkill>>(Config.PATH.SKILL_CONFIG);
	}

	// RVA 0x1130DA0
	public Dictionary<int, DataSkill> GetAllData()
	{
		// PORT-CHECK: original = BinaryFormatter serialize/deserialize round trip of _data (deep copy); Utils.DeepCopy is the skeleton helper for it (its body is still `throw null` in the skeleton)
		return Utils.DeepCopy(_data);
	}

	// RVA 0x11296BC
	public DataSkill GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x1130DF0
	public SkillConfig()
	{
		_data = new Dictionary<int, DataSkill>();
		Init();
	}
}
