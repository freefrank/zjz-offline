
namespace BattleManager;

public class WaitingState : FSMState
{
	private Timer _waitingTimer;

	// RVA 0xDAF55C
	public override void OnEnter()
	{
		base.OnEnter();
		Actor owner = Owner;
		// the original inlines Actor.OnActorChangeStateEvent((ActorState)9): dead check, _currentState = 9, petrified check (Attri 0x46 == 1), fire ActorChangeStateEvent
		owner.OnActorChangeStateEvent((ActorState)9);
	}

	// RVA 0xDAF5A4
	public override bool OnMessage(FSMMessage message)
	{
		if (message.MessageType == FSMMessageType.Wait && message is WaitMessage)
		{
			if (_waitingTimer != null)
			{
				_waitingTimer.SetDeposedFlag();
			}
			TimerSystem timerSystem = Owner.Battle.TimerSystem;
			// PORT-CHECK: interval is read from message offset 0x14 (WaitMessage.WaitTime backing field)
			float interval = ((WaitMessage)message).WaitTime;
			OnTime task = new OnTime(_003COnMessage_003Eb__2_0);
			_waitingTimer = timerSystem.AddTimer(interval, 1, task, null);
			return true;
		}
		return false;
	}

	// RVA 0xDAF724
	public WaitingState()
	{
		_transitions = new System.Collections.Generic.List<FSMTransition>();
	}

	// RVA 0xDAF72C
	private void _003COnMessage_003Eb__2_0()
	{
		_fsm.SetActiveState(typeof(MoveState));
		_waitingTimer = null;
	}
}
