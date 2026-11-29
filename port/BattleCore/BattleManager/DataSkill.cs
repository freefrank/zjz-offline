using System;

namespace BattleManager;

[Serializable]
public class DataSkill
{
	public int Id;

	public string Name;

	public string[] Desc;

	public string[] DescValue;

	public string[] DescType;

	public string SkillImg;

	public string SkillStr;

	public int SkillType;

	public int TriggerId;

	public int TargetID;

	public float TargetRange;

	public bool IsNeedSwing;

	public int SwingAni;

	public int[] RuneBuffId;

	public int[] BuffId;

	public int[] ChangeAttriId;

	public float[] ChangeAttriNum;

	public int[] StatusChange;

	public int DamageType;

	public float DamageRange;

	public int BulletID;

	public int BulletType;

	public int[] SummonID;

	public int[] SummonCount;

	public float[] SummonPosition;

	public int SummonType;

	public int[] SummonSkill;

	public float Fareal;

	public float Harea;

	public float Hfact;

	public float Qarea;

	public float Qfact;

	public float AHarmRange;

	public int AHarmType;

	public float AHarmValue;

	public int EffectMe;

	public int EffectTarget;

	public float SpecialValue;

	public bool AddCritRate;

	public int CastLumber;

	public int CastGold;

	public int Productivity;

	public bool CanOtherBattleLine;

	public int UseSkillType;

	public int NextSkillID;

	public int Probability;

	public bool IsAllGroup;

	public bool IsPassive;

	public int AddSkillID;

	public int PassiveNumMax;

	public bool OpeningEffect;

	public bool RealTime;

	public bool IsCheck;

	public int[] AttriId;

	public float[] AttriValue;

	public int[] CheckCon;

	// RVA 0x10EED80
	public DataSkill()
	{
		throw null;
	}
}
