using System;

namespace BattleManager;

[Serializable]
public class STData
{
	public int ID;

	public int UpgradeType;

	public int UpgradeCost;

	public float Speed;

	// RVA 0x112831C
	public STData()
	{
		throw null;
	}
}
