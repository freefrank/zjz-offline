using System.Collections.Generic;

namespace BattleManager;

public class UnholyFrenzySkill : GeneralSkill
{
	// RVA 0xDA8F80
	public override void Excute(params object[] args)
	{
		_castCount++;
		UnholyFrenzy(_owner, _skillTargetList, _data);
	}

	// RVA 0xDA8F98
	private void UnholyFrenzy(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: the loops in the pseudo-C lost their exit tests; read as index < targets.Count and i < skillData.BuffId.Length. AddTimer count is (int)DataSkill.AHarmRange (field at 0xD4).
		_003C_003Ec__DisplayClass1_0 locals = new _003C_003Ec__DisplayClass1_0();
		locals.skillData = skillData;
		locals.owner = owner;
		DYLog.Log("就为了爽几秒。。。。");
		int index = 0;
		while (index < targets.Count)
		{
			_003C_003Ec__DisplayClass1_1 locals1 = new _003C_003Ec__DisplayClass1_1();
			locals1.CS_0024_003C_003E8__locals1 = locals;
			locals1.aTarget = targets[index];
			for (int i = 0; i < locals1.CS_0024_003C_003E8__locals1.skillData.BuffId.Length; i++)
			{
				BuffComponent buffComp = locals1.aTarget.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				buffComp.AddBuff(locals1.CS_0024_003C_003E8__locals1.owner, locals1.CS_0024_003C_003E8__locals1.skillData.BuffId[i], 0.0f);
			}
			float count = locals1.CS_0024_003C_003E8__locals1.skillData.AHarmRange;
			OnTime task = new OnTime(locals1._003CUnholyFrenzy_003Eb__0);
			locals1.aTarget.AddTimer(1.0f, (int)count, task);
			if (locals1.CS_0024_003C_003E8__locals1.skillData.EffectTarget != 0)
			{
				int targetId = locals1.aTarget.ActorID;
				int effectId = locals1.CS_0024_003C_003E8__locals1.skillData.EffectTarget;
				Vector3 effPos = locals1.aTarget.Transform.Position;
				locals1.aTarget.OnActorCreateEffectEvent(targetId, effectId, effPos, 0.0f);
			}
			index = index + 1;
		}
	}

	// RVA 0xDA934C
	public UnholyFrenzySkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}

	// @@new UnholyFrenzySkill: // compiler-generated closures of UnholyFrenzy (RVAs 0xDA933C ctor of 1_0, 0xDA9344 ctor of 1_1, 0xDA9354 b__0)
	// compiler-generated closures of UnholyFrenzy (RVAs 0xDA933C ctor of 1_0, 0xDA9344 ctor of 1_1, 0xDA9354 b__0)
	// PORT-CHECK: skeleton has no closure classes for UnholyFrenzySkill
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public DataSkill skillData;

		public Actor owner;

		public _003C_003Ec__DisplayClass1_0()
		{
		}
	}

	private sealed class _003C_003Ec__DisplayClass1_1
	{
		public Actor aTarget;

		public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass1_1()
		{
		}

		public void _003CUnholyFrenzy_003Eb__0()
		{
			AttriComponent attri = aTarget.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float hp = attri.Get((AttriType)1);
			float newHp;
			if (hp <= CS_0024_003C_003E8__locals1.skillData.AHarmValue)
			{
				newHp = attri.Set((AttriType)1, 1.0f);
			}
			else
			{
				newHp = attri.Add((AttriType)1, -CS_0024_003C_003E8__locals1.skillData.AHarmValue);
			}
			float maxHp = attri.Get((AttriType)2);
			attri.Set((AttriType)0x65, (newHp / maxHp) * 100.0f);
			Actor owner = CS_0024_003C_003E8__locals1.owner;
			float linkedId = attri.Get((AttriType)0xa2);
			if ((int)linkedId < 1)
			{
				return;
			}
			// attri._actor is aTarget
			Actor linked = aTarget.Battle.GetActor((int)linkedId);
			if (linked == null)
			{
				return;
			}
			if (linked.Dead)
			{
				return;
			}
			AttriComponent linkedAttri = linked.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			linkedAttri.Set((AttriType)1, newHp);
			float linkedMax = linkedAttri.Get((AttriType)2);
			linkedAttri.Set((AttriType)0x65, (newHp / linkedMax) * 100.0f);
			if (0.0f < newHp)
			{
				return;
			}
			owner.OnActorKill(linked);
			if (linked.Dead)
			{
				return;
			}
			// PORT-CHECK: the decompile inlines Actor.OnActorDeadEvent(owner) here (ActorDeadEvent/ActorAfterDeadEvent invoke, _dead = true, _currentState = Dead, virtual Destroy; or the Bury branch when Get(0x52) != 0); identical to calling it with isOnActorAfterDeadEvent = true
			linked.OnActorDeadEvent(owner);
		}
	}
	// @@end
}
