using System;

namespace BattleManager;

[Serializable]
public class DataClanAI
{
	public int ID;

	public int Group;

	public int Round;

	public int[] Unit;

	public int[] Unit_Position;

	public int[] Hero;

	public int[] Hero_Position;

	// RVA 0x10EEC8C
	public DataClanAI()
	{
		throw null;
	}
}
