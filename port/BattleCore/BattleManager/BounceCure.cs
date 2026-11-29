using System.Collections.Generic;

namespace BattleManager;

public class BounceCure : TargetedProjectile
{
	protected int _hitCount;

	protected HashSet<Actor> _hitedActors;

	protected List<Actor> _candicates;

	// RVA 0xD35B20
	public BounceCure(int bulletID) : base(default(int))
	{
		throw null;
	}

	// RVA 0xD35C38
	protected override void OnHitTarget(Actor target)
	{
		throw null;
	}

	// RVA 0xD35DB0
	protected void FindNeastTarget()
	{
		throw null;
	}
}
