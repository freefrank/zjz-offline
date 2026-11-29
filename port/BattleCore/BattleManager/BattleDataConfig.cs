using System.Collections.Generic;

namespace BattleManager;

public class BattleDataConfig : DataBaseConfig<BattleDataConfig>
{
	private Dictionary<int, DataBattle> _data;

	// RVA 0xD2CCDC
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataBattle>>(Config.PATH.BATTLE_CONFIG);
	}

	// RVA 0xD2CD60
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataBattle>>(Config.PATH.BATTLE_CONFIG);
	}

	// RVA 0xD2CDE4
	public Dictionary<int, DataBattle> GetAllData()
	{
		// PORT-CHECK: original round-trips _data through BinaryFormatter (Utils.DeepCopy); relies on Utils.DeepCopy being implemented
		return Utils.DeepCopy(_data);
	}

	// RVA 0xD2CE34
	public DataBattle GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xD2CF34
	public BattleDataConfig()
	{
		_data = new Dictionary<int, DataBattle>();
		Init();
	}
}
