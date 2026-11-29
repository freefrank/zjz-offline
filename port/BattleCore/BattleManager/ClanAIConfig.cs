using System.Collections.Generic;

namespace BattleManager;

public class ClanAIConfig : DataBaseConfig<ClanAIConfig>
{
	private Dictionary<int, DataClanAI> _data;

	// RVA 0xD4725C
	protected override void Init()
	{
		throw null;
	}

	// RVA 0xD472E0
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0xD47364
	public Dictionary<int, DataClanAI> GetAllData()
	{
		throw null;
	}

	// RVA 0xD473B4
	public DataClanAI GetData(int id)
	{
		throw null;
	}

	// RVA 0xD474B4
	public DataClanAI GetConfigByRound(int type, int round)
	{
		throw null;
	}

	// RVA 0xD47664
	public ClanAIConfig()
	{
		throw null;
	}
}
