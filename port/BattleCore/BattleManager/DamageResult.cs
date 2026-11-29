
namespace BattleManager;

public class DamageResult
{
	private eDamageResult _atkResult;

	private float _atkDmg;

	private Actor _defer;

	private int _hitEffect;

	public eDamageResult AtkResult
	{
		// RVA 0x10EE1E8
		get
		{
			return _atkResult;
		}
	}

	public float AtkDamage
	{
		// RVA 0x10EE1F0
		get
		{
			return _atkDmg;
		}
	}

	public Actor defer
	{
		// RVA 0x10EE1F8
		get
		{
			return _defer;
		}
	}

	public int HitEffect
	{
		// RVA 0x10EE200
		get
		{
			return _hitEffect;
		}
	}

	// RVA 0x10EE208
	public void Set(eDamageResult atkResult, float atkDamge, Actor def, int hitEffect = 0)
	{
		_atkResult = atkResult;
		_atkDmg = atkDamge;
		_defer = def;
		_hitEffect = hitEffect;
	}

	// RVA 0x10EE21C
	public DamageResult()
	{

	}
}
