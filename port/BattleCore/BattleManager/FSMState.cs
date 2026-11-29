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
			throw null;
		}
	}

	public List<FSMTransition> Transitions
	{
		// RVA 0x10F18F4
		get
		{
			throw null;
		}
		// RVA 0x10F1948
		set
		{
			throw null;
		}
	}

	// RVA 0x10F1860
	public virtual void OnEnter()
	{
		throw null;
	}

	// RVA 0x10F1864
	public virtual void OnUpdate()
	{
		throw null;
	}

	// RVA 0x10F1868
	public virtual void OnExit()
	{
		throw null;
	}

	// RVA 0x10F186C
	public void AddTransition(FSMTransition transition)
	{
		throw null;
	}

	// RVA 0x10F1904
	public virtual bool OnMessage(FSMMessage message)
	{
		throw null;
	}

	// RVA 0x10F1940
	public void SetFSM(FiniteStateMachine fsm)
	{
		throw null;
	}

	// RVA 0x10F1950
	protected FSMState()
	{
		throw null;
	}
}
