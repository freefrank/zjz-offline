
namespace BattleManager;

public class GlobalState : FSMState
{
	// RVA 0x10F49C0
	public override bool OnMessage(FSMMessage message)
	{
		int messageType = (int)message.MessageType;
		if (messageType == 3)
		{
			if (message is ChangeStateMessage changeMsg)
			{
				_fsm.SetActiveState(changeMsg.StateType);
			}
		}
		else
		{
			if (messageType != 2)
			{
				return false;
			}
			_fsm.SetActiveState(typeof(WaitingState));
			FSMState active = _fsm.ActiveState;
			active.OnMessage(message);
		}
		return true;
	}

	// RVA 0x10F4B28
	public GlobalState()
	{
		_transitions = new System.Collections.Generic.List<FSMTransition>();
	}
}
