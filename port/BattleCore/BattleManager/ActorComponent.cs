
namespace BattleManager;

public abstract class ActorComponent
{
	protected TransformComponent _transform;

	protected Actor _actor;

	public TransformComponent Transform
	{
		// RVA 0xBE6510
		get
		{
			return _transform;
		}
	}

	// RVA 0xBE6518
	public virtual void BeforeUpdate(float deltaTime)
	{

	}

	// RVA 0xBE651C
	public virtual void Update(float deltaTime)
	{

	}

	// RVA 0xBE6520
	public virtual void Init()
	{
		_transform = _actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
	}

	// RVA 0xBE658C
	public virtual void Start()
	{

	}

	// RVA 0xBE6590
	public void SetOwner(Actor actor)
	{
		_actor = actor;
	}

	// RVA 0xBE6598
	public virtual void Deposed()
	{

	}

	// RVA 0xBE659C
	protected ActorComponent()
	{

	}
}
