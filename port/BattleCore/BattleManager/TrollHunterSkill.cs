using System.Collections.Generic;

namespace BattleManager;

public class TrollHunterSkill : SkillBase
{
	// RVA 0xDA8530
	public override void Excute(params object[] args)
	{
		_castCount++;
		TrollHunter(_owner, _skillTargetList, _data);
	}

	// RVA 0xDA8548
	private void TrollHunter(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("烧你烧我，大家一起烧血吧。");
		Battle battle = owner.Battle;
		Vector3 pos = owner.Transform.Position;
		Projectile bullet = battle.AddBullet(pos, owner.Player, skillData.BulletID, owner.MyBattleLine, null);
		owner.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)owner.ActorID, (float)targets[0].ActorID);
		bullet.InitProjectile(owner, targets[0], (eDamageType)skillData.BulletType);
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		// PORT-CHECK: Ghidra shows AttriComponent.TakenDamage inlined here (identical to the pseudo-C of RVA 0xBF6190); written as the call.
		DamageSource source = new DamageSource(owner, 1.0f, skillData.SpecialValue, 8, (eDamageType)2);
		source.A1_baseAtkValue = 0.0f;
		attri.TakenDamage(source);
	}

	// RVA 0xDA8860
	public TrollHunterSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
