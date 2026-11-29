using System;

namespace BattleManager;

[Serializable]
public class DataTarget
{
	public int Id;

	public string Desc;

	public int TargetType;

	public bool IsCheck;

	public int[] AttriID;

	public float[] AttriValue;

	public int[] CheckCon;

	public float CheckRange;

	public bool IsSelfCore;

	public bool IsSelfOut;

	public bool HasPriority;

	public int[] PriorityAttri;

	public float[] PriorityValue;

	public int[] PriorityCheckCon;

	public bool IsSort;

	public int TargetNum;

	public bool IsAtkSpellImmu;

	public bool IsAtkInvincibility;

	public int[] RejectBuff;

	public int MarkSkill;

	public int KickBuff;

	// RVA 0x10EF058
	public DataTarget()
	{
		throw null;
	}
}
