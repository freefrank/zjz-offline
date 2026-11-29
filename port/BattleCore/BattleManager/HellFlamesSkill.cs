using System.Collections.Generic;

namespace BattleManager;

public class HellFlamesSkill : SkillBase
{
	// RVA 0x10F6ADC
	public override void Excute(params object[] args)
	{
		List<Actor> targets = _skillTargetList;
		Actor caster = _owner;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < targets.Count
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			target.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddAureoleBuff(caster, data.BuffId[0], data.TargetRange, 0.0f);
			DamageSource ds = new DamageSource(caster, 1.0f, (eDamageType)2);
			AttriComponent attri = caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float harm = data.AHarmValue;
			float add = attri.Get((AttriType)0x29);
			float v = harm + add;
			ds.A3_addtionAtkValue = v;
			if (20.0f < v)
			{
				ds.A3_addtionAtkValue = 20.0f;
			}
			ds.A4_addtionAtkType = (eAttackType)data.AHarmType;
			ds.A1_baseAtkValue = 0.0f;
			target.OnActorUnderAttackEvent(ds);
		}
	}

	// RVA 0x10F6AF4
	private void HellFlames(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < targets.Count
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			target.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddAureoleBuff(owner, skillData.BuffId[0], skillData.TargetRange, 0.0f);
			DamageSource ds = new DamageSource(owner, 1.0f, (eDamageType)2);
			AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float harm = skillData.AHarmValue;
			float add = attri.Get((AttriType)0x29);
			float v = harm + add;
			ds.A3_addtionAtkValue = v;
			if (20.0f < v)
			{
				ds.A3_addtionAtkValue = 20.0f;
			}
			ds.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
			ds.A1_baseAtkValue = 0.0f;
			target.OnActorUnderAttackEvent(ds);
		}
	}

	// RVA 0x10F6D5C
	public HellFlamesSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
