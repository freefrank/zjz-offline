using System.Collections.Generic;

namespace BattleManager;

public class TitleConfig : DataBaseConfig<TitleConfig>
{
	private Dictionary<int, DataTitle> _data;

	private List<int> _continueBreakout;

	private List<int> _totalBreakout;

	private int _suspendNum;

	// RVA 0xDA6F6C
	protected override void Init()
	{
		_data = GetConfig<Dictionary<int, DataTitle>>(Config.PATH.Title_CONFIG);
		foreach (KeyValuePair<int, DataTitle> kv in _data)
		{
			if (kv.Value.Type == 1)
			{
				_continueBreakout.Add(kv.Value.TypeNum);
			}
			else if (kv.Value.Type == 2)
			{
				_totalBreakout.Add(kv.Value.TypeNum);
			}
			else if (kv.Value.Type == 3)
			{
				_suspendNum = kv.Value.TypeNum;
			}
		}
	}

	// RVA 0xDA7248
	public void ReloadData()
	{
		_data = GetConfig<Dictionary<int, DataTitle>>(Config.PATH.Title_CONFIG);
		foreach (KeyValuePair<int, DataTitle> kv in _data)
		{
			if (kv.Value.Type == 1)
			{
				_continueBreakout.Add(kv.Value.TypeNum);
			}
			else if (kv.Value.Type == 2)
			{
				_totalBreakout.Add(kv.Value.TypeNum);
			}
			else if (kv.Value.Type == 3)
			{
				_suspendNum = kv.Value.TypeNum;
			}
		}
	}

	// RVA 0xDA7524
	public Dictionary<int, DataTitle> GetAllData()
	{
		// the original is Utils.DeepCopy<Dictionary<int, DataTitle>>(_data) inlined: BinaryFormatter serialize + deserialize into a fresh dictionary (same entry order, fresh DataTitle objects)
		Dictionary<int, DataTitle> copy = new Dictionary<int, DataTitle>();
		foreach (KeyValuePair<int, DataTitle> kv in _data)
		{
			DataTitle src = kv.Value;
			DataTitle dst = null;
			if (src != null)
			{
				dst = new DataTitle();
				dst.ID = src.ID;
				dst.Title = src.Title;
				dst.Type = src.Type;
				dst.TypeNum = src.TypeNum;
				dst.Icon = src.Icon;
				dst.Tips = src.Tips;
				dst.soundPath = src.soundPath;
			}
			copy.Add(kv.Key, dst);
		}
		return copy;
	}

	// RVA 0xDA7574
	public DataTitle GetData(int id)
	{
		return _data[id];
	}

	// RVA 0xDA7674
	public List<int> GetContinueBreakout()
	{
		return _continueBreakout;
	}

	// RVA 0xDA767C
	public List<int> GetTotalBreakout()
	{
		return _totalBreakout;
	}

	// RVA 0xDA7684
	public int GetSuspendNum()
	{
		return _suspendNum;
	}

	// RVA 0xDA768C
	public int GetIDByTypeNum(int type, int typenum)
	{
		foreach (KeyValuePair<int, DataTitle> kv in _data)
		{
			if (kv.Value.Type == type && kv.Value.TypeNum == typenum)
			{
				return kv.Value.ID;
			}
		}
		return 0;
	}

	// RVA 0xDA7850
	public TitleConfig()
	{
		// PORT-CHECK: the original runs field initialisers, then the DataBaseConfig ctor, which calls the virtual Init(). C# cannot create the fields before the base ctor from here,
		// so the base DataBaseConfig<T>() must have an EMPTY body (no Init() call) and Init() is called here at the end, after the fields exist.
		_data = new Dictionary<int, DataTitle>();
		_continueBreakout = new List<int>();
		_totalBreakout = new List<int>();
		Init();
	}
}
