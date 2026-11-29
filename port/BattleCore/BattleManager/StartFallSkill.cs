using System.Collections.Generic;

namespace BattleManager;

public class StartFallSkill : SkillBase
{
	// RVA 0x1132C40
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		StartFall(_owner, _skillTargetList, _data);
	}

	// RVA 0x1132C58
	private void StartFall(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.targets = targets;
		closure.owner = owner;
		closure.skillData = skillData;
		DYLog.Log("流星一颗颗");
		int count = closure.targets.Count;
		Actor actor = closure.owner;
		int totalCount = closure.targets.Count;
		OnTime task = new OnTime(closure._003CStartFall_003Eb__0);
		// PORT-CHECK: original inlines TimerSystem.AddTimer (new Timer(1f / (float)count, totalCount, timeSinceStart, task, actor) + _timerList.Add); private fields, so go through AddTimer
		actor.Battle.TimerSystem.AddTimer(1.0f / (float)count, totalCount, task, actor);
	}

	// RVA 0x1130E7C
	public StartFallSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}

	// @@new StartFallSkill: private sealed class _003C_003Ec__DisplayClass1_0
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public List<Actor> targets;

		public Actor owner;

		public DataSkill skillData;

		// RVA 0x1132DFC (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x1132E04
		public void _003CStartFall_003Eb__0()
		{
			if (targets.Count < 1)
			{
				return;
			}
			Actor first = targets[0];
			if (!first.Dead)
			{
				if (owner.MyBattleLine == first.MyBattleLine)
				{
					Battle battle = owner.Battle;
					Vector3 pos = owner.Transform.Position;
					Player player = owner.Player;
					Projectile bullet = battle.AddBullet(pos, player, skillData.BulletID, owner.MyBattleLine, null);
					owner.OnActorCreateBulletEvent(bullet.ActorID, bullet.Config.id, (float)owner.ActorID, (float)first.ActorID);
					bullet.InitProjectile(owner, first, (eDamageType)skillData.BulletType);
				}
			}
			// inlined List<Actor>.RemoveAt(0)
			targets.RemoveAt(0);
		}
	}
	// @@end
}
