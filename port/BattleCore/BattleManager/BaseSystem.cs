
namespace BattleManager;

public class BaseSystem
{
	protected Battle _battle;

	// RVA 0xBFA940
	public virtual void Init(Battle battle)
	{
		_battle = battle;
		// PORT-CHECK: delegate construction args dropped by the decompile; read as new BattleTickEventHandler(this.Update) added to battle.BattleTickEvent (same as b26)
		battle.BattleTickEvent += new BattleTickEventHandler(Update);
	}

	// RVA 0xBFAACC
	public virtual void Update(float deltaTime)
	{

	}

	// RVA 0xBFAAD0
	public BaseSystem()
	{
		throw null;
	}
}
