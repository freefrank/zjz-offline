
namespace BattleManager;

public class SyncEventComponent : ActorComponent
{
	private BattleSyncSystem _syncSystem;

	private AttriComponent _attriComponent;

	private float _currentHpCheck;

	private float _hpCheckThreshold;

	private bool _isFirstSync;

	// RVA 0x11353A0
	public override void Init()
	{
		base.Init();
		_actor.ActorWaypointEvent += waypointEvent;
		_actor.ActorBeforeSwingEvent += startAttackEvent;
		_actor.ActorAttriChgEvent += attriChgEvent;
		_actor.ActorAppearEvent += actorAppearEvent;
		_actor.ActorDeadEvent += actorDeadEvent;
		_actor.ActorSpecailDeadEvent += actorSpecialDeadEvent;
		_actor.ActorChangeStateEvent += actorChangeStateEvent;
		_actor.ActorMovingStateChangeEvent += actorMovingStateChange;
		_actor.ActorCreateEffectEvent += createEffectEvent;
		_actor.ActorCreateBulletEvent += createBullentEvent;
		_actor.ActorBulletChgTargetEvent += bulletChgTargetEvent;
		_actor.ActorBuffChgEvent += buffChgEvent;
		_actor.ActorLookAtTargetEvent += actorLookAtTargetEvent;
		_actor.ActorChgPositionEvent += chgPositionEvent;
		_actor.ActorBreakoutEvent += actorBreakOut;
		_actor.ActorRobGoldEvent += actorRobGold;
		_actor.ActorShowCriNumEvent += actorShowCirtNum;
		_actor.ActorShowDodgeFontEvent += actorShowDodgeFont;
		_actor.ActorShowDragonEvent += actorShowDargonNum;
		_actor.ActorStartAttackEvent += actorStartAttackEvent;
		_actor.ActorChangeBattleLineEvent += actorChangeBattleLine;
		_actor.AcotrForceSycnAttriEvent += acotrForceSycnAttriEvent;
		_syncSystem = _actor.Battle.SyncSystem;
		_attriComponent = _actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
	}

	// RVA 0x1135AE0
	private void acotrForceSycnAttriEvent()
	{
		if (_actor.Dead)
		{
			return;
		}
		MsgDef.SyncEvent e1 = new MsgDef.SyncEvent();
		e1.eventType = 5;
		e1.id = _actor.ActorID;
		e1.iArg1 = 2;
		e1.fArg2 = _attriComponent.Get((AttriType)2);
		_syncSystem.PushBattleEvent(e1);
		MsgDef.SyncEvent e2 = new MsgDef.SyncEvent();
		e2.eventType = 5;
		e2.id = _actor.ActorID;
		e2.iArg1 = 1;
		e2.fArg2 = _attriComponent.Get((AttriType)1);
		_syncSystem.PushBattleEvent(e2);
		MsgDef.SyncEvent e3 = new MsgDef.SyncEvent();
		e3.eventType = 5;
		e3.id = _actor.ActorID;
		e3.iArg1 = 8;
		e3.fArg2 = _attriComponent.Get((AttriType)8);
		_syncSystem.PushBattleEvent(e3);
		MsgDef.SyncEvent e4 = new MsgDef.SyncEvent();
		e4.eventType = 5;
		e4.id = _actor.ActorID;
		e4.iArg1 = 0x6b;
		e4.fArg2 = _attriComponent.Get((AttriType)0x6b);
		_syncSystem.PushBattleEvent(e4);
		MsgDef.SyncEvent e5 = new MsgDef.SyncEvent();
		e5.eventType = 5;
		e5.id = _actor.ActorID;
		e5.iArg1 = 0x12;
		e5.fArg2 = _attriComponent.Get((AttriType)0x12);
		_syncSystem.PushBattleEvent(e5);
		MsgDef.SyncEvent e6 = new MsgDef.SyncEvent();
		e6.eventType = 5;
		e6.id = _actor.ActorID;
		e6.iArg1 = 0x76;
		e6.fArg2 = _attriComponent.Get((AttriType)0x76);
		_syncSystem.PushBattleEvent(e6);
		MsgDef.SyncEvent e7 = new MsgDef.SyncEvent();
		e7.eventType = 5;
		e7.id = _actor.ActorID;
		e7.iArg1 = 0x6d;
		float v7 = _attriComponent.Get((AttriType)0x6d);
		if (v7 <= -90f)
		{
			v7 = -90f;
		}
		e7.fArg2 = v7;
		_syncSystem.PushBattleEvent(e7);
		MsgDef.SyncEvent e8 = new MsgDef.SyncEvent();
		e8.eventType = 5;
		e8.id = _actor.ActorID;
		e8.iArg1 = 0x36;
		e8.fArg2 = _attriComponent.Get((AttriType)0x36);
		AddFrameEvent(e8);
	}

