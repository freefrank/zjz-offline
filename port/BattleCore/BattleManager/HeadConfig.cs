using System.Collections.Generic;

namespace BattleManager;

public class HeadConfig : DataBaseConfig<HeadConfig>
{
	private Dictionary<int, HeadConfig> _data;

	// RVA 0x10F68E8
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, HeadConfig>>(Config.PATH.Head_CONFIG);
	}

	// RVA 0x10F696C
	public HeadConfig GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x10F6A64
	public HeadConfig()
	{
		_data = new Dictionary<int, HeadConfig>();
	}
}
