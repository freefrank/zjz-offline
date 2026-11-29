using System.Collections.Generic;

namespace BattleManager;

public class FrostNovaSkill : GeneralSkill
{
	// RVA 0x10F31F0
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		FrostNova(_owner, _skillTargetList, _data, args);
	}

	// RVA 0x10F3208
	private void FrostNova(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.targets = targets;
		closure.owner = owner;
		closure.__4__this = this;
		closure.skillData = skillData;
		if (targets.Count < 1)
		{
			return;
		}
		Actor first = closure.targets[0];
		DamageSource source = new DamageSource(closure.owner, 1.0f, (eDamageType)2);
		source.A3_addtionAtkValue = HarmAddByRune(closure.skillData.AHarmValue);
		source.A1_baseAtkValue = 0.0f;
		source.A4_addtionAtkType = (eAttackType)closure.skillData.AHarmType;
		source.EffectID = closure.skillData.EffectTarget;
		first.OnActorUnderAttackEvent(source);
		Actor timerOwner = closure.owner;
		float range = closure.skillData.AHarmRange;
		// tail call Actor.AddTimer(0.4f, (int)AHarmRange - 1, task); args is unused
		// PORT-CHECK: 0.4f interval taken from the pseudo-C Timer ctor argument
		timerOwner.AddTimer(0.4f, (int)range - 1, new OnTime(closure._003CFrostNova_003Eb__0));
	}

	// RVA 0x10F35EC
	public FrostNovaSkill()
	{
		// SkillBase::.ctor is tail-called; nothing else
	}

	// @@new FrostNovaSkill: private sealed class _003C_003Ec__DisplayClass1_0
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public List<Actor> targets;

		public Actor owner;

		public FrostNovaSkill __4__this;

		public DataSkill skillData;

		// RVA 0x10F34E0 (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x10F35F4
		public void _003CFrostNova_003Eb__0()
		{
			if (targets[0].Dead)
			{
				return;
			}
			DamageSource source = new DamageSource(owner, 1.0f, (eDamageType)2);
			source.A3_addtionAtkValue = __4__this.HarmAddByRune(skillData.AHarmValue);
			source.A1_baseAtkValue = 0.0f;
			source.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
			source.EffectID = skillData.EffectTarget;
			targets[0].OnActorUnderAttackEvent(source);
		}
	}
	// @@end
}
