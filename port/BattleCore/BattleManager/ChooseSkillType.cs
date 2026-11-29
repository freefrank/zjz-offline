using System.Collections.Generic;

namespace BattleManager;

public static class ChooseSkillType
{
	public delegate void ChooseSkillTypeHandler(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args);

	public static Dictionary<eSkillType, ChooseSkillTypeHandler> ChooseSkillDic;

	// RVA 0xD3D8C4
	private static void passiveSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		DYLog.Log(string.Concat("释放被动技能", skillData.Name));
		// PORT-CHECK: loop exit tests were stripped from the cleaned pseudo-C; taken from the raw decompile (index < targets.Count, j < ChangeAttriId.Length)
		for (int index = 0; index < targets.Count; index++)
		{
			for (int j = 0; j < skillData.ChangeAttriId.Length; j++)
			{
				AttriComponent attri = targets[index].GetComponent<AttriComponent>(ComponentType.AttriComponent);
				attri.Add((AttriType)skillData.ChangeAttriId[j], skillData.ChangeAttriNum[j]);
			}
		}
	}

	// RVA 0xD3DA90
	private static void harmSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		if (owner == null)
		{
			return;
		}
		DYLog.Log(string.Concat("释放Harm技能", skillData.Name));
		float value = skillData.AHarmValue;
		if ((int)owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x3f) == 4)
		{
			float runeA = owner.Player.MyRuneDic.GetValue<int, float>(0x15, 0f);
			float runeB = owner.Player.NewMyRune.GetValue<int, float>(0x19, 0f);
			value = value * (runeA / 100f + 1f) * (runeB / 100f + 1f);
		}
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			if (target != null && !target.Dead)
			{
				DamageSource ds = new DamageSource(owner, 1f, (eDamageType)2);
				ds.A3_addtionAtkValue = value;
				ds.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
				ds.A1_baseAtkValue = 0f;
				ds.Damagetype = (eDamageType)2;
				if (skillData.BuffId[0] != 0)
				{
					for (int j = 0; j < skillData.BuffId.Length; j++)
					{
						BuffComponent buff = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
						buff.AddBuff(owner, skillData.BuffId[j], 0f);
					}
				}
				if ((int)skillData.SpecialValue == 0x4ee)
				{
					if (index == 0)
					{
						Actor atkTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
						if (atkTarget != null)
						{
							atkTarget.OnActorCreateEffectEvent(atkTarget.ActorID, skillData.EffectTarget, atkTarget.Transform.Position, 0f);
						}
					}
				}
				else
				{
					ds.EffectID = skillData.EffectTarget;
				}
				target.OnActorUnderAttackEvent(ds);
			}
		}
	}

	// RVA 0xD3DF3C
	private static void cureSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		DYLog.Log(string.Concat("释放治疗技能", skillData.Name));
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float amount;
			if (skillData.ChangeAttriId[0] < 100)
			{
				amount = skillData.ChangeAttriNum[0];
			}
			else
			{
				amount = attri.Get((AttriType)2);
				amount = amount * skillData.ChangeAttriNum[0] * 0.01f;
			}
			attri.RecoverHp(amount, false);
			if (skillData.EffectTarget != 0)
			{
				target.OnActorCreateEffectEvent(target.ActorID, skillData.EffectTarget, target.Transform.Position, 0f);
			}
		}
	}

	// RVA 0xD3E1E8
	private static void changeAtrSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		DYLog.Log(string.Concat("释放ChangeAtr技能", skillData.Name));
		for (int index = 0; index < targets.Count; index++)
		{
			AttriComponent attri = targets[index].GetComponent<AttriComponent>(ComponentType.AttriComponent);
			attri.AddTmpAttris(skillData.ChangeAttriId, skillData.ChangeAttriNum);
			if (skillData.BuffId[0] != 0)
			{
				for (int j = 0; j < skillData.BuffId.Length; j++)
				{
					BuffComponent buff = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buff.AddBuff(owner, skillData.BuffId[j], 0f);
				}
			}
		}
	}

	// RVA 0xD3E410
	private static void summonSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		if (owner == null)
		{
			return;
		}
		DYLog.Log(string.Concat("施放召唤技能 ", skillData.Name));
		// PORT-CHECK: loop exit tests were stripped from the cleaned pseudo-C; taken from the raw decompile
		if ((int)owner.ActorType == 3)
		{
			// ActorType 3 = GeneralSkillActor: summon at the position passed in args[1]
			for (int i = 0; i < skillData.SummonCount[0]; i++)
			{
				Battle battle = owner.Battle;
				int summonType = skillData.SummonType;
				object posObj = args[1];
				Player player = owner.Player;
				int dataID = skillData.SummonID[0];
				int line = owner.MyBattleLine;
				// PORT-CHECK: args[1] is unboxed as Vector3 (InvalidCast / IndexOutOfRange as in the original)
				Actor summoned = battle.AddActor((ActorType)summonType, (Vector3)posObj, player, dataID, line, (CreateActorType)0);
				if (summoned == null)
				{
					return;
				}
				if (skillData.SummonSkill[0] != 0)
				{
					summoned.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddSkills(skillData.SummonSkill);
				}
				AttriComponent attri = summoned.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				attri.Set((AttriType)0x36, skillData.SummonPosition[0]);
				if (skillData.ChangeAttriId[0] != 0)
				{
					for (int j = 0; j < skillData.ChangeAttriId.Length; j++)
					{
						attri = summoned.GetComponent<AttriComponent>(ComponentType.AttriComponent);
						attri.Add((AttriType)skillData.ChangeAttriId[j], skillData.ChangeAttriNum[j]);
					}
				}
				if (skillData.EffectMe != 0)
				{
					summoned.OnActorCreateEffectEvent(summoned.ActorID, skillData.EffectMe, summoned.Transform.Position, 0f);
				}
			}
		}
		else
		{
			for (int u = 0; u < skillData.SummonID.Length; u++)
			{
				for (int i = 0; i < skillData.SummonCount[u]; i++)
				{
					float summonPos = skillData.SummonPosition[u];
					Vector3 pos = owner.Transform.Position;
					Battle battle;
					Player player;
					int dataID;
					int line;
					int summonType;
					if (summonPos == 0f)
					{
						battle = owner.Battle;
						player = owner.Player;
						dataID = skillData.SummonID[u];
						line = owner.MyBattleLine;
						summonType = 0;
					}
					else
					{
						Vector3 heading = owner.Transform.Heading;
						summonPos = skillData.SummonPosition[u];
						heading = heading * summonPos;
						pos = pos + heading;
						battle = owner.Battle;
						summonType = skillData.SummonType;
						player = owner.Player;
						dataID = skillData.SummonID[u];
						line = owner.MyBattleLine;
					}
					Actor summoned = battle.AddActor((ActorType)summonType, pos, player, dataID, line, (CreateActorType)0);
					if (skillData.SummonSkill[0] != 0)
					{
						summoned.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddSkills(skillData.SummonSkill);
					}
				}
				if (skillData.EffectMe != 0)
				{
					owner.OnActorCreateEffectEvent(owner.ActorID, skillData.EffectMe, owner.Transform.Position, 0f);
				}
			}
		}
	}

	// RVA 0xD3EC40
	private static void buffSkill(Actor caster, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		DYLog.Log(string.Concat("施放buff技能 ", skillData.Name));
		for (int index = 0; index < targets.Count; index++)
		{
			for (int j = 0; j < skillData.BuffId.Length; j++)
			{
				BuffComponent buff = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
				buff.AddBuff(caster, skillData.BuffId[j], 0f);
			}
		}
	}

	// RVA 0xD3EDD4
	private static void aureoleSkill(Actor caster, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		for (int index = 0; index < targets.Count; index++)
		{
			for (int j = 0; j < skillData.BuffId.Length; j++)
			{
				BuffComponent buff = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
				buff.AddAureoleBuff(caster, skillData.BuffId[j], skillData.TargetRange, 0f);
			}
		}
	}

	// RVA 0xD3EF58
	private static void bulletSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		DYLog.Log(string.Concat("施放子弹技能 ", skillData.Name));
		for (int index = 0; index < targets.Count; index++)
		{
			for (int j = 0; j < skillData.BuffId.Length; j++)
			{
				if (skillData.BuffId[j] != 0)
				{
					BuffComponent buff = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buff.AddBuff(owner, skillData.BuffId[j], 0f);
				}
			}
			Battle battle = owner.Battle;
			Vector3 pos = owner.Transform.Position;
			Player player = owner.Player;
			int bulletID = skillData.BulletID;
			int line = owner.MyBattleLine;
			Projectile proj = battle.AddBullet(pos, player, bulletID, line, null);
			int projActorID = proj.ActorID;
			int configID = proj.Config.id;
			int ownerID = owner.ActorID;
			int targetID = targets[index].ActorID;
			owner.OnActorCreateBulletEvent(projActorID, configID, (float)ownerID, (float)targetID);
			Actor bulletTarget = targets[index];
			proj.InitProjectile(owner, bulletTarget, (eDamageType)skillData.BulletType);
		}
	}

	// RVA 0xD3F344
	private static void rangeHarmSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		DYLog.Log(string.Concat("释放范围溅射伤害", skillData.Name));
		Actor attackTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			for (int j = 0; j < skillData.BuffId.Length; j++)
			{
				if (skillData.BuffId[j] != 0)
				{
					BuffComponent buff = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buff.AddBuff(owner, skillData.BuffId[j], 0f);
				}
			}
			Vector3 a = attackTarget.Transform.Position;
			Vector3 b = target.Transform.Position;
			Vector3 diff = a - b;
			// PORT-CHECK: rt_da6824(&diff) is Vector3.LengthSquared (see GroundFissureSkill), so the area thresholds are compared against squared distance
			float dist = diff.LengthSquared();
			DamageSource ds = new DamageSource(owner, 1f, (eDamageType)2);
			if (dist != 0f)
			{
				float fareal = skillData.Fareal;
				if (fareal < dist)
				{
					// PORT-CHECK: Q/H branches share one tail (A3 = A1 * factor; A4 = A2; A1 = 0) in the binary (goto LAB_00e3f688)
					bool apply = false;
					float fact = 0f;
					if (dist <= fareal || skillData.Harea < dist)
					{
						if (dist <= skillData.Qarea)
						{
							apply = true;
							fact = skillData.Qfact;
						}
					}
					else
					{
						apply = true;
						fact = skillData.Hfact;
					}
					if (apply)
					{
						ds.A3_addtionAtkValue = ds.A1_baseAtkValue * fact;
						ds.A4_addtionAtkType = ds.A2_baseAtkType;
						ds.A1_baseAtkValue = 0f;
					}
				}
				if (dist <= skillData.AHarmRange)
				{
					ds.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
					float cur = ds.A3_addtionAtkValue;
					ds.A3_addtionAtkValue = skillData.AHarmValue + cur;
				}
				ds.EffectID = skillData.EffectTarget;
				target.OnActorUnderAttackEvent(ds);
			}
		}
	}

	// RVA 0xD3F874
	private static void rangeAddtionHarmSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		DYLog.Log(string.Concat("释放范围附加伤害", skillData.Name));
		for (int index = 0; index < targets.Count; index++)
		{
			for (int j = 0; j < skillData.BuffId.Length; j++)
			{
				if (skillData.BuffId[j] != 0)
				{
					BuffComponent buff = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buff.AddBuff(owner, skillData.BuffId[j], 0f);
				}
			}
			DamageSource ds = new DamageSource(owner, 1f, (eDamageType)2);
			ds.A1_baseAtkValue = 0f;
			Actor cur = targets[index];
			Actor atkTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
			float addValue;
			if (atkTarget == cur && skillData.SpecialValue != 0f)
			{
				addValue = skillData.AHarmValue;
				addValue = addValue + skillData.SpecialValue;
			}
			else
			{
				addValue = skillData.AHarmValue;
			}
			ds.A3_addtionAtkValue = addValue;
			ds.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
			ds.CritRate = 0f;
			ds.EffectID = skillData.EffectTarget;
			targets[index].OnActorUnderAttackEvent(ds);
		}
	}

	// RVA 0xD3FBFC
	private static void statusChangeSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		SkillBase skillBase;
		if (!skillComp.UnitAllSkills.TryGetValue(skillData.Id, out skillBase))
		{
			return;
		}
		int state = skillBase.SpacialValue;
		if (state == -1)
		{
			if (skillData.StatusChange[1] != -1)
			{
				attri.Add((AttriType)skillData.ChangeAttriId[0], skillData.ChangeAttriNum[0]);
			}
		}
		else
		{
			float cur = attri.Get((AttriType)0x65);
			if (state == 0 && cur < (float)skillData.StatusChange[0])
			{
				if (skillData.StatusChange[1] != -1)
				{
					attri.Add((AttriType)skillData.ChangeAttriId[0], -skillData.ChangeAttriNum[0]);
				}
				if (skillData.StatusChange[1] != 1)
				{
					attri.Add((AttriType)skillData.ChangeAttriId[1], skillData.ChangeAttriNum[1]);
				}
				if ((int)skillData.SpecialValue != 0)
				{
					owner.OnActorCreateEffectEvent(owner.ActorID, (int)skillData.SpecialValue, owner.Transform.Position, 0f);
				}
				skillBase.SpacialValue = 1;
				return;
			}
			cur = attri.Get((AttriType)0x65);
			if (state != 1)
			{
				return;
			}
			if (cur < (float)skillData.StatusChange[0])
			{
				return;
			}
			if (skillData.StatusChange[1] != -1)
			{
				attri.Add((AttriType)skillData.ChangeAttriId[0], skillData.ChangeAttriNum[0]);
			}
			if (skillData.StatusChange[1] != 1)
			{
				attri.Add((AttriType)skillData.ChangeAttriId[1], -skillData.ChangeAttriNum[1]);
			}
			if ((int)skillData.SpecialValue != 0)
			{
				owner.OnActorCreateEffectEvent(owner.ActorID, (int)skillData.SpecialValue, owner.Transform.Position, 0f);
			}
		}
		skillBase.SpacialValue = 0;
	}

	// @@new ChooseSkillType: // RVA 0xD4031C (.cctor)
	// RVA 0xD4031C (.cctor)
	static ChooseSkillType()
	{
		ChooseSkillDic = new Dictionary<eSkillType, ChooseSkillTypeHandler>();
		ChooseSkillDic.Add((eSkillType)1, passiveSkill);
		ChooseSkillDic.Add((eSkillType)2, harmSkill);
		ChooseSkillDic.Add((eSkillType)3, summonSkill);
		ChooseSkillDic.Add((eSkillType)4, aureoleSkill);
		ChooseSkillDic.Add((eSkillType)5, changeAtrSkill);
		ChooseSkillDic.Add((eSkillType)6, buffSkill);
		ChooseSkillDic.Add((eSkillType)7, bulletSkill);
		ChooseSkillDic.Add((eSkillType)8, rangeHarmSkill);
		ChooseSkillDic.Add((eSkillType)10, cureSkill);
		ChooseSkillDic.Add((eSkillType)11, rangeAddtionHarmSkill);
		ChooseSkillDic.Add((eSkillType)12, statusChangeSkill);
	}
	// @@end
}
