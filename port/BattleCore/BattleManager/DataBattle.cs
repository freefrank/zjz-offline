using System;

namespace BattleManager;

[Serializable]
public class DataBattle
{
	public int ID;

	public int InitialGlod;

	public int InitialLumber;

	public int InitialFood;

	public int ChooseRuneTime;

	public int FirstTurnTime;

	public int TurnTime;

	public int FirstPay;

	public int PayUp;

	public int FirstBloodGold;

	public int TroopsRange;

	public int HomeRange;

	public int HalfRange;

	public int FinalRound;

	public int LumberMaxLever;

	public int[] WinType;

	public int[] LoseType;

	public int AIStrategy;

	public int AIGodID;

	public int RefuseGiveUp;

	public int[] UnlockRein;

	public int[] UnlockMagic;

	public float SpaceLength;

	public int GodSubAtc;

	public int GodSubLife;

	public float SpeedUpRate;

	public int BreakGoldRate;

	public int KillGoldRate;

	// RVA 0x10EEC74
	public DataBattle()
	{
		throw null;
	}
}
