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
		throw null;
	}

	// RVA 0x1130DA0
	public Dictionary<int, DataSkill> GetAllData()
	{
		throw null;
	}

	// RVA 0x11296BC
	public DataSkill GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x1130DF0
	public SkillConfig()
	{
		throw null;
	}
}
