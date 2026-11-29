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
		// PORT-CHECK: original is PVEDataCache(1); the Shims stub PVEDataCache has no constructor argument (client-only cache), so the default constructor is used
		pveData = new PVEDataCache();
		LineCapacity = 2;
		_finishChooseRune = false;
		GameMode = (eGameMode)5;
		_battleLineActors = new Dictionary<int, Dictionary<int, List<Actor>>>();
		_magicActors = new List<Actor>();
		List<BattleLine> lines = new List<BattleLine>();
		lines.Add((BattleLine)0);
		_battleLines = lines;
		// PORT-CHECK: loop condition is not visible in the decompile (the exit test was optimised away); assumed i < _battleLines.Count, same as Battle.Init
		for (int i = 0; i < _battleLines.Count; i++)
		{
			int lineKey = (int)_battleLines[i];
			List<Actor> leftList = new List<Actor>();
			List<Actor> rightList = new List<Actor>();
			_battleLineActors[lineKey] = new Dictionary<int, List<Actor>>();
			_battleLineActors[lineKey][1] = leftList;
			_battleLineActors[lineKey][2] = rightList;
		}
		// the battleData argument is ignored: this mode always uses row 3
		_battleData = BattleDataConfig.Instance.GetData(3);
		_firstWaveInterval = (float)_battleData.FirstTurnTime;
		_waveInterval = (float)_battleData.TurnTime;
		random = new Random();
		random.Init(seed);
		_currentTime = 0f;
		_leftTime = _firstWaveInterval;
		DataBattle bd = _battleData;
		_mapWidth = Battle.mapWidth;
		_mapHeight = Battle.mapHeight;
		float spaceLength = bd.SpaceLength;
		// PORT-CHECK: loop condition is not visible in the decompile; assumed i < _battleLines.Count
		for (int i = 0; i < _battleLines.Count; i++)
		{
			Vector3 startBase = Battle.mapStartPos;
			// rt_da5bb8(0, 0, spaceLength, &v) is the Vector3(x, y, z) constructor
			Vector3 lineOffset = new Vector3(0f, 0f, spaceLength);
			lineOffset = lineOffset * (float)i;
			Vector3 linePos = startBase + lineOffset;
			_mapStartPos = linePos;
			short mapH = _mapHeight;
			short mapW = _mapWidth;
			float gridSize = Battle.mapGridSize;
			_gridSize = gridSize;
			Map map = new Map(mapW, mapH, linePos, gridSize);
			map.Init();
			_battleMap[(int)_battleLines[i]] = map;
		}
		_leftPlacementArea = new List<Rectangle>();
		_rightPlacementArea = new List<Rectangle>();
		Battle.GetPlacementAreas((GroupDef)1, _leftPlacementArea);
		Battle.GetPlacementAreas((GroupDef)2, _rightPlacementArea);
		_leftReinforcePlacementArea = new List<Rectangle>();
		_rightReinforcePlacementArea = new List<Rectangle>();
		Battle.GetReinforcementAreas((GroupDef)1, _leftReinforcePlacementArea);
		Battle.GetReinforcementAreas((GroupDef)2, _rightReinforcePlacementArea);
		_timerSystem = new TimerSystem();
		_timerSystem.Init(this);
		// PORT-CHECK: the OnTime delegate target is not visible in the decompile; startBattleRound assumed (Battle.Init does the same, and startBattleRound is what starts the rounds)
		_timerSystem.AddTimer(_firstWaveInterval, 1, new OnTime(startBattleRound), null);
		_pathSystem = new PathSystem();
		_pathSystem.Init(this);
		_battleSyncSystem = new BattleSyncSystem();
		_battleSyncSystem.Init(this);
		addPlayerToBattle(UserList, ai);
		addPlayerResource(_battleData.InitialGlod);
		_leftBreakout = 0;
		_rightBreakout = 0;
		_breakoutLevel = 0;
		onAIRefreshBuild();
	}

	// RVA 0xD48028
	protected override void startBattleRound()
	{
		onBattleRound();
		// PORT-CHECK: the OnTime delegate target is not visible in the decompile (OnTime ctor shows no target); onCheckRoundEnd assumed (the only private method of this class that otherwise has no caller and tests round end)
		_timerSystem.AddTimer((float)_checkRoundInterval, _totalBattleRound, new OnTime(onCheckRoundEnd), null);
	}

	// RVA 0xD480E8
	protected override void addPlayerToBattle(List<UserData> UserList, int ai)
	{
		// original reads LineCapacity here and discards it
		int[] lineIdx = new int[1];
		UserData leftUser = UserList[0];
		UserData rightUser = UserList[1];
		PlayerSkillInfo.Add(0, new List<int>());
		PlayerSkillInfo.Add(1, new List<int>());
		SyncPlayerSkillInfo();
		Player leftPlayer = new Player((GroupDef)1, (GroupDef)2, 3);
		int aiIndex = rightUser.ai_strategy;
		ClanTaskPlayer rightPlayer = new ClanTaskPlayer((GroupDef)2, (GroupDef)1, aiIndex);
		AddPlayer(leftPlayer, rightPlayer, _leftPlayers, (BattleLine)lineIdx[0], leftUser);
		AddPlayer(rightPlayer, leftPlayer, _rightPlayers, (BattleLine)lineIdx[0], rightUser);
	}

	// RVA 0xD48D64
	private void onCheckRoundEnd()
	{
		if (_battlestate == 0)
		{
			foreach (KeyValuePair<int, List<Actor>> kv in _battleLineActors[0])
			{
				if (kv.Value.Count != 0)
				{
					return;
				}
			}
			_battlestate = 1;
			// PORT-CHECK: the OnTime delegate target is not visible in the decompile; onBattleRound assumed (starts the next wave after _waveInterval)
			_timerSystem.AddTimer(_waveInterval, 1, new OnTime(onBattleRound), null);
		}
	}

	// RVA 0xD48F84
	protected override void onBattleRound()
	{
		base.onBattleRound();
		_battlestate = 0;
		// PORT-CHECK: the OnTime delegate target is not visible in the decompile; onAIRefreshBuild assumed (the AI-refresh interval timer; the method is otherwise never referenced)
		_timerSystem.AddTimer((float)_aiRefreshInterval, 1, new OnTime(onAIRefreshBuild), null);
		// same loop as OnPridictionRoundEnd
		foreach (KeyValuePair<int, Player> pkv in _allPlayers)
		{
			Player ply = pkv.Value;
			SkillComponent skillComp = ply.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
			foreach (KeyValuePair<int, SkillBase> skv in skillComp.UnitAllSkills)
			{
				if (skv.Key == 0xaae72)
				{
					((UnionPridictionSkill)skv.Value).AddRound();
				}
			}
		}
	}

	// RVA 0xD47EA0
	private void onAIRefreshBuild()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player ply = kv.Value;
			if (ply.IsAI)
			{
				ply.RefreshAIBuilding(_currentRound + 1);
			}
		}
	}

	// RVA 0xD494B4
	public override bool SpecialBreakout()
	{
		return true;
	}

	// RVA 0xD494BC
	public override void GiveUp(int group)
	{
		bool canGiveUp = CanGiveUp();
		SyncEvent ev = new SyncEvent();
		if (!canGiveUp)
		{
			ev.eventType = 0x19;
			ev.id = group;
			ev.iArg1 = 0x12;
		}
		else
		{
			ev.eventType = 0x3f;
			ev.id = group;
			_battleSyncSystem.PushBattleEvent(ev);
			_battleEnd = true;
			// ((group + 1) % 2) + 1 with truncating remainder, as the compiler emitted it
			_winner = ((group + 1) % 2) + 1;
			ev = new SyncEvent();
			ev.eventType = 0x1c;
			ev.id = group;
		}
		_battleSyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xD49698
	protected override bool CanGiveUp()
	{
		return true;
	}

	// RVA 0xD496A0
	public override void FirstBlood(Player player)
	{
		return;
	}

	// RVA 0xD496A4
	protected override bool checkBattleEnd()
	{
		if (_aiPoint < _aiMaxPoint)
		{
			if (_currentRound <= _battleData.FinalRound)
			{
				if (!_battleEnd)
				{
					return false;
				}
			}
			else
			{
				_battleEnd = true;
				_winner = 1;
			}
		}
		else
		{
			_battleEnd = true;
			_winner = 2;
		}
		SyncEvent endEv = new SyncEvent();
		endEv.eventType = 0x1c;
		endEv.id = _winner % 2 + 1;
		_battleSyncSystem.PushBattleEvent(endEv);
		return _battleEnd;
	}

	// RVA 0xD497F0
	protected override bool CheckFinalRound()
	{
		if (_currentRound >= _battleData.FinalRound)
		{
			_battleEnd = true;
			_winner = 1;
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x1c;
			ev.id = _winner % 2 + 1;
			_battleSyncSystem.PushBattleEvent(ev);
		}
		return _battleEnd;
	}

	// RVA 0xD4990C
	public override void ActorChangeBattleLine(Actor actor, int nextBattleLine)
	{
		Player ply = actor.Player;
		int group = (int)ply.MyGroup;
		removeActorFormBattline(actor.MyBattleLine, group, actor);
		actor.OnActorBuryEvent(actor);
		if (group == 2)
		{
			DataUnit unitData = actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
			_aiPoint = _aiPoint + unitData.KillGold * 2;
		}
	}

	// RVA 0xD49A5C
	public override int CalBattleResult(int playerID)
	{
		int winner = Winner;
		int result = 3;
		if (playerID % 2 == winner - 1)
		{
			result = 1;
		}
		return result;
	}

	// RVA 0xD49AA0
	public void AddMercenary(string ID)
	{
		return;
	}

	// RVA 0xD49AA4
	public void DeleteMercenary(string ID)
	{
		return;
	}

	// RVA 0xD49AA8
	public void OnSTUpgrade()
	{
		// PORT-CHECK: not ported. The original upgrades the PVE strength-tower level on pveData (PVEDataCache.m_STLevel/m_STPoint/m_Gold, STConfig.GetData(level).UpgradeCost/UpgradeType). PVEDataCache is a client-only empty shim here, so this is a no-op.
		return;
	}

	// RVA 0xD49AD8
	public void OnTowerUpgrade()
	{
		return;
	}

	// RVA 0xD4903C
	private void OnPridictionRoundEnd()
	{
		foreach (KeyValuePair<int, Player> pkv in _allPlayers)
		{
			Player ply = pkv.Value;
			SkillComponent skillComp = ply.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
			foreach (KeyValuePair<int, SkillBase> skv in skillComp.UnitAllSkills)
			{
				if (skv.Key == 0xaae72)
				{
					((UnionPridictionSkill)skv.Value).AddRound();
				}
			}
		}
	}

	// RVA 0xD49ADC
	public override void UseSkill(int skillID, int playerID, Vector3 pos, int flag)
	{
		base.UseSkill(skillID, playerID, pos, flag);
		Player ply;
		bool found = _allPlayers.TryGetValue(playerID, out ply);
		// the rest of the original only reads BuyPrediction / DiamondNum / WarCoinNum / BuyPredictionCast and discards the values (no effect)
		if (flag == 1 && skillID == 0xaae72 && found)
		{
			int bp = ply.BuyPrediction;
			if (bp < 3)
			{
				int diamond = ply.DiamondNum;
				int warCoin = ply.WarCoinNum;
				int[] cast = BuyPredictionCast;
				int bp2 = ply.BuyPrediction;
			}
		}
	}

	// RVA 0xD49C74
	public ClanTaskBattle()
	{
		// the inlined Battle() field initialisation of the pseudo-C is done by the Battle() base constructor
		_checkRoundInterval = 10;
		_aiMaxPoint = 100;
		_aiRefreshInterval = 5;
	}
}
