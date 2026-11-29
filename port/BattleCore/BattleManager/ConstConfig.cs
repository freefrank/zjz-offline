using System.Collections.Generic;

namespace BattleManager;

public class ConstConfig : DataBaseConfig<ConstConfig>
{
	private Dictionary<string, DataConst> _data;

	// RVA 0x10ED0C0
	protected override void Init()
	{
		_data = GetConfig<Dictionary<string, DataConst>>(Config.PATH.Const_Config);
	}

	// RVA 0x10ED144
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<string, DataConst>>(Config.PATH.Const_Config);
	}

	// RVA 0x10ED1C8
	public Dictionary<string, DataConst> GetAllData()
	{
		// PORT-CHECK: original round-trips _data through BinaryFormatter (Utils.DeepCopy); relies on Utils.DeepCopy being implemented
		return Utils.DeepCopy(_data);
	}

	// RVA 0x10ED218
	public DataConst GetData(string sKey)
	{
		return _data[sKey];
	}

	// RVA 0x10ED320
	public ConstConfig()
	{
		_data = new Dictionary<string, DataConst>();
		Init();
	}
}
