using System.Collections.Generic;

namespace BattleManager;

public class FrendsSkill : SkillBase
{
	// RVA 0x10F2E98
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		for (int i = 0; i < data.SummonID.Length; i++)
		{
			// PORT-CHECK: inner loop exit test was optimised away in the decompile; assumed j < data.SummonCount[i]
			for (int j = 0; j < data.SummonCount[i]; j++)
			{
				Vector3 pos = owner.Transform.Position;
				Battle battle = owner.Battle;
				Player player = owner.Player;
				int dataID = data.SummonID[i];
				int battleLine = owner.MyBattleLine;
				Actor friend = battle.AddActor((ActorType)0, pos, player, dataID, battleLine, (CreateActorType)0);
				AttriComponent attri = friend.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				int ownerId = owner.ActorID;
				attri.Set((AttriType)0x53, (float)ownerId);
				FriendList.Add(friend);
			}
			if (data.EffectMe != 0)
			{
				int ownerId2 = owner.ActorID;
				int effectMe = data.EffectMe;
				Vector3 effPos = owner.Transform.Position;
				owner.OnActorCreateEffectEvent(ownerId2, effectMe, effPos, 0.0f);
			}
		}
	}

	// RVA 0x10F2EB0
	private void Frends(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		for (int i = 0; i < skillData.SummonID.Length; i++)
		{
			// PORT-CHECK: inner loop exit test was optimised away in the decompile; assumed j < skillData.SummonCount[i]
			for (int j = 0; j < skillData.SummonCount[i]; j++)
			{
				Vector3 pos = owner.Transform.Position;
				Battle battle = owner.Battle;
				Player player = owner.Player;
				int dataID = skillData.SummonID[i];
				int battleLine = owner.MyBattleLine;
				Actor friend = battle.AddActor((ActorType)0, pos, player, dataID, battleLine, (CreateActorType)0);
				AttriComponent attri = friend.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				int ownerId = owner.ActorID;
				attri.Set((AttriType)0x53, (float)ownerId);
				FriendList.Add(friend);
			}
			if (skillData.EffectMe != 0)
			{
				int ownerId2 = owner.ActorID;
				int effectMe = skillData.EffectMe;
				Vector3 effPos = owner.Transform.Position;
				owner.OnActorCreateEffectEvent(ownerId2, effectMe, effPos, 0.0f);
			}
		}
	}

	// RVA 0x10F31E8
	public FrendsSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
