using System.Collections.Generic;

namespace BattleManager;

public class DeadAimSkill : SkillBase
{
	// RVA 0x10EF078
	public override void Excute(params object[] args)
	{
		_castCount++;
		DeadAim(_owner, _skillTargetList, _data);
	}

	// RVA 0x10EF090
	private void DeadAim(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		if (targets[0] == null)
		{
			return;
		}
		Actor target = targets[0];
		AttriComponent targetAttri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		int bulletID = skillData.SummonID[0];
		int effectArg = skillData.SummonCount[0];
		if (targetAttri.Get((AttriType)0x65) < 50.0f)
		{
			bulletID = skillData.SummonID[1];
			effectArg = skillData.SummonCount[1];
		}
		else
		{
			int roll = owner.Battle.random.Range(1, 100);
			if ((float)roll < skillData.SpecialValue)
			{
				bulletID = skillData.SummonID[1];
				effectArg = skillData.SummonCount[1];
			}
		}
		Battle battle = owner.Battle;
		Vector3 pos = owner.Transform.Position;
		Projectile bullet = battle.AddBullet(pos, owner.Player, bulletID, owner.MyBattleLine, null);
		owner.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)owner.ActorID, (float)target.ActorID);
		bullet.InitProjectile(owner, target, (eDamageType)skillData.BulletType);
		// PORT-CHECK: the inlined ActorCreateEffectEvent call passes SummonCount[i] as the effect id (second int argument); kept literally
		owner.OnActorCreateEffectEvent(owner.ActorID, effectArg, owner.Transform.Position, 0f);
	}

	// RVA 0x10EF538
	public DeadAimSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
