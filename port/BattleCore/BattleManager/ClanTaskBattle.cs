using System.Collections.Generic;
using System.Runtime.InteropServices;
using MsgDef;

namespace BattleManager;

public class ClanTaskBattle : Battle
{
	private int _checkRoundInterval;

	private int _aiPoint;

	private int _aiMaxPoint;

	private int _aiRefreshInterval;

	private int _battlestate;

	public PVEDataCache pveData;

	// RVA 0xD476DC
	public override void Init(List<UserData> UserList = default, int seed = 0, int ai = 0, int battleData = 1, int gameMode = 1)
	{
		throw null;
	}

	// RVA 0xD48028
	protected override void startBattleRound()
	{
		throw null;
	}

	// RVA 0xD480E8
	protected override void addPlayerToBattle(List<UserData> UserList, int ai)
	{
		throw null;
	}

	// RVA 0xD48D64
	private void onCheckRoundEnd()
	{
		throw null;
	}

	// RVA 0xD48F84
	protected override void onBattleRound()
	{
		throw null;
	}

	// RVA 0xD47EA0
	private void onAIRefreshBuild()
	{
		throw null;
	}

	// RVA 0xD494B4
	public override bool SpecialBreakout()
	{
		throw null;
	}

	// RVA 0xD494BC
	public override void GiveUp(int group)
	{
		throw null;
	}

	// RVA 0xD49698
	protected override bool CanGiveUp()
	{
		throw null;
	}

	// RVA 0xD496A0
	public override void FirstBlood(Player player)
	{
		throw null;
	}

	// RVA 0xD496A4
	protected override bool checkBattleEnd()
	{
		throw null;
	}

	// RVA 0xD497F0
	protected override bool CheckFinalRound()
	{
		throw null;
	}

	// RVA 0xD4990C
	public override void ActorChangeBattleLine(Actor actor, int nextBattleLine)
	{
		throw null;
	}

	// RVA 0xD49A5C
	public override int CalBattleResult(int playerID)
	{
		throw null;
	}

	// RVA 0xD49AA0
	public void AddMercenary(string ID)
	{
		throw null;
	}

	// RVA 0xD49AA4
	public void DeleteMercenary(string ID)
	{
		throw null;
	}

	// RVA 0xD49AA8
	public void OnSTUpgrade()
	{
		throw null;
	}

	// RVA 0xD49AD8
	public void OnTowerUpgrade()
	{
		throw null;
	}

	// RVA 0xD4903C
	private void OnPridictionRoundEnd()
	{
		throw null;
	}

	// RVA 0xD49ADC
	public override void UseSkill(int skillID, int playerID, Vector3 pos, int flag)
	{
		throw null;
	}

	// RVA 0xD49C74
	public ClanTaskBattle()
	{
		throw null;
	}
}
