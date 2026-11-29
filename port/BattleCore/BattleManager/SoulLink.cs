using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class SoulLink : TargetedProjectile
{
	protected List<Actor> _candicates;

	// RVA 0x1131A58
	public SoulLink(int bulletID, List<Actor> targets = default) : base(default(int))
	{
		throw null;
	}

	// RVA 0x1131AFC
	protected override void OnHitTarget(Actor target)
	{
		throw null;
	}
}
