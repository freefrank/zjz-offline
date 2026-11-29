using System.Collections.Generic;

namespace BattleManager;

public class RangeHarm : TargetedProjectile
{
	protected List<Actor> candidates;

	// RVA 0x1123B10
	public RangeHarm(int bulletID) : base(default(int))
	{
		throw null;
	}

	// RVA 0x1123C70
	protected override void OnHitTarget(Actor target)
	{
		throw null;
	}
}
