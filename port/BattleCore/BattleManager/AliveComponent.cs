
namespace BattleManager;

public class AliveComponent : ActorComponent
{
	private AttriComponent _attriComponent;

	// RVA 0xBF075C
	public override void Init()
	{
		_attriComponent = _actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
	}

	// RVA 0xBF07C8
	public override void Update(float deltaTime)
	{
		_attriComponent.Add((AttriType)0x36, -deltaTime);
		if (0.0001f < _attriComponent.Get((AttriType)0x36))
		{
			return;
		}
		if ((int)_attriComponent.Get((AttriType)0x3d) == 1)
		{
			// the pseudo-C inlines Actor.OnActorBuryEvent(actor) here
			_actor.OnActorBuryEvent(_actor);
			return;
		}
		_attriComponent.ShareHp(0.0f, _actor);
		// PORT-CHECK: the pseudo-C inlines _actor.OnActorDeadEvent(_actor, true) (Dead check, Get(0x52)==0 dead path, else bury + after-dead event); the call is used because those members are private in Actor
		_actor.OnActorDeadEvent(_actor, true);
	}

	// RVA 0xBE9700
	public AliveComponent()
	{
		throw null;
	}
}
