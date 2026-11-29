using System.Collections.Generic;

namespace BattleManager;

public class HunLingSkill : SkillBase
{
	// RVA 0x10F7418
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines HunLing here (identical statements, reading _owner / _data / _skillTargetList)
		HunLing(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F7430
	private void HunLing(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		if (targets.Count > 0)
		{
			if (!targets[0].Dead)
			{
				int roll = owner.Battle.random.Range(0, 100);
				if ((float)roll < skillData.SpecialValue)
				{
					Battle battle = owner.Battle;
					Vector3 pos = owner.Transform.Position;
					Player player = owner.Player;
					int bulletID = skillData.BulletID;
					int battleLine = owner.MyBattleLine;
					Projectile bullet = battle.AddBullet(pos, player, bulletID, battleLine, null);
					int bulletActorID = bullet.ActorID;
					int configID = bullet.Config.id;
					owner.OnActorCreateBulletEvent(bulletActorID, configID, (float)owner.ActorID, (float)targets[0].ActorID);
					bullet.InitProjectile(owner, targets[0], (eDamageType)skillData.BulletType);
					int castLumber = skillData.CastLumber;
					Linghun linghun = targets[0].Player.LinghunData;
					if (castLumber == 1)
					{
						linghun.count1 = linghun.count1 + 1;
					}
					else
					{
						linghun.count2 = linghun.count2 + 1;
					}
				}
			}
		}
	}

	// RVA 0x10F7818
	public HunLingSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
