
namespace BattleManager;

public abstract class FSMTransition
{
	protected FiniteStateMachine _fsm;

	protected FSMState _nextState;

	protected FSMState _fromState;

	public Actor Actor
	{
		// RVA 0x10F1A0C
		get
		{
			return _fsm.Owner;
		}
	}

	// RVA 0x10F19C0
	public virtual bool IsValid()
	{
		return true;
	}

	// RVA 0x10F19C8
	public virtual FSMState GetNextState()
	{
		return _nextState;
	}

	// RVA 0x10F19D0
	public virtual void OnTransition()
	{

	}

	// RVA 0x10F19D4
	public FSMTransition(FSMState fromState, FSMState nextState)
	{
		_nextState = nextState;
		_fromState = fromState;
	}

	// RVA 0x10F18FC
	public void SetFSM(FiniteStateMachine fsm)
	{
		_fsm = fsm;
	}

	// @@new FSMTransition: // r11: lets FSMState.AddTransition store _fsm like the original (same as SetFSM)
	// r11: lets FSMState.AddTransition store _fsm like the original (same as SetFSM)
	internal void R11SetFsmDirect(FiniteStateMachine fsm)
	{
		_fsm = fsm;
	}
	// @@end
}
