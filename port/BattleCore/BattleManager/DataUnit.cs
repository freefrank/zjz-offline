using System;

namespace BattleManager;

[Serializable]
public class DataUnit
{
	public int ID;

	public string Name;

	public string UnitIcon;

	public string[] Describe;

	public string[] DescribeDetail;

	public string[] DescribeIcon;

	public int UnitType;

	public int IfHero;

	public int UnitSpType;

	public int UnitLocation;

	public int AliveTime;

	public float Acquire;

	public float RangeN;

	public float RangeBuffer;

	public float DmgPt;

	public float BackSw;

	public int WeaponType;

	public float AtkCool;

	public float ImpactY;

	public float LaunchX;

	public float LaunchY;

	public float LaunchZ;

	public int MissileLeart;

	public float MissileScale;

	public float MissileSpeed;

	public float MissiLearc;

	public int AtkType;

	public int DmgMin;

	public int DmgMax;

	public float Fareal;

	public float Harea;

	public float Hfact;

	public float Qarea;

	public float Qfact;

	public int TargCount;

	public float TargRange;

	public int TargType;

	public float DamageLoss;

	public int DefType;

	public int DefNum;

	public float HP;

	public float RegenHP;

	public int ManaN;

	public float RegenMana;

	public int ManaO;

	public int KillGold;

	public int[] AbilList;

	public float CastPt;

	public float CastBsw;

	public string ModelPath;

	public float ModelScale;

	public float CosScale;

	public float CosY;

	public float Red;

	public float Green;

	public float Blue;

	public string Shader;

	public float ShadowW;

	public float ShadowH;

	public float ShadowX;

	public float ShadowZ;

	public float MoveSpeed;

	public float TurnSpeed;

	public float UnitSight;

	public float CollisionRadius;

	public string BuildSound;

	public string ClickSound;

	public string DeadSound;

	public string AtkSound;

	public int UnderAtkSound;

	public int LumberCost;

	public int StockRegen;

	public int StockMax;

	public int UpIncome;

	public float BloodHeight;

	public int[] AppearEffect;

	public int DeadEffect;

	public bool NoDeadAni;

	public float MoveAniSpeed;

	// RVA 0x10EF068
	public DataUnit()
	{
		throw null;
	}
}
