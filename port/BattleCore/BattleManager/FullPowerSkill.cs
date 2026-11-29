using System.Collections.Generic;

namespace BattleManager;

public class FullPowerSkill : SkillBase
{
	// RVA 0x10F377C
	public override void Excute(params object[] args)
	{
		DataSkill data = _data;
		_castCount = _castCount + 1;
		SkillBase skill = null;
		Actor owner = _owner;
		BuffComponent buff = owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		owner = _owner;
		buff.AddBuff(owner, data.BuffId[0], 0.0f);
		skill = null;
		owner = _owner;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		float sv = data.SpecialValue;
		if (skillComp.UnitAllSkills.TryGetValue((int)sv, out skill))
		{
			skill.CurCDTime = 0.0f;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x39;
			owner = _owner;
			int actorId = owner.ActorID;
			ev.id = actorId;
			ev.iArg1 = (int)data.SpecialValue;
			ev.fArg2 = 0.0f;
			owner = _owner;
			owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0x10F3790
	private void FullPower(List<Actor> targets, DataSkill skillData)
	{
		SkillBase skill = null;
		Actor owner = _owner;
		BuffComponent buff = owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		owner = _owner;
		buff.AddBuff(owner, skillData.BuffId[0], 0.0f);
		skill = null;
		owner = _owner;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		float sv = skillData.SpecialValue;
		if (skillComp.UnitAllSkills.TryGetValue((int)sv, out skill))
		{
			skill.CurCDTime = 0.0f;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x39;
			owner = _owner;
			int actorId = owner.ActorID;
			ev.id = actorId;
			ev.iArg1 = (int)skillData.SpecialValue;
			ev.fArg2 = 0.0f;
			owner = _owner;
			owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0x10F3A30
	public FullPowerSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
