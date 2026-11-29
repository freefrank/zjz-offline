using System.Collections.Generic;

namespace BattleManager;

public static class Caculate
{
	private static Dictionary<eAttackType, AttriType> DeHarm;

	private static float[,] Coefficient;

	private static AttriType[] ForceArmorID;

	// RVA 0xD3B54C
	public static int CaculateHarm(DamageSource atker, AttriComponent defer, ref eDamageResult result, ref int normalHarmValue, ref int addHarmValue)
	{
		float addValue = atker.A3_addtionAtkValue - atker.ShiledReduceAddtion;
		eAttackType addType = atker.A4_addtionAtkType;
		float crit;
		if (atker.CritRate <= 0.0f)
		{
			crit = 1.0f;
		}
		else
		{
			crit = atker.CritValue;
		}
		float baseAtk = atker.A1_baseAtkValue;
		float shiledReduce = atker.ShiledReduce;
		float normalReduce = atker.NormalReduce;
		crit = crit * ((baseAtk - shiledReduce) * normalReduce);
		if (0.0f < atker.CritRate)
		{
			DataUnit unitData = UnitConfig.Instance.GetData(atker.Atker.DataID);
			Vector3 critPos = atker.Atker.Transform.Position;
			Vector3 critOffset = new Vector3(0.0f, unitData.CosY, 0.0f);
			critPos = critPos + critOffset;
			atker.Atker.OnActorShowCriNumEvent((int)crit, critPos);
		}
		float normalHarm = CalculateNomarl(atker.A2_baseAtkType, crit, defer);
		normalHarmValue = (int)normalHarm;
		if ((int)normalHarm < 0)
		{
			// DYLog.Error(string.Format(...)): boxed float formatting goes through Compat.F2S
			DYLog.Error(string.Format("{0}对{1}造成{2}普通伤害", atker.Atker.DataID, Compat.F2S(defer.Get((AttriType)0x1c)), Compat.F2S(normalHarm)));
		}
		float addHarm;
		if ((int)addType == 0 || addValue == 0.0f)
		{
			addHarmValue = 0;
			addHarm = 0.0f;
		}
		else
		{
			addHarm = CalculateAddition(addType, addValue, defer, atker);
			addHarmValue = (int)addHarm;
			if (addHarm < 0.0f)
			{
				DYLog.Error(string.Format("{0}对{1}造成{2}附加伤害", atker.Atker.DataID, Compat.F2S(defer.Get((AttriType)0x1c)), Compat.F2S(addHarm)));
			}
		}
		float mul = defer.Get((AttriType)0x37);
		return System.Math.Max((int)mul * (int)(normalHarm + addHarm), 0);
	}

	// RVA 0xD3BB40
	private static float CalculateNomarl(eAttackType atkType, float rawHarm, AttriComponent defer)
	{
		float armorTypeF = defer.Get((AttriType)0x13);
		float fVar10 = defer.Get((AttriType)((int)DeHarm[atkType] + 100));
		AttriType deHarmType = DeHarm[atkType];
		float fVar11 = defer.Get(deHarmType);
		float fVar12 = defer.Get((AttriType)0x8b);
		uint uVar4 = (uint)armorTypeF;
		float fVar9 = defer.Get((AttriType)0x8c);
		float fVar17 = Coefficient[(int)atkType, (int)uVar4];
		AttriType forceArmor = ForceArmorID[(int)uVar4];
		float fVar13 = defer.Get(forceArmor);
		float fVar14 = defer.Get((AttriType)0x12);
		if ((int)atkType < 7)
		{
			if (0.0f <= fVar14)
			{
				fVar14 = 1.0f - (fVar14 * 0.06f) / (fVar14 * 0.06f + 1.0f);
			}
			else
			{
				double dVar16 = System.Math.Pow(0.94, (double)-fVar14);
				fVar14 = (float)(2.0 - dVar16);
			}
		}
		else
		{
			fVar14 = 1.0f;
		}
		float fVar15 = defer.Get((AttriType)0x27);
		fVar14 = fVar14 * ((fVar17 - fVar13) * ((1.0f - fVar12 * 0.01f) * ((fVar9 * 0.01f + 1.0f) * ((((1.0f - fVar10 * 0.01f) * rawHarm) - fVar11) - fVar15))));
		fVar9 = defer.Get((AttriType)0x7c);
		if (fVar9 == 0.0f)
		{
			fVar9 = fVar14;
		}
		else
		{
			fVar9 = 0.0f;
			if ((int)atkType == 3)
			{
				fVar9 = defer.Get((AttriType)0x7c);
				fVar9 = fVar14 * (fVar9 / 100.0f);
			}
		}
		if (fVar9 <= 0.0f)
		{
			fVar9 = 0.0f;
		}
		return fVar9;
	}

