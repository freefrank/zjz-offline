using System.Collections.Generic;

namespace BattleManager;

public class ImprisonmentSkill : SkillBase
{
	// RVA 0x10F83C0
	public override void Excute(params object[] args)
	{
		// PORT-CHECK: Ghidra shows BlackDragon's body inlined in Excute; written as the call
		_castCount = _castCount + 1;
		BlackDragon(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F83D8
	private void BlackDragon(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		SkillBase skill = null;
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.owner = owner;
		closure.__4__this = this;
		closure.targetSkillTimer = targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent).SkillTimer;
		if (!closure.targetSkillTimer.ContainsKey(_data.Id))
		{
			targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(closure.owner, skillData.BuffId[0], 0.0f);
			SkillComponent targetSkills = targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent);
			int[] ids = new int[1];
			ids[0] = (int)_data.SpecialValue;
			targetSkills.AddSkills(ids);
			skill = null;
			if (targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue((int)_data.SpecialValue, out skill))
			{
				skill.TrueOwner = closure.owner;
				closure.atarget = targets[0];
				OnTime task = new OnTime(closure._003CBlackDragon_003Eb__0);
				Timer timer = closure.atarget.AddTimer(3.9f, 1, task);
				closure.targetSkillTimer.Add(_data.Id, timer);
			}
		}
	}

	// RVA 0x10F8804
	public ImprisonmentSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new ImprisonmentSkill: // compiler-generated closure of BlackDragon (RVAs 0x10F87FC ctor, 0x10F880C b__0)
	// compiler-generated closure of BlackDragon (RVAs 0x10F87FC ctor, 0x10F880C b__0)
	// PORT-CHECK: skeleton has no closure class; fields named from the b__0 body (owner, atarget, targetSkillTimer, __4__this)
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public Actor atarget;

		public ImprisonmentSkill __4__this;

		public Dictionary<int, Timer> targetSkillTimer;

		// RVA 0x10F87FC (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x10F880C
		public void _003CBlackDragon_003Eb__0()
		{
			SkillBase skill = null;
			if (!owner.Dead)
			{
				skill = null;
				SkillComponent skillComp = atarget.GetComponent<SkillComponent>(ComponentType.SkillComponent);
				if (!skillComp.UnitAllSkills.TryGetValue((int)__4__this._data.SpecialValue, out skill))
				{
					return;
				}
				object[] args = new object[1];
				args[0] = skill.TrueOwner;
				// result of CheckCondition (virtual slot 4) is discarded
				skill.CheckCondition(args);
			}
			targetSkillTimer.Remove(__4__this._data.Id);
			atarget.GetComponent<SkillComponent>(ComponentType.SkillComponent).RemoveASkill((int)__4__this._data.SpecialValue);
		}
	}
	// @@end
}
