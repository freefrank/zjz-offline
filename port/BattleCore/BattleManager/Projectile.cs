
namespace BattleManager;

public abstract class Projectile : ActorComponent
{
	protected DataProjectile _config;

	protected Actor _caster;

	protected IMovement _movement;

	protected DamageSource _damageSource;

	protected bool _dead;

	private float _weakDamage;

	private Battle _battle;

	public DataProjectile Config
	{
		// RVA 0xD4C004
		get
		{
			throw null;
		}
	}

	public int ActorID
	{
		// RVA 0xD4BFD4
		get
		{
			throw null;
		}
	}

	public Actor Caster
	{
		// RVA 0xD622B0
		get
		{
			throw null;
		}
	}

	public float WeakDamage
	{
		// RVA 0xD622B8
		get
		{
			throw null;
		}
	}

	public DamageSource DamageSource
	{
		// RVA 0xD622C0
		get
		{
			throw null;
		}
	}

	// RVA 0xD5380C
	public virtual void InitProjectile(Actor caster, Actor target, eDamageType bullettype)
	{
		throw null;
	}

	// RVA 0xD622C8
	public void SetAddHarm(float addHarm, eAttackType atcType)
	{
		throw null;
	}

	// RVA 0xD54188
	public void Destroy()
	{
		throw null;
	}

	// RVA 0xD545B8
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD62338
	public virtual void FireToTarget(Actor target, Actor src)
	{
		throw null;
	}

	// RVA 0xD6233C
	protected virtual void OnHitTarget(Actor target)
	{
		throw null;
	}

	// RVA 0xD53670
	protected Projectile()
	{
		throw null;
	}
}
