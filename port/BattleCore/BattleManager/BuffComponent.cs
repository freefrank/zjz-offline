using System.Collections.Generic;

namespace BattleManager;

public class BuffComponent : ActorComponent
{
	private List<BuffBase> _buffList;

	private Dictionary<int, int> _buffCount;

	private Dictionary<int, int> _effectList;

	private DataUnit tmpData;

	public List<BuffBase> BuffList
	{
		// RVA 0xD306D4
		get
		{
			return _buffList;
		}
	}

	public Dictionary<int, int> BuffCount
	{
		// RVA 0xD39330
		get
		{
			return _buffCount;
		}
	}

	public Dictionary<int, int> EffectList
	{
		// RVA 0xD39338
		get
		{
			return _effectList;
		}
	}

	// RVA 0xD39340
	public override void Init()
	{
		_buffCount = new Dictionary<int, int>();
		_buffList = new List<BuffBase>();
		_effectList = new Dictionary<int, int>();
		tmpData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
	}

	// RVA 0xD39434
	public override void Update(float deltaTime)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			_buffList[i].Update(deltaTime);
		}
		for (int i = 0; i < _buffList.Count; i++)
		{
			BuffBase buff = _buffList[i];
			if (buff.Dead)
			{
				_buffList.RemoveAt(i);
				int cnt = _buffCount.GetValue(buff.ID, 0);
				_buffCount[buff.ID] = cnt - 1;
			}
		}
	}

	// RVA 0xD39660
	public bool CanAddBuff(int curCount, int maxCount)
	{
		return curCount < maxCount;
	}

	// RVA 0xD316A4
	public void AddBuff(Actor caster, int buffId, float durationTime = 0f)
	{
		DataBuff buffConfig = BuffConfig.Instance.GetData(buffId);
		int count = _buffCount.GetValue(buffId, 0);
		if (_actor.ActorType == (ActorType)5)
		{
			if (buffConfig.ActiveToGod == 0.0f)
			{
				return;
			}
		}
		if (count < buffConfig.MaxCount)
		{
			DYLog.Log(string.Concat((object)_actor.ActorID, (object)"添加buff: ", (object)buffConfig.Name));
			BuffBase buff = BuffFactory.CreateBuff(_actor, caster, buffConfig, durationTime);
			_buffList.Add(buff);
			_buffCount.AddOrReplace(buffId, count + 1);
		}
		else if (!buffConfig.NoRefresh)
		{
			// PORT-CHECK: loop exit condition lost in pseudo-C; assumed index < _buffList.Count
			for (int index = 0; index < _buffList.Count; index++)
			{
				BuffBase b = _buffList[index];
				if (b.ID == buffId)
				{
					// PORT-CHECK: store of int 0 at BuffBase+0x14 (_totalTimer, float 0.0f)
					b._totalTimer = 0.0f;
					if (0 < buffConfig.BuffAtkCount)
					{
						AttriComponent attri = _actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
						attri.Set((AttriType)0x38, 0.0f);
					}
				}
			}
		}
	}

	// RVA 0xD39858
	public void AddAureoleBuff(Actor caster, int buffId, float range, float durationTime = 0f)
	{
		DataBuff buffConfig = BuffConfig.Instance.GetData(buffId);
		int count = _buffCount.GetValue(buffId, 0);
		if (_actor.ActorType == (ActorType)5)
		{
			if (buffConfig.ActiveToGod == 0.0f)
			{
				return;
			}
		}
		if (buffConfig.MaxCount <= count)
		{
			return;
		}
		object[] logArgs = new object[5];
		logArgs[0] = _actor.ActorID;
		logArgs[1] = "添加buff ";
		logArgs[2] = buffConfig.Name;
		logArgs[3] = " 作用对象：";
		logArgs[4] = caster.ActorID;
		DYLog.Log(string.Concat(logArgs));
		BuffBase item = BuffFactory.CreateBuff(_actor, caster, buffConfig, durationTime);
		((BuffAureole)item).SetRange(range);
		_buffList.Add(item);
		_buffCount.AddOrReplace(buffId, count + 1);
	}

	// RVA 0xD39514
	public void ClearDeadBuff()
	{
		for (int index = 0; index < _buffList.Count; index++)
		{
			BuffBase buff = _buffList[index];
			if (buff.Dead)
			{
				_buffList.RemoveAt(index);
				int cnt = _buffCount.GetValue(buff.ID, 0);
				_buffCount[buff.ID] = cnt - 1;
			}
		}
	}

	// RVA 0xD39C80
	public BuffComponent()
	{

	}
}
