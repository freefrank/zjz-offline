using System.Collections.Generic;

namespace BattleManager;

public class Actor
{
	private ActorMovementEventHander m_ActorMovementEvent;

	private ActorDeposeEventHandler m_ActorDeposeEvent;

	private ActorStopMoveEventHandler m_ActorStopMoveEvent;

	private ActorBreakoutEventHandler m_ActorBreakoutEvent;

	private ActorBreakoutEventHandler m_ActorBeforeBreakoutEvent;

	private ActorUpdateEventHandler m_ActorUpdateEvent;

	private ActorDieReasonEventHandler m_ActorDieReasonEvent;

	private ActorUnderAttackEventHandler m_ActorUnderAttackEvent;

	private ActorBecomeFocusHandler m_ActorBecomeFocusEvent;

	private ActorFocusStateChangeHandler m_ActorFocusStateChangeEvent;

	private ActorAppearEventHandler m_ActorAppearEvent;

	private ActorBuildDoneEventHandler m_ActorBuildDoneEvent;

	private ActorBeforeSwingEventHandler m_ActorBeforeSwingEvent;

	private ActorAfterApplyDamageEventHandler m_ActorAfterApplyDamageEvent;

	private ActorBeforeHurtEventHandler m_ActorBeforeHurtEvent;

	private ActorAfterHurtEventHandler m_ActorAfterHurtEvent;

	private ActorDeadEventHandler m_ActorDeadEvent;

	private ActorSpecailDeadEventHandler m_ActorSpecailDeadEvent;

	private ActorAfterDeadEventHandler m_ActorAfterDeadEvent;

	private ActorKillEventHandler m_ActorKillEvent;

	private ActorWaypointEventHandler m_ActorWaypointEvent;

	private ActorAttriChgEventHandler m_ActorAttriChgEvent;

	private ActorMovingStatusChangeEventHandler m_ActorMovingStateChangeEvent;

	private ActorChangeStateEventHandler m_ActorChangeStateEvent;

	private ActorCreateEffectEventHandler m_ActorCreateEffectEvent;

	private ActorCreateBulletEventHandler m_ActorCreateBulletEvent;

	private ActorBulletChgTargetEventHandler m_ActorBulletChgTargetEvent;

	private ActorBuffChgEventHandler m_ActorBuffChgEvent;

	private ActorLookAtTargetEventHandler m_ActorLookAtTargetEvent;

	private ActorStartAttackEventHandler m_ActorStartAttackEvent;

	private ActorChgPositionEventHandler m_ActorChgPositionEvent;

	private ActorRobGoldEventHandler m_ActorRobGoldEvent;

	private ActorShowCriNumEventHandler m_ActorShowCriNumEvent;

	private ActorShowDragonEventHandler m_ActorShowDragonEvent;

	private ActorShowDodgeFontEventHandler m_ActorShowDodgeFontEvent;

	private ActorChangeBattleLineEventHandler m_ActorChangeBattleLineEvent;

	private ActorChangeOwnerEventHandler m_ActorChangeOwnerEvent;

	private AcotrForceSycnAttriEventHandler m_AcotrForceSycnAttriEvent;

	private int _actorID;

	private int _dataID;

	private TransformComponent _transform;

	private ActorComponent[] _components;

	private bool _deposed;

	private ActorState _currentState;

	private Player _player;

	private int[] _actorSkills;

	protected bool _dead;

	protected bool _pause;

	private Battle _battle;

	private int _battleLine;

	public TransformComponent Transform
	{
		// RVA 0x238C2FC
		get
		{
			return _transform;
		}
	}

	public ActorType ActorType
	{
		// RVA 0x2392924
		get
		{
			return _ActorType_k__BackingField;
		}
		// RVA 0x239292C
		set
		{
			_ActorType_k__BackingField = value;
		}
	}

	public bool Deposed
	{
		// RVA 0x2392934
		get
		{
			return _deposed;
		}
	}

	public int ActorID
	{
		// RVA 0x238D858
		get
		{
			return _actorID;
		}
		// RVA 0x239293C
		set
		{
			_actorID = value;
		}
	}

	public int DataID
	{
		// RVA 0x2392944
		get
		{
			return _dataID;
		}
		// RVA 0x239294C
		set
		{
			_dataID = value;
		}
	}

	public int TypeID
	{
		// RVA 0x2392954
		get
		{
			return _TypeID_k__BackingField;
		}
		// RVA 0x239295C
		set
		{
			_TypeID_k__BackingField = value;
		}
	}

	public ActorState CurrentState
	{
		// RVA 0x2392964
		get
		{
			return _currentState;
		}
	}

	public Player Player
	{
		// RVA 0x238D860
		get
		{
			return _player;
		}
		// RVA 0x239296C
		set
		{
			_player = value;
		}
	}

	public bool Dead
	{
		// RVA 0x2392974
		get
		{
			return _dead;
		}
	}

	public bool Pause
	{
		// RVA 0x239297C
		get
		{
			return _pause;
		}
		// RVA 0x2392984
		set
		{
			_pause = value;
		}
	}

