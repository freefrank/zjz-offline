using System.Collections.Generic;

namespace BattleManager;

public class SoulAttackSkill : SkillBase
{
	// RVA 0x1131514
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		SoulAttack(_owner, _skillTargetList, _data);
	}

	// RVA 0x113152C
	private void SoulAttack(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 c0 = new _003C_003Ec__DisplayClass1_0();
		c0.owner = owner;
		c0.skillData = skillData;
		c0.owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x28, 1.0f);
		DYLog.Log("biu biu biu,6连发。");
		// PORT-CHECK: loop condition was dropped by the decompiler; read as index < targets.Count (get_Count is called every iteration)
		for (int index = 0; index < targets.Count; index++)
		{
			_003C_003Ec__DisplayClass1_1 c1 = new _003C_003Ec__DisplayClass1_1();
			c1.CS_0024_003C_003E8__locals1 = c0;
			c1.atarget = targets[index];
			Actor timerOwner = c1.CS_0024_003C_003E8__locals1.owner;
			OnTime task = new OnTime(c1._003CSoulAttack_003Eb__0);
			timerOwner.AddTimer((float)index * 0.15f, 1, task);
		}
	}

	// RVA 0x1130E74
	public SoulAttackSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}

	// @@new SoulAttackSkill: private sealed class _003C_003Ec__DisplayClass1_0
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public DataSkill skillData;

		// RVA 0x1131744 (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}
	}

	private sealed class _003C_003Ec__DisplayClass1_1
	{
		public Actor atarget;

		public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;

		// RVA 0x113174C (.ctor)
		public _003C_003Ec__DisplayClass1_1()
		{
		}

		// RVA 0x1131754
		public void _003CSoulAttack_003Eb__0()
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
			// PORT-CHECK: decompiler output after the null-check of CS$<>8__locals1 is garbled (TargetedProjectile ctor text); read as the InitProjectile virtual call
			bullet.InitProjectile(CS_0024_003C_003E8__locals1.owner, atarget, (eDamageType)CS_0024_003C_003E8__locals1.skillData.BulletType);
		}
	}
	// @@end
}
