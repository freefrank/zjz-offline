
namespace BattleManager;

public class AttackState : FSMState
{
	private Timer _attackEndTask;

	private Timer _skillEndTask;

	private Timer _attackIntervalTask;

	private Timer _attackSuccess;

	private Timer _skillSuccess;

	private AttackComponent _attackComponent;

	private SkillComponent _skillComponent;

	private AttriComponent _attriComponent;

	// RVA 0xBF3500
	public override void OnEnter()
	{
		base.OnEnter();
		Owner.ChgActorState((ActorState)2);
		_attackComponent = Owner.GetComponent<AttackComponent>(ComponentType.AttackComponent);
		_attriComponent = Owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float atkInterval = _attackComponent.GetAtkInterval();
		float frontSwing = _attackComponent.FrontSwing;
		_attackSuccess = Owner.AddTimer(frontSwing, 1, new OnTime(attack));
		float endTime = MathHelper.Min(_attackComponent.TotalSwing, atkInterval);
		_attackEndTask = Owner.AddTimer(endTime, 1, new OnTime(attackEnd));
		if (_attackIntervalTask != null)
		{
			_attackIntervalTask.DeposeTimer();
			_attackIntervalTask = null;
		}
		_attackIntervalTask = Owner.AddTimer(atkInterval, 1, new OnTime(_003COnEnter_003Eb__8_0));
		_attriComponent.SubTmpAtkAttris();
		// PORT-CHECK: the pseudo-C shows Actor.OnActorBeforeSwingEvent() inlined (delegate list invoke of ActorBeforeSwingEvent); written as the call
		Owner.OnActorBeforeSwingEvent();
	}

	// RVA 0xBF3900
	public override void OnExit()
	{
		if (_attackEndTask != null)
		{
			_attackEndTask.DeposeTimer();
			_attackEndTask = null;
		}
		if (_attackSuccess != null)
		{
			_attackSuccess.DeposeTimer();
			_attackSuccess = null;
		}
		if (_skillSuccess != null)
		{
			_skillSuccess.DeposeTimer();
			_skillSuccess = null;
		}
		if (_skillEndTask != null)
		{
			_skillEndTask.DeposeTimer();
			_skillEndTask = null;
		}
	}

	// RVA 0xBF396C
	public override bool OnMessage(FSMMessage message)
	{
		if (message.MessageType != FSMMessageType.CastSkill || message == null)
		{
			return false;
		}
		CastSkillMessage castMsg = message as CastSkillMessage;
		if (castMsg == null)
		{
			return false;
		}
		DataSkill skillData = SkillConfig.Instance.GetData(castMsg.SkillID);
		_skillComponent = Owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		// PORT-CHECK: OnTime delegate targets are not visible in the pseudo-C; recovered from the MethodInfo loads in the arm64 code (attack/attackEnd/castSkill/castEnd/<OnMessage>b__10_0)
		if (skillData.BulletType == 3)
		{
			if (_attackEndTask != null)
			{
				_attackEndTask.DeposeTimer();
				_attackEndTask = null;
			}
			if (_attackSuccess != null)
			{
				_attackSuccess.DeposeTimer();
				_attackSuccess = null;
			}
			int swingAni = skillData.SwingAni;
			Owner.ChgActorState(swingAni == 2 ? (ActorState)0xB : (ActorState)2);
			_skillSuccess = Owner.AddTimer(_attackComponent.FrontSwing, 1, new OnTime(castSkill));
			_skillEndTask = Owner.AddTimer(_attackComponent.TotalSwing, 1, new OnTime(attackEnd));
			return true;
		}
		int swing = skillData.SwingAni;
		if (swing == 1)
		{
			if (_attackEndTask != null)
			{
				_attackEndTask.DeposeTimer();
				_attackEndTask = null;
			}
			if (_attackSuccess != null)
			{
				_attackSuccess.DeposeTimer();
				_attackSuccess = null;
			}
			Owner.ChgActorState((ActorState)4);
			_attackComponent.AttackState_SetInCD(true);
			_skillSuccess = Owner.AddTimer(_skillComponent.FrontSwing, 1, new OnTime(castSkill));
			_skillEndTask = Owner.AddTimer(_skillComponent.TotalSwing, 1, new OnTime(_003COnMessage_003Eb__10_0));
			return true;
		}
		if (swing == 3)
		{
			Owner.ChgActorState((ActorState)0xB);
			_skillSuccess = Owner.AddTimer(_attackComponent.FrontSwing, 1, new OnTime(castSkill));
			Timer endTimer = Owner.AddTimer(_attackComponent.TotalSwing, 1, new OnTime(castEnd));
			Timer oldAttackEnd = _attackEndTask;
			_skillEndTask = endTimer;
			if (oldAttackEnd != null)
			{
				oldAttackEnd.DeposeTimer();
				_attackEndTask = null;
			}
			if (_attackSuccess == null)
			{
				return true;
			}
			_attackSuccess.DeposeTimer();
			_attackSuccess = null;
			return true;
		}
		if (swing != 2)
		{
			_skillComponent.CastSkill();
			return true;
		}
		Owner.ChgActorState((ActorState)0xB);
		_skillSuccess = Owner.AddTimer(_attackComponent.FrontSwing, 1, new OnTime(castSkill));
		_skillEndTask = Owner.AddTimer(_attackComponent.TotalSwing, 1, new OnTime(castEnd));
		return true;
	}

