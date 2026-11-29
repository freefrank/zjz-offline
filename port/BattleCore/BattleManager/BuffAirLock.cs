
namespace BattleManager;

public class BuffAirLock : BuffBase
{
	// RVA 0xD37644
	public override void OnApply()
	{
		// PORT-CHECK: the code after il2cpp_throw_null_reference in the pseudo-C (SetTarget(null), FSM Idle, Set(0x3c,1), Add(0xa0,+1)) is the body of BuffBase.stun() mis-merged into this function; only the DamageSource path is OnApply
		DamageSource ds = new DamageSource(_caster, 0f, _config.HarmValue, _config.HarmType, (eDamageType)2);
		_ownerAttriComponent.TakenDamage(ds);
		stun();
		_hasStun = true;
	}

	// RVA 0xD378E8
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add((AttriType)0xa0, -1.0f);
		if (0.0f < _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0xa0))
		{
			return;
		}
		// PORT-CHECK: the tail is AttriComponent.Set(0x3c, 0f) inlined (_attriData[0x3c] at Il2CppClass _2.method_count/property_count; event 0x3c when changed); written as the call
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x3c, 0.0f);
	}

	// RVA 0xD37A2C
	public BuffAirLock()
	{
		throw null;
	}
}
