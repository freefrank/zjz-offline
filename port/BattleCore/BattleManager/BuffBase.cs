
namespace BattleManager;

public abstract class BuffBase
{
	public float _perTimer;

	public float _totalTimer;

	protected int _id;

	protected Actor _owner;

	protected Actor _caster;

	protected DataBuff _config;

	protected bool _isDead;

	protected bool _isRemoveAttri;

	protected int _maxCount;

	protected AttriComponent _ownerAttriComponent;

	protected float _changedDuration;

	protected float _effectTime;

	protected bool _isApply;

	protected bool _hasStun;

	public int[] BuffEffects
	{
		// RVA 0xD38324
		get
		{
			throw null;
		}
	}

	public bool Dead
	{
		// RVA 0xD38350
		get
		{
			throw null;
		}
	}

	public int ID
	{
		// RVA 0xD306DC
		get
		{
			throw null;
		}
	}

	public int MaxCount
	{
		// RVA 0xD38358
		get
		{
			throw null;
		}
	}

	public Actor Caster
	{
		// RVA 0xD38360
		get
		{
			throw null;
		}
	}

	// RVA 0xD37A40
	public virtual void OnInit(Actor owner, Actor caster, DataBuff config, float durationTime)
	{
		throw null;
	}

	// RVA 0xD370B4
	public virtual void OnApply()
	{
		throw null;
	}

	// RVA 0xD38368
	public virtual void OnRevertBuff()
	{
		throw null;
	}

	// RVA 0xD374B0
	public virtual void OnBuffVanish()
	{
		throw null;
	}

	// RVA 0xD37208
	public virtual void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD383B4
	protected virtual void AddAttri()
	{
		throw null;
	}

	// RVA 0xD38758
	protected virtual void RemoveAttri()
	{
		throw null;
	}

	// RVA 0xD37720
	protected void stun()
	{
		throw null;
	}

	// RVA 0xD38B5C
	protected void sleep()
	{
		throw null;
	}

	// RVA 0xD38CCC
	protected void hide()
	{
		throw null;
	}

	// RVA 0xD38E3C
	protected void petrified()
	{
		throw null;
	}

	// RVA 0xD38FAC
	protected void revertHide()
	{
		throw null;
	}

	// RVA 0xD39030
	protected void revertPetrified()
	{
		throw null;
	}

	// RVA 0xD3790C
	protected void revertStun()
	{
		throw null;
	}

	// RVA 0xD390B4
	protected void revertSleep()
	{
		throw null;
	}

	// RVA 0xD3763C
	protected BuffBase()
	{
		throw null;
	}
}
