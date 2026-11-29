using System.Collections.Generic;

namespace BattleManager;

public class UnitConfig : DataBaseConfig<UnitConfig>
{
	private Dictionary<int, DataUnit> _data;

	public Dictionary<int, DataUnit> AllData
	{
		// RVA 0xDA9890
		get
		{
			return _data;
		}
	}

	// RVA 0xDA9898
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataUnit>>(Config.PATH.UNIT_CONFIG);
	}

	// RVA 0xDA991C
	public Dictionary<int, DataUnit> GetAllData()
	{
		// original round-trips _data through BinaryFormatter (Utils.DeepCopy)
		return Utils.DeepCopy(_data);
	}

	// RVA 0xDA996C
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataUnit>>(Config.PATH.UNIT_CONFIG);
	}

	// RVA 0xDA99F0
	public DataUnit GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xDA9B04
	public UnitConfig()
	{
		_data = new Dictionary<int, DataUnit>();
		Init();
	}
}
