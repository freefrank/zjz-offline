using System.Collections.Generic;

namespace BattleManager;

public class EffectConfig : DataBaseConfig<EffectConfig>
{
	private Dictionary<int, DataEffect> _data;

	// RVA 0x10F1118
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataEffect>>(Config.PATH.EFFECT_CONFIG);
	}

	// RVA 0x10F119C
	public DataEffect GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x10F12AC
	public EffectConfig()
	{
		_data = new Dictionary<int, DataEffect>();
		Init();
	}
}
