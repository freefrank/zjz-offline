using System.Collections.Generic;

namespace BattleManager;

public class JibanDeadSkill : SkillBase
{
	// RVA 0x10F8E38
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows JibanDead's body inlined (fall-through); written as the call
		JibanDead(_owner, _skillTargetList);
	}

	// RVA 0x10F8E4C
	private void JibanDead(Actor owner, List<Actor> targets)
	{
		SkillBase skill = null;
		if (!targets[0].Dead)
		{
			skill = null;
			// PORT-CHECK: SkillComponent field at +0x40 is UnitAllSkills (per dump offsets)
			if (targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue(JibanSkillID, out skill))
			{
				skill.CurCDTime = _data.SpecialValue;
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x39;
				ev.id = targets[0].ActorID;
				ev.iArg1 = skill._data.Id;
				ev.fArg2 = _data.SpecialValue;
				_owner.Battle.SyncSystem.PushBattleEvent(ev);
			}
		}
	}

	// RVA 0x10F90F8
	public JibanDeadSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