	public Battle Battle
	{
		// RVA 0x238DDD0
		get
		{
			return _battle;
		}
	}

	public int MyBattleLine
	{
		// RVA 0x238DDD8
		get
		{
			return _battleLine;
		}
	}

	public bool IsFocus
	{
		// RVA 0x2392990
		get
		{
			return _IsFocus_k__BackingField;
		}
		// RVA 0x2392998
		set
		{
			_IsFocus_k__BackingField = value;
		}
	}

	public CreateActorType CreateActorType
	{
		// RVA 0x23929A4
		get
		{
			return _CreateActorType_k__BackingField;
		}
		// RVA 0x23929AC
		set
		{
			_CreateActorType_k__BackingField = value;
		}
	}

	public event ActorMovementEventHander ActorMovementEvent
	{
		// RVA 0x238E3C4
		add
		{
			m_ActorMovementEvent = (ActorMovementEventHander)System.Delegate.Combine(m_ActorMovementEvent, value);
		}
		// RVA 0x238E4B0
		remove
		{
			m_ActorMovementEvent = (ActorMovementEventHander)System.Delegate.Remove(m_ActorMovementEvent, value);
		}
	}

	public event ActorDeposeEventHandler ActorDeposeEvent
	{
		// RVA 0x238E59C
		add
		{
			m_ActorDeposeEvent = (ActorDeposeEventHandler)System.Delegate.Combine(m_ActorDeposeEvent, value);
		}
		// RVA 0x238E688
		remove
		{
			m_ActorDeposeEvent = (ActorDeposeEventHandler)System.Delegate.Remove(m_ActorDeposeEvent, value);
		}
	}

	public event ActorStopMoveEventHandler ActorStopMoveEvent
	{
		// RVA 0x238E774
		add
		{
			m_ActorStopMoveEvent = (ActorStopMoveEventHandler)System.Delegate.Combine(m_ActorStopMoveEvent, value);
		}
		// RVA 0x238E860
		remove
		{
			m_ActorStopMoveEvent = (ActorStopMoveEventHandler)System.Delegate.Remove(m_ActorStopMoveEvent, value);
		}
	}

	public event ActorBreakoutEventHandler ActorBreakoutEvent
	{
		// RVA 0x238E94C
		add
		{
			m_ActorBreakoutEvent = (ActorBreakoutEventHandler)System.Delegate.Combine(m_ActorBreakoutEvent, value);
		}
		// RVA 0x238EA38
		remove
		{
			m_ActorBreakoutEvent = (ActorBreakoutEventHandler)System.Delegate.Remove(m_ActorBreakoutEvent, value);
		}
	}

	public event ActorBreakoutEventHandler ActorBeforeBreakoutEvent
	{
		// RVA 0x238EB24
		add
		{
			m_ActorBeforeBreakoutEvent = (ActorBreakoutEventHandler)System.Delegate.Combine(m_ActorBeforeBreakoutEvent, value);
		}
		// RVA 0x238EC10
		remove
		{
			m_ActorBeforeBreakoutEvent = (ActorBreakoutEventHandler)System.Delegate.Remove(m_ActorBeforeBreakoutEvent, value);
		}
	}

	public event ActorUpdateEventHandler ActorUpdateEvent
	{
		// RVA 0x238ECFC
		add
		{
			m_ActorUpdateEvent = (ActorUpdateEventHandler)System.Delegate.Combine(m_ActorUpdateEvent, value);
		}
		// RVA 0x238EDE8
		remove
		{
			m_ActorUpdateEvent = (ActorUpdateEventHandler)System.Delegate.Remove(m_ActorUpdateEvent, value);
		}
	}

	public event ActorDieReasonEventHandler ActorDieReasonEvent
	{
		// RVA 0x238EED4
		add
		{
			m_ActorDieReasonEvent = (ActorDieReasonEventHandler)System.Delegate.Combine(m_ActorDieReasonEvent, value);
		}
		// RVA 0x238EFC0
		remove
		{
			m_ActorDieReasonEvent = (ActorDieReasonEventHandler)System.Delegate.Remove(m_ActorDieReasonEvent, value);
		}
	}

	public event ActorUnderAttackEventHandler ActorUnderAttackEvent
	{
		// RVA 0x238F0AC
		add
		{
			m_ActorUnderAttackEvent = (ActorUnderAttackEventHandler)System.Delegate.Combine(m_ActorUnderAttackEvent, value);
		}
		// RVA 0x238F198
		remove
		{
			m_ActorUnderAttackEvent = (ActorUnderAttackEventHandler)System.Delegate.Remove(m_ActorUnderAttackEvent, value);
		}
	}

	public event ActorBecomeFocusHandler ActorBecomeFocusEvent
	{
		// RVA 0x238F284
		add
		{
			m_ActorBecomeFocusEvent = (ActorBecomeFocusHandler)System.Delegate.Combine(m_ActorBecomeFocusEvent, value);
		}
		// RVA 0x238F370
		remove
		{
			m_ActorBecomeFocusEvent = (ActorBecomeFocusHandler)System.Delegate.Remove(m_ActorBecomeFocusEvent, value);
		}
	}