	// RVA 0xD3BF4C
	private static float CalculateAddition(eAttackType atkType, float rawHarm, AttriComponent defer, DamageSource atker)
	{
		float armorTypeF = defer.Get((AttriType)0x13);
		bool bVar1;
		if ((int)atker.Atker.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x1c) == 0x3ee)
		{
			bVar1 = true;
		}
		else
		{
			bVar1 = (int)atker.Atker.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x1c) == 1000;
		}
		float fVar13 = defer.Get((AttriType)((int)DeHarm[atkType] + 0x6f));
		float fStack_94 = defer.Get((AttriType)((int)DeHarm[atkType] + 0xb));
		float fVar14 = defer.Get((AttriType)0x8b);
		if (!bVar1)
		{
			float fVar15a = defer.Get((AttriType)0x96);
			fVar14 = fVar14 + fVar15a;
		}
		float fVar15 = defer.Get((AttriType)0x8c);
		uint uVar7 = (uint)armorTypeF;
		float fVar12 = Coefficient[(int)atkType, (int)uVar7];
		AttriType forceArmor = ForceArmorID[(int)uVar7];
		float fVar16 = defer.Get(forceArmor);
		float fVar17 = defer.Get((AttriType)0x12);
		float fVar19 = 1.0f;
		if ((int)atkType < 7)
		{
			if (0.0f <= fVar17)
			{
				fVar19 = 1.0f - (fVar17 * 0.06f) / (fVar17 * 0.06f + 1.0f);
			}
			else
			{
				double dVar18 = System.Math.Pow(0.94, (double)-fVar17);
				fVar19 = (float)(2.0 - dVar18);
			}
		}
		fVar19 = (((1.0f - fVar14 * 0.01f) * ((((1.0f - fVar13 * 0.01f) * rawHarm) - fStack_94) * (fVar15 * 0.01f + 1.0f))) * (fVar12 - fVar16)) * fVar19;
		fVar12 = defer.Get((AttriType)0x7c);
		if (fVar12 == 0.0f)
		{
			fVar12 = fVar19;
		}
		else
		{
			fVar12 = 0.0f;
			if ((int)atkType == 3)
			{
				fVar12 = defer.Get((AttriType)0x7c);
				fVar12 = fVar19 * (fVar12 / 100.0f);
			}
		}
		if (fVar12 <= 0.0f)
		{
			fVar12 = 0.0f;
		}
		return fVar12;
	}

	// @@new Caculate: // .cctor 0xD3C440. Coefficient / ForceArmorID data = RuntimeHelpers.InitializeArray blobs read from global-metadata.dat
	// .cctor 0xD3C440. Coefficient / ForceArmorID data = RuntimeHelpers.InitializeArray blobs read from global-metadata.dat
	// (<PrivateImplementationDetails> 00DB6F1B... = 252 bytes = 9x7 floats, 4DA38D9A... = 28 bytes = 7 ints).
	static Caculate()
	{
		DeHarm = new Dictionary<eAttackType, AttriType>();
		DeHarm.Add((eAttackType)0, (AttriType)0);
		DeHarm.Add((eAttackType)1, (AttriType)0x1f);
		DeHarm.Add((eAttackType)2, (AttriType)0x20);
		DeHarm.Add((eAttackType)4, (AttriType)0x21);
		DeHarm.Add((eAttackType)6, (AttriType)0x24);
		DeHarm.Add((eAttackType)3, (AttriType)0x22);
		DeHarm.Add((eAttackType)8, (AttriType)0x26);
		DeHarm.Add((eAttackType)5, (AttriType)0x23);
		DeHarm.Add((eAttackType)7, (AttriType)0x25);
		Coefficient = new float[9, 7]
		{
			{ 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f },
			{ 0.0f, 0.9f, 1.3f, 0.8f, 0.9f, 1.0f, 0.85f },
			{ 0.0f, 0.8f, 1.0f, 1.3f, 0.8f, 1.0f, 0.85f },
			{ 0.0f, 1.3f, 0.8f, 1.1f, 0.7f, 1.0f, 0.85f },
			{ 0.0f, 0.9f, 0.9f, 0.8f, 1.3f, 1.0f, 0.85f },
			{ 0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f },
			{ 0.0f, 1.1f, 1.1f, 1.1f, 1.1f, 1.1f, 1.1f },
			{ 0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 0.85f },
			{ 0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f }
		};
		ForceArmorID = new AttriType[7] { (AttriType)0, (AttriType)67, (AttriType)66, (AttriType)65, (AttriType)68, (AttriType)0, (AttriType)0 };
	}
	// @@end
}
