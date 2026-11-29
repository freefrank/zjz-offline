using System.Collections.Generic;

namespace BattleManager;

public class MissileSkill : SkillBase
{
	// RVA 0xD4BAF0
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		Missile(_owner, _skillTargetList, _data);
	}

	// RVA 0xD4BB08
	private void Missile(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 c0 = new _003C_003Ec__DisplayClass1_0();
		c0.owner = owner;
		c0.skillData = skillData;
		DYLog.Log("NNNN连发。");
		// PORT-CHECK: loop condition was dropped by the decompiler; read as index < targets.Count (get_Count is called every iteration)
		for (int index = 0; index < targets.Count; index++)
		{
			_003C_003Ec__DisplayClass1_1 c1 = new _003C_003Ec__DisplayClass1_1();
			c1.CS_0024_003C_003E8__locals1 = c0;
			c1.atarget = targets[index];
			Actor timerOwner = c1.CS_0024_003C_003E8__locals1.owner;
			OnTime task = new OnTime(c1._003CMissile_003Eb__0);
			timerOwner.AddTimer((float)index * 0.15f, 1, task);
		}
	}

	// RVA 0xD4BCE8
	public MissileSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new MissileSkill: private sealed class _003C_003Ec__DisplayClass1_0
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public DataSkill skillData;

		// RVA 0xD4BCC8 (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}
	}

	private sealed class _003C_003Ec__DisplayClass1_1
	{
		public Actor atarget;

		public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;

		// RVA 0xD4BCD0 (.ctor)
		public _003C_003Ec__DisplayClass1_1()
		{
		}

		// RVA 0xD4BCF0
		public void _003CMissile_003Eb__0()
		{
			if (atarget.Dead)
			{
				return;
			}
			Battle battle = CS_0024_003C_003E8__locals1.owner.Battle;
			Vector3 pos = CS_0024_003C_003E8__locals1.owner.Transform.Position;
			Player player = CS_0024_003C_003E8__locals1.owner.Player;
			Projectile bullet = battle.AddBullet(pos, player, CS_0024_003C_003E8__locals1.skillData.BulletID, CS_0024_003C_003E8__locals1.owner.MyBattleLine, null);
			CS_0024_003C_003E8__locals1.owner.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)CS_0024_003C_003E8__locals1.owner.ActorID, (float)atarget.ActorID);
			bullet.InitProjectile(CS_0024_003C_003E8__locals1.owner, atarget, (eDamageType)CS_0024_003C_003E8__locals1.skillData.BulletType);
		}
	}
	// @@end
}
