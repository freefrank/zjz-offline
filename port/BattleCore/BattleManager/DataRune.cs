using System;

namespace BattleManager;

[Serializable]
public class DataRune
{
	public int ID;

	public string Title;

	public string Icon;

	public string Desc;

	public int Category;

	public int PreID;

	public int[] NeedResID;

	public int[] NeedResNum;

	public int[] AddID;

	public float[] AddNum;

	// RVA 0x10EED78
	public DataRune()
	{
		throw null;
	}
}
