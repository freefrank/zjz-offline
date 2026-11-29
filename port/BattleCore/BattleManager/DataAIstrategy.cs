using System;

namespace BattleManager;

[Serializable]
public class DataAIstrategy
{
	public int ID;

	public int Difficulty;

	public int[] UnitN;

	public int[] Area;

	// RVA 0x10EEC6C
	public DataAIstrategy()
	{
		throw null;
	}
}
