using System.Collections.Generic;

namespace BattleManager;

public class BounceArrow : TargetedProjectile
{
	protected int _hitCount;

	protected HashSet<Actor> _hitedActors;

	protected List<Actor> _candicates;

	// RVA 0xD34A20
	public BounceArrow(int bulletID) : base(default(int))
	{
		throw null;
	}

	// RVA 0xD34B38
	protected override void OnHitTarget(Actor target)
	{
		throw null;
	}

	// RVA 0xD34D44
	protected void FindNeastTarget()
	{
		throw null;
	}

	// RVA 0xD35948
	private int _003CFindNeastTarget_003Eb__5_0(Actor a, Actor b)
	{
		throw null;
	}
}