	// RVA 0x1136330
	private void actorChangeBattleLine()
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x24;
		e.id = _actor.ActorID;
		e.iArg1 = _actor.MyBattleLine;
		AddFrameEvent(e);
	}

	// RVA 0x1136444
	private void actorRobGold(int addGold, int type, int playerID)
	{
		if (_actor.Dead)
		{
			return;
		}
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x1e;
		e.id = playerID;
		e.iArg1 = addGold;
		e.fArg2 = (float)type;
		AddFrameEvent(e);
	}

	// RVA 0x11365A4
	private void actorBreakOut()
	{
		_003C_003Ec__DisplayClass9_0 c = new _003C_003Ec__DisplayClass9_0();
		// PORT-CHECK: unused DataUnit local; the pseudo-C tail raises (null-check path) only if GetData() returned null, otherwise the value is unused
		DataUnit data = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		Player player = _actor.Player;
		player.BreakoutNum = player.BreakoutNum + 1;
		_actor.Player.AddTotalBreakNum(1);
		c.tmpActor = _actor.Player.GeneralSkillActor;
		c.tmpActor.AddTimer(10f, 1, new OnTime(c._003CactorBreakOut_003Eb__0));
		_actor.Battle.AddTotalBreakout(_actor.Player.ID);
	}

	// RVA 0x1136838
	private void actorLookAtTargetEvent(int actorID)
	{
		if (_actor.Dead)
		{
			return;
		}
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x17;
		e.id = _actor.ActorID;
		e.iArg1 = actorID;
		AddFrameEvent(e);
	}

	// RVA 0x1136970
	private void actorStartAttackEvent(int actorID, Vector3 pos)
	{
		if (_actor.Dead)
		{
			return;
		}
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 4;
		e.id = _actor.ActorID;
		e.iArg1 = actorID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = _transform.Position.X;
		e.pos.vZ = _transform.Position.Z;
		AddFrameEvent(e);
	}

	// RVA 0x1136BAC
	private void actorMovingStateChange(MovingState movingState)
	{
		if (_actor.Dead)
		{
			return;
		}
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 8;
		e.id = _actor.ActorID;
		e.iArg1 = (int)movingState;
		AddFrameEvent(e);
	}

	// RVA 0x1136CE4
	private void actorChangeStateEvent(ActorState actorState)
	{
		if (_actor.Dead)
		{
			return;
		}
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 7;
		e.id = _actor.ActorID;
		e.iArg1 = (int)actorState;
		AddFrameEvent(e);
	}

	// RVA 0x1136E1C
	private void actorDeadEvent(Actor source)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 1;
		e.id = _actor.ActorID;
		e.iArg1 = (source == null) ? (-1) : source.Player.ID;
		e.fArg2 = (float)_actor.DataID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = _transform.Position.X;
		e.pos.vZ = _transform.Position.Z;
		AddFrameEvent(e);
	}

	// RVA 0x1137088
	private void actorSpecialDeadEvent(Actor source)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x38;
		e.id = _actor.ActorID;
		e.iArg1 = (source == null) ? (-1) : source.Player.ID;
		e.fArg2 = (float)_actor.DataID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = _transform.Position.X;
		e.pos.vZ = _transform.Position.Z;
		AddFrameEvent(e);
	}

	// RVA 0x11372F4
	private void actorAppearEvent()
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0;
		e.id = _actor.ActorID;
		e.iArg1 = _actor.DataID;
		int createType = (int)_actor.CreateActorType;
		e.fArg2 = (float)(_actor.Player.ID | (createType << 3));
		e.pos = new MsgDef.Vector3();
		e.pos.vX = _transform.Position.X;
		e.pos.vZ = _transform.Position.Z;
		_syncSystem.PushBattleEvent(e);
		if ((int)_actor.ActorType != 5)
		{
			MsgDef.SyncEvent e2 = new MsgDef.SyncEvent();
			e2.eventType = 5;
			e2.id = _actor.ActorID;
			e2.iArg1 = 0x11;
			e2.fArg2 = _attriComponent.Get((AttriType)0x11);
			_syncSystem.PushBattleEvent(e2);
		}
		MsgDef.SyncEvent e3 = new MsgDef.SyncEvent();
		e3.eventType = 5;
		e3.id = _actor.ActorID;
		e3.iArg1 = 0x65;
		float maxHp = _attriComponent.Get((AttriType)2);
		float curHp = _attriComponent.Get((AttriType)1);
		_currentHpCheck = curHp / maxHp;
		e3.fArg2 = curHp / maxHp;
		_syncSystem.PushBattleEvent(e3);
		MsgDef.SyncEvent e4 = new MsgDef.SyncEvent();
		e4.eventType = 0x24;
		e4.id = _actor.ActorID;
		e4.iArg1 = _actor.MyBattleLine;
		AddFrameEvent(e4);
	}

	// RVA 0x11377CC
	private void waypointEvent(Vector3 waypoint)
	{
		if (_actor.Dead)
		{
			return;
		}
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 2;
		e.id = _actor.ActorID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = waypoint.X;
		e.pos.vZ = waypoint.Z;
		AddFrameEvent(e);
	}

	// RVA 0x1137998
	private void startAttackEvent()
	{

	}

	// RVA 0x113799C
	private void attriChgEvent(AttriType attribute, float resultValue)
	{
		if (_actor.Dead)
		{
			return;
		}
		int a = (int)attribute;
		float resultValue2 = resultValue;
		if (a < 0x36)
		{
			if (a < 9)
			{
				if ((uint)a > 8u)
				{
					return;
				}
				if (((1u << (a & 0x1f)) & 0x106u) == 0)
				{
					return;
				}
			}
			else
			{
				if (a == 0x11)
				{
					goto LAB_ab4;
				}
				if (a != 0x12)
				{
					if (a != 0x35)
					{
						return;
					}
					goto LAB_send;
				}
			}
		}
		else if (a < 0x6c)
		{
			if (a == 0x65)
			{
				float maxHp = _attriComponent.Get((AttriType)2);
				float curHp = _attriComponent.Get((AttriType)1);
				resultValue2 = curHp / maxHp;
				if (!_isFirstSync)
				{
					float last = _currentHpCheck;
					if (MathF.Abs(resultValue2 - last) < _hpCheckThreshold)
					{
						return;
					}
				}
				else
				{
					_isFirstSync = false;
				}
				_currentHpCheck = resultValue2;
				goto LAB_send;
			}
			if (a != 0x6b)
			{
				return;
			}
		}
		else
		{
			if (a == 0x6d)
			{
				resultValue2 = _attriComponent.Get((AttriType)0x6d);
				if (resultValue2 < -90f)
				{
					resultValue2 = -90f;
				}
				goto LAB_send;
			}
			if (a != 0x76)
			{
				if (a != 0x75)
				{
					return;
				}
				goto LAB_ab4;
			}
		}
		if (!_actor.IsFocus)
		{
			return;
		}
		goto LAB_send;
		LAB_ab4:
		if ((int)_actor.ActorType == 5)
		{
			return;
		}
		resultValue2 = _attriComponent.Get((AttriType)0x11);
		LAB_send:
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 5;
		e.id = _actor.ActorID;
		e.iArg1 = a;
		e.fArg2 = resultValue2;
		AddFrameEvent(e);
	}

	// RVA 0x1137CD0
	private void buffChgEvent(int actorID, int buffID, float value)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x12;
		e.id = _actor.ActorID;
		e.iArg1 = buffID;
		e.fArg2 = value;
		AddFrameEvent(e);
	}

	// RVA 0x1137E0C
	private void bulletChgTargetEvent(int bulletGuid, int targetID)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0xb;
		e.id = bulletGuid;
		e.iArg1 = targetID;
		AddFrameEvent(e);
	}

	// RVA 0x1137F04
	private void createEffectEvent(int actorID, int effectID, Vector3 pos, float arg2 = 0f)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 9;
		e.id = actorID;
		e.iArg1 = effectID;
		e.fArg2 = arg2;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = pos.X;
		e.pos.vZ = pos.Z;
		AddFrameEvent(e);
	}

	// RVA 0x11380F0
	private void createBullentEvent(int actorID, int effecID, float atkerID, float deferID)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 10;
		e.id = actorID;
		e.iArg1 = effecID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = atkerID;
		e.pos.vZ = deferID;
		AddFrameEvent(e);
	}

	// RVA 0x11382A8
	private void chgPositionEvent(Vector3 realPos)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x18;
		e.id = _actor.ActorID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = realPos.X;
		e.pos.vZ = realPos.Z;
		AddFrameEvent(e);
	}

	// RVA 0x1138440
	private void actorShowCirtNum(int num, Vector3 pos)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x1d;
		e.iArg1 = num;
		e.id = _actor.ActorID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = pos.X;
		e.pos.vY = pos.Y;
		e.pos.vZ = pos.Z;
		AddFrameEvent(e);
	}

	// RVA 0x1138648
	private void actorShowDargonNum(float num, Vector3 pos, float flat)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x2f;
		e.id = _actor.ActorID;
		e.iArg1 = (int)num;
		e.fArg2 = flat;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = pos.X;
		e.pos.vY = pos.Y;
		e.pos.vZ = pos.Z;
		AddFrameEvent(e);
	}

	// RVA 0x1138884
	private void actorShowDodgeFont(Vector3 pos)
	{
		MsgDef.SyncEvent e = new MsgDef.SyncEvent();
		e.eventType = 0x20;
		e.id = _actor.ActorID;
		e.pos = new MsgDef.Vector3();
		e.pos.vX = pos.X;
		e.pos.vY = pos.Y;
		e.pos.vZ = pos.Z;
		AddFrameEvent(e);
	}

	// RVA 0x1138A5C
	public SyncEventComponent()
	{
		_currentHpCheck = 1f;
		_hpCheckThreshold = 0.03f;
		_isFirstSync = true;
	}

	// @@new SyncEventComponent: // helper for the inlined `_syncSystem._frameEvents.events.Add(e)` sequence
	// helper for the inlined `_syncSystem._frameEvents.events.Add(e)` sequence
	private void AddFrameEvent(MsgDef.SyncEvent e)
	{
		// PORT-CHECK: original reads BattleSyncSystem._frameEvents (private) directly; GetBattleEvents() is assumed to return that same field
		_syncSystem.GetBattleEvents().events.Add(e);
	}
	// @@end

	// @@new SyncEventComponent: private sealed class _003C_003Ec__DisplayClass9_0
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Actor tmpActor;

		// RVA 0x1136830 (.ctor)
		public _003C_003Ec__DisplayClass9_0()
		{
		}

		// RVA 0x1138A7C
		public void _003CactorBreakOut_003Eb__0()
		{
			Player p = tmpActor.Player;
			p.BreakoutNum = p.BreakoutNum - 1;
		}
	}
	// @@end
}
