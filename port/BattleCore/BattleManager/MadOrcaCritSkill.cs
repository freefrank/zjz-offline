using System.Collections.Generic;

namespace BattleManager;

public class MadOrcaCritSkill : SkillBase
{
	// RVA 0x10FA3A8
	public override void Excute(params object[] args)
	{
		// the pseudo-C has MadOrcaCrit() inlined here (targets = _skillTargetList, skillData = _data)
		List<Actor> targets = _skillTargetList;
		DataSkill skillData = _data;
		_castCount = _castCount + 1;
		MadOrcaCrit(targets, skillData);
	}

	// RVA 0x10FA3C0
	private void MadOrcaCrit(List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.__4__this = this;
		closure.skillData = skillData;
		if (targets.Count == 0)
		{
			return;
		}
		BuffComponent buffComp = _owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		Actor first = targets[0];
		buffComp.AddBuff(first, closure.skillData.BuffId[0], 0.0f);
		SkillComponent skillComp = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		skillComp.RemoveASkill((int)closure.skillData.SpecialValue);
		Actor timerOwner = _owner;
		// PORT-CHECK: the OnTime constructor arguments are dropped by the decompiler; the delegate is the closure method b__0 (the only other member of the closure)
		OnTime task = new OnTime(closure._003CMadOrcaCrit_003Eb__0);
		// inlined TimerSystem.AddTimer(3.0f, 1, task, owner)
		timerOwner.Battle.TimerSystem.AddTimer(3.0f, 1, task, timerOwner);
	}

	// RVA 0x10FA608
	public MadOrcaCritSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new MadOrcaCritSkill: // compiler-generated closure of MadOrcaCrit (RVAs 0x10FA600 ctor, 0x10FA610 b__0)
	// compiler-generated closure of MadOrcaCrit (RVAs 0x10FA600 ctor, 0x10FA610 b__0)
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public MadOrcaCritSkill __4__this;

		public DataSkill skillData;

		// RVA 0x10FA600
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x10FA610
		public void _003CMadOrcaCrit_003Eb__0()
		{
			// PORT-CHECK: the pseudo-C has SkillComponent.AddSkills(new int[] { (int)skillData.SpecialValue }) inlined (array of one element, same body as AddSkills 0x1126528); calls it instead of repeating the body
			SkillComponent skillComp = __4__this._owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
			int[] ids = new int[1];
			ids[0] = (int)skillData.SpecialValue;
			skillComp.AddSkills(ids);
		}
	}
	// @@end
}
