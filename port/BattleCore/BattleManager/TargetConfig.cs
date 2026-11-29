using System.Collections.Generic;

namespace BattleManager;

public class TargetConfig : DataBaseConfig<TargetConfig>
{
	private Dictionary<int, DataTarget> _data;

	// RVA 0x1138B4C
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataTarget>>(Config.PATH.TARGET_CONFIG);
	}

	// RVA 0x1138BD0
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0x1138C54
	public Dictionary<int, DataTarget> GetAllData()
	{
		throw null;
	}

	// RVA 0x11298BC
	public DataTarget GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x1138CA4
	public TargetConfig()
	{
		throw null;
	}
}
