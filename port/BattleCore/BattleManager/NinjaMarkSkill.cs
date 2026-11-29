using System.Collections.Generic;

namespace BattleManager;

public class NinjaMarkSkill : SkillBase
{
	// RVA 0xD53040
	public override void Excute(params object[] args)
	{
		List<Actor> targets = _skillTargetList;
		Actor owner = _owner;
		DataSkill skillData = _data;
		_castCount = _castCount + 1;
		NinjaMark(owner, targets, skillData);
	}

	// RVA 0xD53058
	private void NinjaMark(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 c0 = new _003C_003Ec__DisplayClass1_0();
		c0.owner = owner;
		c0.__4__this = this;
		DYLog.Log("忍者标记。");
		if (targets[0] == null)
		{
			return;
		}
		_003C_003Ec__DisplayClass1_1 c1 = new _003C_003Ec__DisplayClass1_1();
		c1.CS_0024_003C_003E8__locals1 = c0;
		c1.aTarget = targets[0];
		MarkActor = c1.aTarget;
		if (skillData.BuffId[0] != 0)
		{
			c1.aTarget.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(c1.CS_0024_003C_003E8__locals1.owner, skillData.BuffId[0], 0.0f);
		}
		float interval = DataBaseConfig<BuffConfig>.Instance.GetData(skillData.BuffId[0]).BuffDuration;
		Actor markActor = c1.aTarget;
		OnTime task = new OnTime(c1._003CNinjaMark_003Eb__0);
		// PORT-CHECK: the pseudo-C inlines TimerSystem.AddTimer; Battle taken from the marked actor (vtable[6].methodPtr misread of Actor._battle)
		markActor.Battle.TimerSystem.AddTimer(interval, 1, task, markActor);
	}

	// RVA 0xD5333C
	public NinjaMarkSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new NinjaMarkSkill: // compiler-generated closures of NinjaMark (RVAs 0xD5332C / 0xD53334 ctors, 0xD53344 b__0)
	// compiler-generated closures of NinjaMark (RVAs 0xD5332C / 0xD53334 ctors, 0xD53344 b__0)
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public NinjaMarkSkill __4__this;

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

		public void _003CNinjaMark_003Eb__0()
		{
			if (aTarget == null)
			{
				return;
			}
			_003C_003Ec__DisplayClass1_0 l = CS_0024_003C_003E8__locals1;
			DamageSource src = new DamageSource(l.owner, 0.0f, l.__4__this._data.AHarmValue, l.__4__this._data.AHarmType, (eDamageType)2);
			src.A1_baseAtkValue = 0.0f;
			aTarget.OnActorUnderAttackEvent(src);
			if (CS_0024_003C_003E8__locals1.__4__this._data.EffectTarget == 0)
			{
				return;
			}
			int id = aTarget.ActorID;
			int effectID = CS_0024_003C_003E8__locals1.__4__this._data.EffectTarget;
			Vector3 pos = aTarget.Transform.Position;
			aTarget.OnActorCreateEffectEvent(id, effectID, pos, 0f);
		}
	}
	// @@end
}
