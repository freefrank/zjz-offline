
namespace BattleManager;

public class BuffPercentDamage : BuffDamage
{
	// RVA 0xD3ACE8
	public override void OnApply()
	{
		// PORT-CHECK: Ghidra shows AttriComponent.TakenDamage (RVA 0xBF6190) inlined here (same call sequence and strings as that method); written as the call. The null-config / petrify-buff code at the top of the pseudo-C is a mis-decoded neighbouring function and is ignored.
		float maxHp = _ownerAttriComponent.Get((AttriType)2);
		int harmType = _config.HarmType;
		float harmValue = _config.HarmValue;
		DamageSource source = new DamageSource(_caster, 0.0f, maxHp * harmValue, harmType, (eDamageType)2);
		_ownerAttriComponent.TakenDamage(source);
	}

	// RVA 0xD3A388
	public BuffPercentDamage()
	{
		throw null;
	}
}
