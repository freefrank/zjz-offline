using System;

namespace BattleManager;

[Serializable]
public class DataSkillCondition
{
	public int Id;

	public int TriggerType;

	public float CD;

	public float Mana;

	public int MaxCastCount;

	public int CheckType;

	public int CheckProble;

	public bool IsNeedDetail;

	public int CheckTargetType;

	public float CheckRange;

	public int[] CheckAttribute;

	public int[] CheckCon;

	public float[] CheckNumber;

	// RVA 0x10EED88
	public DataSkillCondition()
	{
		throw null;
	}
}
