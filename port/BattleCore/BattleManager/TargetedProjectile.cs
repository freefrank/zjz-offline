
namespace BattleManager;

public class TargetedProjectile : Projectile
{
	protected bool _needMove;

	protected Actor _currentTarget;

	protected float _duration;

	protected Vector3 _nextPosition;

	protected float _speed;

	protected float _impactY;

	public Actor CurrentTarget
	{
		// RVA 0x1138D1C
		get
		{
			throw null;
		}
	}

	// RVA 0x1138D24
	public override void FireToTarget(Actor target, Actor src)
	{
		throw null;
	}

	// RVA 0x1123BD4
	public TargetedProjectile(int bulletID)
	{
		throw null;
	}

	// RVA 0x1138DE0
	public override void InitProjectile(Actor caster, Actor target, eDamageType bulletType)
	{
		throw null;
	}

	// RVA 0x11394EC
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0x1139850
	protected virtual void Arrived()
	{
		throw null;
	}

	// RVA 0x1131C8C
	protected override void OnHitTarget(Actor target)
	{
		throw null;
	}

	// RVA 0x1138E30
	protected void InitMovement()
	{
		throw null;
	}
}
