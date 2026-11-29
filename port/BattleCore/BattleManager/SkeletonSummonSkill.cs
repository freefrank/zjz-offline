using System.Collections.Generic;

namespace BattleManager;

public class SkeletonSummonSkill : SkillBase
{
	// RVA 0x1128A24
	public override void Excute(params object[] args)
	{
		_castCount++;
		SkeletonSummon(_owner, _skillTargetList, _data);
	}

	// RVA 0x1128A3C
	private void SkeletonSummon(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("施放大死灵法师召唤技能 " + skillData.Name);
		Vector3 pos = owner.Transform.Position;
		int rx = owner.Battle.random.Range(-1, 1);
		int rz = owner.Battle.random.Range(-1, 1);
		pos = pos + new Vector3((float)rx, 0f, (float)rz);
		owner.Battle.AddActor((ActorType)0, pos, owner.Player, skillData.SummonID[0], owner.MyBattleLine, (CreateActorType)0);
		pos = pos + new Vector3(0f, 0f, 1f);
		owner.Battle.AddActor((ActorType)0, pos, owner.Player, skillData.SummonID[0], owner.MyBattleLine, (CreateActorType)0);
		List<Actor> allies = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Allies;
		// PORT-CHECK: loop condition was dropped by the decompiler; read as i < allies.Count (Count is fetched at the loop head)
		for (int i = 0; i < allies.Count; i++)
		{
			Actor ally = allies[i];
			if (0f < _triggerCondition.CheckRange && CheckInRange(ally))
			{
				AttriComponent allyAttri = ally.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float unitId = allyAttri.Get(AttriType.id);
				if ((int)unitId == 0x5ad)
				{
					float times = allyAttri.Get((AttriType)0x39);
					if (0 < (int)times)
					{
						allyAttri.Set((AttriType)0x39, (float)((int)times + -1));
						Vector3 allyPos = ally.Transform.Position;
						int ox = owner.Battle.random.Range(-2, 2);
						int oz = owner.Battle.random.Range(-2, 2);
						allyPos = allyPos + new Vector3((float)ox, 0f, (float)oz);
						owner.Battle.AddActor((ActorType)0, allyPos, owner.Player, skillData.SummonID[0], owner.MyBattleLine, (CreateActorType)0);
					}
				}
			}
		}
	}

	// RVA 0x1129338
	public SkeletonSummonSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
