using System.Collections.Generic;

namespace BattleManager;

public class MagicStoreSkill : SkillBase
{
	// RVA 0x10FAAC4
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines MagicStore(_owner, _skillTargetList)
		MagicStore(_owner, _skillTargetList);
	}

	// RVA 0x10FAAD8
	private void MagicStore(Actor owner, List<Actor> targets)
	{
		Actor msFirst = targets[0];
		if (!msFirst.Dead)
		{
			// PORT-CHECK: loop condition was lost in the pseudo-C; read as i < _data.SummonCount[0]
			for (int msI = 0; msI < _data.SummonCount[0]; msI++)
			{
				Battle msBattle = owner.Battle;
				int msType = _data.SummonType;
				Vector3 msPos = targets[0].Transform.Position;
				Player msPlayer = owner.Player;
				int msDataID = _data.SummonID[0];
				int msLine = owner.MyBattleLine;
				Actor msActor = msBattle.AddActor((ActorType)msType, msPos, msPlayer, msDataID, msLine, (CreateActorType)0);
				if (msActor == null)
				{
					return;
				}
				if (_data.SummonSkill[0] != 0)
				{
					SkillComponent msSkills = msActor.GetComponent<SkillComponent>((ComponentType)5);
					msSkills.AddSkills(_data.SummonSkill);
				}
				AttriComponent msAttri = msActor.GetComponent<AttriComponent>((ComponentType)7);
				msAttri.Set((AttriType)0x36, _data.SummonPosition[0]);
				if ((int)_data.SpecialValue != 0)
				{
					int msActorID = msActor.ActorID;
					float msEffect = _data.SpecialValue;
					Vector3 msEffPos = msActor.Transform.Position;
					msActor.OnActorCreateEffectEvent(msActorID, (int)msEffect, msEffPos, 0f);
				}
			}
		}
	}

	// RVA 0x10FAE9C
	public MagicStoreSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
