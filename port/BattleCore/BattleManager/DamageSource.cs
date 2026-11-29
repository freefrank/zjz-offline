
namespace BattleManager;

public class DamageSource
{
	public float A1_baseAtkValue
	{
		// RVA 0x10EE224
		get
		{
			return _A1_baseAtkValue_k__BackingField;
		}
		// RVA 0x10EE22C
		set
		{
			_A1_baseAtkValue_k__BackingField = value;
		}
	}

	public eAttackType A2_baseAtkType
	{
		// RVA 0x10EE234
		get
		{
			return _A2_baseAtkType_k__BackingField;
		}
		// RVA 0x10EE23C
		set
		{
			_A2_baseAtkType_k__BackingField = value;
		}
	}

	public float A3_addtionAtkValue
	{
		// RVA 0x10EE244
		get
		{
			return _A3_addtionAtkValue_k__BackingField;
		}
		// RVA 0x10EE24C
		set
		{
			_A3_addtionAtkValue_k__BackingField = value;
		}
	}

	public eAttackType A4_addtionAtkType
	{
		// RVA 0x10EE254
		get
		{
			return _A4_addtionAtkType_k__BackingField;
		}
		// RVA 0x10EE25C
		set
		{
			_A4_addtionAtkType_k__BackingField = value;
		}
	}

	public Actor Atker
	{
		// RVA 0x10EE264
		get
		{
			return _Atker_k__BackingField;
		}
		// RVA 0x10EE26C
		set
		{
			_Atker_k__BackingField = value;
		}
	}

	public float CritRate
	{
		// RVA 0x10EE274
		get
		{
			return _CritRate_k__BackingField;
		}
		// RVA 0x10EE27C
		set
		{
			_CritRate_k__BackingField = value;
		}
	}

	public float CritValue
	{
		// RVA 0x10EE284
		get
		{
			return _CritValue_k__BackingField;
		}
		// RVA 0x10EE28C
		set
		{
			_CritValue_k__BackingField = value;
		}
	}

	public float HitRate
	{
		// RVA 0x10EE294
		get
		{
			return _HitRate_k__BackingField;
		}
		// RVA 0x10EE29C
		set
		{
			_HitRate_k__BackingField = value;
		}
	}

	public float NormalReduce
	{
		// RVA 0x10EE2A4
		get
		{
			return _NormalReduce_k__BackingField;
		}
		// RVA 0x10EE2AC
		set
		{
			_NormalReduce_k__BackingField = value;
		}
	}

	public int EffectID
	{
		// RVA 0x10EE2B4
		get
		{
			return _EffectID_k__BackingField;
		}
		// RVA 0x10EE2BC
		set
		{
			_EffectID_k__BackingField = value;
		}
	}

	public eDamageType Damagetype
	{
		// RVA 0x10EE2C4
		get
		{
			return _Damagetype_k__BackingField;
		}
		// RVA 0x10EE2CC
		set
		{
			_Damagetype_k__BackingField = value;
		}
	}

	public float ShiledReduce
	{
		// RVA 0x10EE2D4
		get
		{
			return _ShiledReduce_k__BackingField;
		}
		// RVA 0x10EE2DC
		set
		{
			_ShiledReduce_k__BackingField = value;
		}
	}

	public float ShiledReduceAddtion
	{
		// RVA 0x10EE2E4
		get
		{
			return _ShiledReduceAddtion_k__BackingField;
		}
		// RVA 0x10EE2EC
		set
		{
			_ShiledReduceAddtion_k__BackingField = value;
		}
	}

	// RVA 0x10EE2F4
	public DamageSource(Actor atker, float nomalReduce, float A3_addtionAtkValue, int A4_addtionAtkType, eDamageType damagetype)
	{
		AttriComponent attri = atker.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float minAtk = attri.Get((AttriType)7);
		float maxAtk = attri.Get((AttriType)8);
		float rawMin = attri.GetRawData((AttriType)7);
		float rawMax = attri.GetRawData((AttriType)8);
		float rawAvg = (rawMin + rawMax) * 0.5f;
		float rolled = atker.Battle.random.Range(minAtk, maxAtk);
		float pct = attri.Get((AttriType)0x6b);
		_A1_baseAtkValue_k__BackingField = rolled + rawAvg * pct * 0.01f;
		float baseType = attri.Get((AttriType)0x3e);
		_A3_addtionAtkValue_k__BackingField = A3_addtionAtkValue;
		_A2_baseAtkType_k__BackingField = (eAttackType)(int)baseType;
		_A4_addtionAtkType_k__BackingField = (eAttackType)A4_addtionAtkType;
		_CritRate_k__BackingField = attri.Get((AttriType)0xe);
		_HitRate_k__BackingField = attri.Get((AttriType)0x1d);
		_NormalReduce_k__BackingField = nomalReduce;
		_Atker_k__BackingField = atker;
		_EffectID_k__BackingField = 0;
		_CritValue_k__BackingField = attri.Get((AttriType)0xf);
		_Damagetype_k__BackingField = damagetype;
	}

	// RVA 0x10EE5B4
	public DamageSource(Actor atker, float nomalReduce, eDamageType damagetype)
	{
		AttriComponent attri = atker.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float addAtk = attri.Get((AttriType)0x10);
		float addType = attri.Get((AttriType)0xb);
		float rawMin = attri.GetRawData((AttriType)7);
		float rawMax = attri.GetRawData((AttriType)8);
		float rawSum = rawMin + rawMax;
		float minAtk = attri.Get((AttriType)7);
		float maxAtk = attri.Get((AttriType)8);
		float rolled = atker.Battle.random.Range(minAtk, maxAtk);
		float pct = attri.Get((AttriType)0x6b);
		_A1_baseAtkValue_k__BackingField = rolled + rawSum * 0.5f * pct * 0.01f;
		float baseType = attri.Get((AttriType)0x3e);
		_A3_addtionAtkValue_k__BackingField = addAtk;
		_A2_baseAtkType_k__BackingField = (eAttackType)(int)baseType;
		_A4_addtionAtkType_k__BackingField = (eAttackType)(int)addType;
		_CritRate_k__BackingField = attri.Get((AttriType)0xe);
		_HitRate_k__BackingField = attri.Get((AttriType)0x1d);
		_NormalReduce_k__BackingField = nomalReduce;
		_Atker_k__BackingField = atker;
		_EffectID_k__BackingField = 0;
		_CritValue_k__BackingField = attri.Get((AttriType)0xf);
		_Damagetype_k__BackingField = damagetype;
	}

	// @@new DamageSource: // backing fields of the auto-properties (the skeleton declares only the properties)
	// backing fields of the auto-properties (the skeleton declares only the properties)
	private float _A1_baseAtkValue_k__BackingField;
	private eAttackType _A2_baseAtkType_k__BackingField;
	private float _A3_addtionAtkValue_k__BackingField;
	private eAttackType _A4_addtionAtkType_k__BackingField;
	private Actor _Atker_k__BackingField;
	private float _CritRate_k__BackingField;
	private float _CritValue_k__BackingField;
	private float _HitRate_k__BackingField;
	private float _NormalReduce_k__BackingField;
	private int _EffectID_k__BackingField;
	private eDamageType _Damagetype_k__BackingField;
	private float _ShiledReduce_k__BackingField;
	private float _ShiledReduceAddtion_k__BackingField;
	// @@end
}
