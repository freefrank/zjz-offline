using System;

namespace BattleManager;

[Serializable]
public class DataBuff
{
	public int ID;

	public string Name;

	public string Des;

	public int BuffType;

	public int[] AddAttri;

	public float[] AddNum;

	public float BuffEffectTime;

	public float BuffDuration;

	public int BuffAtkCount;

	public float BuffInterval;

	public int MaxCount;

	public bool CanDispel;

	public float ActiveToGod;

	public int[] UseEffect;

	public int HarmType;

	public float HarmValue;

	public int AddSkillID;

	public bool IsBaseAttri;

	public bool NoRefresh;

	public bool ChangeRGB;

	public float Red;

	public float Green;

	public float Blue;

	public int SummonID;

	// RVA 0x10EEC7C
	public DataBuff()
	{
		throw null;
	}
}
