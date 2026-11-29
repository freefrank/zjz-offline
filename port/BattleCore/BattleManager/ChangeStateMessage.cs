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
	public ChangeStateMessage() : base(default(FSMMessageType))
	{
		throw null;
	}

	public void SetState<T>() where T : FSMState
	{
	}
}
