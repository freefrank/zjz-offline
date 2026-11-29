using System.Collections.Generic;

namespace BattleManager;

public class NinjaAtcSkill : SkillBase
{
	// RVA 0xD52940
	public override void Excute(params object[] args)
	{
		_castCount++;
		NinjaAtc(_owner, _skillTargetList, _data);
	}

	// RVA 0xD52958
	private void NinjaAtc(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: the BuffId loop in the pseudo-C lost its exit test and the BuffComponent source (uninitialised variable); read as target.GetComponent<BuffComponent>(6) inside the loop (the same shape survives in UnholyFrenzy) and i < BuffId.Length.
		_003C_003Ec__DisplayClass1_0 locals = new _003C_003Ec__DisplayClass1_0();
		locals.owner = owner;
		locals.__4__this = this;
		DYLog.Log("忍者攻击标记单位。");
		if (targets[0] == null)
		{
			return;
		}
		_003C_003Ec__DisplayClass1_1 locals1 = new _003C_003Ec__DisplayClass1_1();
		locals1.CS_0024_003C_003E8__locals1 = locals;
		Actor target = targets[0];
		for (int i = 0; i < skillData.BuffId.Length; i++)
		{
			BuffComponent buffComp = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
			buffComp.AddBuff(locals.owner, skillData.BuffId[i], 0.0f);
		}
		locals1.pos = target.Transform.Position;
		float interval = _data.SpecialValue;
		OnTime task = new OnTime(locals1._003CNinjaAtc_003Eb__0);
		locals.owner.AddTimer(interval, 1, task);
		if (_data.EffectTarget == 0)
		{
			return;
		}
		int targetId = target.ActorID;
		int effectId = _data.EffectTarget;
		Vector3 effPos = target.Transform.Position;
		// the pseudo-C inlines Actor.OnActorCreateEffectEvent (null check + delegate invoke on ActorCreateEffectEvent)
		target.OnActorCreateEffectEvent(targetId, effectId, effPos, 0.0f);
	}

	// RVA 0xD52CF4
	public NinjaAtcSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}

	// @@new NinjaAtcSkill: // compiler-generated closures of NinjaAtc (RVAs 0xD52CE4 ctor of 1_0, 0xD52CEC ctor of 1_1, 0xD52CFC b__0)
	// compiler-generated closures of NinjaAtc (RVAs 0xD52CE4 ctor of 1_0, 0xD52CEC ctor of 1_1, 0xD52CFC b__0)
	// PORT-CHECK: skeleton has no closure classes for NinjaAtcSkill
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public NinjaAtcSkill __4__this;

		public _003C_003Ec__DisplayClass1_0()
		{
		}
	}

	private sealed class _003C_003Ec__DisplayClass1_1
	{
		public Vector3 pos;

		public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass1_1()
		{
		}

		public void _003CNinjaAtc_003Eb__0()
		{
			Actor owner = CS_0024_003C_003E8__locals1.owner;
			Battle battle = owner.Battle;
			DataSkill data = CS_0024_003C_003E8__locals1.__4__this._data;
			Actor summoned = battle.AddActor((ActorType)data.SummonType, pos, CS_0024_003C_003E8__locals1.owner.Player, CS_0024_003C_003E8__locals1.__4__this._data.SummonID[0], CS_0024_003C_003E8__locals1.owner.MyBattleLine, (CreateActorType)0);
			if (summoned == null)
			{
				return;
			}
			if (CS_0024_003C_003E8__locals1.__4__this._data.SummonSkill[0] != 0)
			{
				SkillComponent skillComp = summoned.GetComponent<SkillComponent>(ComponentType.SkillComponent);
				skillComp.AddSkills(CS_0024_003C_003E8__locals1.__4__this._data.SummonSkill);
			}
			AttriComponent attri = summoned.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			// the pseudo-C inlines AttriComponent.Set(0x36, value) (store, re-read, AttriChg event when changed)
			attri.Set((AttriType)0x36, CS_0024_003C_003E8__locals1.__4__this._data.SummonPosition[0]);
		}
	}
	// @@end
}
