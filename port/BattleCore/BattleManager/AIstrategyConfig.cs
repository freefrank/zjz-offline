using System.Collections.Generic;

namespace BattleManager;

public class AIstrategyConfig : DataBaseConfig<AIstrategyConfig>
{
	private Dictionary<int, DataAIstrategy> _data;

	// RVA 0x238CFE4
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataAIstrategy>>(Config.PATH.AIstrategy_CONFIG);
	}

	// RVA 0x238D068
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0x238D0EC
	public Dictionary<int, DataAIstrategy> GetAllData()
	{
		throw null;
	}

	// RVA 0x238C304
	public DataAIstrategy GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x238D13C
	public List<int> GetDataByLevel(int level)
	{
		throw null;
	}

	// RVA 0x238D3D0
	public AIstrategyConfig()
	{
		throw null;
	}
}
