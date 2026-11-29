using System.Collections.Generic;

namespace BattleManager;

public class FightAwakenSkill : SkillBase
{
	// RVA 0x10F1A38
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows FightAwaken's body inlined (fall-through); written as the call
		FightAwaken(_owner, _skillTargetList);
	}

	// RVA 0x10F1A4C
	private void FightAwaken(Actor owner, List<Actor> targets)
	{
		// PORT-CHECK: the block after il2cpp_throw_null_reference in the pseudo-C (list allocations, +0x80 = -1) is the next function's (SkillBase ctor) code mis-merged; ignored
		SkillBase awakenSkill = null;
		if (owner.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue(0x35481, out awakenSkill))
		{
			int curProble = awakenSkill.CheckProble;
			int value;
			if ((float)(_data.CastLumber + curProble) <= _data.SpecialValue)
			{
				value = _data.CastLumber + awakenSkill.CheckProble;
			}
			else
			{
				value = (int)_data.SpecialValue;
			}
			awakenSkill.CheckProble = value;
		}
	}

	// RVA 0x10F1BD8
	public FightAwakenSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
