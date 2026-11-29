using System.Collections.Generic;

namespace BattleManager;

public class BeheadedSkill : SkillBase
{
	// RVA 0xD30C44
	public override void Excute(params object[] args)
	{
		_castCount++;
		Beheaded(_owner, _skillTargetList, _data);
	}

	// RVA 0xD30C58
	private void Beheaded(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("领主斩杀。");
		if (targets[0] == null)
		{
			return;
		}
		AttriComponent targetAttri = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent);
		targetAttri.Set((AttriType)1, 0f);
		targetAttri.Set((AttriType)0x65, 0f);
		int gold = targets[0].GetComponent<DataComponent>(ComponentType.DataComponent).GetData().KillGold;
		if ((int)owner.Battle.GameMode == 2)
		{
			gold = gold + (int)targetAttri.Get((AttriType)0x51);
			if (gold < 0)
			{
				gold = gold + 1;
			}
			gold = gold >> 1;
			owner.Player.KillReward(gold, owner, targets[0], false, false);
			int reinId = Battle.getReinforcementPlayerID(owner.Player.ID);
			Player reinPlayer = owner.Battle.GetPlayer(reinId);
			reinPlayer.KillReward(gold, owner, targets[0], false, true);
		}
		else
		{
			Player killerPlayer = owner.Player;
			float bonus = targetAttri.Get((AttriType)0x51);
			Actor killed = targets[0];
			gold = gold + (int)bonus;
			killerPlayer.KillReward(gold, owner, killed, false, false);
		}
		owner.OnActorKill(targets[0]);
		targets[0].OnActorDeadEvent(owner, true);
		float linkId = targetAttri.Get((AttriType)0xa2);
		if ((int)linkId < 1)
		{
			return;
		}
		// PORT-CHECK: the decompile reads the battle through targetAttri._actor (protected); that is targets[0] (the component's owner)
		Actor linked = targets[0].Battle.GetActor((int)linkId);
		if (linked == null)
		{
			return;
		}
		if (linked.Dead)
		{
			return;
		}
		AttriComponent linkedAttri = linked.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		linkedAttri.Set((AttriType)1, 0f);
		float linkedMaxHp = linkedAttri.Get((AttriType)2);
		linkedAttri.Set((AttriType)0x65, (0f / linkedMaxHp) * 100f);
		owner.OnActorKill(linked);
		// PORT-CHECK: the decompile inlines linked.OnActorDeadEvent(owner, true) here (Dead check, then Get(0x52)==0: dead/after-dead events, _dead, state Dead, Destroy; else OnActorBuryEvent + after-dead event); the call is used because those members are private in Actor
		linked.OnActorDeadEvent(owner, true);
	}

	// RVA 0xD310E8
	public BeheadedSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
