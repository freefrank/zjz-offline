
namespace BattleManager;

public class BuffPetrified : BuffBase
{
	// RVA 0xD3ADDC
	public override void OnApply()
	{
		DYLog.Log("被施加石化buff");
		_owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
		_owner.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		// inlined AttriComponent.Set((AttriType)0x46, 1f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x46, 1f);
	}

	// RVA 0xD3AE34
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x46, 0f);
	}

	// RVA 0xD3A3A0
	public BuffPetrified()
	{
		throw null;
	}
}
