using System;

namespace BattleManager;

[Serializable]
public class DataProjectile
{
	public int id;

	public string des;

	public int type;

	public int showType;

	public int resourceID;

	public float speed;

	public int BulletCount;

	public float timeInterval;

	public int moveType;

	public float collisionRadius;

	public int takeDamageEffect;

	public int fireRange;

	public int DegreeType;

	public float BulletFireDegree;

	public bool BulletTargeted;

	public bool HasNormalAtk;

	public int NormalAtkCount;

	public int Fareal;

	public float Harea;

	public float Hfact;

	public float Qarea;

	public float Qfact;

	public float AHarmRange;

	public int AHarmCount;

	public int AHarmType;

	public float AHarmValue;

	public float TouchHarmValue;

	public int TargCount;

	public float TargRange;

	public int TargType;

	public float DamageLoss;

	public int duration;

	public int[] buffID;

	public string hitAudio;

	public float AliveTime;

	public float DestoryTime;

	public bool IsNeedDetail;

	public int[] AttriId;

	public float[] AttriValue;

	public int[] CheckCon;

	public int[] OwnAttriId;

	public float[] OwnAttriValue;

	public int[] OwnCheckCon;

	public bool ShowDamage;

	public int UnitEffect;

	// RVA 0x10EED70
	public DataProjectile()
	{
		throw null;
	}
}
