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
		_data = GetConfig<Dictionary<int, DataAIstrategy>>(Config.PATH.AIstrategy_CONFIG);
	}

	// RVA 0x238D0EC
	public Dictionary<int, DataAIstrategy> GetAllData()
	{
		// PORT-CHECK: original round-trips _data through BinaryFormatter (Utils.DeepCopy); relies on Utils.DeepCopy being implemented
		return Utils.DeepCopy(_data);
	}

	// RVA 0x238C304
	public DataAIstrategy GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x238D13C
	public List<int> GetDataByLevel(int level)
	{
		List<int> result = new List<int>();
		foreach (KeyValuePair<int, DataAIstrategy> kv in _data)
		{
			if (kv.Value.Difficulty == level)
			{
				result.Add(kv.Key);
			}
		}
		return result;
	}

	// RVA 0x238D3D0
	public AIstrategyConfig()
	{
		_data = new Dictionary<int, DataAIstrategy>();
		Init();
	}
}
