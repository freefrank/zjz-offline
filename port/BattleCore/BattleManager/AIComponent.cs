
namespace BattleManager;

public class AIComponent : ActorComponent
{
	private FiniteStateMachine _fsm;

	public FiniteStateMachine FSM
	{
		// RVA 0x238AF68
		get
		{
			return _fsm;
		}
	}

	// RVA 0x238AF70
	public override void Init()
	{
		FiniteStateMachine fsm = new FiniteStateMachine();
		Actor actor = _actor;
		_fsm = fsm;
		fsm.Owner = actor;
		MoveState moveState = new MoveState();
		IdleState idleState = new IdleState();
		AttackState attackState = new AttackState();
		WaitingState waitingState = new WaitingState();
		GlobalState globalState = new GlobalState();
		_fsm.SetGlobalState(globalState);
		_fsm.AddState(moveState, null);
		_fsm.AddState(idleState, null);
		_fsm.AddState(attackState, null);
		_fsm.Init(moveState);
		_fsm.AddState(waitingState, null);
		_actor.ActorChangeOwnerEvent += new ActorChangeOwnerEventHandler(ToIdle);
		_transform = _actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
	}

	// RVA 0x238B2A8
	public override void Update(float deltaTime)
	{
		_fsm.Update();
	}

	// RVA 0x238B2DC
	public void WaitingForCollision(float deltaTime)
	{
		FiniteStateMachine fsm = _fsm;
		fsm.HandlerMessage(new WaitMessage(deltaTime));
	}

	// RVA 0x238B368
	private void ToIdle()
	{
		FiniteStateMachine fsm = _fsm;
		FSMState state = null;
		if (fsm.StateDict.TryGetValue(typeof(IdleState), out state))
		{
			fsm.SetActiveState(state);
		}
	}

	// RVA 0x238B400
	public AIComponent()
	{

	}
}
