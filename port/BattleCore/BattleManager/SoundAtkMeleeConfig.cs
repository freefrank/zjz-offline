using System.Collections.Generic;

namespace BattleManager;

public class SoundAtkMeleeConfig : DataBaseConfig<SoundAtkMeleeConfig>
{
	private Dictionary<int, DataSoundAtkMelee> _data;

	// RVA 0x11321BC
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataSoundAtkMelee>>(Config.PATH.SOUNDATKMELEE_CONFIG);
	}

	// RVA 0x1132240
	public DataSoundAtkMelee GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x1132340
	public SoundAtkMeleeConfig()
	{
		_data = new Dictionary<int, DataSoundAtkMelee>();
		Init();
	}
}
