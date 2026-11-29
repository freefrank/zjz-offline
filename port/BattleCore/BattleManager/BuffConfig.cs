using System.Collections.Generic;

namespace BattleManager;

public class BuffConfig : DataBaseConfig<BuffConfig>
{
	private Dictionary<int, DataBuff> _data;

	// RVA 0xD39C88
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataBuff>>(Config.PATH.BUFF_CONFIG);
	}

	// RVA 0xD39D0C
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0xD39D90
	public Dictionary<int, DataBuff> GetAllData()
	{
		throw null;
	}

	// RVA 0xD34190
	public DataBuff GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xD39DE0
	public BuffConfig()
	{
		throw null;
	}
}
