using System.Collections.Generic;

namespace BattleManager;

public class DissolutionSkill : SkillBase
{
	// RVA 0x10F076C
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: loop exit test was optimised away in the decompile (while(true) with Count result unused); assumed index < _skillTargetList.Count
		for (int index = 0; index < _skillTargetList.Count; index++)
		{
			Actor target = _skillTargetList[index];
			int roll = _owner.Battle.random.Range(0, 100);
			if ((float)roll <= _data.SpecialValue)
			{
				BuffComponent buff = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				buff.AddBuff(_owner, _data.BuffId[0], 0f);
			}
		}
	}

	// RVA 0x10F0784
	private void Dissolution(List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: loop exit test was optimised away in the decompile (while(true) with Count result unused); assumed index < targets.Count
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			int roll = _owner.Battle.random.Range(0, 100);
			if ((float)roll <= skillData.SpecialValue)
			{
				BuffComponent buff = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				buff.AddBuff(_owner, skillData.BuffId[0], 0f);
			}
		}
	}

	// RVA 0x10F0930
	public DissolutionSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