	public event ActorFocusStateChangeHandler ActorFocusStateChangeEvent
	{
		// RVA 0x238F45C
		add
		{
			m_ActorFocusStateChangeEvent = (ActorFocusStateChangeHandler)System.Delegate.Combine(m_ActorFocusStateChangeEvent, value);
		}
		// RVA 0x238F548
		remove
		{
			m_ActorFocusStateChangeEvent = (ActorFocusStateChangeHandler)System.Delegate.Remove(m_ActorFocusStateChangeEvent, value);
		}
	}

	public event ActorAppearEventHandler ActorAppearEvent
	{
		// RVA 0x238F634
		add
		{
			m_ActorAppearEvent = (ActorAppearEventHandler)System.Delegate.Combine(m_ActorAppearEvent, value);
		}
		// RVA 0x238F720
		remove
		{
			m_ActorAppearEvent = (ActorAppearEventHandler)System.Delegate.Remove(m_ActorAppearEvent, value);
		}
	}

	public event ActorBuildDoneEventHandler ActorBuildDoneEvent
	{
		// RVA 0x238F80C
		add
		{
			m_ActorBuildDoneEvent = (ActorBuildDoneEventHandler)System.Delegate.Combine(m_ActorBuildDoneEvent, value);
		}
		// RVA 0x238F8F8
		remove
		{
			m_ActorBuildDoneEvent = (ActorBuildDoneEventHandler)System.Delegate.Remove(m_ActorBuildDoneEvent, value);
		}
	}

	public event ActorBeforeSwingEventHandler ActorBeforeSwingEvent
	{
		// RVA 0x238F9E4
		add
		{
			m_ActorBeforeSwingEvent = (ActorBeforeSwingEventHandler)System.Delegate.Combine(m_ActorBeforeSwingEvent, value);
		}
		// RVA 0x238FAD0
		remove
		{
			m_ActorBeforeSwingEvent = (ActorBeforeSwingEventHandler)System.Delegate.Remove(m_ActorBeforeSwingEvent, value);
		}
	}

	public event ActorAfterApplyDamageEventHandler ActorAfterApplyDamageEvent
	{
		// RVA 0x238FBBC
		add
		{
			m_ActorAfterApplyDamageEvent = (ActorAfterApplyDamageEventHandler)System.Delegate.Combine(m_ActorAfterApplyDamageEvent, value);
		}
		// RVA 0x238FCA8
		remove
		{
			m_ActorAfterApplyDamageEvent = (ActorAfterApplyDamageEventHandler)System.Delegate.Remove(m_ActorAfterApplyDamageEvent, value);
		}
	}

	public event ActorBeforeHurtEventHandler ActorBeforeHurtEvent
	{
		// RVA 0x238FD94
		add
		{
			m_ActorBeforeHurtEvent = (ActorBeforeHurtEventHandler)System.Delegate.Combine(m_ActorBeforeHurtEvent, value);
		}
		// RVA 0x238FE80
		remove
		{
			m_ActorBeforeHurtEvent = (ActorBeforeHurtEventHandler)System.Delegate.Remove(m_ActorBeforeHurtEvent, value);
		}
	}

	public event ActorAfterHurtEventHandler ActorAfterHurtEvent
	{
		// RVA 0x238FF6C
		add
		{
			m_ActorAfterHurtEvent = (ActorAfterHurtEventHandler)System.Delegate.Combine(m_ActorAfterHurtEvent, value);
		}
		// RVA 0x2390058
		remove
		{
			m_ActorAfterHurtEvent = (ActorAfterHurtEventHandler)System.Delegate.Remove(m_ActorAfterHurtEvent, value);
		}
	}

	public event ActorDeadEventHandler ActorDeadEvent
	{
		// RVA 0x2390144
		add
		{
			m_ActorDeadEvent = (ActorDeadEventHandler)System.Delegate.Combine(m_ActorDeadEvent, value);
		}
		// RVA 0x2390230
		remove
		{
			m_ActorDeadEvent = (ActorDeadEventHandler)System.Delegate.Remove(m_ActorDeadEvent, value);
		}
	}

	public event ActorSpecailDeadEventHandler ActorSpecailDeadEvent
	{
		// RVA 0x239031C
		add
		{
			m_ActorSpecailDeadEvent = (ActorSpecailDeadEventHandler)System.Delegate.Combine(m_ActorSpecailDeadEvent, value);
		}
		// RVA 0x2390408
		remove
		{
			m_ActorSpecailDeadEvent = (ActorSpecailDeadEventHandler)System.Delegate.Remove(m_ActorSpecailDeadEvent, value);
		}
	}

	public event ActorAfterDeadEventHandler ActorAfterDeadEvent
	{
		// RVA 0x23904F4
		add
		{
			m_ActorAfterDeadEvent = (ActorAfterDeadEventHandler)System.Delegate.Combine(m_ActorAfterDeadEvent, value);
		}
		// RVA 0x23905E0
		remove
		{
			m_ActorAfterDeadEvent = (ActorAfterDeadEventHandler)System.Delegate.Remove(m_ActorAfterDeadEvent, value);
		}
	}

