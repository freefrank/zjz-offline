using System;

namespace BattleManager;

[Serializable]
public class DataBuilding
{
	public int ID;

	public string Name;

	public string UnitIcon;

	public string Describe;

	public string Race;

	public int IfHero;

	public int PoBulid;

	public int FrontBuliding;

	public int[] Upgrade;

	public int GoldCost;

	public int GoldALL;

	public int Fused;

	public string Model;

	public float ModelScale;

	public int UnitGo;

	public int BaseSkin;

	public int AiBuliding;

	public int IfBaseBuild;

	public int CostLv;

	public int IfUnlock;

	// RVA 0x10EEC84
	public DataBuilding()
	{
		throw null;
	}
}
