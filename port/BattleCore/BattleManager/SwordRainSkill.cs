using System.Collections.Generic;

namespace BattleManager;

public class SwordRainSkill : SkillBase
{
	// RVA 0x1134FBC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		SwordRain(_skillTargetList, _data);
	}

	// RVA 0x1134FD4
	private void SwordRain(List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("剑雨");
		// the AttackComponent.Target getter result is dropped by the original
		Actor unusedTarget = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		if (!targets[0].Dead)
		{
			targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(_owner, skillData.BuffId[0], 0f);
		}
		Battle battle = _owner.Battle;
		Vector3 pos = _owner.Transform.Position;
		Player player = _owner.Player;
		// note: BulletID / BulletType are read from the _data field here, not from the skillData parameter
		Projectile bullet = battle.AddBullet(pos, player, _data.BulletID, _owner.MyBattleLine, null);
		_owner.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)_owner.ActorID, (float)targets[0].ActorID);
		bullet.InitProjectile(_owner, targets[0], (eDamageType)_data.BulletType);
	}

	// RVA 0x1130E94
	public SwordRainSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