	public event ActorKillEventHandler ActorKillEvent
	{
		// RVA 0x23906CC
		add
		{
			m_ActorKillEvent = (ActorKillEventHandler)System.Delegate.Combine(m_ActorKillEvent, value);
		}
		// RVA 0x23907B8
		remove
		{
			m_ActorKillEvent = (ActorKillEventHandler)System.Delegate.Remove(m_ActorKillEvent, value);
		}
	}

	public event ActorWaypointEventHandler ActorWaypointEvent
	{
		// RVA 0x23908A4
		add
		{
			m_ActorWaypointEvent = (ActorWaypointEventHandler)System.Delegate.Combine(m_ActorWaypointEvent, value);
		}
		// RVA 0x2390990
		remove
		{
			m_ActorWaypointEvent = (ActorWaypointEventHandler)System.Delegate.Remove(m_ActorWaypointEvent, value);
		}
	}

	public event ActorAttriChgEventHandler ActorAttriChgEvent
	{
		// RVA 0x2390A7C
		add
		{
			m_ActorAttriChgEvent = (ActorAttriChgEventHandler)System.Delegate.Combine(m_ActorAttriChgEvent, value);
		}
		// RVA 0x2390B68
		remove
		{
			m_ActorAttriChgEvent = (ActorAttriChgEventHandler)System.Delegate.Remove(m_ActorAttriChgEvent, value);
		}
	}

	public event ActorMovingStatusChangeEventHandler ActorMovingStateChangeEvent
	{
		// RVA 0x2390C54
		add
		{
			m_ActorMovingStateChangeEvent = (ActorMovingStatusChangeEventHandler)System.Delegate.Combine(m_ActorMovingStateChangeEvent, value);
		}
		// RVA 0x2390D40
		remove
		{
			m_ActorMovingStateChangeEvent = (ActorMovingStatusChangeEventHandler)System.Delegate.Remove(m_ActorMovingStateChangeEvent, value);
		}
	}

	public event ActorChangeStateEventHandler ActorChangeStateEvent
	{
		// RVA 0x2390E2C
		add
		{
			m_ActorChangeStateEvent = (ActorChangeStateEventHandler)System.Delegate.Combine(m_ActorChangeStateEvent, value);
		}
		// RVA 0x2390F18
		remove
		{
			m_ActorChangeStateEvent = (ActorChangeStateEventHandler)System.Delegate.Remove(m_ActorChangeStateEvent, value);
		}
	}

	public event ActorCreateEffectEventHandler ActorCreateEffectEvent
	{
		// RVA 0x2391004
		add
		{
			m_ActorCreateEffectEvent = (ActorCreateEffectEventHandler)System.Delegate.Combine(m_ActorCreateEffectEvent, value);
		}
		// RVA 0x23910F0
		remove
		{
			m_ActorCreateEffectEvent = (ActorCreateEffectEventHandler)System.Delegate.Remove(m_ActorCreateEffectEvent, value);
		}
	}

	public event ActorCreateBulletEventHandler ActorCreateBulletEvent
	{
		// RVA 0x23911DC
		add
		{
			m_ActorCreateBulletEvent = (ActorCreateBulletEventHandler)System.Delegate.Combine(m_ActorCreateBulletEvent, value);
		}
		// RVA 0x23912C8
		remove
		{
			m_ActorCreateBulletEvent = (ActorCreateBulletEventHandler)System.Delegate.Remove(m_ActorCreateBulletEvent, value);
		}
	}

	public event ActorBulletChgTargetEventHandler ActorBulletChgTargetEvent
	{
		// RVA 0x23913B4
		add
		{
			m_ActorBulletChgTargetEvent = (ActorBulletChgTargetEventHandler)System.Delegate.Combine(m_ActorBulletChgTargetEvent, value);
		}
		// RVA 0x23914A0
		remove
		{
			m_ActorBulletChgTargetEvent = (ActorBulletChgTargetEventHandler)System.Delegate.Remove(m_ActorBulletChgTargetEvent, value);
		}
	}

	public event ActorBuffChgEventHandler ActorBuffChgEvent
	{
		// RVA 0x239158C
		add
		{
			m_ActorBuffChgEvent = (ActorBuffChgEventHandler)System.Delegate.Combine(m_ActorBuffChgEvent, value);
		}
		// RVA 0x2391678
		remove
		{
			m_ActorBuffChgEvent = (ActorBuffChgEventHandler)System.Delegate.Remove(m_ActorBuffChgEvent, value);
		}
	}

	public event ActorLookAtTargetEventHandler ActorLookAtTargetEvent
	{
		// RVA 0x2391764
		add
		{
			m_ActorLookAtTargetEvent = (ActorLookAtTargetEventHandler)System.Delegate.Combine(m_ActorLookAtTargetEvent, value);
		}
		// RVA 0x2391850
		remove
		{
			m_ActorLookAtTargetEvent = (ActorLookAtTargetEventHandler)System.Delegate.Remove(m_ActorLookAtTargetEvent, value);
		}
	}

