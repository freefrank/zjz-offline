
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
			throw null;
		}
	}

	// RVA 0xBE6518
	public virtual void BeforeUpdate(float deltaTime)
	{
		throw null;
	}

	// RVA 0xBE651C
	public virtual void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xBE6520
	public virtual void Init()
	{
		throw null;
	}

	// RVA 0xBE658C
	public virtual void Start()
	{
		throw null;
	}

	// RVA 0xBE6590
	public void SetOwner(Actor actor)
	{
		throw null;
	}

	// RVA 0xBE6598
	public virtual void Deposed()
	{
		throw null;
	}

	// RVA 0xBE659C
	protected ActorComponent()
	{
		throw null;
	}
}
