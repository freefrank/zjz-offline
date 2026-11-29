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
			throw null;
		}
	}

	public ActorType ActorType
	{
		// RVA 0x2392924
		get
		{
			throw null;
		}
		// RVA 0x239292C
		set
		{
			throw null;
		}
	}

	public bool Deposed
	{
		// RVA 0x2392934
		get
		{
			throw null;
		}
	}

	public int ActorID
	{
		// RVA 0x238D858
		get
		{
			throw null;
		}
		// RVA 0x239293C
		set
		{
			throw null;
		}
	}

	public int DataID
	{
		// RVA 0x2392944
		get
		{
			throw null;
		}
		// RVA 0x239294C
		set
		{
			throw null;
		}
	}

	public int TypeID
	{
		// RVA 0x2392954
		get
		{
			throw null;
		}
		// RVA 0x239295C
		set
		{
			throw null;
		}
	}

	public ActorState CurrentState
	{
		// RVA 0x2392964
		get
		{
			throw null;
		}
	}

	public Player Player
	{
		// RVA 0x238D860
		get
		{
			throw null;
		}
		// RVA 0x239296C
		set
		{
			throw null;
		}
	}

	public bool Dead
	{
		// RVA 0x2392974
		get
		{
			throw null;
		}
	}

	public bool Pause
	{
		// RVA 0x239297C
		get
		{
			throw null;
		}
		// RVA 0x2392984
		set
		{
			throw null;
		}
	}

	public Battle Battle
	{
		// RVA 0x238DDD0
		get
		{
			throw null;
		}
	}

	public int MyBattleLine
	{
		// RVA 0x238DDD8
		get
		{
			throw null;
		}
	}

	public bool IsFocus
	{
		// RVA 0x2392990
		get
		{
			throw null;
		}
		// RVA 0x2392998
		set
		{
			throw null;
		}
	}

	public CreateActorType CreateActorType
	{
		// RVA 0x23929A4
		get
		{
			throw null;
		}
		// RVA 0x23929AC
		set
		{
			throw null;
		}
	}

	public event ActorMovementEventHander ActorMovementEvent
	{
		// RVA 0x238E3C4
		add
		{
		}
		// RVA 0x238E4B0
		remove
		{
		}
	}

	public event ActorDeposeEventHandler ActorDeposeEvent
	{
		// RVA 0x238E59C
		add
		{
		}
		// RVA 0x238E688
		remove
		{
		}
	}

	public event ActorStopMoveEventHandler ActorStopMoveEvent
	{
		// RVA 0x238E774
		add
		{
		}
		// RVA 0x238E860
		remove
		{
		}
	}

	public event ActorBreakoutEventHandler ActorBreakoutEvent
	{
		// RVA 0x238E94C
		add
		{
		}
		// RVA 0x238EA38
		remove
		{
		}
	}

	public event ActorBreakoutEventHandler ActorBeforeBreakoutEvent
	{
		// RVA 0x238EB24
		add
		{
		}
		// RVA 0x238EC10
		remove
		{
		}
	}

	public event ActorUpdateEventHandler ActorUpdateEvent
	{
		// RVA 0x238ECFC
		add
		{
		}
		// RVA 0x238EDE8
		remove
		{
		}
	}

	public event ActorDieReasonEventHandler ActorDieReasonEvent
	{
		// RVA 0x238EED4
		add
		{
		}
		// RVA 0x238EFC0
		remove
		{
		}
	}

	public event ActorUnderAttackEventHandler ActorUnderAttackEvent
	{
		// RVA 0x238F0AC
		add
		{
		}
		// RVA 0x238F198
		remove
		{
		}
	}

	public event ActorBecomeFocusHandler ActorBecomeFocusEvent
	{
		// RVA 0x238F284
		add
		{
		}
		// RVA 0x238F370
		remove
		{
		}
	}

	public event ActorFocusStateChangeHandler ActorFocusStateChangeEvent
	{
		// RVA 0x238F45C
		add
		{
		}
		// RVA 0x238F548
		remove
		{
		}
	}

	public event ActorAppearEventHandler ActorAppearEvent
	{
		// RVA 0x238F634
		add
		{
		}
		// RVA 0x238F720
		remove
		{
		}
	}

	public event ActorBuildDoneEventHandler ActorBuildDoneEvent
	{
		// RVA 0x238F80C
		add
		{
		}
		// RVA 0x238F8F8
		remove
		{
		}
	}

	public event ActorBeforeSwingEventHandler ActorBeforeSwingEvent
	{
		// RVA 0x238F9E4
		add
		{
		}
		// RVA 0x238FAD0
		remove
		{
		}
	}

	public event ActorAfterApplyDamageEventHandler ActorAfterApplyDamageEvent
	{
		// RVA 0x238FBBC
		add
		{
		}
		// RVA 0x238FCA8
		remove
		{
		}
	}

	public event ActorBeforeHurtEventHandler ActorBeforeHurtEvent
	{
		// RVA 0x238FD94
		add
		{
		}
		// RVA 0x238FE80
		remove
		{
		}
	}

	public event ActorAfterHurtEventHandler ActorAfterHurtEvent
	{
		// RVA 0x238FF6C
		add
		{
		}
		// RVA 0x2390058
		remove
		{
		}
	}

	public event ActorDeadEventHandler ActorDeadEvent
	{
		// RVA 0x2390144
		add
		{
		}
		// RVA 0x2390230
		remove
		{
		}
	}

	public event ActorSpecailDeadEventHandler ActorSpecailDeadEvent
	{
		// RVA 0x239031C
		add
		{
		}
		// RVA 0x2390408
		remove
		{
		}
	}

	public event ActorAfterDeadEventHandler ActorAfterDeadEvent
	{
		// RVA 0x23904F4
		add
		{
		}
		// RVA 0x23905E0
		remove
		{
		}
	}

	public event ActorKillEventHandler ActorKillEvent
	{
		// RVA 0x23906CC
		add
		{
		}
		// RVA 0x23907B8
		remove
		{
		}
	}

	public event ActorWaypointEventHandler ActorWaypointEvent
	{
		// RVA 0x23908A4
		add
		{
		}
		// RVA 0x2390990
		remove
		{
		}
	}

	public event ActorAttriChgEventHandler ActorAttriChgEvent
	{
		// RVA 0x2390A7C
		add
		{
		}
		// RVA 0x2390B68
		remove
		{
		}
	}

	public event ActorMovingStatusChangeEventHandler ActorMovingStateChangeEvent
	{
		// RVA 0x2390C54
		add
		{
		}
		// RVA 0x2390D40
		remove
		{
		}
	}

	public event ActorChangeStateEventHandler ActorChangeStateEvent
	{
		// RVA 0x2390E2C
		add
		{
		}
		// RVA 0x2390F18
		remove
		{
		}
	}

	public event ActorCreateEffectEventHandler ActorCreateEffectEvent
	{
		// RVA 0x2391004
		add
		{
		}
		// RVA 0x23910F0
		remove
		{
		}
	}

	public event ActorCreateBulletEventHandler ActorCreateBulletEvent
	{
		// RVA 0x23911DC
		add
		{
		}
		// RVA 0x23912C8
		remove
		{
		}
	}

	public event ActorBulletChgTargetEventHandler ActorBulletChgTargetEvent
	{
		// RVA 0x23913B4
		add
		{
		}
		// RVA 0x23914A0
		remove
		{
		}
	}

	public event ActorBuffChgEventHandler ActorBuffChgEvent
	{
		// RVA 0x239158C
		add
		{
		}
		// RVA 0x2391678
		remove
		{
		}
	}

	public event ActorLookAtTargetEventHandler ActorLookAtTargetEvent
	{
		// RVA 0x2391764
		add
		{
		}
		// RVA 0x2391850
		remove
		{
		}
	}

	public event ActorStartAttackEventHandler ActorStartAttackEvent
	{
		// RVA 0x239193C
		add
		{
		}
		// RVA 0x2391A28
		remove
		{
		}
	}

	public event ActorChgPositionEventHandler ActorChgPositionEvent
	{
		// RVA 0x2391B14
		add
		{
		}
		// RVA 0x2391C04
		remove
		{
		}
	}

	public event ActorRobGoldEventHandler ActorRobGoldEvent
	{
		// RVA 0x2391CF4
		add
		{
		}
		// RVA 0x2391DE4
		remove
		{
		}
	}

	public event ActorShowCriNumEventHandler ActorShowCriNumEvent
	{
		// RVA 0x2391ED4
		add
		{
		}
		// RVA 0x2391FC4
		remove
		{
		}
	}

	public event ActorShowDragonEventHandler ActorShowDragonEvent
	{
		// RVA 0x23920B4
		add
		{
		}
		// RVA 0x23921A4
		remove
		{
		}
	}

	public event ActorShowDodgeFontEventHandler ActorShowDodgeFontEvent
	{
		// RVA 0x2392294
		add
		{
		}
		// RVA 0x2392384
		remove
		{
		}
	}

	public event ActorChangeBattleLineEventHandler ActorChangeBattleLineEvent
	{
		// RVA 0x2392474
		add
		{
		}
		// RVA 0x2392564
		remove
		{
		}
	}

	public event ActorChangeOwnerEventHandler ActorChangeOwnerEvent
	{
		// RVA 0x238B1B8
		add
		{
		}
		// RVA 0x2392654
		remove
		{
		}
	}

	public event AcotrForceSycnAttriEventHandler AcotrForceSycnAttriEvent
	{
		// RVA 0x2392744
		add
		{
		}
		// RVA 0x2392834
		remove
		{
		}
	}

	// RVA 0x238E24C
	public Actor(Vector3 pos)
	{
		throw null;
	}

	// RVA 0x23929B4
	public void OnActorForceSycnAttriEvent()
	{
		throw null;
	}

	// RVA 0x23929C4
	public void OnActorChangeOwner()
	{
		throw null;
	}

	// RVA 0x23929D8
	public void OnActorChangeBattleLine()
	{
		throw null;
	}

	// RVA 0x23929EC
	public void OnActorShowDodgeFontEvent(Vector3 pos)
	{
		throw null;
	}

	// RVA 0x2392A00
	public void OnActorRobGoldEvent(int addGold, int type, int playerID)
	{
		throw null;
	}

	// RVA 0x2392A14
	public void OnActorLookAtTargetEvent(int actorID)
	{
		throw null;
	}

	// RVA 0x2392A28
	public void OnActorStartAttackEvent(int actorID, Vector3 pos)
	{
		throw null;
	}

	// RVA 0x2392A3C
	public void OnActorChangeStateEvent(ActorState actorState)
	{
		throw null;
	}

	// RVA 0x2392A50
	public void OnActorMovingStateChangeEvent(MovingState movingStatus)
	{
		throw null;
	}

	// RVA 0x238DDE0
	public void OnActorCreateEffectEvent(int actorID, int effectID, Vector3 pos, float arg2 = 0f)
	{
		throw null;
	}

	// RVA 0x2392A64
	public void OnActorCreateBulletEvent(int actorID, int dataID, float atkerID, float deferID)
	{
		throw null;
	}

	// RVA 0x2392A78
	public void OnActorBulletChgTargetEvent(int bulletGuid, int defID)
	{
		throw null;
	}

	// RVA 0x2392B00
	public void OnActorBuffChgEventHandler(int actorID, int effectID, float v)
	{
		throw null;
	}

	// RVA 0x2392B14
	public void OnActorBecomeFocusEvent(Actor source)
	{
		throw null;
	}

	// RVA 0x2392B28
	public void OnActorFocusStateChangeEvent()
	{
		throw null;
	}

	// RVA 0x2392B3C
	public void OnActorAttriChgEventHandler(AttriType attriType, float resultValue)
	{
		throw null;
	}

	// RVA 0x2392B50
	public void OnActorWaypointEvent(Vector3 waypoint)
	{
		throw null;
	}

	// RVA 0x2392B64
	public void OnActorBeforeSwingEvent()
	{
		throw null;
	}

	// RVA 0x2392B78
	public void OnActorAfterApplyDamageEvent(DamageResult source)
	{
		throw null;
	}

	// RVA 0x2392B8C
	public void OnActorUnderAttackEvent(DamageSource source)
	{
		throw null;
	}

	// RVA 0x2392BA0
	public void OnActorBeforeHurtEvent(DamageSource source)
	{
		throw null;
	}

	// RVA 0x2392BB4
	public void OnActorAfterHurtEvent(Actor source, int damage)
	{
		throw null;
	}

	// RVA 0x2392BC8
	public void OnActorDeadEvent(Actor source, bool isOnActorAfterDeadEvent = true)
	{
		throw null;
	}

	// RVA 0x2392DB4
	public void OnActorAfterDeadEvent(Actor source)
	{
		throw null;
	}

	// RVA 0x2392CE0
	public void OnActorBuryEvent(Actor source)
	{
		throw null;
	}

	// RVA 0x2392DC8
	public void OnActorMovement(Vector3 des, float dis)
	{
		throw null;
	}

	// RVA 0x2392DF0
	public void OnActorStopMove()
	{
		throw null;
	}

	// RVA 0x2392E04
	public void OnActorBreakout()
	{
		throw null;
	}

	// RVA 0x239340C
	public void OnActorAppear()
	{
		throw null;
	}

	// RVA 0x2393420
	public void OnActorKill(Actor deader)
	{
		throw null;
	}

	// RVA 0x2393440
	public void OnActorBuildDoneEvent()
	{
		throw null;
	}

	// RVA 0x2393454
	public void OnActorChgPositionEvent(Vector3 realpos)
	{
		throw null;
	}

	// RVA 0x2393468
	public void OnActorShowCriNumEvent(int critNum, Vector3 pos)
	{
		throw null;
	}

	// RVA 0x239347C
	public void OnActorShowDragonEvent(float num, Vector3 pos, float flat)
	{
		throw null;
	}

	// RVA 0x2393240
	public void ChangeBattleLine(int battleLine, Point newGridPoint)
	{
		throw null;
	}

	// RVA 0x2393490
	public void SetBattleLine(int battleLine)
	{
		throw null;
	}

	// RVA 0x23934D0
	public void ChgActorState(ActorState state)
	{
		throw null;
	}

	// RVA 0x2393588
	public virtual void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0x239369C
	public virtual void Init()
	{
		throw null;
	}

	// RVA 0x239388C
	public virtual void BuildDone()
	{
		throw null;
	}

	// RVA 0x23939A4
	public virtual void Destroy()
	{
		throw null;
	}

	// RVA 0x238E318
	public void AddComponent(ComponentType type, ActorComponent component)
	{
		throw null;
	}

	public T GetComponent<T>(ComponentType type) where T : ActorComponent
	{
		return null;
	}

	// RVA 0x2393814
	public Timer AddTimer(float interval, int totalCount, OnTime task)
	{
		throw null;
	}

	// RVA 0x2393498
	public Map GetBattleMap()
	{
		throw null;
	}

	// RVA 0x2393ABC
	public List<Actor> GetBattleLineActors(GroupDef groupDef)
	{
		throw null;
	}

	// RVA 0x2393B04
	private void _003CInit_003Eb__205_0()
	{
		throw null;
	}
}
