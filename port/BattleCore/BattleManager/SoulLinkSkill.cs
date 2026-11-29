using System.Collections.Generic;

namespace BattleManager;

public class SoulLinkSkill : SkillBase
{
	// RVA 0x1131CE0
	public override void Excute(params object[] args)
	{
		_castCount++;
		SoulLink(_owner, _skillTargetList);
	}

	// RVA 0x1131CF4
	private void SoulLink(Actor owner, List<Actor> targets)
	{
		DYLog.Log("灵魂连接");
		for (int index = 0; index < targets.Count; index++)
		{
			// PORT-CHECK: inner loop condition was dropped by the decompiler; read as j < _data.BuffId.Length
			for (int j = 0; j < _data.BuffId.Length; j++)
			{
				targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, _data.BuffId[j], 0f);
			}
		}
		if (!targets[0].Dead)
		{
			if (targets.Count > 1)
			{
				Actor first = targets[0];
				targets.RemoveAt(0);
				Actor second = targets[0];
				targets.RemoveAt(0);
				Projectile bullet = first.Battle.AddBullet(first.Transform.Position, first.Player, _data.BulletID, first.MyBattleLine, targets);
				first.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)first.ActorID, (float)second.ActorID);
				bullet.InitProjectile(first, second, (eDamageType)_data.BulletType);
			}
		}
	}

	// RVA 0x1130E84
	public SoulLinkSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
