using System.Collections.Generic;

namespace BattleManager;

public class WarBossConfig : DataBaseConfig<WarBossConfig>
{
	private Dictionary<int, DataWarBoss> _data;

	public Dictionary<int, DataWarBoss> AllData
	{
		// RVA 0xDAF7D4
		get
		{
			return _data;
		}
	}

	// RVA 0xDAF7DC
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataWarBoss>>(Config.PATH.WARBOSS_CONFIG);
	}

	// RVA 0xDAF860
	public DataWarBoss GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xDAF974
	public WarBossConfig()
	{
		_data = new Dictionary<int, DataWarBoss>();
		Init();
	}
}
