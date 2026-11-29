using System.Collections.Generic;

namespace BattleManager;

public class PVEConfig : DataBaseConfig<PVEConfig>
{
	private Dictionary<int, PVEData> _data;

	// RVA 0xD56540
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, PVEData>>(Config.PATH.PVE_Config);
	}

	// RVA 0xD565C8
	public Dictionary<int, PVEData> GetAllData()
	{
		// PORT-CHECK: original = BinaryFormatter serialize/deserialize round trip of _data (deep copy); Utils.DeepCopy is the skeleton helper for it (its body is still `throw null` in the skeleton)
		return Utils.DeepCopy(_data);
	}

	// RVA 0xD56544
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, PVEData>>(Config.PATH.PVE_Config);
	}

	// RVA 0xD56618
	public PVEData GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xD5672C
	public PVEConfig()
	{
		_data = new Dictionary<int, PVEData>();
		Init();
	}
}
