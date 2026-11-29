using System.Collections.Generic;

namespace BattleManager;

public class BuffConfig : DataBaseConfig<BuffConfig>
{
	private Dictionary<int, DataBuff> _data;

	// RVA 0xD39C88
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataBuff>>(Config.PATH.BUFF_CONFIG);
	}

	// RVA 0xD39D0C
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataBuff>>(Config.PATH.BUFF_CONFIG);
	}

	// RVA 0xD39D90
	public Dictionary<int, DataBuff> GetAllData()
	{
		// PORT-CHECK: original = BinaryFormatter serialize/deserialize round trip of _data (deep copy); Utils.DeepCopy is the skeleton helper for it (its body is still `throw null` in the skeleton)
		return Utils.DeepCopy(_data);
	}

	// RVA 0xD34190
	public DataBuff GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xD39DE0
	public BuffConfig()
	{
		_data = new Dictionary<int, DataBuff>();
		Init();
	}
}
