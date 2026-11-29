using System.Collections.Generic;

namespace BattleManager;

public class GoAlongCDSkill : SkillBase
{
	// RVA 0x10F4C18
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		_castCount = _castCount + 1;
		SkillBase skill = null;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (skillComp.UnitAllSkills.TryGetValue(_data.SummonSkill[0], out skill))
		{
			float cd = skill.CurCDTime;
			float sv = _data.SpecialValue;
			skill.CurCDTime = cd - sv;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x48;
			ev.id = owner.ActorID;
			ev.iArg1 = _data.SummonSkill[0];
			ev.fArg2 = _data.SpecialValue;
			owner = _owner;
			owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0x10F4C2C
	private void GoAlongCD(Actor owner, List<Actor> targets)
	{
		SkillBase skill = null;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (skillComp.UnitAllSkills.TryGetValue(_data.SummonSkill[0], out skill))
		{
			float cd = skill.CurCDTime;
			float sv = _data.SpecialValue;
			skill.CurCDTime = cd - sv;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x48;
			ev.id = owner.ActorID;
			ev.iArg1 = _data.SummonSkill[0];
			ev.fArg2 = _data.SpecialValue;
			// the pseudo-C reads this._owner here, not the parameter
			_owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0x10F4EC0
	public GoAlongCDSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
