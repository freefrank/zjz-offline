using System.Collections.Generic;

namespace BattleManager;

public class SkillBase
{
	public int SkillLevel;

	public int JibanSkillID;

	public Actor DamnedBloodOwner;

	public DataSkill _data;

	public DataSkillCondition _triggerCondition;

	public DataTarget _targetCfg;

	public Actor MarkActor;

	public List<Actor> FriendList;

	protected int _castCount;

	protected List<Actor> _skillTargetList;

	protected Actor _owner;

	protected Actor _trueOwner;

	protected float _targetRange;

	protected bool _isCoolDown;

	protected AttriComponent _attriComponent;

	protected SkillComponent _skillComponent;

	protected int _spacialValue;

	protected int _hurtValue;

	protected float _curCDTime;

	protected int _magicBottonIndex;

	protected int _checkProble;

	public Actor Owner
	{
		// RVA 0x112933C
		get
		{
			throw null;
		}
		// RVA 0x1129344
		set
		{
			throw null;
		}
	}

	public bool IsCoolDown
	{
		// RVA 0x112934C
		get
		{
			throw null;
		}
		// RVA 0x1129354
		set
		{
			throw null;
		}
	}

	public float CurCDTime
	{
		// RVA 0x1129360
		get
		{
			throw null;
		}
		// RVA 0x1129368
		set
		{
			throw null;
		}
	}

	public int SpacialValue
	{
		// RVA 0x1129370
		get
		{
			throw null;
		}
		// RVA 0x1129378
		set
		{
			throw null;
		}
	}

	public int MagicBottonIndex
	{
		// RVA 0x1129380
		get
		{
			throw null;
		}
		// RVA 0x1129388
		set
		{
			throw null;
		}
	}

	public int CheckProble
	{
		// RVA 0x1129390
		get
		{
			throw null;
		}
		// RVA 0x1129398
		set
		{
			throw null;
		}
	}

	public int TriggerType
	{
		// RVA 0x11293A0
		get
		{
			throw null;
		}
	}

	public Actor TrueOwner
	{
		// RVA 0x11293CC
		get
		{
			throw null;
		}
		// RVA 0x11293D4
		set
		{
			throw null;
		}
	}

	// RVA 0x11293DC
	public void Init(int skillId, Actor owner)
	{
		throw null;
	}

	// RVA 0x11299BC
	public virtual bool CheckCondition(params object[] args)
	{
		throw null;
	}

	// RVA 0x1129D74
	public virtual void GetTarget(params object[] args)
	{
		throw null;
	}

	// RVA 0x112A1A0
	public virtual void Excute(params object[] args)
	{
		throw null;
	}

	// RVA 0x112A290
	public virtual void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0x112A2C4
	public float GetCurCD()
	{
		throw null;
	}

	// RVA 0x112A2CC
	public int GetCastCount()
	{
		throw null;
	}

	// RVA 0x112A2D4
	protected virtual bool checkCouldCast()
	{
		throw null;
	}

	// RVA 0x11291D4
	public bool CheckInRange(Actor _caster)
	{
		throw null;
	}

	// RVA 0x1127924
	protected void readyCast()
	{
		throw null;
	}

	// RVA 0x112B028
	protected virtual void onExcute()
	{
		throw null;
	}

	// RVA 0x112B728
	protected virtual void SetCDAfterSkillExcute()
	{
		throw null;
	}

	// RVA 0x112B5B4
	private static bool CheckRejectBuff(Actor target, DataTarget con)
	{
		throw null;
	}

	// RVA 0x11254B0
	public SkillBase()
	{
		throw null;
	}

	// RVA 0x112B944
	private void _003CreadyCast_003Eb__53_0()
	{
		throw null;
	}
}
