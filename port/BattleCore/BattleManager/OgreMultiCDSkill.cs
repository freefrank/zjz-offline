using System.Collections.Generic;

namespace BattleManager;

public class OgreMultiCDSkill : SkillBase
{
	// RVA 0xD54D7C
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("打一下减cd");
		SkillBase skill = null;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		int skillId = data.SummonSkill[0];
		if (skillComp.UnitAllSkills.TryGetValue(skillId, out skill))
		{
			float value = data.SpecialValue;
			float cd = skill.CurCDTime;
			skill.CurCDTime = cd - value;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x48;
			ev.id = owner.ActorID;
			ev.iArg1 = data.SummonSkill[0];
			ev.fArg2 = value;
			owner = _owner;
			owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xD54D94
	private void OgreMultiCD(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("打一下减cd");
		SkillBase skill = null;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		int skillId = skillData.SummonSkill[0];
		if (skillComp.UnitAllSkills.TryGetValue(skillId, out skill))
		{
			float value = skillData.SpecialValue;
			float cd = skill.CurCDTime;
			skill.CurCDTime = cd - value;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x48;
			ev.id = owner.ActorID;
			ev.iArg1 = skillData.SummonSkill[0];
			ev.fArg2 = value;
			// the pseudo-C reads this._owner here, not the parameter
			_owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xD55028
	public OgreMultiCDSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
