using System.Collections.Generic;

namespace BattleManager;

public class IceShockSkill : SkillBase
{
	// RVA 0x10F7820
	public override void Excute(params object[] args)
	{
		_castCount++;
		IceShock(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F7838
	private void IceShock(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: loop exit test was lost in the decompile (while(true)); assumed index < skillData.BuffId.Length
		for (int i = 0; i < skillData.BuffId.Length; i++)
		{
			targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[i], 0.0f);
		}
		int chance = owner.Battle.random.Range(1, 99);
		if (skillData.SpecialValue < (float)chance)
		{
			return;
		}
		float summonOffset = skillData.SummonPosition[0];
		Vector3 spawnPos = owner.Transform.Position;
		Battle spawnBattle;
		Player spawnPlayer;
		int spawnDataID;
		int spawnLine;
		int spawnType;
		if (summonOffset == 0.0f)
		{
			spawnBattle = owner.Battle;
			spawnPlayer = owner.Player;
			spawnDataID = skillData.SummonID[0];
			spawnLine = owner.MyBattleLine;
			spawnType = 0;
		}
		else
		{
			Vector3 heading = owner.Transform.Heading;
			heading = heading * skillData.SummonPosition[0];
			spawnPos = spawnPos + heading;
			spawnBattle = owner.Battle;
			spawnType = skillData.SummonType;
			spawnPlayer = owner.Player;
			spawnDataID = skillData.SummonID[0];
			spawnLine = owner.MyBattleLine;
		}
		// PORT-CHECK: the first argument of AddActor is the ActorType; the decompile passes 0 (summon offset == 0) or skillData.SummonType
		spawnBattle.AddActor((ActorType)spawnType, spawnPos, spawnPlayer, spawnDataID, spawnLine, CreateActorType.Normal);
		if (skillData.EffectMe == 0)
		{
			return;
		}
		owner.OnActorCreateEffectEvent(owner.ActorID, skillData.EffectMe, owner.Transform.Position, 0f);
	}

	// RVA 0x10F7D6C
	public IceShockSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
