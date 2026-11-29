using System.Collections.Generic;

namespace BattleManager;

public class BaseAtkHarmSkill : SkillBase
{
	// RVA 0xBFA5E8
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows BaseAtkHarm's body inlined (fall-through); written as the call
		BaseAtkHarm(_owner, _skillTargetList, _data);
	}

	// RVA 0xBFA600
	private void BaseAtkHarm(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: loop exit tests were lost by the decompiler; assumed index < targets.Count and i < skillData.BuffId.Length; the BuffComponent source is an uninitialised variable in the pseudo-C, read as target.GetComponent<BuffComponent>(6) inside the inner loop
		DYLog.Log("邪能风暴");
		AttriComponent ownerAttri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			if (target != null && !target.Dead)
			{
				DamageSource ds = new DamageSource(owner, 1.0f, (eDamageType)2);
				float special = skillData.SpecialValue;
				float baseAtk = ds.A1_baseAtkValue;
				ds.A3_addtionAtkValue = (special * baseAtk) / 100.0f;
				float atkType = ownerAttri.Get((AttriType)0x3e);
				ds.A4_addtionAtkType = (eAttackType)(int)atkType;
				ds.A1_baseAtkValue = 0f;
				if (skillData.BuffId[0] != 0)
				{
					for (int i = 0; i < skillData.BuffId.Length; i++)
					{
						target.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[i], 0f);
					}
				}
				ds.EffectID = skillData.EffectTarget;
				target.OnActorUnderAttackEvent(ds);
			}
		}
	}

	// RVA 0xBFA938
	public BaseAtkHarmSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
