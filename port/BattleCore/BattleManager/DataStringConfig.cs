using System.Collections.Generic;

namespace BattleManager;

public class DataStringConfig : DataBaseConfig<DataStringConfig>
{
	private Dictionary<string, DataString> _data;

	// RVA 0x10EEDA0
	protected override void Init()
	{
		_data = GetConfig<Dictionary<string, DataString>>(Config.PATH.String_Config);
	}

	// RVA 0x10EEE24
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<string, DataString>>(Config.PATH.String_Config);
	}

	// RVA 0x10EEEA8
	public Dictionary<string, DataString> GetAllData()
	{
		// PORT-CHECK: original round-trips _data through BinaryFormatter (Utils.DeepCopy); relies on Utils.DeepCopy being implemented
		return Utils.DeepCopy(_data);
	}

	// RVA 0x10EEEF8
	public DataString GetData(string key)
	{
		return _data[key];
	}

	// RVA 0x10EEFE0
	public DataStringConfig()
	{
		_data = new Dictionary<string, DataString>();
		Init();
	}
}
