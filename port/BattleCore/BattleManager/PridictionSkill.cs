
namespace BattleManager;

public class PridictionSkill : GeneralSkill
{
	private int _useCount;

	private float[] _castCD;

	private int _remindCount;

	private int _pridictionID;

	public int RemindCount
	{
		// RVA 0xD61210
		get
		{
			return _remindCount;
		}
	}

	public float PredictionCD
	{
		// RVA 0xD61E2C
		get
		{
			// NOTE: the pseudo-C names its fields by shifted offsets: float[] at *(long*)&_useCount is _castCD, *(int*)&_castCD is _remindCount, field_0x84 is _useCount
			float[] cd = _castCD;
			int idx = _remindCount + _useCount;
			float cdAt = cd[idx];
			float now = _owner.Battle.TimerSystem.TimeSinceStart;
			return cdAt - now;
		}
	}

	public int PredictionIndex
	{
		// RVA 0xD61EEC
		get
		{
			return _remindCount + _useCount;
		}
	}

	public int PridictionID
	{
		// RVA 0xD61EFC
		get
		{
			// Ghidra: *(int*)((long)&_castCD + 4), i.e. the int after _remindCount (names shifted by one slot, see PredictionCD)
			return _pridictionID;
		}
		// RVA 0xD61F04
		set
		{
			_pridictionID = value;
		}
	}

	// RVA 0xD61F0C
	public override bool CheckCondition(params object[] args)
	{
		if (_remindCount < 1)
		{
			int flag = (int)args[2];
			if (flag == 0)
			{
				return false;
			}
		}
		Excute(args);
		return false;
	}

	// RVA 0xD61FC0
	public override void Update(float deltaTime)
	{
		float now = _owner.Battle.TimerSystem.TimeSinceStart;
		float[] cd = _castCD;
		int idx = _remindCount + _useCount;
		if (cd[idx] < now)
		{
			_remindCount = _remindCount + 1;
		}
	}

	// RVA 0xD62094
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		Player ply = owner.Player;
		// the pseudo-C reads DicExtMethod.GetValue(ply._myRuneLevel, 0x1d, 0f) and discards the result (no side effects)
		int flag = (int)args[2];
		if (flag == 0)
		{
			int old = _remindCount;
			_useCount = _useCount + 1;
			_remindCount = old - 1;
		}
		owner = _owner;
		int pid = _pridictionID;
		Battle battle = owner.Battle;
		if (pid == -1)
		{
			owner = _owner;
			ply = owner.Player;
			battle.Prediction(ply.ID);
		}
		else
		{
			battle.Prediction(_pridictionID);
			_pridictionID = -1;
		}
		// PORT-CHECK: original ends with Console.Out.WriteLine("释放预言技能") (debug output only, dropped)
	}

	// RVA 0xD62230
	public PridictionSkill()
	{
		// PORT-CHECK: _castCD initial data is the static array blob 81C31529... read from global-metadata.dat at 0x590DC8 (5 floats: 0, 240, 600, 1080, 99999)
		_castCD = new float[] { 0f, 240f, 600f, 1080f, 99999f };
		_pridictionID = -1;
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
