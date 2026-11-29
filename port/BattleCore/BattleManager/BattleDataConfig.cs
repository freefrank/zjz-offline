using System.Collections.Generic;

namespace BattleManager;

public class BattleDataConfig : DataBaseConfig<BattleDataConfig>
{
	private Dictionary<int, DataBattle> _data;

	// RVA 0xD2CCDC
	protected override void Init()
	{
		throw null;
	}

	// RVA 0xD2CD60
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0xD2CDE4
	public Dictionary<int, DataBattle> GetAllData()
	{
		throw null;
	}

	// RVA 0xD2CE34
	public DataBattle GetData(int id)
	{
		throw null;
	}

	// RVA 0xD2CF34
	public BattleDataConfig()
	{
		throw null;
	}
}
