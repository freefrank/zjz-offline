
namespace BattleManager;

public class UnionPridictionSkill : GeneralSkill
{
	private int _useCount;

	private int _remindCount;

	private int _pridictionID;

	private int _passAddRound;

	public int RemindCount
	{
		// RVA 0xDA9514
		get
		{
			// PORT-CHECK: Ghidra's field names in SkillBase subclasses are shifted by one slot (its "_useCount" is the dump's _remindCount at 0x98, its unnamed field_0x84 is _useCount at 0x94, its "_remindCount" is _pridictionID, its "_pridictionID" is _passAddRound); real names used here
			return _remindCount;
		}
	}

	public int PredictionIndex
	{
		// RVA 0xDA951C
		get
		{
			return _remindCount + _useCount;
		}
	}

	public int PridictionID
	{
		// RVA 0xDA9528
		get
		{
			return _pridictionID;
		}
		// RVA 0xDA9530
		set
		{
			_pridictionID = value;
		}
	}

	public float PredictionCD
	{
		// RVA 0xDA9538
		get
		{
			if (_remindCount < _triggerCondition.MaxCastCount)
			{
				return (float)_passAddRound / _triggerCondition.CD;
			}
			return 1f;
		}
	}

	// RVA 0xDA95A4
	public override bool CheckCondition(params object[] args)
	{
		if (_remindCount < 1)
		{
			if ((int)args[2] == 0)
			{
				return false;
			}
		}
		Excute(args);
		return false;
	}

	// RVA 0xDA9658
	public void AddRound()
	{
		// Ghidra's field names in SkillBase subclasses are shifted: its "_pridictionID" is _passAddRound, its "_useCount" is _remindCount
		DataSkillCondition cond = _triggerCondition;
		int round = _passAddRound + 1;
		_passAddRound = round;
		int cd = (int)cond.CD;
		int quotient = 0;
		if (cd != 0)
		{
			quotient = round / cd;
		}
		if (round == quotient * cd)
		{
			cond = _triggerCondition;
			int used = _remindCount;
			if (used < cond.MaxCastCount)
			{
				_remindCount = _remindCount + 1;
			}
		}
	}

	// RVA 0xDA96D8
	public override void Excute(params object[] args)
	{
		_owner.Player.MyRuneDic.GetValue(0x1d, 0f);
		if ((int)args[2] == 0)
		{
			int remind = _remindCount;
			_useCount = _useCount + 1;
			_remindCount = remind - 1;
		}
		int predictionID = _pridictionID;
		Battle battle = _owner.Battle;
		if (predictionID == -1)
		{
			battle.Prediction(_owner.Player.ID);
		}
		else
		{
			battle.Prediction(_pridictionID);
			_pridictionID = -1;
		}
		// the original also did Console.WriteLine("释放预言技能") here (debug output, dropped)
	}

	// RVA 0xDA9880
	public UnionPridictionSkill()
	{
		_pridictionID = -1;
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
