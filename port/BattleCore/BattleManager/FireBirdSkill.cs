using System.Collections.Generic;

namespace BattleManager;

public class FireBirdSkill : GeneralSkill
{
	// RVA 0x10F2060
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		FireBird(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F2078
	private void FireBird(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		var c = new _003C_003Ec__DisplayClass1_0();
		c.targets = targets;
		c.owner = owner;
		c.skillData = skillData;
		// PORT-CHECK: pseudo-C loop head is garbled; no Dead check is visible in this copy of the loop (the b__0 copy has one)
		for (int i = 0; i < targets.Count; i++)
		{
			Battle battle = owner.Battle;
			Vector3 pos = c.owner.Transform.Position;
			Player player = c.owner.Player;
			Projectile bullet = battle.AddBullet(pos, player, c.skillData.BulletID, c.owner.MyBattleLine, null);
			c.owner.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)c.owner.ActorID, (float)c.targets[i].ActorID);
			bullet.InitProjectile(c.owner, c.targets[i], (eDamageType)c.skillData.BulletType);
		}
		if (c.skillData.SummonCount[0] < 2)
		{
			return;
		}
		int repeat = c.skillData.SummonCount[0];
		// PORT-CHECK: OnTime delegate target not visible in pseudo-C; assumed c.b__0
		OnTime task = new OnTime(c._003CFireBird_003Eb__0);
		TimerSystem ts = owner.Battle.TimerSystem;
		ts.AddTimer(1.5f, repeat - 1, task, owner);
	}

	// RVA 0x10F2520
	public FireBirdSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new FireBirdSkill: // compiler-generated closure <>c__DisplayClass1_0 (ctor 0x10F2518, <FireBird>b__0 0x10F2530)
	// compiler-generated closure <>c__DisplayClass1_0 (ctor 0x10F2518, <FireBird>b__0 0x10F2530)
	[System.Serializable]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public List<Actor> targets;

		public Actor owner;

		public DataSkill skillData;

		public _003C_003Ec__DisplayClass1_0()
		{
		}

		internal void _003CFireBird_003Eb__0()
		{
			for (int index = 0; index < targets.Count; index++)
			{
				if (!targets[index].Dead)
				{
					Battle battle = owner.Battle;
					Vector3 pos = owner.Transform.Position;
					Player player = owner.Player;
					Projectile bullet = battle.AddBullet(pos, player, skillData.BulletID, owner.MyBattleLine, null);
					owner.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)owner.ActorID, (float)targets[index].ActorID);
					bullet.InitProjectile(owner, targets[index], (eDamageType)skillData.BulletType);
				}
			}
		}
	}
	// @@end
}
