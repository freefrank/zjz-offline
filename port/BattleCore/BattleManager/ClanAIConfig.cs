using System.Collections.Generic;

namespace BattleManager;

public class ClanAIConfig : DataBaseConfig<ClanAIConfig>
{
	private Dictionary<int, DataClanAI> _data;

	// RVA 0xD4725C
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataClanAI>>(Config.PATH.CLANAI_CONFIG);
	}

	// RVA 0xD472E0
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataClanAI>>(Config.PATH.CLANAI_CONFIG);
	}

	// RVA 0xD47364
	public Dictionary<int, DataClanAI> GetAllData()
	{
		// PORT-CHECK: original round-trips _data through BinaryFormatter (Utils.DeepCopy); relies on Utils.DeepCopy being implemented
		return Utils.DeepCopy(_data);
	}

	// RVA 0xD473B4
	public DataClanAI GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xD474B4
	public DataClanAI GetConfigByRound(int type, int round)
	{
		foreach (KeyValuePair<int, DataClanAI> kv in _data)
		{
			if (kv.Value.Group != type)
			{
				continue;
			}
			if (kv.Value.Round != round)
			{
				continue;
			}
			return kv.Value;
		}
		return null;
	}

	// RVA 0xD47664
	public ClanAIConfig()
	{
		_data = new Dictionary<int, DataClanAI>();
		Init();
	}
}