	public event ActorStartAttackEventHandler ActorStartAttackEvent
	{
		// RVA 0x239193C
		add
		{
			m_ActorStartAttackEvent = (ActorStartAttackEventHandler)System.Delegate.Combine(m_ActorStartAttackEvent, value);
		}
		// RVA 0x2391A28
		remove
		{
			m_ActorStartAttackEvent = (ActorStartAttackEventHandler)System.Delegate.Remove(m_ActorStartAttackEvent, value);
		}
	}

	public event ActorChgPositionEventHandler ActorChgPositionEvent
	{
		// RVA 0x2391B14
		add
		{
			m_ActorChgPositionEvent = (ActorChgPositionEventHandler)System.Delegate.Combine(m_ActorChgPositionEvent, value);
		}
		// RVA 0x2391C04
		remove
		{
			m_ActorChgPositionEvent = (ActorChgPositionEventHandler)System.Delegate.Remove(m_ActorChgPositionEvent, value);
		}
	}

	public event ActorRobGoldEventHandler ActorRobGoldEvent
	{
		// RVA 0x2391CF4
		add
		{
			m_ActorRobGoldEvent = (ActorRobGoldEventHandler)System.Delegate.Combine(m_ActorRobGoldEvent, value);
		}
		// RVA 0x2391DE4
		remove
		{
			m_ActorRobGoldEvent = (ActorRobGoldEventHandler)System.Delegate.Remove(m_ActorRobGoldEvent, value);
		}
	}

	public event ActorShowCriNumEventHandler ActorShowCriNumEvent
	{
		// RVA 0x2391ED4
		add
		{
			m_ActorShowCriNumEvent = (ActorShowCriNumEventHandler)System.Delegate.Combine(m_ActorShowCriNumEvent, value);
		}
		// RVA 0x2391FC4
		remove
		{
			m_ActorShowCriNumEvent = (ActorShowCriNumEventHandler)System.Delegate.Remove(m_ActorShowCriNumEvent, value);
		}
	}

	public event ActorShowDragonEventHandler ActorShowDragonEvent
	{
		// RVA 0x23920B4
		add
		{
			m_ActorShowDragonEvent = (ActorShowDragonEventHandler)System.Delegate.Combine(m_ActorShowDragonEvent, value);
		}
		// RVA 0x23921A4
		remove
		{
			m_ActorShowDragonEvent = (ActorShowDragonEventHandler)System.Delegate.Remove(m_ActorShowDragonEvent, value);
		}
	}

	public event ActorShowDodgeFontEventHandler ActorShowDodgeFontEvent
	{
		// RVA 0x2392294
		add
		{
			m_ActorShowDodgeFontEvent = (ActorShowDodgeFontEventHandler)System.Delegate.Combine(m_ActorShowDodgeFontEvent, value);
		}
		// RVA 0x2392384
		remove
		{
			m_ActorShowDodgeFontEvent = (ActorShowDodgeFontEventHandler)System.Delegate.Remove(m_ActorShowDodgeFontEvent, value);
		}
	}

	public event ActorChangeBattleLineEventHandler ActorChangeBattleLineEvent
	{
		// RVA 0x2392474
		add
		{
			m_ActorChangeBattleLineEvent = (ActorChangeBattleLineEventHandler)System.Delegate.Combine(m_ActorChangeBattleLineEvent, value);
		}
		// RVA 0x2392564
		remove
		{
			m_ActorChangeBattleLineEvent = (ActorChangeBattleLineEventHandler)System.Delegate.Remove(m_ActorChangeBattleLineEvent, value);
		}
	}

	public event ActorChangeOwnerEventHandler ActorChangeOwnerEvent
	{
		// RVA 0x238B1B8
		add
		{
			m_ActorChangeOwnerEvent = (ActorChangeOwnerEventHandler)System.Delegate.Combine(m_ActorChangeOwnerEvent, value);
		}
		// RVA 0x2392654
		remove
		{
			m_ActorChangeOwnerEvent = (ActorChangeOwnerEventHandler)System.Delegate.Remove(m_ActorChangeOwnerEvent, value);
		}
	}

	public event AcotrForceSycnAttriEventHandler AcotrForceSycnAttriEvent
	{
		// RVA 0x2392744
		add
		{
			m_AcotrForceSycnAttriEvent = (AcotrForceSycnAttriEventHandler)System.Delegate.Combine(m_AcotrForceSycnAttriEvent, value);
		}
		// RVA 0x2392834
		remove
		{
			m_AcotrForceSycnAttriEvent = (AcotrForceSycnAttriEventHandler)System.Delegate.Remove(m_AcotrForceSycnAttriEvent, value);
		}
	}

	// RVA 0x238E24C
	public Actor(Vector3 pos)
	{
		_components = new ActorComponent[0xe];
		TransformComponent t = new TransformComponent();
		t.Position = pos;
		_components[0] = t;
		t.SetOwner(this);
	}

	// RVA 0x23929B4
	public void OnActorForceSycnAttriEvent()
	{
		m_AcotrForceSycnAttriEvent?.Invoke();
	}

	// RVA 0x23929C4
	public void OnActorChangeOwner()
	{
		m_ActorChangeOwnerEvent?.Invoke();
	}

