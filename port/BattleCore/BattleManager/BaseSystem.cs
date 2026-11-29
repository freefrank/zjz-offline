
namespace BattleManager;

public class BaseSystem
{
	protected Battle _battle;

	// RVA 0xBFA940
	public virtual void Init(Battle battle)
	{
		throw null;
	}

	// RVA 0xBFAACC
	public virtual void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xBFAAD0
	public BaseSystem()
	{
		throw null;
	}
}
