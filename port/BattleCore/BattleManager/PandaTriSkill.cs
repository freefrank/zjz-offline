using System.Collections.Generic;

namespace BattleManager;

public class PandaTriSkill : SkillBase
{
	// RVA 0xD56B8C
	public override void Excute(params object[] args)
	{
		_castCount++;
		PandaTri(_owner, _skillTargetList);
	}

	// RVA 0xD56BA0
	private void PandaTri(Actor owner, List<Actor> targets)
	{
		DYLog.Log("生财有道");
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (attri == null)
		{
			return;
		}
		if (targets[0] == null)
		{
			return;
		}
		float playerIdF = attri.Get((AttriType)0x4c);
		DataComponent dc = targets[0].GetComponent<DataComponent>(ComponentType.DataComponent);
		int killGold = dc.GetData().KillGold;
		// PORT-CHECK: the pseudo-C passes (int)Get(0x4c) as Battle.PandaTriSkill's playerID and as ActorRobGoldEvent's third argument
		owner.Battle.PandaTriSkill((int)playerIdF, killGold, owner, targets[0]);
		// OnActorRobGoldEvent(addGold, type, playerID) inlined in the original
		owner.OnActorRobGoldEvent(killGold, 2, (int)playerIdF);
	}

	// RVA 0xD56D80
	public PandaTriSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
