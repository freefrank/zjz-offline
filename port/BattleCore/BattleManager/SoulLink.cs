using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class SoulLink : TargetedProjectile
{
	protected List<Actor> _candicates;

	// RVA 0x1131A58
	public SoulLink(int bulletID, List<Actor> targets = default) : base(default(int))
	{
		// PORT-CHECK: the skeleton initializer is `: base(default(int))`, which calls TargetedProjectile(0); the original passes bulletID (TargetedProjectile(bulletID)). The skeleton line must be `: base(bulletID)`.
		_config = DataBaseConfig<ProjectileConfig>.Instance.GetData(bulletID);
		float spd = _config.speed;
		_candicates = targets;
		_speed = spd;
	}

	// RVA 0x1131AFC
	protected override void OnHitTarget(Actor target)
	{
		base.OnHitTarget(target);
		if (_candicates.Count < 1)
		{
			Arrived();
			return;
		}
		Actor caster = _caster;
		int bulletGuid = _actor.ActorID;
		int defID = _candicates[0].ActorID;
		caster.OnActorBulletChgTargetEvent(bulletGuid, defID);
		FireToTarget(_candicates[0], _caster);
		_candicates.RemoveAt(0);
	}
}
