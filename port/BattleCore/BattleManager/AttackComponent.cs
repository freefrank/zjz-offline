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
			float v = _attriComponent.Get((AttriType)0x6d);
			// original is Math.Max(v, -90f): arm64 fmax (the pseudo-C shows it as a compare)
			v = MonoMath.Max(v, -90.0f);
			return _frontSwing / (v * 0.01f + 1.0f);
		}
	}

	public float TotalSwing
	{
		// RVA 0xBF1B64
		get
		{
			float v = _attriComponent.Get((AttriType)0x6d);
			v = MonoMath.Max(v, -90.0f);
			return _totalSwing / (v * 0.01f + 1.0f);
		}
	}

	public Actor Target
	{
		// RVA 0xBF1BC4
		get
		{
			return _target;
		}
	}

	public float AttackRange
	{
		// RVA 0xBF1BCC
		get
		{
			return _attackRange;
		}
	}

	// RVA 0xBF1BD4
	public override void Init()
	{
		_sceneRange = 13.0f;
		_attackRange = _attriComponent.GetRawData((AttriType)0xd);
		DataUnit data = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		_frontSwing = data.DmgPt;
		data = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		_totalSwing = data.BackSw + _frontSwing;
		_aiComponent = _actor.GetComponent<AIComponent>(ComponentType.AIComponent);
		_sceneRangeSqr = _sceneRange * _sceneRange;
		_attackRangeSqr = _attackRange * _attackRange;
		_actor.ActorFocusStateChangeEvent += new ActorFocusStateChangeHandler(OnActorFocusStateChangeEvent);
		_actor.ActorChangeOwnerEvent += new ActorChangeOwnerEventHandler(ResetTarget);
		_transform = _actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
	}

	// RVA 0xBF1E20
	public void ResetTarget()
	{
		_target = null;
	}

	// RVA 0xBF1E70
	public override void Start()
	{
		_neighbour = _actor.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent);
		_attriComponent = _actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
	}

	// RVA 0xBF1F08
	public override void Update(float deltaTime)
	{

	}

	// RVA 0xBF1F0C
	public Actor CanSenseTarget(List<int> excludedActors = default)
	{
		// NOTE: the pseudo-C of this method lost several tests (null / self / dead / battle-line skips and the loop
		// exit); this body was rebuilt from the arm64 disassembly (0xBF1F0C..0xBF2570).
		// distance helpers below are the inlined Vector3 (v - zero) squared-length at RVA 0xDA6824: (x*x + y*y) + z*z
		// PORT-CHECK: rt_da6824 (RVA 0xDA6824) assumed to be (v - Vector3.zero) squared length; verified from its disassembly, zero static assumed (0,0,0)
		Actor best = null;            // [sp+0x20]
		Actor fallback = null;        // x26: last Actor of ActorType 5 seen
		float bestDist = float.PositiveInfinity;   // s10
		float bestHp = float.PositiveInfinity;     // [sp+8]
		float prio = 0.0f;            // s15
		List<Actor> enemies = _neighbour.EnemyNeighbours;
		bool noMiss;
		if (_attriComponent.Get((AttriType)0x55) <= 0.0f)
		{
			noMiss = true;
		}
		else
		{
			int roll = _actor.Battle.random.Range(0, 100);
			noMiss = _attriComponent.Get((AttriType)0x55) <= (float)roll;
		}
		if ((int)_attriComponent.Get((AttriType)0x45) != 0)
		{
			return null;
		}
		for (int index = 0; index < enemies.Count; index++)
		{
			Actor item = enemies[index];
			if (item == null)
			{
				continue;
			}
			if (_actor == item)
			{
				continue;
			}
			if (item.Dead)
			{
				continue;
			}
			if (item.MyBattleLine != _actor.MyBattleLine)
			{
				continue;
			}
			if (excludedActors != null && excludedActors.Contains(item.ActorID))
			{
				continue;
			}
			ActorType itemType = item.ActorType;
			Actor oldFallback = fallback;
			if (itemType == (ActorType)5)
			{
				fallback = item;
			}
			if (_actor.ActorType == (ActorType)5)
			{
				if (!noMiss)
				{
					AttriComponent itemAttri = item.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					UnitConfig unitConfig = DataBaseConfig<UnitConfig>.Instance;
					float unitId = itemAttri.Get((AttriType)0x1c);
					DataUnit unit = unitConfig.GetData((int)unitId);
					if (unit.IfHero == 1)
					{
						best = item;
						break;
					}
				}
				float mode = _attriComponent.Get((AttriType)0x47);
				float itemPrio = item.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0xa);
				fallback = oldFallback;
				if (best == null)
				{
					prio = itemPrio;
				}
				Vector3 diff = _transform.Position - item.Transform.Position;
				float dist = (diff.X * diff.X + diff.Y * diff.Y) + diff.Z * diff.Z;
				if (itemType == (ActorType)5)
				{
					fallback = item;
					continue;
				}
				if (!isInSenceRange(item))
				{
					continue;
				}
				if (!isValidTarget(item))
				{
					continue;
				}
				if (!IsInAttackRange(item))
				{
					continue;
				}
				int modeInt = (int)mode;
				if (modeInt == 2)
				{
					float hp = item.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)1);
					if (hp < bestHp)
					{
						best = item;
						bestHp = hp;
					}
				}
				else if (modeInt == 1)
				{
					if (prio == itemPrio)
					{
						if (dist < bestDist)
						{
							best = item;
							bestDist = dist;
						}
					}
					else if (prio < itemPrio)
					{
						best = item;
						prio = itemPrio;
						bestDist = dist;
					}
				}
				else if (modeInt == 0)
				{
					if (prio == itemPrio)
					{
						if (dist < bestDist)
						{
							best = item;
							bestDist = dist;
						}
					}
					else if (prio > itemPrio)
					{
						best = item;
						prio = itemPrio;
						bestDist = dist;
					}
				}
			}
			else
			{
				if (itemType == (ActorType)5)
				{
					fallback = item;
					continue;
				}
				if (!isInSenceRange(item))
				{
					continue;
				}
				if (!isValidTarget(item))
				{
					continue;
				}
				Vector3 diff = _transform.Position - item.Transform.Position;
				float dist = (diff.X * diff.X + diff.Y * diff.Y) + diff.Z * diff.Z;
				if (dist < bestDist)
				{
					best = item;
					bestDist = dist;
				}
			}
		}
		return best == null ? fallback : best;
	}

	// RVA 0xBF2804
	public bool IsInAttackRange(Actor other)
	{
		if (other.MyBattleLine != _actor.MyBattleLine)
		{
			return false;
		}
		float otherRadius = other.Transform.Radius;
		float selfRadius = _actor.Transform.Radius;
		Vector3 diff = other.Transform.Position - _actor.Transform.Position;
		// Vector3 (v - zero) length at RVA 0xDA8B08: sqrt((x*x + y*y) + z*z)
		// PORT-CHECK: 0.04f constant read as float from the pseudo-C (not verified in the literal pool)
		float len = System.MathF.Sqrt((diff.X * diff.X + diff.Y * diff.Y) + diff.Z * diff.Z);
		return len <= otherRadius + selfRadius + _attackRange + 0.04f;
	}

	// RVA 0xBF2A24
	public void SetCD()
	{
		_isInCD = true;
	}

	// RVA 0xBF2A30
	public void ResetCD()
	{
		_isInCD = false;
	}

	// RVA 0xBF2A38
	public bool CanAttack(Actor other)
	{
		if (!_isInCD)
		{
			return !other.Dead;
		}
		return false;
	}

	// RVA 0xBF2A84
	public void Attack(Actor other)
	{
		if (other != null && !other.Dead && IsInAttackRange(other))
		{
			// the original stores _actor into field +0x28 of other's FocusComponent (AckSource)
			other.GetComponent<FocusComponent>(ComponentType.ForcusComponent).AckSource = _actor;
			NormalAttack(other);
			_isInCD = true;
		}
	}

	// RVA 0xBF2B34
	public void NormalAttack(Actor other)
	{
		DataUnit unitData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		if (unitData.WeaponType == 2)
		{
			if (_attriComponent.Get((AttriType)0x5c) != 0.0f)
			{
				_attriComponent.Set((AttriType)0x5c, 0.0f);
			}
			unitData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
			int bulletID = unitData.MissileLeart;
			ProjectileAttack(_target, bulletID);
		}
		else
		{
			int actorID = other.DataID;
			Vector3 pos = _actor.Transform.Position;
			_actor.OnActorStartAttackEvent(actorID, pos);
			DamageSource beforeHurt = new DamageSource(_actor, 1.0f, (eDamageType)1);
			other.OnActorBeforeHurtEvent(beforeHurt);
			if ((int)_attriComponent.Get((AttriType)0x3c) == 0)
			{
				if ((int)_attriComponent.Get((AttriType)0x4b) == 0)
				{
					DamageSource underAttack = new DamageSource(_actor, 1.0f, (eDamageType)1);
					other.OnActorUnderAttackEvent(underAttack);
				}
			}
		}
		int buffAtkCount = (int)_attriComponent.Get((AttriType)0x38);
		if (buffAtkCount != -1)
		{
			DYLog.Log(string.Concat("攻击前的BUFF攻击次数：", (object)buffAtkCount));
			_attriComponent.Add((AttriType)0x38, 1.0f);
		}
	}

	// RVA 0xBF1E28
	public void SetTarget(Actor target)
	{
		if (target != null && !target.Dead)
		{
			target.OnActorBecomeFocusEvent(_actor);
		}
		_target = target;
	}

	// RVA 0xBF31A8
	public float GetAtkInterval()
	{
		float v = _attriComponent.Get((AttriType)0x6d);
		v = MonoMath.Max(v, -90.0f);
		float raw = _attriComponent.GetRawData((AttriType)9);
		float front = _frontSwing;
		float interval = raw / (v * 0.01f + 1.0f);
		_attackInterval = interval;
		if (!(interval > front))
		{
			interval = front + 0.05f;
			_attackInterval = interval;
		}
		return interval;
	}

	// RVA 0xBF26C4
	public bool isValidTarget(Actor other)
	{
		AttriComponent attri = other.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float invincible = attri.Get((AttriType)0x33);
		float hide = attri.Get((AttriType)0x35);
		float spellImmunity = attri.Get((AttriType)0x34);
		float atkType = _attriComponent.Get((AttriType)0x3e);
		return (hide < 1.0f && invincible < 1.0f) && (spellImmunity < 1.0f || (int)atkType != 3);
	}

	// RVA 0xBF2574
	private bool isInSenceRange(Actor other)
	{
		Vector3 diff = other.Transform.Position - _actor.Transform.Position;
		float sqr = (diff.X * diff.X + diff.Y * diff.Y) + diff.Z * diff.Z;
		return sqr <= _sceneRangeSqr;
	}

	// RVA 0xBF2E78
	private void ProjectileAttack(Actor other, int bulletID)
	{
		if (other.Dead)
		{
			return;
		}
		DataProjectile bulletCfg = DataBaseConfig<ProjectileConfig>.Instance.GetData(bulletID);
		int effectID = bulletCfg.UnitEffect;
		if (effectID != 0)
		{
			_actor.OnActorCreateEffectEvent(_actor.ActorID, effectID, _actor.Transform.Position, 0.0f);
		}
		Projectile projectile = _actor.Battle.AddBullet(_actor.Transform.Position, _actor.Player, bulletID, _actor.MyBattleLine, null);
		int projectileActorID = projectile.ActorID;
		DataProjectile cfg = projectile.Config;
		_actor.OnActorCreateBulletEvent(projectileActorID, cfg.id, (float)_actor.ActorID, (float)other.ActorID);
		projectile.InitProjectile(_actor, other, (eDamageType)1);
	}

	// RVA 0xBF33C0
	private void OnActorFocusStateChangeEvent()
	{
		if (_target == null || isValidTarget(_target))
		{
			return;
		}
		_target = null;
		FiniteStateMachine fsm = _actor.GetComponent<AIComponent>(ComponentType.AIComponent).FSM;
		FSMState idle = null;
		if (fsm.StateDict.TryGetValue(typeof(IdleState), out idle))
		{
			fsm.SetActiveState(idle);
		}
	}

	// RVA 0xBE96F8
	public AttackComponent()
	{
		// empty: the original constructor only returns
	}

	// @@new AttackComponent: // AttackState writes/reads these protected members of AttackComponent directly in the original
	// AttackState writes/reads these protected members of AttackComponent directly in the original
	internal void AttackState_SetTargetRaw(Actor t)
	{
		_target = t;
	}
	internal void AttackState_SetInCD(bool v)
	{
		_isInCD = v;
	}
	internal Actor AttackState_GetActorRaw()
	{
		return _actor;
	}
	// @@end
}
