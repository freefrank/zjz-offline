
namespace BattleManager;

public class MoveState : FSMState
{
	private Vector3 _tmpDes;

	private AttackComponent _attackComponent;

	private MovementComponent _moveComponent;

	private AttriComponent _attriComponent;

	private Vector3 _center;

	private Player _targetPlayer;

	private Actor _senseTarget;

	private float _changeTargetThre;

	private bool _needChange;

	private Timer _changeTargetTask;

	// RVA 0xD4C32C
	public override void OnEnter()
	{
		base.OnEnter();
		Owner.ChgActorState((ActorState)1);
		_changeTargetTask = Owner.AddTimer(_changeTargetThre, 10000, new OnTime(_003COnEnter_003Eb__10_0));
		int line = Owner.MyBattleLine;
		int playerIdx = (int)Owner.Player.EnemyGroup + line * 2;
		if (Owner.Battle.GameMode == eGameMode.Crowded)
		{
			playerIdx = (int)Owner.Player.EnemyGroup;
			int lineMul;
			if (line == 2)
			{
				lineMul = 2;
			}
			else
			{
				lineMul = Owner.Battle.LineCapacity;
			}
			playerIdx = playerIdx + lineMul * line;
		}
		_targetPlayer = Owner.Battle.GetPlayer(playerIdx + -1);
		// IArea slot 0 = GetCenter
		_center = _targetPlayer.TeleportArea.GetCenter();
		Vector3 ownerPosY = Owner.Transform.Position;
		Vector3 ownerPosZ = Owner.Transform.Position;
		// PORT-CHECK: rt_da5bb8(x, y, z, &out) read as the Vector3(x, y, z) constructor; args decompiled as (center.X, ownerPos.Y, ownerPos.Z)
		_tmpDes = new Vector3(_center.X, ownerPosY.Y, ownerPosZ.Z);
		_attackComponent = Owner.GetComponent<AttackComponent>(ComponentType.AttackComponent);
		_moveComponent = Owner.GetComponent<MovementComponent>(ComponentType.MovementComponent);
		_attriComponent = Owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
	}

	// RVA 0xD4C77C
	public override void OnUpdate()
	{
		base.OnUpdate();
		// the original falls through into the body of checkMoveState
		checkMoveState();
	}

	// RVA 0xD4CE8C
	public override void OnExit()
	{
		Owner.OnActorStopMove();
		_changeTargetTask.DeposeTimer();
		_changeTargetTask = null;
		_senseTarget = null;
	}

	// RVA 0xD4C7A4
	private void checkMoveState()
	{
		Actor tgt = null;
		Actor cand;
		Vector3 diff;
		Vector3 dest;
		float stopDis;
		if (Owner.MyBattleLine != 2)
		{
			if ((int)_attriComponent.Get((AttriType)0x3f) != 4)
			{
				// IArea slot 2 = IsInArea
				if (_targetPlayer.TeleportArea.IsInArea(Owner.Transform.Position))
				{
					Owner.OnActorBreakout();
					_fsm.SetActiveState(typeof(IdleState));
					return;
				}
			}
		}
		// LAB_00e4c964
		if (_senseTarget == null || _senseTarget.Dead)
		{
			goto findNew;
		}
		if (_senseTarget.MyBattleLine != Owner.MyBattleLine)
		{
			goto findNew;
		}
		if (_senseTarget.ActorType == (ActorType)5)
		{
			goto findNew;
		}
		if (!_attackComponent.isValidTarget(_senseTarget))
		{
			goto findNew;
		}
		if (_needChange == false)
		{
			goto keepTarget;
		}
		cand = _attackComponent.CanSenseTarget(_moveComponent.ExcludedActors);
		if (cand == null)
		{
			goto keepTarget;
		}
		diff = cand.Transform.Position - _senseTarget.Transform.Position;
		// rt_da6824 is Vector3.LengthSquared (Vector3.LengthSquared 0xAB79B0 tail-branches to 0xDA6824; Length 0xAB79A8 goes to 0xDA8B08), so the threshold is compared against the squared distance
		if (diff.LengthSquared() < 1.0f)
		{
			goto keepTarget;
		}
		_senseTarget = cand;
		_needChange = false;
		tgt = cand;
		goto haveTarget;
		findNew:
		// LAB_00e4cb30
		cand = _attackComponent.CanSenseTarget(_moveComponent.ExcludedActors);
		if (cand == null)
		{
			_senseTarget = null;
			goto noTarget;
		}
		_senseTarget = cand;
		_moveComponent.SenseTarget = cand;
		keepTarget:
		// LAB_00e4cb80
		tgt = _senseTarget;
		if (tgt != null)
		{
			goto haveTarget;
		}
		noTarget:
		{
			Actor mover = Owner;
			diff = mover.Transform.Position - _center;
			// rt_da6824 is Vector3.LengthSquared (see above)
			if (diff.LengthSquared() <= 150.0f)
			{
				dest = _center;
			}
			else
			{
				dest = _tmpDes;
			}
			stopDis = 0.0f;
			mover.OnActorMovement(dest, stopDis);
			return;
		}
		haveTarget:
		// LAB_00e4cb8c
		if (_attackComponent.IsInAttackRange(tgt))
		{
			_attackComponent.SetTarget(_senseTarget);
			Owner.Transform.LookAt(_senseTarget.Transform);
			bool canAttack = _attackComponent.CanAttack(_senseTarget);
			FiniteStateMachine fsm = _fsm;
			if (!canAttack)
			{
				fsm.SetActiveState(typeof(IdleState));
			}
			else
			{
				fsm.SetActiveState(typeof(AttackState));
			}
			return;
		}
		{
			Actor mover2 = Owner;
			dest = _senseTarget.Transform.Position;
			stopDis = _attackComponent.AttackRange;
			stopDis = stopDis + -0.2f;
			mover2.OnActorMovement(dest, stopDis);
		}
	}

	// RVA 0xD4CEFC
	public MoveState()
	{
		_changeTargetThre = 0.5f;
		_needChange = true;
		_transitions = new System.Collections.Generic.List<FSMTransition>();
	}

	// RVA 0xD4CF14
	private void _003COnEnter_003Eb__10_0()
	{
		_needChange = true;
	}
}
