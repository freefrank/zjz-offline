using System.Collections.Generic;

namespace BattleManager;

public class ConstConfig : DataBaseConfig<ConstConfig>
{
	private Dictionary<string, DataConst> _data;

	// RVA 0x10ED0C0
	protected override void Init()
	{
		throw null;
	}

	// RVA 0x10ED144
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0x10ED1C8
	public Dictionary<string, DataConst> GetAllData()
	{
		throw null;
	}

	// RVA 0x10ED218
	public DataConst GetData(string sKey)
	{
		throw null;
	}

	// RVA 0x10ED320
	public ConstConfig()
	{
		throw null;
	}
}
