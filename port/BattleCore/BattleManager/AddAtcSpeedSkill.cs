using System.Collections.Generic;

namespace BattleManager;

public class AddAtcSpeedSkill : SkillBase
{
	// RVA 0xBEF0C4
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines AddAtcSpeed(_owner, _skillTargetList, _data)
		AddAtcSpeed(_owner, _skillTargetList, _data);
	}

	// RVA 0xBEF0DC
	private void AddAtcSpeed(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		BuffComponent aaBuffComp = owner.GetComponent<BuffComponent>((ComponentType)6);
		uint aaId = (uint)skillData.BuffId[0];
		DataBuff aaConfig = BuffConfig.Instance.GetData((int)aaId);
		int aaCount = aaBuffComp.BuffCount.GetValue((int)aaId, 0);
		// PORT-CHECK: the original reads the BuffComponent's own _actor field (ActorComponent._actor, protected); it is the actor the component was fetched from, i.e. owner
		if ((int)owner.ActorType == 5)
		{
			if (aaConfig.ActiveToGod == 0f)
			{
				return;
			}
		}
		if (aaCount < aaConfig.MaxCount)
		{
			int aaActorID = owner.ActorID;
			DYLog.Log(aaActorID.ToString() + "添加buff: " + aaConfig.Name);
			BuffBase aaBuff = BuffFactory.CreateBuff(owner, owner, aaConfig, 0f);
			aaBuffComp.BuffList.Add(aaBuff);
			aaBuffComp.BuffCount.AddOrReplace((int)aaId, aaCount + 1);
		}
		else if (aaConfig.NoRefresh == false)
		{
			// PORT-CHECK: the loop condition was lost in the pseudo-C (while(true) with no exit); read as index < BuffList.Count. The original touches (WeakReference-typed) offsets +0x14 and +0x18 of BuffBase = _totalTimer and _id.
			for (int aaIndex = 0; aaIndex < aaBuffComp.BuffList.Count; aaIndex++)
			{
				BuffBase aaItem = aaBuffComp.BuffList[aaIndex];
				if ((uint)aaItem.ID == aaId)
				{
					aaItem._totalTimer = 0f;
					if (0 < aaConfig.BuffAtkCount)
					{
						AttriComponent aaAttri = owner.GetComponent<AttriComponent>((ComponentType)7);
						aaAttri.Set((AttriType)0x38, 0f);
					}
				}
			}
		}
	}

	// RVA 0xBEF1A8
	public AddAtcSpeedSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
