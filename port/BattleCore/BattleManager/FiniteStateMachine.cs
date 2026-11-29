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
			return _activeState;
		}
	}

	public FSMState InitState
	{
		// RVA 0x10F1FD8
		get
		{
			return _initState;
		}
	}

	[field: Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public Actor Owner
	{
		// RVA 0x10F1938
		get
		{
			return _Owner_k__BackingField;
		}
		// RVA 0x10F1FE0
		set
		{
			_Owner_k__BackingField = value;
		}
	}

	public Dictionary<Type, FSMState> StateDict
	{
		// RVA 0x10F1FE8
		get
		{
			return _stateDict;
		}
	}

	// RVA 0x10F1BE0
	public virtual void Update()
	{
		if (_initState != null)
		{
			SetActiveState(_initState);
			_initState = null;
		}
		if (_globalState != null)
		{
			List<FSMTransition> globalTransitions = _globalState.Transitions;
			if (0 < globalTransitions.Count && CheckValidTransition(_globalState))
			{
				return;
			}
		}
		if (CheckValidTransition(_activeState))
		{
			return;
		}
		_activeState.OnUpdate();
	}

	// RVA 0x10F1E10
	public virtual void Init(FSMState state)
	{
		_initState = state;
	}

	// RVA 0x10F1E18
	public void SetGlobalState(FSMState state)
	{
		_globalState = state;
		_stateDict[state.GetType()] = state;
		state.SetFSM(this);
	}

	// RVA 0x10F1D00
	protected bool CheckValidTransition(FSMState state)
	{
		List<FSMTransition> transitions = state.Transitions;
		if (transitions == null)
		{
			return false;
		}
		// PORT-CHECK: loop exit test is not visible in the decompile; reconstructed as index < Count, falling out to LAB_011f1dd4 (return false)
		for (int index = 0; index < transitions.Count; index++)
		{
			FSMTransition transition = transitions[index];
			if (transition.IsValid())
			{
				SetActiveState(transition.GetNextState());
				return true;
			}
			transitions = state.Transitions;
		}
		return false;
	}

	// RVA 0x10EE07C
	public void SetActiveState(Type type)
	{
		FSMState found = null;
		if (_stateDict.TryGetValue(type, out found))
		{
			SetActiveState(found);
		}
	}

	// RVA 0x10F1CB0
	public void SetActiveState(FSMState state)
	{
		if (_activeState != null)
		{
			_activeState.OnExit();
		}
		_activeState = state;
		state.OnEnter();
	}

	// RVA 0x10F1E24
	public void AddState(FSMState state, List<FSMTransition> transitions = default)
	{
		_stateDict[state.GetType()] = state;
		state.SetFSM(this);
		if (transitions != null)
		{
			if (0 < transitions.Count)
			{
				int index = 0;
				do
				{
					FSMTransition item = transitions[index];
					state.Transitions.Add(item);
					item.SetFSM(this);
					index = index + 1;
				}
				while (index < transitions.Count);
			}
		}
	}

	// RVA 0x10F1F74
	public virtual void HandlerMessage(FSMMessage message)
	{
		if (_activeState != null && _activeState.OnMessage(message))
		{
			return;
		}
		if (_globalState == null)
		{
			return;
		}
		_globalState.OnMessage(message);
	}

	// RVA 0x10F1FF0
	public FiniteStateMachine()
	{
		_stateDict = new Dictionary<Type, FSMState>();
	}

	// @@new FiniteStateMachine: // backing field of the auto-property Owner (the skeleton declares only the property)
	// backing field of the auto-property Owner (the skeleton declares only the property)
	private Actor _Owner_k__BackingField;
	// @@end
}
