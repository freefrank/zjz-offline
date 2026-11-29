
namespace BattleManager;

public abstract class Projectile : ActorComponent
{
	protected DataProjectile _config;

	protected Actor _caster;

	protected IMovement _movement;

	protected DamageSource _damageSource;

	protected bool _dead;

	private float _weakDamage;

	private Battle _battle;

	public DataProjectile Config
	{
		// RVA 0xD4C004
		get
		{
			return _config;
		}
	}

	public int ActorID
	{
		// RVA 0xD4BFD4
		get
		{
			return _actor.ActorID;
		}
	}

	public Actor Caster
	{
		// RVA 0xD622B0
		get
		{
			return _caster;
		}
	}

	public float WeakDamage
	{
		// RVA 0xD622B8
		get
		{
			return _weakDamage;
		}
	}

	public DamageSource DamageSource
	{
		// RVA 0xD622C0
		get
		{
			return _damageSource;
		}
	}

	// RVA 0xD5380C
	public virtual void InitProjectile(Actor caster, Actor target, eDamageType bullettype)
	{
		_caster = caster;
		Transform.Position = _caster.Transform.Position;
		// the original performs the Position copy twice
		Transform.Position = _caster.Transform.Position;
		Transform.Heading = _caster.Transform.Heading;
		float addtionAtkValue = _config.AHarmValue;
		AttriComponent casterAttri = _caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float modeValue = casterAttri.Get((AttriType)0x3f);
		if ((int)modeValue == 4)
		{
			float runeA = _caster.Player.MyRuneDic.GetValue(0x15, 0f);
			float runeB = _caster.Player.NewMyRune.GetValue(0x19, 0f);
			addtionAtkValue = addtionAtkValue * (runeA / 100f + 1f) * (runeB / 100f + 1f);
		}
		int addtionAtkType = _config.AHarmType;
		_damageSource = new DamageSource(_caster, 1f, addtionAtkValue, addtionAtkType, (eDamageType)bullettype);
		if (_config.HasNormalAtk)
		{
			return;
		}
		_damageSource.A1_baseAtkValue = 0f;
	}

	// RVA 0xD622C8
	public void SetAddHarm(float addHarm, eAttackType atcType)
	{
		_damageSource.A3_addtionAtkValue = addHarm;
		_damageSource.A4_addtionAtkType = atcType;
	}

	// RVA 0xD54188
	public void Destroy()
	{
		_dead = true;
	}

	// RVA 0xD545B8
	public override void Update(float deltaTime)
	{
		// empty
	}

	// RVA 0xD62338
	public virtual void FireToTarget(Actor target, Actor src)
	{
		// empty
	}

	// RVA 0xD6233C
	protected virtual void OnHitTarget(Actor target)
	{
		if (target == null)
		{
			return;
		}
		if (target.Dead)
		{
			return;
		}
		if (_config.buffID[0] != 0)
		{
			bool skipBuff = false;
			if (_config.type == 0xb)
			{
				if (target.Player.MyGroup == _caster.Player.MyGroup)
				{
					skipBuff = true;
				}
			}
			if (!skipBuff)
			{
				BuffComponent targetBuff = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				// PORT-CHECK: loop condition was dropped by the decompiler; read as i < buffID.Length; the AddBuff caster is _caster (register reused by the compiler)
				for (int i = 0; i < _config.buffID.Length; i++)
				{
					targetBuff.AddBuff(_caster, _config.buffID[i], 0f);
				}
			}
		}
		if (_config.ShowDamage)
		{
			DataUnit casterUnit = DataBaseConfig<UnitConfig>.Instance.GetData(_caster.DataID);
			Vector3 casterPos = _caster.Transform.Position;
			Vector3 offset = new Vector3(0f, casterUnit.CosY, 0f);
			Vector3 showPos = casterPos + offset;
			_caster.OnActorShowCriNumEvent((int)_config.AHarmValue, showPos);
		}
		float healValue;
		if (_config.type == 8)
		{
			if (0f < _config.AHarmValue)
			{
				healValue = _damageSource.A3_addtionAtkValue * _damageSource.NormalReduce;
				target.GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(healValue, false);
				return;
			}
		}
		if (_config.type == 0xb)
		{
			if (target.Player.MyGroup == _caster.Player.MyGroup)
			{
				// the original repeats the same group comparison once more before healing (always true here)
				if (target.Player.MyGroup == _caster.Player.MyGroup)
				{
					healValue = _damageSource.A3_addtionAtkValue * 0.5f;
					target.GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(healValue, false);
					return;
				}
				target.OnActorUnderAttackEvent(_damageSource);
				return;
			}
		}
		if (_config.type == 0xd)
		{
			_caster.GetComponent<SkillComponent>(ComponentType.SkillComponent).CastProjectileSkill();
			return;
		}
		target.OnActorUnderAttackEvent(_damageSource);
	}

	// RVA 0xD53670
	protected Projectile()
	{
		_weakDamage = 1f;
	}
}
