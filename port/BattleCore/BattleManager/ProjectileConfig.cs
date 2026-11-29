using System.Collections.Generic;

namespace BattleManager;

public class ProjectileConfig : DataBaseConfig<ProjectileConfig>
{
	private Dictionary<int, DataProjectile> _data;

	// RVA 0xD628A8
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataProjectile>>(Config.PATH.PROJECTILE_CONFIG);
	}

	// RVA 0xD6292C
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0xD629B0
	public Dictionary<int, DataProjectile> GetAllData()
	{
		throw null;
	}

	// RVA 0xD53680
	public DataProjectile GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xD62A00
	public ProjectileConfig()
	{
		throw null;
	}
}
