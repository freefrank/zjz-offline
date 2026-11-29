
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
			throw null;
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
		throw null;
	}

	// RVA 0x10F19D0
	public virtual void OnTransition()
	{
		throw null;
	}

	// RVA 0x10F19D4
	public FSMTransition(FSMState fromState, FSMState nextState)
	{
		throw null;
	}

	// RVA 0x10F18FC
	public void SetFSM(FiniteStateMachine fsm)
	{
		throw null;
	}
}
