using System.Collections.Generic;

namespace BattleManager;

public class AbyssgazeSkill : SkillBase
{
	// RVA 0x238DAAC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines Abyssgaze(_owner, _skillTargetList, _data)
		Abyssgaze(_owner, _skillTargetList, _data);
	}

	// RVA 0x238DAC0
	private void Abyssgaze(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("深渊凝视");
		Vector3 abPos = targets[0].Transform.Position;
		// the original reads owner._battle, owner._player, owner._battleLine fields and _data (not the skillData argument)
		Actor abActor = owner.Battle.AddActor((ActorType)_data.SummonType, abPos, owner.Player, _data.SummonID[0], owner.MyBattleLine, (CreateActorType)0);
		if (_data.SummonSkill[0] != 0)
		{
			SkillComponent abSkills = abActor.GetComponent<SkillComponent>((ComponentType)5);
			abSkills.AddSkills(_data.SummonSkill);
		}
		if (_data.SpecialValue == 0f)
		{
		}
		else
		{
			int abActorID = abActor.ActorID;
			float abEffect = _data.SpecialValue;
			Vector3 abEffPos = abActor.Transform.Position;
			// PORT-CHECK: original invokes the ActorCreateEffectEvent delegate inline (null -> skip); assumed equal to OnActorCreateEffectEvent
			abActor.OnActorCreateEffectEvent(abActorID, (int)abEffect, abEffPos, 0f);
		}
		AttriComponent abAttri = abActor.GetComponent<AttriComponent>((ComponentType)7);
		// the original open-codes AttriComponent.Set(0x36, SummonPosition[0]) (store, re-read, OnActorAttriChgEventHandler when changed)
		abAttri.Set((AttriType)0x36, _data.SummonPosition[0]);
	}

	// RVA 0x238DDF4
	public AbyssgazeSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
