using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class FiniteStateMachine
{
	protected FSMState _globalState;

	protected FSMState _activeState;

	protected FSMState _initState;

	protected Dictionary<Type, FSMState> _stateDict;

	public FSMState ActiveState
	{
		// RVA 0x10F1FD0
		get
		{
			throw null;
		}
	}

	public FSMState InitState
	{
		// RVA 0x10F1FD8
		get
		{
			throw null;
		}
	}

	[field: Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public Actor Owner
	{
		// RVA 0x10F1938
		get
		{
			throw null;
		}
		// RVA 0x10F1FE0
		set
		{
			throw null;
		}
	}

	public Dictionary<Type, FSMState> StateDict
	{
		// RVA 0x10F1FE8
		get
		{
			throw null;
		}
	}

	// RVA 0x10F1BE0
	public virtual void Update()
	{
		throw null;
	}

	// RVA 0x10F1E10
	public virtual void Init(FSMState state)
	{
		throw null;
	}

	// RVA 0x10F1E18
	public void SetGlobalState(FSMState state)
	{
		throw null;
	}

	// RVA 0x10F1D00
	protected bool CheckValidTransition(FSMState state)
	{
		throw null;
	}

	// RVA 0x10EE07C
	public void SetActiveState(Type type)
	{
		throw null;
	}

	// RVA 0x10F1CB0
	public void SetActiveState(FSMState state)
	{
		throw null;
	}

	// RVA 0x10F1E24
	public void AddState(FSMState state, List<FSMTransition> transitions = default)
	{
		throw null;
	}

	// RVA 0x10F1F74
	public virtual void HandlerMessage(FSMMessage message)
	{
		throw null;
	}

	// RVA 0x10F1FF0
	public FiniteStateMachine()
	{
		throw null;
	}
}