	// RVA 0xBF3FCC
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (_attackComponent.Target != null)
		{
			Actor curTarget = _attackComponent.Target;
			GroupDef targetGroup = curTarget.Player.MyGroup;
			GroupDef ownGroup = Owner.Player.MyGroup;
			if (targetGroup != ownGroup)
			{
				if (!_attackComponent.Target.Dead)
				{
					return;
				}
				if ((int)Owner.CurrentState != 2)
				{
					return;
				}
				_attackComponent.AttackState_SetTargetRaw(null);
				_attackComponent.AttackState_SetInCD(false);
				_attackIntervalTask.DeposeTimer();
				_attackIntervalTask = null;
				_fsm.SetActiveState(typeof(IdleState));
				return;
			}
		}
		_attackComponent.AttackState_SetTargetRaw(null);
		// PORT-CHECK: SetActiveState(Type) was inlined (TryGetValue on _stateDict + SetActiveState(FSMState)); written as the call
		_fsm.SetActiveState(typeof(IdleState));
	}

	// RVA 0xBF41E8
	private void attackEnd()
	{
		// PORT-CHECK: SetActiveState(Type) was inlined (TryGetValue on _stateDict + SetActiveState(FSMState)); written as the call
		_fsm.SetActiveState(typeof(IdleState));
	}

	// RVA 0xBF4280
	private void attack()
	{
		if (_attackComponent.Target != null)
		{
			if (!_attackComponent.Target.Dead)
			{
				Owner.ChgActorState((ActorState)5);
				AttackComponent atkComp = _attackComponent;
				Actor tgt = atkComp.Target;
				if (tgt != null && !tgt.Dead && atkComp.IsInAttackRange(tgt))
				{
					FocusComponent focus = tgt.GetComponent<FocusComponent>(ComponentType.ForcusComponent);
					focus.AckSource = atkComp.AttackState_GetActorRaw();
					atkComp.NormalAttack(tgt);
					atkComp.AttackState_SetInCD(true);
				}
			}
		}
	}

	// RVA 0xBF4348
	private void castSkill()
	{
		_attackComponent.AttackState_SetInCD(true);
		Owner.ChgActorState((ActorState)6);
		SkillComponent skillComp = _skillComponent;
		System.Action nextSkill = skillComp.NextSkill;
		if (nextSkill != null)
		{
			nextSkill();
		}
		skillComp.NextSkill = null;
	}

	// RVA 0xBF43BC
	private void castEnd()
	{
		_attackComponent.AttackState_SetInCD(false);
		_fsm.SetActiveState(typeof(IdleState));
	}

	// RVA 0xBF43F0
	public AttackState()
	{
		// PORT-CHECK: the base FSMState constructor is shown inlined (creates the transitions list); kept explicitly
		_transitions = new System.Collections.Generic.List<FSMTransition>();
	}

	// RVA 0xBF43F8
	private void _003COnEnter_003Eb__8_0()
	{
		_attackIntervalTask = null;
		_attackComponent.AttackState_SetInCD(false);
	}

	// RVA 0xBF4428
	private void _003COnMessage_003Eb__10_0()
	{
		AttackComponent atkComp = _attackComponent;
		Actor sensed = atkComp.CanSenseTarget(null);
		atkComp.SetTarget(sensed);
		_attackComponent.AttackState_SetInCD(false);
		_fsm.SetActiveState(typeof(IdleState));
	}
}
