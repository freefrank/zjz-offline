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
		throw null;
	}

	// RVA 0xDA7248
	public void ReloadData()
	{
		throw null;
	}

	// RVA 0xDA7524
	public Dictionary<int, DataTitle> GetAllData()
	{
		throw null;
	}

	// RVA 0xDA7574
	public DataTitle GetData(int id)
	{
		throw null;
	}

	// RVA 0xDA7674
	public List<int> GetContinueBreakout()
	{
		throw null;
	}

	// RVA 0xDA767C
	public List<int> GetTotalBreakout()
	{
		throw null;
	}

	// RVA 0xDA7684
	public int GetSuspendNum()
	{
		throw null;
	}

	// RVA 0xDA768C
	public int GetIDByTypeNum(int type, int typenum)
	{
		throw null;
	}

	// RVA 0xDA7850
	public TitleConfig()
	{
		throw null;
	}
}
