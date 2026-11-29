using System;

namespace BattleManager;

public class ChangeStateMessage : FSMMessage
{
	private Type _stateType;

	public Type StateType
	{
		// RVA 0xD3C774
		get
		{
			return _stateType;
		}
	}

	// RVA 0xD3C768
	public ChangeStateMessage() : base((FSMMessageType)3)
	{
		// base ctor with FSMMessageType.ChangeState (3); the skeleton's base(default(FSMMessageType)) cannot carry it
		MessageType = FSMMessageType.ChangeState;
	}

	public void SetState<T>() where T : FSMState
	{
	}
}
