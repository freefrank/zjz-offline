using System.Collections.Generic;

namespace BattleManager;

public class STConfig : DataBaseConfig<STConfig>
{
	private Dictionary<int, STData> _data;

	// RVA 0x11280B8
	protected override void Init()
	{
		throw null;
	}

	// RVA 0x1128140
	public Dictionary<int, STData> GetAllData()
	{
		throw null;
	}

	// RVA 0x11280BC
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0x1128190
	public STData GetData(int level)
	{
		throw null;
	}

	// RVA 0x11282A4
	public STConfig()
	{
		throw null;
	}
}
