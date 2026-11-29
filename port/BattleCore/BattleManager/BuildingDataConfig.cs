using System.Collections.Generic;

namespace BattleManager;

public class BuildingDataConfig : DataBaseConfig<BuildingDataConfig>
{
	private Dictionary<int, DataBuilding> _data;

	// RVA 0xD3B1E8
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataBuilding>>(Config.PATH.BUILDING_CONFIG);
	}

	// RVA 0xD3B26C
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataBuilding>>(Config.PATH.BUILDING_CONFIG);
	}

	// RVA 0xD3B2F0
	public Dictionary<int, DataBuilding> GetAllData()
	{
		// PORT-CHECK: original round-trips _data through BinaryFormatter (Utils.DeepCopy); relies on Utils.DeepCopy being implemented
		return Utils.DeepCopy(_data);
	}

	// RVA 0xD3B340
	public DataBuilding GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xD3B454
	public bool CheckData(int id)
	{
		DataBuilding unused = null;
		return _data.TryGetValue(id, out unused);
	}

	// RVA 0xD3B4D4
	public BuildingDataConfig()
	{
		_data = new Dictionary<int, DataBuilding>();
		Init();
	}
}