	// RVA 0x23929D8
	public void OnActorChangeBattleLine()
	{
		m_ActorChangeBattleLineEvent?.Invoke();
	}

	// RVA 0x23929EC
	public void OnActorShowDodgeFontEvent(Vector3 pos)
	{
		m_ActorShowDodgeFontEvent?.Invoke(pos);
	}

	// RVA 0x2392A00
	public void OnActorRobGoldEvent(int addGold, int type, int playerID)
	{
		m_ActorRobGoldEvent?.Invoke(addGold, type, playerID);
	}

	// RVA 0x2392A14
	public void OnActorLookAtTargetEvent(int actorID)
	{
		m_ActorLookAtTargetEvent?.Invoke(actorID);
	}

	// RVA 0x2392A28
	public void OnActorStartAttackEvent(int actorID, Vector3 pos)
	{
		m_ActorStartAttackEvent?.Invoke(actorID, pos);
	}

	// RVA 0x2392A3C
	public void OnActorChangeStateEvent(ActorState actorState)
	{
		m_ActorChangeStateEvent?.Invoke(actorState);
	}

	// RVA 0x2392A50
	public void OnActorMovingStateChangeEvent(MovingState movingStatus)
	{
		m_ActorMovingStateChangeEvent?.Invoke(movingStatus);
	}

	// RVA 0x238DDE0
	public void OnActorCreateEffectEvent(int actorID, int effectID, Vector3 pos, float arg2 = 0f)
	{
		m_ActorCreateEffectEvent?.Invoke(actorID, effectID, pos, arg2);
	}

	// RVA 0x2392A64
	public void OnActorCreateBulletEvent(int actorID, int dataID, float atkerID, float deferID)
	{
		ActorCreateBulletEventHandler h = m_ActorCreateBulletEvent;
		if (h == null)
		{
			return;
		}
		h(actorID, dataID, atkerID, deferID);
	}

	// RVA 0x2392A78
	public void OnActorBulletChgTargetEvent(int bulletGuid, int defID)
	{
		DYLog.Log("子弹目标切换 ");
		ActorBulletChgTargetEventHandler h = m_ActorBulletChgTargetEvent;
		if (h == null)
		{
			return;
		}
		h(bulletGuid, defID);
	}

	// RVA 0x2392B00
	public void OnActorBuffChgEventHandler(int actorID, int effectID, float v)
	{
		ActorBuffChgEventHandler h = m_ActorBuffChgEvent;
		if (h == null)
		{
			return;
		}
		h(actorID, effectID, v);
	}

	// RVA 0x2392B14
	public void OnActorBecomeFocusEvent(Actor source)
	{
		ActorBecomeFocusHandler h = m_ActorBecomeFocusEvent;
		if (h == null)
		{
			return;
		}
		h(source);
	}

	// RVA 0x2392B28
	public void OnActorFocusStateChangeEvent()
	{
		m_ActorFocusStateChangeEvent?.Invoke();
	}

	// RVA 0x2392B3C
	public void OnActorAttriChgEventHandler(AttriType attriType, float resultValue)
	{
		ActorAttriChgEventHandler h = m_ActorAttriChgEvent;
		if (h == null)
		{
			return;
		}
		h(attriType, resultValue);
	}

	// RVA 0x2392B50
	public void OnActorWaypointEvent(Vector3 waypoint)
	{
		m_ActorWaypointEvent?.Invoke(waypoint);
	}

	// RVA 0x2392B64
	public void OnActorBeforeSwingEvent()
	{
		m_ActorBeforeSwingEvent?.Invoke();
	}

	// RVA 0x2392B78
	public void OnActorAfterApplyDamageEvent(DamageResult source)
	{
		ActorAfterApplyDamageEventHandler h = m_ActorAfterApplyDamageEvent;
		if (h == null)
		{
			return;
		}
		h(source);
	}

	// RVA 0x2392B8C
	public void OnActorUnderAttackEvent(DamageSource source)
	{
		ActorUnderAttackEventHandler h = m_ActorUnderAttackEvent;
		if (h == null)
		{
			return;
		}
		h(source);
	}

	// RVA 0x2392BA0
	public void OnActorBeforeHurtEvent(DamageSource source)
	{
		ActorBeforeHurtEventHandler h = m_ActorBeforeHurtEvent;
		if (h == null)
		{
			return;
		}
		h(source);
	}

	// RVA 0x2392BB4
	public void OnActorAfterHurtEvent(Actor source, int damage)
	{
		ActorAfterHurtEventHandler h = m_ActorAfterHurtEvent;
		if (h == null)
		{
			return;
		}
		h(source, damage);
	}

