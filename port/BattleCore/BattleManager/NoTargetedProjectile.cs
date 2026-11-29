using System.Collections.Generic;

namespace BattleManager;

public class NoTargetedProjectile : Projectile
{
	protected float _duration;

	protected Vector3 _dir;

	private List<int> _harmedActorIDs;

	private int _hitFriendNum;

	// RVA 0xD535AC
	public NoTargetedProjectile(int bulletID)
	{
		throw null;
	}

	// RVA 0xD53780
	public override void InitProjectile(Actor caster, Actor target, eDamageType bulletType)
	{
		throw null;
	}

	// RVA 0xD53B78
	protected void InitMovement(Actor caster)
	{
		throw null;
	}

	// RVA 0xD54074
	protected virtual void Arrived()
	{
		throw null;
	}

	// RVA 0xD54194
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD545BC
	private List<Actor> CheckTarget()
	{
		throw null;
	}

	// RVA 0xD54724
	private bool CheckAttri(Actor aCandidate, int[] attribute, int[] checkCon, float[] checkNum)
	{
		throw null;
	}
}
