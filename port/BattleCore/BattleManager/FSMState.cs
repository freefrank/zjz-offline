using System.Collections.Generic;

namespace BattleManager;

public abstract class FSMState
{
	protected FiniteStateMachine _fsm;

	protected List<FSMTransition> _transitions;

	public Actor Owner
	{
		// RVA 0x10F190C
		get
		{
			return _fsm.Owner;
		}
	}

	public List<FSMTransition> Transitions
	{
		// RVA 0x10F18F4
		get
		{
			return _transitions;
		}
		// RVA 0x10F1948
		set
		{
			_transitions = value;
		}
	}

	// RVA 0x10F1860
	public virtual void OnEnter()
	{

	}

	// RVA 0x10F1864
	public virtual void OnUpdate()
	{

	}

	// RVA 0x10F1868
	public virtual void OnExit()
	{

	}

	// RVA 0x10F186C
	public void AddTransition(FSMTransition transition)
	{
		_transitions.Add(transition);
		// transition._fsm = _fsm (protected in FSMTransition; direct-store helper declared below)
		transition.R11SetFsmDirect(_fsm);
	}

	// RVA 0x10F1904
	public virtual bool OnMessage(FSMMessage message)
	{
		return false;
	}

	// RVA 0x10F1940
	public void SetFSM(FiniteStateMachine fsm)
	{
		_fsm = fsm;
	}

	// RVA 0x10F1950
	protected FSMState()
	{
		_transitions = new List<FSMTransition>();
	}
}
