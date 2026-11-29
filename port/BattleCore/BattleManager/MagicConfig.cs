using System.Collections.Generic;

namespace BattleManager;

public class MagicConfig : DataBaseConfig<MagicConfig>
{
	private Dictionary<int, DataMagic> _data;

	// RVA 0x10FA8D0
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataMagic>>(Config.PATH.Magic_CONFIG);
	}

	// RVA 0x10FA954
	public DataMagic GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x10FAA4C
	public MagicConfig()
	{
		_data = new Dictionary<int, DataMagic>();
		Init();
	}
}
