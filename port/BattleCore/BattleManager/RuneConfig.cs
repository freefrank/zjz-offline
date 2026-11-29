using System.Collections.Generic;

namespace BattleManager;

public class RuneConfig : DataBaseConfig<RuneConfig>
{
	private Dictionary<int, DataRune> _data;

	// RVA 0x11274C0
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataRune>>(Config.PATH.RUNE_CONFIG);
	}

	// RVA 0x1127544
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataRune>>(Config.PATH.RUNE_CONFIG);
	}

	// RVA 0x11275C8
	public Dictionary<int, DataRune> GetAllData()
	{
		// PORT-CHECK: original = BinaryFormatter serialize/deserialize round trip of _data (deep copy); Utils.DeepCopy is the skeleton helper for it (its body is still `throw null` in the skeleton)
		return Utils.DeepCopy(_data);
	}

	// RVA 0x1127618
	public DataRune GetData(int id)
	{
		return _data[id];
	}

	// RVA 0x1127718
	public RuneConfig()
	{
		_data = new Dictionary<int, DataRune>();
		Init();
	}
}
