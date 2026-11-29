using System.Collections.Generic;

namespace BattleManager;

public class StrengthSkeleton : SkillBase
{
	// RVA 0x1133FFC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines StrengthSkelet(_owner, _skillTargetList, _data)
		StrengthSkelet(_owner, _skillTargetList, _data);
	}

	// RVA 0x1134014
	private void StrengthSkelet(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		NeighbourComponent ssNeighbour = owner.GetComponent<NeighbourComponent>((ComponentType)1);
		List<Actor> ssAllies = ssNeighbour.Allies;
		int ssCount = 0;
		// PORT-CHECK: loop conditions were lost in the pseudo-C; read as index < Allies.Count and i < skillData.ChangeAttriId.Length
		for (int ssIndex = 0; ssIndex < ssAllies.Count; ssIndex++)
		{
			Actor ssAlly = ssAllies[ssIndex];
			if (0f < _triggerCondition.CheckRange && CheckInRange(ssAlly))
			{
				AttriComponent ssAllyAttri = ssAlly.GetComponent<AttriComponent>((ComponentType)7);
				float ssMark = ssAllyAttri.Get((AttriType)0x1c);
				if ((int)ssMark == 0x5ad)
				{
					ssCount = ssCount + 1;
				}
			}
		}
		if (3 < ssCount)
		{
			ssCount = 4;
		}
		AttriComponent ssAttri = _owner.GetComponent<AttriComponent>((ComponentType)7);
		for (int ssI = 0; ssI < skillData.ChangeAttriId.Length; ssI++)
		{
			int ssAttriId = skillData.ChangeAttriId[ssI];
			float ssAttriNum = skillData.ChangeAttriNum[ssI];
			ssAttri.Add((AttriType)ssAttriId, ssAttriNum * (float)ssCount);
		}
		MsgDef.SyncEvent ssEvent = new MsgDef.SyncEvent();
		ssEvent.eventType = 5;
		ssEvent.id = owner.ActorID;
		ssEvent.iArg1 = 0x36;
		ssEvent.fArg2 = ssAttri.Get((AttriType)0x36);
		_owner.Battle.SyncSystem.PushBattleEvent(ssEvent);
		float ssAfter = ssAttri.Get((AttriType)skillData.ChangeAttriId[0]);
		DYLog.Log("属性改变后:" + Compat.F2S(ssAfter));
	}

	// RVA 0x1130E6C
	public StrengthSkeleton()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
