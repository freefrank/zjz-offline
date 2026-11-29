using System.Collections.Generic;

namespace BattleManager;

public class MixingDrugsSkill : SkillBase
{
	// RVA 0xD4C00C
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("a一下，练一点。");
		SkillBase skill = null;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (skillComp.UnitAllSkills.TryGetValue(0x351bc, out skill))
		{
			// the null branch of the pseudo-C (data == null reads garbage) is not reproduced: data.SpecialValue throws like the original would on a null
			float sv = data.SpecialValue;
			int v = owner.Battle.random.Range((int)sv / 100, (int)sv % 100);
			float cd = skill.CurCDTime;
			skill.CurCDTime = cd - (float)v;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x48;
			ev.id = owner.ActorID;
			ev.iArg1 = 0x351bc;
			ev.fArg2 = (float)v;
			owner = _owner;
			owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xD4C024
	private void MixingDrugs(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("a一下，练一点。");
		SkillBase skill = null;
		SkillComponent skillComp = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (skillComp.UnitAllSkills.TryGetValue(0x351bc, out skill))
		{
			float sv = skillData.SpecialValue;
			int v = owner.Battle.random.Range((int)sv / 100, (int)sv % 100);
			float cd = skill.CurCDTime;
			skill.CurCDTime = cd - (float)v;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x48;
			ev.id = owner.ActorID;
			ev.iArg1 = 0x351bc;
			ev.fArg2 = (float)v;
			// the pseudo-C reads this._owner here, not the parameter
			_owner.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xD4C324
	public MixingDrugsSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
