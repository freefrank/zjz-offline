using System;

namespace BattleManager;

[Serializable]
public class DataTitle
{
	public int ID;

	public string Title;

	public int Type;

	public int TypeNum;

	public string Icon;

	public string Tips;

	public string soundPath;

	// RVA 0x10EF060
	public DataTitle()
	{
		throw null;
	}
}
