
namespace BattleManager;

public class BuffSleep : BuffBase
{
	// RVA 0xD3B0E4
	public override void OnApply()
	{
		DYLog.Log("被施加睡眠buff");
		_owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
		_owner.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		// inlined AttriComponent.Set((AttriType)0x4b, 1f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x4b, 1f);
	}

	// RVA 0xD3B13C
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x4b, 0f);
	}

	// RVA 0xD3A3B0
	public BuffSleep()
	{
		throw null;
	}
}
