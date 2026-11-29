
namespace BattleManager;

public class BuffHide : BuffBase
{
	// RVA 0xD3A3C0
	public override void OnApply()
	{
		_owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
		_owner.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		// inlined AttriComponent.Set((AttriType)0x35, 1f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x35, 1f);
	}

	// RVA 0xD3A3C4
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x35, 0f);
	}

	// RVA 0xD3A380
	public BuffHide()
	{
		throw null;
	}
}
