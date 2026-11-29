using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class AttackComponent : ActorComponent
{
	protected float _sceneRange;

	protected float _sceneRangeSqr;

	protected float _attackRange;

	protected float _attackRangeSqr;

	protected float _frontSwing;

	protected float _totalSwing;

	protected bool _isInCD;

	protected Actor _target;

	protected AttriComponent _attriComponent;

	protected NeighbourComponent _neighbour;

	protected AIComponent _aiComponent;

	protected float _attackInterval;

	public float FrontSwing
	{
		// RVA 0xBF1B04
		get
		{
			throw null;
		}
	}

	public float TotalSwing
	{
		// RVA 0xBF1B64
		get
		{
			throw null;
		}
	}

	public Actor Target
	{
		// RVA 0xBF1BC4
		get
		{
			throw null;
		}
	}

	public float AttackRange
	{
		// RVA 0xBF1BCC
		get
		{
			throw null;
		}
	}

	// RVA 0xBF1BD4
	public override void Init()
	{
		throw null;
	}

	// RVA 0xBF1E20
	public void ResetTarget()
	{
		throw null;
	}

	// RVA 0xBF1E70
	public override void Start()
	{
		throw null;
	}

	// RVA 0xBF1F08
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xBF1F0C
	public Actor CanSenseTarget(List<int> excludedActors = default)
	{
		throw null;
	}

	// RVA 0xBF2804
	public bool IsInAttackRange(Actor other)
	{
		throw null;
	}

	// RVA 0xBF2A24
	public void SetCD()
	{
		throw null;
	}

	// RVA 0xBF2A30
	public void ResetCD()
	{
		throw null;
	}

	// RVA 0xBF2A38
	public bool CanAttack(Actor other)
	{
		throw null;
	}

	// RVA 0xBF2A84
	public void Attack(Actor other)
	{
		throw null;
	}

	// RVA 0xBF2B34
	public void NormalAttack(Actor other)
	{
		throw null;
	}

	// RVA 0xBF1E28
	public void SetTarget(Actor target)
	{
		throw null;
	}

	// RVA 0xBF31A8
	public float GetAtkInterval()
	{
		throw null;
	}

	// RVA 0xBF26C4
	public bool isValidTarget(Actor other)
	{
		throw null;
	}

	// RVA 0xBF2574
	private bool isInSenceRange(Actor other)
	{
		throw null;
	}

	// RVA 0xBF2E78
	private void ProjectileAttack(Actor other, int bulletID)
	{
		throw null;
	}

	// RVA 0xBF33C0
	private void OnActorFocusStateChangeEvent()
	{
		throw null;
	}

	// RVA 0xBE96F8
	public AttackComponent()
	{
		throw null;
	}
}