	// RVA 0x2392BC8
	public void OnActorDeadEvent(Actor source, bool isOnActorAfterDeadEvent = true)
	{
		if (_dead)
		{
			return;
		}
		if ((int)GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x52) == 0)
		{
			if (m_ActorDeadEvent != null)
			{
				m_ActorDeadEvent(source);
			}
			if (m_ActorAfterDeadEvent != null && isOnActorAfterDeadEvent)
			{
				m_ActorAfterDeadEvent(source);
			}
			_dead = true;
			_currentState = (ActorState)8;
			Destroy();
			return;
		}
		OnActorBuryEvent(source);
		if (m_ActorAfterDeadEvent != null)
		{
			m_ActorAfterDeadEvent(source);
		}
	}

	// RVA 0x2392DB4
	public void OnActorAfterDeadEvent(Actor source)
	{
		if (m_ActorAfterDeadEvent != null)
		{
			m_ActorAfterDeadEvent(source);
		}
	}

	// RVA 0x2392CE0
	public void OnActorBuryEvent(Actor source)
	{
		_currentState = (ActorState)10;
		m_ActorChangeStateEvent((ActorState)10);
		_dead = true;
		GetComponent<AttriComponent>(ComponentType.AttriComponent).ShareHp(0f, source);
		if (m_ActorSpecailDeadEvent != null)
		{
			m_ActorSpecailDeadEvent(source);
		}
		Destroy();
	}

	// RVA 0x2392DC8
	public void OnActorMovement(Vector3 des, float dis)
	{
		if (m_ActorMovementEvent == null || _dead || _pause)
		{
			return;
		}
		m_ActorMovementEvent(des, dis);
	}

	// RVA 0x2392DF0
	public void OnActorStopMove()
	{
		if (m_ActorStopMoveEvent != null)
		{
			m_ActorStopMoveEvent();
		}
	}

	// RVA 0x2392E04
	public void OnActorBreakout()
	{
		Point pt = default(Point);
		if (m_ActorBeforeBreakoutEvent != null)
		{
			m_ActorBeforeBreakoutEvent();
		}
		int roll = _battle.random.Range(0, 99);
		Player enemy = _battle.GetPlayer((int)_player.EnemyGroup + _battleLine * 2 - 1);
		float runeA = enemy.NewMyRune.GetValue<int, float>(0x22, 0f);
		float runeB = enemy.MyRuneDic.GetValue<int, float>(5, 0f);
		if ((float)roll < runeA + runeB)
		{
			DataBattle battleData = _player.Battle.BattleData;
			int gold = GetComponent<DataComponent>(ComponentType.DataComponent).GetData().KillGold;
			gold = gold * battleData.BreakGoldRate * 2;
			enemy.ChangeMyGold(gold, (eGoldChange)0x11);
			Actor skillActor = enemy.GeneralSkillActor;
			int enemyId = enemy.ID;
			if (skillActor.m_ActorRobGoldEvent != null)
			{
				skillActor.m_ActorRobGoldEvent(gold, 3, enemyId);
			}
		}
		{
			Vector3 effPos = _transform.Position;
			if (m_ActorCreateEffectEvent != null)
			{
				m_ActorCreateEffectEvent(_actorID, 0x645f1, effPos, 0f);
			}
		}
		if (!_battle.SpecialBreakout())
		{
			pt = default(Point);
			int myGroup = (int)_player.MyGroup;
			int px;
			int py;
			if (myGroup == 1)
			{
				py = _battle.MapHeight;
				if (py < 0)
				{
					py = py + 1;
				}
				px = 0;
			}
			else
			{
				int w = _battle.MapWidth;
				py = _battle.MapHeight;
				if (py < 0)
				{
					py = py + 1;
				}
				px = w - 1;
			}
			pt = new Point(px, py >> 1);
			_battle.ActorChangeBattleLine(this, 2);
			ChangeBattleLine(2, pt);
		}
		else
		{
			_battle.ActorChangeBattleLine(this, 0);
		}
		if (m_ActorBreakoutEvent != null)
		{
			m_ActorBreakoutEvent();
		}
		{
			Vector3 effPos2 = _transform.Position;
			if (m_ActorCreateEffectEvent != null)
			{
				m_ActorCreateEffectEvent(_actorID, 0x645f1, effPos2, 0f);
			}
		}
	}

	// RVA 0x239340C
	public void OnActorAppear()
	{
		if (m_ActorAppearEvent != null)
		{
			m_ActorAppearEvent();
		}
	}

	// RVA 0x2393420
	public void OnActorKill(Actor deader)
	{
		if (m_ActorKillEvent != null)
		{
			m_ActorKillEvent(deader);
		}
	}

	// RVA 0x2393440
	public void OnActorBuildDoneEvent()
	{
		m_ActorBuildDoneEvent?.Invoke();
	}

	// RVA 0x2393454
	public void OnActorChgPositionEvent(Vector3 realpos)
	{
		if (m_ActorChgPositionEvent != null)
		{
			m_ActorChgPositionEvent(realpos);
		}
	}

	// RVA 0x2393468
	public void OnActorShowCriNumEvent(int critNum, Vector3 pos)
	{
		if (m_ActorShowCriNumEvent != null)
		{
			m_ActorShowCriNumEvent(critNum, pos);
		}
	}

	// RVA 0x239347C
	public void OnActorShowDragonEvent(float num, Vector3 pos, float flat)
	{
		if (m_ActorShowDragonEvent != null)
		{
			m_ActorShowDragonEvent(num, pos, flat);
		}
	}

	// RVA 0x2393240
	public void ChangeBattleLine(int battleLine, Point newGridPoint)
	{
		_battleLine = battleLine;
		Map map = GetBattleMap();
		Point validPt = default(Point);
		// MyGroup getter result is dropped by the original
		GroupDef unusedGroup = _player.MyGroup;
		Vector3 gridPos = map.GetGridPosition(newGridPoint.X, newGridPoint.Y);
		if (map.GetUnitValidPosition(gridPos, ref validPt))
		{
			gridPos = map.GetGridPosition(validPt.X, validPt.Y);
			_transform.Position = gridPos;
			map.SetGridHoldStatus(validPt.X, validPt.Y, this, true);
			if (m_ActorChgPositionEvent != null)
			{
				m_ActorChgPositionEvent(gridPos);
			}
		}
		if (m_ActorChangeBattleLineEvent != null)
		{
			m_ActorChangeBattleLineEvent();
		}
	}

	// RVA 0x2393490
	public void SetBattleLine(int battleLine)
	{
		_battleLine = battleLine;
	}

	// RVA 0x23934D0
	public void ChgActorState(ActorState state)
	{
		if (_dead)
		{
			return;
		}
		_currentState = state;
		// PORT-CHECK: the pseudo-C casts the Attri value to int (truncation) before comparing with 1 (petrified)
		if ((int)GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x46) == 1)
		{
			return;
		}
		m_ActorChangeStateEvent?.Invoke(state);
	}

	// RVA 0x2393588
	public virtual void Update(float deltaTime)
	{
		if (_dead)
		{
			return;
		}
		// PORT-CHECK: loop bound is not visible in the decompile (the exit test was optimised away); assumed _components.Length
		for (int i = 0; i < _components.Length; i++)
		{
			if (_components[i] != null)
			{
				_components[i].Update(deltaTime);
			}
		}
		m_ActorUpdateEvent?.Invoke(deltaTime);
	}

	// RVA 0x239369C
	public virtual void Init()
	{
		_battle = _player.Battle;
		_battle.AddActorToUpdateList(this);
		// PORT-CHECK: loop bound assumed _components.Length (not visible in the decompile)
		for (int i = 0; i < _components.Length; i++)
		{
			if (_components[i] != null)
			{
				_components[i].Init();
			}
		}
		OnTime task = new OnTime(_003CInit_003Eb__205_0);
		// PORT-CHECK: original inlines TimerSystem.AddTimer (new Timer(0.1f, 1, timeSinceStart, task, this) then _timerList.Add); private fields, so go through AddTimer
		_battle.TimerSystem.AddTimer(0.1f, 1, task, this);
	}

	// RVA 0x239388C
	public virtual void BuildDone()
	{
		_transform = GetComponent<TransformComponent>(ComponentType.TransformComponent);
		// PORT-CHECK: loop bound assumed _components.Length (not visible in the decompile)
		for (int i = 0; i < _components.Length; i++)
		{
			if (_components[i] != null)
			{
				_components[i].Start();
			}
		}
	}

	// RVA 0x23939A4
	public virtual void Destroy()
	{
		_deposed = true;
		m_ActorDeposeEvent?.Invoke();
		_battle.RemoveActorFromUpdateList(this);
		// PORT-CHECK: loop bound assumed _components.Length (not visible in the decompile)
		for (int i = 0; i < _components.Length; i++)
		{
			if (_components[i] != null)
			{
				_components[i].Deposed();
			}
		}
	}

	// RVA 0x238E318
	public void AddComponent(ComponentType type, ActorComponent component)
	{
		_components[(int)type] = component;
		component.SetOwner(this);
	}

	public T GetComponent<T>(ComponentType type) where T : ActorComponent
	{
		return _components[(int)type] as T;
	}

	// RVA 0x2393814
	public Timer AddTimer(float interval, int totalCount, OnTime task)
	{
		// PORT-CHECK: original inlines TimerSystem.AddTimer (new Timer(...) + _timerList.Add)
		return _battle.TimerSystem.AddTimer(interval, totalCount, task, this);
	}

	// RVA 0x2393498
	public Map GetBattleMap()
	{
		Map map;
		if (!_battle.GetBattleMaps().TryGetValue(_battleLine, out map))
		{
			map = null;
		}
		return map;
	}

	// RVA 0x2393ABC
	public List<Actor> GetBattleLineActors(GroupDef groupDef)
	{
		return _battle.GetBattleLineActors(_battleLine, groupDef);
	}

	// RVA 0x2393B04
	private void _003CInit_003Eb__205_0()
	{
		m_ActorBuildDoneEvent?.Invoke();
	}

	// @@new Actor: // backing fields of the auto-properties ActorType / TypeID / IsFocus / CreateActorType (skeleton declares only the properties)
	// backing fields of the auto-properties ActorType / TypeID / IsFocus / CreateActorType (skeleton declares only the properties)
	private ActorType _ActorType_k__BackingField;
	private int _TypeID_k__BackingField;
	private bool _IsFocus_k__BackingField;
	private CreateActorType _CreateActorType_k__BackingField;
	// @@end
}
