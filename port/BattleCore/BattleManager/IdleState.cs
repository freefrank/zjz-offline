
namespace BattleManager;

public class IdleState : FSMState
{
	private AttackComponent _attackComponent;

	private AttriComponent _attriComponent;

	// RVA 0x10F7D74
	public override void OnEnter()
	{
		_fsm.Owner.ChgActorState((ActorState)7);
		_attackComponent = _fsm.Owner.GetComponent<AttackComponent>(ComponentType.AttackComponent);
		_attriComponent = _fsm.Owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
	}

	// RVA 0x10F7E5C
	public override void OnUpdate()
	{
		if ((int)_attriComponent.Get((AttriType)0x4b) == 1)
		{
			return;
		}
		if ((int)_attriComponent.Get((AttriType)0x3c) == 1)
		{
			return;
		}
		if ((int)_attriComponent.Get((AttriType)0x35) == 1)
		{
			return;
		}
		if ((int)_attriComponent.Get((AttriType)0x46) == 1)
		{
			return;
		}
		System.Type nextType = null;
		if (_fsm.Owner.MyBattleLine != 2)
		{
			if ((int)_attriComponent.Get((AttriType)0x3f) != 4)
			{
				IArea area = _fsm.Owner.Player.Target.TeleportArea;
				Vector3 selfPos = _fsm.Owner.Transform.Position;
				if (area.IsInArea(selfPos))
				{
					_fsm.Owner.OnActorBreakout();
					nextType = typeof(IdleState);
				}
			}
		}
		if (nextType == null)
		{
			Actor target = _attackComponent.Target;
			bool needSense;
			if (target == null || target.Dead)
			{
				needSense = true;
			}
			else
			{
				needSense = target.MyBattleLine != _fsm.Owner.MyBattleLine || (int)target.ActorType == 5;
			}
			if (needSense)
			{
				target = _attackComponent.CanSenseTarget(null);
			}
			if (target != null)
			{
				if (_attackComponent.IsInAttackRange(target))
				{
					if (_attackComponent.CanAttack(target))
					{
						_attackComponent.SetTarget(target);
						_fsm.SetActiveState(typeof(AttackState));
					}
					// inlined TransformComponent.LookAt(target.Transform)
					_fsm.Owner.Transform.LookAt(target.Transform);
					return;
				}
			}
			if (_attriComponent.Get((AttriType)0x11) == 0f)
			{
				return;
			}
			nextType = typeof(MoveState);
		}
		FSMState state;
		if (_fsm.StateDict.TryGetValue(nextType, out state))
		{
			_fsm.SetActiveState(state);
		}
	}

	// RVA 0x10F83BC
	public IdleState()
	{
		_transitions = new List<FSMTransition>();
	}
}
