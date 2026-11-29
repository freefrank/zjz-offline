using System.Collections.Generic;
using System.Runtime.InteropServices;
using MsgDef;

namespace BattleManager;

public class Battle
{
	public const int MidFightMaxBuildingNum = 16;

	public bool TestSolider;

	public static Vector3 mapStartPos;

	public static float mapGridSize;

	public static short mapWidth;

	public static short mapHeight;

	public static int maxBuildingCount;

	public int[] BuyPredictionCast;

	public bool useAIReplace;

	public bool updateSkillLimit;

	public Random random;

	protected int _fightID;

	protected int _winner;

	protected int _fightType;

	protected int _playMode;

	protected bool _isDebug;

	protected static int _placementGridCount;

	protected int _currentRound;

	protected float _currentTime;

	protected float _chooseRuneTime;

	protected float _leftTime;

	protected int _frameCount;

	protected Dictionary<int, Map> _battleMap;

	protected TimerSystem _timerSystem;

	protected PathSystem _pathSystem;

	protected BattleSyncSystem _battleSyncSystem;

	protected DataBattle _battleData;

	protected int _totalBattleRound;

	protected float _firstWaveInterval;

	protected float _waveInterval;

	protected Vector3 _mapStartPos;

	protected float _gridSize;

	protected List<Rectangle> _leftPlacementArea;

	protected List<Rectangle> _rightPlacementArea;

	protected List<Rectangle> _leftReinforcePlacementArea;

	protected List<Rectangle> _rightReinforcePlacementArea;

	protected int _playerIDCounter;

	protected List<Player> _leftPlayers;

	protected List<Player> _rightPlayers;

	protected Dictionary<int, Player> _allPlayers;

	protected Dictionary<int, float> _godHpRate;

	protected bool _battleEnd;

	protected bool _hasFirstBlood;

	protected GroupDef _firstBloodGroup;

	protected ReconnectHandler _reconnectHandler;

	protected int _reconnectPlayerID;

	protected Dictionary<int, Dictionary<int, List<Actor>>> _battleLineActors;

	protected Dictionary<int, Actor> _allActors;

	protected List<Actor> _magicActors;

	protected List<BattleLine> _battleLines;

	protected short _mapWidth;

	protected short _mapHeight;

	protected Actor _leftGOW;

	protected Actor _rightGOW;

	protected int _leftGOWIndex;

	protected int _rightGOWIndex;

	protected Vector3 _leftCenterPos;

	protected Vector3 _rightCenterPos;

	protected Rectangle _leftGOWBlock;

	protected Rectangle _rightGOWBlock;

	protected int _leftBreakout;

	protected int _rightBreakout;

	protected int _breakoutLevel;

	protected List<Actor> _updateActorList;

	protected Dictionary<int, List<int>> _playerAddedBuildings;

	protected Dictionary<int, List<int>> _playerAddedHeroBuildings;

	protected Dictionary<int, List<int>> _playerSkillInfo;

	protected int _idCount;

	protected Dictionary<int, Actor> _focusActorDict;

	protected bool _is2v2;

	protected int _playerIDCount;

	protected bool _finishChooseRune;

	protected int _heroNum;

	private BattleTickEventHandler m_BattleTickEvent;

	private BattleRoundEventHandler m_BattleRoundEvent;

	private BattleMapChangedEventHandler m_BattleMapChangedEvent;

	private BattleActorChangeEventHandler m_BattleActorChangeEvent;

	[field: Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public eGameMode GameMode
	{
		// RVA 0xBF4DF0
		get
		{
			return _GameMode_k__BackingField;
		}
		// RVA 0xBFAAD8
		set
		{
			_GameMode_k__BackingField = value;
		}
	}

	[field: Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	public int LineCapacity
	{
		// RVA 0xBFAAE0
		get
		{
			return _LineCapacity_k__BackingField;
		}
		// RVA 0xBFAAE8
		set
		{
			_LineCapacity_k__BackingField = value;
		}
	}

	public List<Player> LeftPlayers
	{
		// RVA 0xBFAAF0
		get
		{
			return _leftPlayers;
		}
	}

	public List<Player> RightPlayers
	{
		// RVA 0xBFAAF8
		get
		{
			return _rightPlayers;
		}
	}

	public DataBattle BattleData
	{
		// RVA 0xBF5864
		get
		{
			return _battleData;
		}
	}

	public Dictionary<int, List<int>> PlayerAddedBuildings
	{
		// RVA 0xBFAB00
		get
		{
			return _playerAddedBuildings;
		}
	}

	public Dictionary<int, List<int>> PlayerAddedHeroBuildings
	{
		// RVA 0xBFAB08
		get
		{
			return _playerAddedHeroBuildings;
		}
	}

	public Dictionary<int, Dictionary<int, List<Actor>>> BattleLineActor
	{
		// RVA 0xBFAB10
		get
		{
			return _battleLineActors;
		}
	}

	public Dictionary<int, List<int>> PlayerSkillInfo
	{
		// RVA 0xBFAB18
		get
		{
			return _playerSkillInfo;
		}
		// RVA 0xBFAB20
		set
		{
			_playerSkillInfo = value;
		}
	}

	public TimerSystem TimerSystem
	{
		// RVA 0xBFAB28
		get
		{
			return _timerSystem;
		}
	}

	public PathSystem PathSystem
	{
		// RVA 0xBFAB30
		get
		{
			return _pathSystem;
		}
	}

	public BattleSyncSystem SyncSystem
	{
		// RVA 0xBF1058
		get
		{
			return _battleSyncSystem;
		}
	}

	public int MapWidth
	{
		// RVA 0xBFAB38
		get
		{
			return (int)_mapWidth;
		}
	}

	public int MapHeight
	{
		// RVA 0xBFAB40
		get
		{
			return (int)_mapHeight;
		}
	}

	public bool HasFirstBlood
	{
		// RVA 0xBF585C
		get
		{
			return _hasFirstBlood;
		}
	}

	public bool BattleEnd
	{
		// RVA 0xBFAB54
		get
		{
			return _battleEnd;
		}
		// RVA 0xBFAB48
		set
		{
			_battleEnd = value;
		}
	}

	public int Winner
	{
		// RVA 0xBFAB5C
		get
		{
			return _winner;
		}
		// RVA 0xBFAB64
		set
		{
			_winner = value;
		}
	}

	public int FightID
	{
		// RVA 0xBFAB6C
		get
		{
			return _fightID;
		}
		// RVA 0xBFAB74
		set
		{
			_fightID = value;
		}
	}

	public int FightType
	{
		// RVA 0xBFAB7C
		get
		{
			return _fightType;
		}
		// RVA 0xBFAB84
		set
		{
			_fightType = value;
		}
	}

	public bool IsDebug
	{
		// RVA 0xBFAB8C
		get
		{
			return _isDebug;
		}
		// RVA 0xBFAB94
		set
		{
			_isDebug = value;
		}
	}

	public int PlayMode
	{
		// RVA 0xBFABA0
		get
		{
			return _playMode;
		}
		// RVA 0xBFABA8
		set
		{
			_playMode = value;
		}
	}

	public Actor LeftGOW
	{
		// RVA 0xBFABB0
		get
		{
			return _leftGOW;
		}
	}

	public Actor RightGOW
	{
		// RVA 0xBFABB8
		get
		{
			return _rightGOW;
		}
	}

	public List<BattleLine> BattleLines
	{
		// RVA 0xBFABC0
		get
		{
			return _battleLines;
		}
	}

	public int FrameCount
	{
		// RVA 0xBFABC8
		get
		{
			return _frameCount;
		}
	}

	public Dictionary<int, Actor> FocusActorDict
	{
		// RVA 0xBFABD0
		get
		{
			return _focusActorDict;
		}
	}

	public bool Is2v2
	{
		// RVA 0xBFABD8
		get
		{
			return _is2v2;
		}
	}

	public int HeroNum
	{
		// RVA 0xBFABE0
		get
		{
			return _heroNum;
		}
	}

	public event BattleTickEventHandler BattleTickEvent
	{
		// RVA 0xBFA9DC
		add
		{
			m_BattleTickEvent = (BattleTickEventHandler)System.Delegate.Combine(m_BattleTickEvent, value);
		}
		// RVA 0xBFABE8
		remove
		{
			m_BattleTickEvent = (BattleTickEventHandler)System.Delegate.Remove(m_BattleTickEvent, value);
		}
	}

	public event BattleRoundEventHandler BattleRoundEvent
	{
		// RVA 0xBFACD8
		add
		{
			m_BattleRoundEvent = (BattleRoundEventHandler)System.Delegate.Combine(m_BattleRoundEvent, value);
		}
		// RVA 0xBFADC8
		remove
		{
			m_BattleRoundEvent = (BattleRoundEventHandler)System.Delegate.Remove(m_BattleRoundEvent, value);
		}
	}

	public event BattleMapChangedEventHandler BattleMapChangedEvent
	{
		// RVA 0xBFAEB8
		add
		{
			m_BattleMapChangedEvent = (BattleMapChangedEventHandler)System.Delegate.Combine(m_BattleMapChangedEvent, value);
		}
		// RVA 0xBFAFA8
		remove
		{
			m_BattleMapChangedEvent = (BattleMapChangedEventHandler)System.Delegate.Remove(m_BattleMapChangedEvent, value);
		}
	}

	public event BattleActorChangeEventHandler BattleActorChangeEvent
	{
		// RVA 0xBFB098
		add
		{
			m_BattleActorChangeEvent = (BattleActorChangeEventHandler)System.Delegate.Combine(m_BattleActorChangeEvent, value);
		}
		// RVA 0xBFB188
		remove
		{
			m_BattleActorChangeEvent = (BattleActorChangeEventHandler)System.Delegate.Remove(m_BattleActorChangeEvent, value);
		}
	}

	// RVA 0xBF465C
	public Actor GetActor(int actorID)
	{
		foreach (KeyValuePair<int, Dictionary<int, List<Actor>>> line in _battleLineActors)
		{
			foreach (KeyValuePair<int, List<Actor>> group in line.Value)
			{
				foreach (Actor a in group.Value)
				{
					if (a.ActorID == actorID)
					{
						return a;
					}
				}
			}
		}
		return null;
	}

	// RVA 0xBFB278
	public void SetFocusActor(int actorID, int playerID)
	{
		Actor actor;
		if (_allActors.TryGetValue(actorID, out actor) && actor != null && !actor.Dead)
		{
			if (_focusActorDict.ContainsKey(playerID))
			{
				Actor old = _focusActorDict[playerID];
				if (old != null)
				{
					old.IsFocus = false;
				}
			}
			actor.IsFocus = true;
			_focusActorDict[playerID] = actor;
			actor.OnActorForceSycnAttriEvent();
		}
	}

	// RVA 0xBF4E14
	public Player GetPlayer(int playerID)
	{
		return _allPlayers[playerID];
	}

	// RVA 0xBFB3E8
	public Map GetBattleLineMap(int battleLine)
	{
		Map map;
		if (!_battleMap.TryGetValue(battleLine, out map))
		{
			map = null;
		}
		return map;
	}

	// RVA 0xBFB470
	public Dictionary<int, Map> GetBattleMaps()
	{
		return _battleMap;
	}

	// RVA 0xBFB478
	public List<Actor> GetBattleLineActors(int battleLine, GroupDef groupDef)
	{
		return _battleLineActors[battleLine][(int)groupDef];
	}

	// RVA 0xBFB510
	public List<Actor> GetMagicActors()
	{
		return _magicActors;
	}

	// RVA 0xBFB518
	public void AddLastGoldHPState(int winner)
	{
		Actor gow;
		int gowIndex;
		if (winner % 2 != 1)
		{
			gow = _leftGOW;
			gowIndex = _leftGOWIndex;
		}
		else
		{
			gow = _rightGOW;
			gowIndex = _rightGOWIndex;
		}
		float hp = gow.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHp);
		if (_allPlayers.ContainsKey(gowIndex + 2))
		{
			Player godPlayer = _allPlayers[gowIndex + 2];
			if (!godPlayer.IsDummy)
			{
				hp = hp + UnitConfig.Instance.GetData(godPlayer.GodID).HP;
			}
			hp = hp * 0.5f;
		}
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			if (!p.IsDummy)
			{
				if ((int)p.MyGroup == winner)
				{
					p.AddGoldBlood((int)hp);
				}
			}
		}
	}

	// RVA 0xBFB81C
	public virtual bool SpecialBreakout()
	{
		return false;
	}

	// RVA 0xBFB824
	public virtual void GiveUp(int group)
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
			// ((group + 1) % 2) + 1 with truncating remainder, as the compiler emitted it
			int winGroup = ((group + 1) % 2) + 1;
			AddLastGoldHPState(winGroup);
			CalGodFinalHpRate();
			_battleEnd = true;
			_winner = winGroup;
			ev = new SyncEvent();
			ev.eventType = 0x3c;
			ev.iArg1 = 1;
			Actor gow = (_winner == 1) ? _rightGOW : _leftGOW;
			ev.id = gow.ActorID;
			_battleSyncSystem.PushBattleEvent(ev);
			ev = new SyncEvent();
			ev.eventType = 0x1c;
			ev.id = group;
		}
		_battleSyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xBFBF60
	protected virtual bool CanGiveUp()
	{
		if (((uint)_fightType < 10u && ((1 << _fightType) & 0x206) != 0) || _isDebug)
		{
			return true;
		}
		return 9 < _currentRound;
	}

	// RVA 0xBFBFA0
	public void BattleOver(int winGroup)
	{
		_winner = winGroup;
		_battleEnd = true;
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x3c;
		ev.iArg1 = 1;
		Actor gow = (_winner == 1) ? _rightGOW : _leftGOW;
		ev.id = gow.ActorID;
		_battleSyncSystem.PushBattleEvent(ev);
		ev = new SyncEvent();
		ev.eventType = 0x1c;
		ev.id = winGroup % 2 + 1;
		_battleSyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xBFC160
	public void ForceEnd()
	{
		_battleEnd = true;
		_winner = -1;
	}

	// RVA 0xBFC174
	public virtual void ActorChangeBattleLine(Actor actor, int nextBattleLine)
	{
		int group = (int)actor.Player.MyGroup;
		removeActorFormBattline(actor.MyBattleLine, group, actor);
		int newGroup = (int)actor.Player.MyGroup;
		_battleLineActors[nextBattleLine][newGroup].Add(actor);
		if (m_BattleActorChangeEvent == null)
		{
			return;
		}
		m_BattleActorChangeEvent(nextBattleLine, newGroup, actor.ActorID);
	}

	// RVA 0xBFC418
	public virtual void FirstBlood(Player player)
	{
		_hasFirstBlood = false;
		player.ChangeMyGold(_battleData.FirstBloodGold, eGoldChange.FirstBlood);
		Player other = null;
		int otherID = (player.ID + 2) % 4;
		if (_allPlayers.TryGetValue(otherID, out other))
		{
			other.ChangeMyGold(_battleData.FirstBloodGold, eGoldChange.FirstBlood);
		}
		Dictionary<int, int> achieve = player.MyAchieve;
		if (achieve.ContainsKey(9))
		{
			achieve[9] = achieve[9] + 1;
		}
		else
		{
			achieve.Add(9, 1);
		}
		player.IsFirstBlood = 1;
		_firstBloodGroup = (GroupDef)(((uint)player.ID & 1u) + 1u);
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x22;
		ev.id = player.ID;
		ev.iArg1 = 1;
		_battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xBFC738
	public void Update(float deltaTime)
	{
		if (_battleEnd)
		{
			return;
		}
		if (!_finishChooseRune)
		{
			_finishChooseRune = true;
			foreach (KeyValuePair<int, Player> kv in _allPlayers)
			{
				Player p = kv.Value;
				if (!p.FinishRuneChoose)
				{
					int runePage = p.DefaltRunePage;
					p.FinishRuneChoose = true;
					string key = runePage.ToString();
					if (p.PlayerRunePages.ContainsKey(key))
					{
						Dictionary<string, float> runeList = p.PlayerRunePages[key];
						p.SetNewRunePage(runeList);
						p.CurChooseRunePage = runePage;
						SyncEvent runeEv = new SyncEvent();
						runeEv.eventType = 0x54;
						runeEv.id = p.ID;
						runeEv.iArg1 = runePage;
						_battleSyncSystem.PushBattleEvent(runeEv);
					}
				}
			}
			return;
		}
		if (checkCareerBattleEnd())
		{
			return;
		}
		ReconnectHandler reconnect = _reconnectHandler;
		_currentTime = _currentTime + deltaTime;
		_leftTime = _leftTime - deltaTime;
		_frameCount = _frameCount + 1;
		if (reconnect != null)
		{
			SyncBattleState state = _battleSyncSystem.GetCurrentBattleState(_reconnectPlayerID);
			reconnect(state);
			_reconnectHandler = null;
		}
		// the list may grow/shrink while actors update: Count is re-read every iteration
		for (int i = 0; i < _updateActorList.Count; i++)
		{
			_updateActorList[i].Update(deltaTime);
		}
		BattleTickEventHandler tick = m_BattleTickEvent;
		if (tick != null)
		{
			tick(deltaTime);
		}
		ClearDeadActor();
		SyncEvent frameEv = new SyncEvent();
		frameEv.eventType = 6;
		_battleSyncSystem.GetBattleEvents().events.Add(frameEv);
	}

	// RVA 0xBFD188
	protected void battlerReconnect(int playerID)
	{
		Player player = null;
		if (_allPlayers.TryGetValue(playerID, out player))
		{
			if (player.AIReplace)
			{
				NotifyAIReplace(playerID, false);
			}
		}
	}

	// RVA 0xBFD4A4
	public virtual SyncBattleState GetCurrentBattleState(int playerID)
	{
		battlerReconnect(playerID);
		syncBattleRound();
		syncAllPlayersProduct();
		syncAllPlayersGodState();
		syncAllPlayersTroopsState();
		syncPlayerSurrend(playerID);
		syncFriendSkill(playerID);
		syncBattleSkill();
		syncBattleCard();
		syncAllPlayersBuyPrediction();
		SyncPlayerSkillInfo();
		syncPlayerHasBreakOut();
		syncNewRunePage();
		syncAssistTeammateCount();
		syncBanHero();
		// PORT-CHECK: the native function has the body of BattleSyncSystem.GetCurrentBattleState (RVA 0xD2DE1C) inlined (it reads the battle via _battleSyncSystem._battle); compared against the already ported body they are the same, so this delegates instead of duplicating it
		return _battleSyncSystem.GetCurrentBattleState(playerID);
	}

	// RVA 0xBFCDB4
	public void ClearDeadActor()
	{
		for (int li = 0; li < _battleLines.Count; li++)
		{
			int line = (int)_battleLines[li];
			foreach (KeyValuePair<int, List<Actor>> kv in _battleLineActors[line])
			{
				List<Actor> list = kv.Value;
				for (int index = list.Count - 1; index >= 0; index--)
				{
					Actor a = list[index];
					if (a.Dead)
					{
						list.RemoveAt(index);
						_allActors.Remove(a.ActorID);
						battleLineActorChange(line, (int)a.Player.MyGroup, a);
					}
					else
					{
						if ((int)a.ActorType == 0)
						{
							a.GetComponent<BuffComponent>(ComponentType.BuffComponent).ClearDeadBuff();
						}
					}
				}
			}
		}
	}

	// RVA 0xC0081C
	public void CheckTitle()
	{
		List<int> continueBreakout = DataBaseConfig<TitleConfig>.Instance.GetContinueBreakout();
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player player = kv.Value;
			int n = 1;
			int level = 0;
			while (true)
			{
				int index = n - 1;
				if (continueBreakout.Count <= index)
				{
					break;
				}
				if (player.BreakoutNum < continueBreakout[index])
				{
					level = index;
					break;
				}
				int next = n;
				if (index != continueBreakout.Count - 1)
				{
					next = level;
				}
				n = n + 1;
				level = next;
			}
			if (player.TitleLevel < level)
			{
				player.TitleLevel = level;
				int titleId = DataBaseConfig<TitleConfig>.Instance.GetIDByTypeNum(1, continueBreakout[player.TitleLevel - 1]);
				if (titleId == 4)
				{
					Dictionary<int, int> achieve = player.MyAchieve;
					if (achieve.ContainsKey(10))
					{
						achieve[10] = achieve[10] + 1;
					}
					else
					{
						achieve.Add(10, 1);
					}
				}
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x22;
				ev.id = player.ID;
				ev.iArg1 = titleId;
				_battleSyncSystem.PushBattleEvent(ev);
			}
			else if (level == 0)
			{
				player.TitleLevel = 0;
			}
		}
	}

	// RVA 0xC00D58
	public void AddTotalBreakout(int playerID)
	{
		CheckTitle();
		List<int> totalBreakout = DataBaseConfig<TitleConfig>.Instance.GetTotalBreakout();
		int suspendNum = DataBaseConfig<TitleConfig>.Instance.GetSuspendNum();
		Player player = null;
		if (!_allPlayers.TryGetValue(playerID, out player))
		{
			return;
		}
		if ((playerID & 1) == 0)
		{
			int otherBreakout = _rightBreakout;
			_leftBreakout = _leftBreakout + 1;
			if (0 < otherBreakout)
			{
				if (suspendNum < otherBreakout)
				{
					Dictionary<int, int> achieve = player.MyAchieve;
					if (achieve.ContainsKey(0xc))
					{
						achieve[0xc] = achieve[0xc] + 1;
					}
					else
					{
						achieve.Add(0xc, 1);
					}
					int titleId = DataBaseConfig<TitleConfig>.Instance.GetIDByTypeNum(3, suspendNum);
					SyncEvent ev = new SyncEvent();
					ev.eventType = 0x22;
					ev.id = playerID;
					ev.iArg1 = titleId;
					_battleSyncSystem.PushBattleEvent(ev);
				}
				_rightBreakout = 0;
				_breakoutLevel = 0;
				return;
			}
			int n = 1;
			int level = 0;
			while (true)
			{
				int index = n - 1;
				if (totalBreakout.Count <= index)
				{
					break;
				}
				// PORT-CHECK: only this (left) branch scales the threshold by the battle line count; the right branch below compares against the plain threshold (as in the pseudo-C)
				if ((double)_leftBreakout < ((double)(_battleLines.Count - 2) * 0.5 + 1.0) * (double)totalBreakout[index])
				{
					level = index;
					break;
				}
				int next = n;
				if (index != totalBreakout.Count - 1)
				{
					next = level;
				}
				n = n + 1;
				level = next;
			}
			if (level <= _breakoutLevel)
			{
				return;
			}
			_breakoutLevel = level;
			int titleId2 = DataBaseConfig<TitleConfig>.Instance.GetIDByTypeNum(2, totalBreakout[_breakoutLevel - 1]);
			if (titleId2 == 8)
			{
				Dictionary<int, int> achieve2 = player.MyAchieve;
				if (achieve2.ContainsKey(0xb))
				{
					achieve2[0xb] = achieve2[0xb] + 1;
				}
				else
				{
					achieve2.Add(0xb, 1);
				}
			}
			SyncEvent ev2 = new SyncEvent();
			ev2.eventType = 0x22;
			ev2.id = playerID;
			ev2.iArg1 = titleId2;
			_battleSyncSystem.PushBattleEvent(ev2);
		}
		else
		{
			int otherBreakout = _leftBreakout;
			_rightBreakout = _rightBreakout + 1;
			if (0 < otherBreakout)
			{
				if (suspendNum < otherBreakout)
				{
					Dictionary<int, int> achieve = player.MyAchieve;
					if (achieve.ContainsKey(0xc))
					{
						achieve[0xc] = achieve[0xc] + 1;
					}
					else
					{
						achieve.Add(0xc, 1);
					}
					int titleId = DataBaseConfig<TitleConfig>.Instance.GetIDByTypeNum(3, suspendNum);
					SyncEvent ev = new SyncEvent();
					ev.eventType = 0x22;
					ev.id = playerID;
					ev.iArg1 = titleId;
					_battleSyncSystem.PushBattleEvent(ev);
				}
				_leftBreakout = 0;
				_breakoutLevel = 0;
				return;
			}
			int n = 1;
			int level = 0;
			while (true)
			{
				int index = n - 1;
				if (totalBreakout.Count <= index)
				{
					break;
				}
				if (_rightBreakout < totalBreakout[index])
				{
					level = index;
					break;
				}
				int next = n;
				if (index != totalBreakout.Count - 1)
				{
					next = level;
				}
				n = n + 1;
				level = next;
			}
			if (level <= _breakoutLevel)
			{
				return;
			}
			_breakoutLevel = level;
			int titleId2 = DataBaseConfig<TitleConfig>.Instance.GetIDByTypeNum(2, totalBreakout[_breakoutLevel - 1]);
			if (titleId2 == 8)
			{
				Dictionary<int, int> achieve2 = player.MyAchieve;
				if (achieve2.ContainsKey(0xb))
				{
					achieve2[0xb] = achieve2[0xb] + 1;
				}
				else
				{
					achieve2.Add(0xb, 1);
				}
			}
			SyncEvent ev2 = new SyncEvent();
			ev2.eventType = 0x22;
			ev2.id = playerID;
			ev2.iArg1 = titleId2;
			_battleSyncSystem.PushBattleEvent(ev2);
		}
	}

	// RVA 0xC01744
	public virtual void Init(List<UserData> UserList = default, int seed = 0, int ai = 0, int battleData = 1, int gameMode = 1)
	{
		_battleFieldBattleDataID = battleData;
		_heroNum = 1;
		int mode;
		switch (_playMode)
		{
			case 0:
			case 1:
				mode = 1;
				break;
			case 2:
			case 6:
			case 8:
				mode = _playMode;
				break;
			case 3:
				battleData = 2;
				mode = _playMode;
				break;
			case 4:
				battleData = 4;
				mode = _playMode;
				break;
			case 7:
				battleData = 5;
				mode = _playMode;
				break;
			case 9:
				battleData = 6;
				_heroNum = 2;
				mode = 9;
				break;
			default:
				mode = gameMode;
				break;
		}
		_finishChooseRune = false;
		_GameMode_k__BackingField = (eGameMode)mode;
		_LineCapacity_k__BackingField = 2;
		_battleLineActors = new Dictionary<int, Dictionary<int, List<Actor>>>();
		_magicActors = new List<Actor>();
		if (UserList == null || UserList.Count < 3)
		{
			List<BattleLine> lines = new List<BattleLine>();
			lines.Add(BattleLine.One);
			lines.Add(BattleLine.Center);
			_battleLines = lines;
		}
		else if (UserList.Count < 5)
		{
			eGameMode gm = _GameMode_k__BackingField;
			List<BattleLine> lines = new List<BattleLine>();
			lines.Add(BattleLine.One);
			if (gm == (eGameMode)2)
			{
				lines.Add(BattleLine.Center);
				_battleLines = lines;
				_LineCapacity_k__BackingField = 4;
			}
			else
			{
				lines.Add(BattleLine.Two);
				lines.Add(BattleLine.Center);
				_battleLines = lines;
			}
			_is2v2 = true;
		}
		for (int i = 0; i < _battleLines.Count; i++)
		{
			int key = (int)_battleLines[i];
			List<Actor> groupLeft = new List<Actor>();
			List<Actor> groupRight = new List<Actor>();
			_battleLineActors[key] = new Dictionary<int, List<Actor>>();
			_battleLineActors[key][1] = groupLeft;
			_battleLineActors[key][2] = groupRight;
		}
		_battleData = DataBaseConfig<BattleDataConfig>.Instance.GetData(battleData);
		_firstWaveInterval = (float)_battleData.FirstTurnTime;
		_waveInterval = (float)_battleData.TurnTime;
		random = new Random();
		random.Init(seed);
		_currentTime = 0f;
		_leftTime = _firstWaveInterval;
		_mapWidth = mapWidth;
		_mapHeight = mapHeight;
		float spaceLength = _battleData.SpaceLength;
		for (int i = 0; i < _battleLines.Count; i++)
		{
			Vector3 offset = new Vector3(0f, 0f, spaceLength);
			offset = offset * (float)i;
			Vector3 start = mapStartPos + offset;
			_mapStartPos = start;
			short mapH = _mapHeight;
			short mapW = _mapWidth;
			float size = mapGridSize;
			_gridSize = size;
			Map map = new Map(mapW, mapH, start, size);
			map.Init();
			_battleMap[(int)_battleLines[i]] = map;
		}
		_leftPlacementArea = new List<Rectangle>();
		_rightPlacementArea = new List<Rectangle>();
		GetPlacementAreas(GroupDef.Left, _leftPlacementArea);
		GetPlacementAreas(GroupDef.Right, _rightPlacementArea);
		_leftReinforcePlacementArea = new List<Rectangle>();
		_rightReinforcePlacementArea = new List<Rectangle>();
		GetReinforcementAreas(GroupDef.Left, _leftReinforcePlacementArea);
		GetReinforcementAreas(GroupDef.Right, _rightReinforcePlacementArea);
		_timerSystem = new TimerSystem();
		_timerSystem.Init(this);
		_timerSystem.AddTimer(_firstWaveInterval, 1, new OnTime(startBattleRound), null);
		_pathSystem = new PathSystem();
		_pathSystem.Init(this);
		_battleSyncSystem = new BattleSyncSystem();
		_battleSyncSystem.Init(this);
		addPlayerToBattle(UserList, ai);
		addPlayerResource(_battleData.InitialGlod);
		Point leftPt = new Point(10, _mapHeight / 2 - 1);
		Vector3 leftCenter = _battleMap[2].GetGridPosition(leftPt.X, leftPt.Y);
		Point rightPt = new Point(0x43, _mapHeight / 2 - 1);
		Vector3 rightCenter = _battleMap[2].GetGridPosition(rightPt.X, rightPt.Y);
		_leftCenterPos = leftCenter;
		_rightCenterPos = rightCenter;
		_leftGOWIndex = 0;
		_rightGOWIndex = 1;
		int leftGodID = _allPlayers[0].GodID;
		int rightGodID = _allPlayers[_rightGOWIndex].GodID;
		_leftGOW = AddActor(ActorType.GodOfWar, _leftCenterPos, _allPlayers[4], leftGodID, 2, CreateActorType.Normal);
		AttriComponent leftAttri = _leftGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (leftAttri != null)
		{
			leftAttri.Set((AttriType)0x4c, (float)_leftGOWIndex);
		}
		_rightGOW = AddActor(ActorType.GodOfWar, _rightCenterPos, _allPlayers[5], rightGodID, 2, CreateActorType.Normal);
		AttriComponent rightAttri = _rightGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (rightAttri != null)
		{
			rightAttri.Set((AttriType)0x4c, (float)_rightGOWIndex);
		}
		if (_GameMode_k__BackingField == (eGameMode)2)
		{
			AddActor(ActorType.OpenFOW, _rightCenterPos, _allPlayers[4], 0x3e9, 2, CreateActorType.Normal);
			AddActor(ActorType.OpenFOW, _leftCenterPos, _allPlayers[5], 0x3e9, 2, CreateActorType.Normal);
		}
		Map centerMap = _battleMap[2];
		_leftGOWBlock = new Rectangle(leftPt.X - 2, leftPt.Y - 2, 4, 4);
		_rightGOWBlock = new Rectangle(rightPt.X - 2, rightPt.Y - 2, 4, 4);
		centerMap.SetStructureBlock(_leftGOWBlock);
		centerMap.SetStructureBlock(_rightGOWBlock);
		_leftBreakout = 0;
		_rightBreakout = 0;
		_breakoutLevel = 0;
		syncBanHero();
	}

	// RVA 0xC039CC
	protected virtual void addPlayerToBattle(List<UserData> UserList, int ai)
	{
		int lineCapacity = _LineCapacity_k__BackingField;
		int[] lineIds = new int[2];
		lineIds[1] = 1;
		if (UserList == null)
		{
			initLocalBattle(ai);
			return;
		}
		int pairCount = UserList.Count / lineCapacity;
		int baseIndex = 0;
		for (int i = 0; i < UserList.Count / lineCapacity; i++)
		{
			if (0 < lineCapacity)
			{
				for (int j = 0; j < lineCapacity; j += 2)
				{
					int index = baseIndex + j;
					UserData userLeft = UserList[index];
					UserData userRight = UserList[index + 1];
					_playerSkillInfo.Add(index, new List<int>());
					_playerSkillInfo.Add(index + 1, new List<int>());
					SyncPlayerSkillInfo();
					Player playerLeft;
					if (userLeft.is_ai_mode == 1)
					{
						int goldLevel = userLeft.ai_gold_level;
						int strategy = userLeft.ai_strategy;
						playerLeft = new AIPlayer(GroupDef.Left, GroupDef.Right, goldLevel, strategy);
					}
					else
					{
						playerLeft = new Player(GroupDef.Left, GroupDef.Right, 3);
					}
					Player playerRight;
					if (userRight.is_ai_mode == 1)
					{
						int goldLevel = userRight.ai_gold_level;
						int strategy = userRight.ai_strategy;
						playerRight = new AIPlayer(GroupDef.Right, GroupDef.Left, goldLevel, strategy);
					}
					else
					{
						playerRight = new Player(GroupDef.Right, GroupDef.Left, 3);
					}
					AddPlayer(playerLeft, playerRight, _leftPlayers, (BattleLine)lineIds[i], userLeft);
					AddPlayer(playerRight, playerLeft, _rightPlayers, (BattleLine)lineIds[i], userRight);
				}
			}
			baseIndex += lineCapacity;
		}
		Player finalLeft = new Player(GroupDef.Left, GroupDef.Right, 3);
		Player finalRight = new Player(GroupDef.Right, GroupDef.Left, 3);
		AddPlayer(finalLeft, finalRight, _leftPlayers, (BattleLine)2, null);
		AddPlayer(finalRight, finalLeft, _rightPlayers, (BattleLine)2, null);
	}

	// RVA 0xC03EF4
	protected void initLocalBattle(int ai)
	{
		Player p0 = new Player((GroupDef)1, (GroupDef)2, 3);
		Player p1 = new Player((GroupDef)2, (GroupDef)1, 3);
		AddPlayer(p0, p1, _leftPlayers, _battleLines[1], null);
		AddPlayer(p1, p0, _rightPlayers, _battleLines[1], null);
		if (ai == 2)
		{
			p0 = new Player((GroupDef)1, (GroupDef)2, 3);
			p1 = new AIPlayer((GroupDef)2, (GroupDef)1, 3, 1);
		}
		else if (ai == 1)
		{
			p0 = new AIPlayer((GroupDef)1, (GroupDef)2, 3, 1);
			p1 = new Player((GroupDef)2, (GroupDef)1, 3);
		}
		AddPlayer(p0, p1, _leftPlayers, _battleLines[0], null);
		AddPlayer(p1, p0, _rightPlayers, _battleLines[0], null);
		_playerSkillInfo.Add((int)p0.MyGroup + (int)_battleLines[0] * 2 - 1, new List<int>());
		_playerSkillInfo.Add((int)p1.MyGroup + (int)_battleLines[0] * 2 - 1, new List<int>());
	}

	// RVA 0xC04288
	public void AddPlayerBuildingCard(Player player)
	{
		if (player.IsDummy)
		{
			return;
		}
		string rtn = player.CurrentRtnString;
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x51;
		ev.id = player.ID;
		ev.sArg3 = rtn;
		_battleSyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xC043D8
	public virtual void AddPlayer(Player player, Player target, List<Player> allies, BattleLine battleLine = (BattleLine)(0), UserData userData = default)
	{
		player.ID = (int)player.MyGroup + (int)battleLine * 2 - 1;
		if (_GameMode_k__BackingField == (eGameMode)2)
		{
			int newId = _playerIDCount;
			_playerIDCount = newId + 1;
			player.ID = newId;
		}
		if (battleLine == BattleLine.Center)
		{
			player.IsDummy = true;
			player.BuildHeroNum = 0;
		}
		else
		{
			_playerAddedBuildings[player.ID] = new List<int>();
			player.BuildHeroNum = 0;
		}
		player.Init(target, this, allies, (int)battleLine);
		_allPlayers[player.ID] = player;
		if (player.MyGroup == GroupDef.Left)
		{
			_leftPlayers.Add(player);
		}
		else if (player.MyGroup == GroupDef.Right)
		{
			_rightPlayers.Add(player);
		}
		if (userData == null)
		{
			player.FinishRuneChoose = true;
			int godId;
			if (player.MyGroup == GroupDef.Right)
			{
				// PORT-CHECK: original used BattleField.Instance.BattleDataID (see _battleFieldBattleDataID)
				godId = DataBaseConfig<BattleDataConfig>.Instance.GetData(_battleFieldBattleDataID).AIGodID;
			}
			else
			{
				godId = 0x65;
			}
			player.GodID = godId;
			player.GodIsDead = false;
		}
		else
		{
			DYLog.Warn("卡组：" + userData.free_card_data);
			player.GodID = userData.king_id;
			player.GodIsDead = false;
			player.InitRuneData(userData.talent_list);
			player.InitFixUnitData(userData.free_card_data);
			player.InitBuilding(userData.building_list);
			player.InitMagicData(userData.skill_list);
			player.DiamondNum = userData.diamond_num;
			player.WarCoinNum = userData.war_coin_num;
			player.CanUseRune = false;
			DYLog.Warn("符文：" + userData.rune_list);
			if (userData.rune_list.Length > 0)
			{
				// PORT-CHECK: JObject enumeration order / ToObject<Dictionary<string,float>> assumed identical to the game's Newtonsoft build
				Newtonsoft.Json.Linq.JObject runeObj = Newtonsoft.Json.Linq.JObject.Parse(userData.rune_list);
				if (runeObj.Count < 1)
				{
					player.CanUseRune = false;
				}
				else
				{
					player.CanUseRune = true;
					player.PlayerRunePages = new Dictionary<string, Dictionary<string, float>>();
					foreach (KeyValuePair<string, Newtonsoft.Json.Linq.JToken> entry in runeObj)
					{
						string runeKey = entry.Key;
						if (runeKey == "default_config")
						{
							player.DefaltRunePage = entry.Value.ToObject<int>();
						}
						else
						{
							Dictionary<string, float> page = entry.Value.ToObject<Dictionary<string, float>>();
							player.PlayerRunePages[runeKey] = page;
						}
					}
				}
			}
			if (!player.CanUseRune)
			{
				player.FinishRuneChoose = true;
			}
		}
		SyncEvent godEvent = new SyncEvent();
		godEvent.eventType = 0x28;
		godEvent.id = player.ID;
		godEvent.iArg1 = player.GodID;
		godEvent.fArg2 = 0f;
		_battleSyncSystem.PushBattleEvent(godEvent);
		SyncEvent infoEvent = new SyncEvent();
		infoEvent.eventType = 0x4d;
		infoEvent.id = player.ID;
		infoEvent.iArg1 = player.DiamondNum;
		infoEvent.fArg2 = (float)player.BuyPrediction;
		int warCoin = player.WarCoinNum;
		infoEvent.sArg3 = warCoin.ToString();
		_battleSyncSystem.PushBattleEvent(infoEvent);
	}

	// RVA 0xC04F70
	public virtual void UseSkill(int skillID, int playerID, Vector3 pos, int flag)
	{
		Player ply;
		if (!_allPlayers.TryGetValue(playerID, out ply))
		{
			return;
		}
		if (skillID == 0xaae6e)
		{
			if (flag == 1)
			{
				if (2 < ply.BuyPrediction)
				{
					return;
				}
				int diamond = ply.DiamondNum;
				int warCoinNum = ply.WarCoinNum;
				if (warCoinNum + diamond < BuyPredictionCast[ply.BuyPrediction])
				{
					return;
				}
			}
		}
		else if (skillID == 0xaae70)
		{
			Player partner;
			if (!_allPlayers.TryGetValue((playerID + 2) % 4, out partner))
			{
				return;
			}
			SkillBase skillBase;
			if (!partner.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue(0xaae6e, out skillBase))
			{
				DYLog.Warn("没有找到武将技能：" + (object)0xaae70);
				return;
			}
			PridictionSkill predSkill = (PridictionSkill)skillBase;
			int remindCount = predSkill.RemindCount;
			SyncEvent remindEvent = new SyncEvent();
			remindEvent.eventType = 0x44;
			remindEvent.id = ply.ID;
			if (remindCount < 1)
			{
				remindEvent.iArg1 = 0;
				_battleSyncSystem.PushBattleEvent(remindEvent);
				return;
			}
			remindEvent.iArg1 = 1;
			_battleSyncSystem.PushBattleEvent(remindEvent);
			SyncEvent partnerEvent = new SyncEvent();
			partnerEvent.eventType = 0x45;
			partnerEvent.id = partner.ID;
			_battleSyncSystem.PushBattleEvent(partnerEvent);
		}
		ply.GeneralSkillRelease(skillID, playerID, pos, flag);
		ply.RefreshIdleFlag();
	}

	// RVA 0xC05528
	public void BuySkill(int skillID, int playerID, float x, float y)
	{
		// partner player id is (playerID + 2) % 4 (same as getReinforcementPlayerID, inlined by the compiler)
		Player ply = null;
		if (_allPlayers.TryGetValue(playerID, out ply) && ValidUpdatekill(ply, skillID))
		{
			if (!ply.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.ContainsKey(skillID))
			{
				if (skillID != 0xaba41 && skillID != 0xaba4b)
				{
					Player partner = null;
					if (_allPlayers.TryGetValue((playerID + 2) % 4, out partner))
					{
						if (partner.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.ContainsKey(skillID))
						{
							return;
						}
					}
				}
				int cost = DataBaseConfig<SkillConfig>.Instance.GetData(skillID).CastGold;
				float runeRate = ply.MyRuneDic.GetValue(0x1a, 0f);
				if (runeRate != 0f)
				{
					cost = (int)((runeRate / -100f + 1f) * (float)cost);
				}
				runeRate = ply.NewMyRune.GetValue(0x15, 0f);
				cost = (int)((runeRate / -100f + 1f) * (float)cost);
				if (cost <= ply.MyGold)
				{
					ply.ChangeMyGold(-cost, (eGoldChange)0xc);
					ply.MyProductivity = ply.MyProductivity + cost;
					ply.SkillProductivity = ply.SkillProductivity + cost;
					if (DataBaseConfig<SkillConfig>.Instance.GetData(skillID).IsAllGroup)
					{
						Player partner2 = null;
						if (_allPlayers.TryGetValue((playerID + 2) % 4, out partner2))
						{
							int[] skillIds = new int[1];
							skillIds[0] = skillID;
							partner2.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddSkills(skillIds);
						}
					}
					ply.GeneralSkillAdd(skillID, x, y);
					if (DataBaseConfig<SkillConfig>.Instance.GetData(skillID).IsPassive)
					{
						if (!ply.UseSkillList.ContainsKey(_currentRound))
						{
							ply.UseSkillList.Add(_currentRound, new List<int>());
						}
						ply.UseSkillList[_currentRound].Add(skillID);
					}
					ply.RefreshIdleFlag();
				}
			}
		}
	}

	// RVA 0xC05BA8
	public bool ValidUpdatekill(Player player, int skillID)
	{
		if ((_is2v2 || (int)GameMode == 2) && updateSkillLimit)
		{
			DataSkill skill = DataBaseConfig<SkillConfig>.Instance.GetData(skillID);
			if (skill == null)
			{
				return false;
			}
			int castGold = skill.CastGold;
			int skillProd = player.SkillProductivity;
			int myProd = player.MyProductivity;
			int skillProd2 = player.SkillProductivity;
			int percent = 0;
			// ARM sdiv returns 0 for a zero divisor (no DivideByZeroException in the original)
			if (myProd - skillProd2 != 0)
			{
				percent = ((skillProd + castGold) * 100) / (myProd - skillProd2);
			}
			if (0x45 < percent)
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x19;
				ev.id = player.ID;
				ev.iArg1 = 0x1c;
				_battleSyncSystem.PushBattleEvent(ev);
				return false;
			}
		}
		return true;
	}

	// RVA 0xC05DA0
	public void UpgradeSkill(int skillID, int playerID)
	{
		Player ply = null;
		if (_allPlayers.TryGetValue(playerID, out ply) && ValidUpdatekill(ply, skillID))
		{
			ply.UpgradeSkill(skillID);
			ply.RefreshIdleFlag();
		}
	}

	// RVA 0xC05E7C
	public void PandaSndSkill(int playerID, int probability)
	{
		Player player = null;
		if (_allPlayers.TryGetValue(playerID, out player))
		{
			player.DoubleBreaken = player.DoubleBreaken + probability;
		}
	}

	// RVA 0xBF9D90
	public void PandaTriSkill(int playerID, int killGold, Actor atker, Actor defer)
	{
		Player ply;
		if (_allPlayers.TryGetValue(playerID, out ply))
		{
			ply.KillReward(killGold, atker, defer, false, false);
		}
	}

	// RVA 0xC05F54
	public void UpgradeGroupSkill(int oldSkillID, int newSkillID, int playerID, bool realTime)
	{
		Player ply = null;
		List<int> skillList = null;
		int partnerID = (playerID + 2) % 4;
		if (_allPlayers.TryGetValue(partnerID, out ply))
		{
			if (ply.PassiveSkillID.ContainsKey(oldSkillID))
			{
				ply.PassiveSkillID.Remove(oldSkillID);
			}
			ply.PassiveSkillID.Add(newSkillID, 0);
			skillList = new List<int>();
			if (_playerSkillInfo.TryGetValue(partnerID, out skillList))
			{
				skillList.Remove(oldSkillID);
				skillList.Add(newSkillID);
				SyncPlayerSkillInfo();
			}
			if (realTime)
			{
				Battle battle = ply.Battle;
				int battleLine = ply.PlayerBattleLine;
				GroupDef group = ply.MyGroup;
				List<Actor> lineActors = battle.GetBattleLineActors(battleLine, group);
				for (int i = 0; i < lineActors.Count; i++)
				{
					Actor a = lineActors[i];
					a.GetComponent<SkillComponent>(ComponentType.SkillComponent).RemoveASkill(oldSkillID);
					a.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddPassiveSkills(newSkillID);
				}
			}
		}
	}

	// RVA 0xBFF30C
	public void SyncPlayerSkillInfo()
	{
		string value = "";
		foreach (KeyValuePair<int, List<int>> kv in _playerSkillInfo)
		{
			if (kv.Value.Count < 1)
			{
				value = value + kv.Key + ";";
			}
			else
			{
				value = value + kv.Key + ",";
				for (int index = 0; index < kv.Value.Count; index++)
				{
					if (index == kv.Value.Count - 1)
					{
						value = value + kv.Value[index] + ";";
					}
					else
					{
						value = value + kv.Value[index] + ",";
					}
				}
			}
		}
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x4e;
		ev.sArg3 = value;
		_battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xC062E8
	public void SellBuilding(int placementIndex, int playerID, bool isAllPrice = false)
	{
		// PORT-CHECK: Ghidra lost three conditions here; they were recovered from the arm64 disassembly:
		//   (1) TryGetValue(placementIndex) false -> RefreshIdleFlag + return, (2) isAllPrice branch, (3) Price != GetRefundPrice() branch.
		Player ply = null;
		Actor actor = null;
		if (!_allPlayers.TryGetValue(playerID, out ply))
		{
			return;
		}
		Dictionary<int, Actor> buildings = ply.Buildings;
		int partnerId = ply.ID;
		bool isRein;
		if (placementIndex < maxBuildingCount)
		{
			isRein = false;
		}
		else
		{
			buildings = ply.ReinBuildings;
			int pid = ply.ID;
			partnerId = (pid + 2) % 4;
			isRein = true;
		}
		int group = (int)ply.MyGroup;
		int battleLine = ply.PlayerBattleLine;
		actor = null;
		Map map = _battleMap[battleLine];
		if (!buildings.TryGetValue(placementIndex, out actor))
		{
			ply.RefreshIdleFlag();
			return;
		}
		DYLog.Log(string.Concat("actor.DataID: ", actor.DataID.ToString()));
		int parsed = 0;
		if (int.TryParse(string.Concat("6", actor.DataID.ToString(), "0"), out parsed))
		{
			DataBuilding heroCfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(parsed);
			if (heroCfg != null && heroCfg.IfHero == 1)
			{
				return;
			}
		}
		actor.Destroy();
		buildings.Remove(placementIndex);
		List<Rectangle> areas;
		int areaIndex;
		if (group == 1)
		{
			if (isRein)
			{
				areas = _leftReinforcePlacementArea;
				areaIndex = placementIndex - maxBuildingCount;
			}
			else
			{
				areas = _leftPlacementArea;
				areaIndex = placementIndex;
			}
		}
		else
		{
			if (!isRein)
			{
				areas = _rightPlacementArea;
				areaIndex = placementIndex;
			}
			else
			{
				areas = _rightReinforcePlacementArea;
				areaIndex = placementIndex - maxBuildingCount;
			}
		}
		map.CancelBlock(areas[areaIndex]);
		CreatorComponent creator = actor.GetComponent<CreatorComponent>(ComponentType.CreatorComponent);
		if (isAllPrice)
		{
			ply.ChangeMyGold(creator.Price, (eGoldChange)7);
			ply.StaticPlayerData("Sell", true, _currentRound, creator.BuildUnitID, _leftTime, _is2v2);
		}
		else
		{
			ply.ChangeMyGold(creator.GetRefundPrice(), (eGoldChange)6);
			int price = creator.Price;
			if (price != creator.GetRefundPrice())
			{
				ply.StaticPlayerData("Sell", true, _currentRound, creator.BuildUnitID, _leftTime, _is2v2);
			}
			else
			{
				int front = DataBaseConfig<BuildingDataConfig>.Instance.GetData(creator.BuildUnitID).FrontBuliding;
				int cur = creator.BuildUnitID;
				int last = cur;
				if (front != 0)
				{
					int param = cur;
					int count = 0;
					while (true)
					{
						last = front;
						ply.StaticPlayerData("Upgrade", false, _currentRound, param, _leftTime, _is2v2);
						front = DataBaseConfig<BuildingDataConfig>.Instance.GetData(last).FrontBuliding;
						if (front == 0)
						{
							break;
						}
						bool more = count < 4;
						param = last;
						count++;
						if (!more)
						{
							break;
						}
					}
				}
				ply.StaticPlayerData("Struct", false, _currentRound, last, _leftTime, _is2v2);
			}
		}
		ply.MyProductivity = ply.MyProductivity - creator.Price;
		DataBuilding soldCfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(creator.BuildUnitID);
		int structNum = ply.StructureNum.GetValue(soldCfg.UnitGo, 0);
		if (0 < structNum)
		{
			ply.StructureNum[soldCfg.UnitGo] = structNum - 1;
		}
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x1f;
		ev.id = placementIndex;
		ev.fArg2 = (float)(ply.ID | (partnerId << 2));
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = actor.Transform.Position.X;
		ev.pos.vZ = actor.Transform.Position.Z;
		_battleSyncSystem.PushBattleEvent(ev);
		ply.RefreshIdleFlag();
	}

	// RVA 0xBF18AC
	public void AssistTeammate(int placementIndex, int playerID)
	{
		Actor actor = null;
		Player ply = null;
		if (_battleLineActors.Count > 2)
		{
			ply = null;
			if (_allPlayers.TryGetValue(playerID, out ply))
			{
				Dictionary<int, Actor> buildings = ply.Buildings;
				if (maxBuildingCount <= placementIndex)
				{
					buildings = ply.ReinBuildings;
				}
				// MyGroup / PlayerBattleLine getters were called and their results dropped
				actor = null;
				if (buildings.TryGetValue(placementIndex, out actor))
				{
					CreatorComponent creator = actor.GetComponent<CreatorComponent>(ComponentType.CreatorComponent);
					creator.IsAssisted = true;
				}
			}
		}
	}

	// RVA 0xC06D8C
	public void SellAllBuilding(int playerID)
	{
		Player ply = null;
		if (_allPlayers.TryGetValue(playerID, out ply))
		{
			Dictionary<int, Actor> buildings = ply.Buildings;
			int group = (int)ply.MyGroup;
			int battleLine = ply.PlayerBattleLine;
			Map map = _battleMap[battleLine];
			List<Rectangle> areas = _leftPlacementArea;
			if (group != 1)
			{
				areas = _rightPlacementArea;
			}
			foreach (KeyValuePair<int, Actor> kv in buildings)
			{
				kv.Value.Destroy();
				map.CancelBlock(areas[kv.Key]);
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x1f;
				ev.id = kv.Key;
				ev.fArg2 = (float)ply.ID;
				ev.pos = new MsgDef.Vector3();
				ev.pos.vX = kv.Value.Transform.Position.X;
				ev.pos.vZ = kv.Value.Transform.Position.Z;
				_battleSyncSystem.PushBattleEvent(ev);
			}
			buildings.Clear();
		}
	}

	// RVA 0xC07324
	public void UpgradeStructure(int placementIndex, int upgradeIndex, int playerID)
	{
		// PORT-CHECK: the "Upgrade.Length <= upgradeIndex -> RefreshIdleFlag" test was dropped by Ghidra; recovered from the disassembly.
		Player ply = null;
		Actor actor = null;
		if (!_allPlayers.TryGetValue(playerID, out ply))
		{
			return;
		}
		Dictionary<int, Actor> buildings = ply.Buildings;
		if (maxBuildingCount <= placementIndex)
		{
			buildings = ply.ReinBuildings;
		}
		GroupDef group = ply.MyGroup;
		int battleLine = ply.PlayerBattleLine;
		Map map = _battleMap[battleLine];
		actor = null;
		if (buildings.TryGetValue(placementIndex, out actor))
		{
			CreatorComponent creator = actor.GetComponent<CreatorComponent>(ComponentType.CreatorComponent);
			DataBuilding curCfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(creator.BuildUnitID);
			int[] upgrades = curCfg.Upgrade;
			if (upgrades.Length <= upgradeIndex)
			{
				ply.RefreshIdleFlag();
				return;
			}
			int newID = upgrades[upgradeIndex];
			DataBuilding newCfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(newID);
			if (newCfg == null)
			{
				DYLog.Log(string.Concat("can't upgrade: ", newID.ToString()));
				return;
			}
			if (newCfg.PoBulid == 8)
			{
				if (ply.MyProductivity < 0xdac)
				{
					SyncEvent lackEv = new SyncEvent();
					lackEv.eventType = 0x19;
					lackEv.id = ply.ID;
					lackEv.iArg1 = 0x10;
					_battleSyncSystem.PushBattleEvent(lackEv);
					return;
				}
			}
			if (ply.MyGold < newCfg.GoldCost)
			{
				SyncEvent goldEv = new SyncEvent();
				goldEv.eventType = 0x19;
				goldEv.id = ply.ID;
				goldEv.iArg1 = 1;
				_battleSyncSystem.PushBattleEvent(goldEv);
				return;
			}
			int oldNum = ply.StructureNum.GetValue(curCfg.UnitGo, 0);
			if (0 < oldNum)
			{
				ply.StructureNum[curCfg.UnitGo] = oldNum - 1;
			}
			int newNum = ply.StructureNum.GetValue(newCfg.UnitGo, 0);
			ply.StructureNum[newCfg.UnitGo] = newNum + 1;
			int poBulid = newCfg.PoBulid;
			int goldCost = newCfg.GoldCost;
			ply.ChangeMyGold(-goldCost, poBulid == 8 ? (eGoldChange)0xb : (eGoldChange)9);
			ply.MyProductivity = ply.MyProductivity + newCfg.GoldCost;
			creator.Price = creator.Price + newCfg.GoldCost;
			creator.Generated = false;
			actor.DataID = newCfg.UnitGo;
			creator.BuildUnitID = newID;
			ply.StaticPlayerData("Upgrade", true, _currentRound, creator.BuildUnitID, _leftTime, _is2v2);
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x16;
			ev.id = placementIndex;
			ev.pos = new MsgDef.Vector3();
			ev.pos.vX = actor.Transform.Position.X;
			ev.pos.vZ = actor.Transform.Position.Z;
			ev.iArg1 = newID;
			ev.fArg2 = (float)ply.ID;
			_battleSyncSystem.PushBattleEvent(ev);
		}
		ply.RefreshIdleFlag();
	}

	// RVA 0xC07CA0
	public void AddBuildingToDict(int playerID, int typeID)
	{
		DataBuilding data = DataBaseConfig<BuildingDataConfig>.Instance.GetData(typeID);
		int[] upgrade = data.Upgrade;
		if (upgrade != null && upgrade[0] == 0)
		{
			if (data.IfHero == 1)
			{
				Player player = null;
				if (!_allPlayers.TryGetValue(playerID, out player))
				{
					DYLog.Error(string.Format("玩家ID{0}不存在", playerID));
					return;
				}
				player.SetUpdataHeroFlag();
				if (data.IfHero == 1)
				{
					return;
				}
			}
			List<int> added = null;
			if (!_playerAddedBuildings.TryGetValue(playerID, out added))
			{
				added = new List<int>();
				_playerAddedBuildings[playerID] = added;
			}
			if (5 < added.Count)
			{
				return;
			}
			if (added.Contains(typeID))
			{
				return;
			}
			added.Add(typeID);
			return;
		}
		if (data.IfHero != 1)
		{
			return;
		}
		if (!_playerAddedHeroBuildings.ContainsKey(playerID))
		{
			_playerAddedHeroBuildings[playerID] = new List<int>();
		}
		_playerAddedHeroBuildings[playerID].Add(typeID);
	}

	// RVA 0xC07FD4
	public bool CheckOpenAIReplace()
	{
		if (!useAIReplace || (!_is2v2 && (int)GameMode != 2))
		{
			return false;
		}
		return true;
	}

	// RVA 0xC08000
	public Actor AddStructureWithID(int placementIndex, int playerID, int buildingID)
	{
		Player ply = null;
		if (_allPlayers.TryGetValue(playerID, out ply))
		{
			Dictionary<int, Actor> buildings = ply.Buildings;
			int group = (int)ply.MyGroup;
			int battleLine = ply.PlayerBattleLine;
			Map map = _battleMap[battleLine];
			if (_fightType == 4)
			{
				if (ply.Buildings.Count > 0xf)
				{
					SyncEvent fullEv = new SyncEvent();
					fullEv.eventType = 0x19;
					fullEv.id = playerID;
					fullEv.iArg1 = 0x16;
					_battleSyncSystem.PushBattleEvent(fullEv);
					return null;
				}
				if (_fightType == 4)
				{
					if (maxBuildingCount <= placementIndex)
					{
						return null;
					}
				}
			}
			if (!buildings.ContainsKey(placementIndex))
			{
				DataBuilding buildingConfig = DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildingID);
				if (buildingConfig != null)
				{
					List<Rectangle> areas = _leftPlacementArea;
					if (group != 1)
					{
						areas = _rightPlacementArea;
					}
					if (ply.HasBuliding(buildingID))
					{
						if (ply.CurHasBuilding(buildingID))
						{
							float needMoney = getBuildingCost(buildingConfig, ply);
							if (TestSolider || firstCheckBuildingCondi(buildingConfig, ply, needMoney))
							{
								Player ownPlayer = ply;
								Rectangle rect;
								bool isRein;
								if (placementIndex < maxBuildingCount)
								{
									rect = areas[placementIndex];
									isRein = false;
								}
								else
								{
									getOwnPlayer(playerID, out ownPlayer);
									buildings = ownPlayer.ReinBuildings;
									int reinforcementIndex = placementIndex - maxBuildingCount;
									if (!checkReinforcement(ply, reinforcementIndex, buildingConfig))
									{
										return null;
									}
									areas = _leftReinforcePlacementArea;
									if (group != 1)
									{
										areas = _rightReinforcePlacementArea;
									}
									int ownLine = ownPlayer.PlayerBattleLine;
									map = _battleMap[ownLine];
									rect = areas[reinforcementIndex];
									ply.AddHelpBuilding(buildingConfig.GoldCost);
									isRein = true;
								}
								int reason = 0;
								if (checkBuildingBlockStatus(map, rect, out reason) && changePlayerData(ownPlayer, ply, buildingConfig))
								{
									Actor actor = addValidStructure(ownPlayer, ply, rect, map, buildingConfig);
									buildings[placementIndex] = actor;
									initStructure(ownPlayer, ply, actor, buildingConfig, isRein, placementIndex);
									ply.StaticPlayerData("Struct", true, _currentRound, buildingConfig.ID, _leftTime, _is2v2);
									ply.RefreshIdleFlag();
									return actor;
								}
							}
						}
					}
				}
			}
		}
		return null;
	}

	// RVA 0xC031F8
	public Actor AddActor(ActorType type, Vector3 pos, Player player, int dataID, int battleLine, CreateActorType createActorType = CreateActorType.Normal)
	{
		DataUnit unit = DataBaseConfig<UnitConfig>.Instance.GetData(dataID);
		float radius = unit.CollisionRadius / 100f;
		Point grid = default(Point);
		Map map;
		if (type == ActorType.totem)
		{
			int lineIndex = 0;
			while (true)
			{
				if (lineIndex >= _battleLines.Count)
				{
					return null;
				}
				map = _battleMap[(int)_battleLines[lineIndex]];
				if (map.IsPositionInMap(pos))
				{
					break;
				}
				lineIndex++;
			}
			grid = map.GetGridByPosition(pos);
			battleLine = (int)_battleLines[lineIndex];
		}
		else
		{
			map = _battleMap[battleLine];
			if (type != ActorType.GodOfWar && 0f < radius)
			{
				if (!map.GetUnitValidPosition(pos, ref grid))
				{
					return null;
				}
			}
			else
			{
				grid = map.GetGridByPosition(pos);
			}
		}
		Vector3 gridPos = map.GetGridPosition(grid.X, grid.Y);
		int actorID = _idCount;
		_idCount = actorID + 1;
		DataBattle battleData = player.Battle._battleData;
		Actor actor = ActorFactory.BuildActor(type, gridPos, dataID, actorID, null, battleData);
		actor.SetBattleLine(battleLine);
		actor.Player = player;
		actor.Transform.Position = gridPos;
		actor.Transform.SetRadius(radius);
		actor.Init();
		SkillComponent skillComp = actor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (skillComp != null)
		{
			skillComp.RealPos = pos;
		}
		_allActors[actor.ActorID] = actor;
		if (((int)type | 2) == 6)
		{
			_magicActors.Add(actor);
		}
		else
		{
			addActorToBattleLine(battleLine, (int)player.MyGroup, actor);
		}
		actor.CreateActorType = createActorType;
		actor.OnActorAppear();
		if (type == ActorType.Creature)
		{
			int[] passiveIds = new int[actor.Player.PassiveSkillID.Count];
			int n = 0;
			foreach (KeyValuePair<int, int> kv in actor.Player.PassiveSkillID)
			{
				passiveIds[n] = kv.Key;
				n++;
			}
			for (int k = 0; k < actor.Player.PassiveSkillID.Count; k++)
			{
				actor.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddPassiveSkills(passiveIds[k]);
			}
		}
		return actor;
	}

	// RVA 0xC09A0C
	public Actor AddGeneralSkillActor(ActorType type, Player player, int dataID, int battleLine)
	{
		Vector3 pos = player.BaseArea.GetEdge(player.MyGroup);
		int actorID = _idCount;
		_idCount = actorID + 1;
		Actor actor = ActorFactory.BuildActor(type, pos, dataID, actorID, null, null);
		actor.SetBattleLine(battleLine);
		actor.Player = player;
		actor.Transform.Position = pos;
		actor.Init();
		_magicActors.Add(actor);
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0;
		ev.id = actor.ActorID;
		ev.iArg1 = actor.DataID;
		ev.fArg2 = (float)actor.Player.ID;
		ev.pos = new MsgDef.Vector3();
		TransformComponent transform = actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
		ev.pos.vX = transform.Position.X;
		ev.pos.vZ = transform.Position.Z;
		actor.Battle._battleSyncSystem.PushBattleEvent(ev);
		SyncEvent lineEv = new SyncEvent();
		lineEv.eventType = 0x24;
		lineEv.id = actor.ActorID;
		lineEv.iArg1 = actor.MyBattleLine;
		actor.Battle._battleSyncSystem.PushBattleEvent(lineEv);
		return actor;
	}

	// RVA 0xC09F14
	public void ChangeGroup(Actor owner, Actor target)
	{
		int battleLine = target.MyBattleLine;
		removeActorFormBattline(battleLine, (int)target.Player.MyGroup, target);
		addActorToBattleLine(battleLine, (int)owner.Player.MyGroup, target);
		target.Player = owner.Player;
		target.OnActorChangeOwner();
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x2e;
		ev.id = target.ActorID;
		ev.iArg1 = target.Player.ID;
		target.Battle._battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xC0A180
	public void GetUnitCard(int playerID)
	{
		Player ply = null;
		if (!_allPlayers.TryGetValue(playerID, out ply))
		{
			DYLog.Warn(string.Concat("不存在当前玩家ID: ", playerID.ToString()));
			return;
		}
		string prediction = ply.CurrentRtnString;
		if (prediction == string.Empty)
		{
			bool fixed_ = false;
			if ((int)GameMode == 4)
			{
				int page = ply.FixUnitCurrPage;
				if (ply.PlayerFixUnit.ContainsKey(page.ToString()))
				{
					Dictionary<string, Dictionary<string, string>> fixUnit = ply.PlayerFixUnit;
					page = ply.FixUnitCurrPage;
					prediction = ply.FixUnitFirstPrediction(fixUnit[page.ToString()]);
					fixed_ = true;
				}
			}
			if (!fixed_)
			{
				prediction = ply.Prediction();
			}
		}
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x37;
		ev.id = playerID;
		ev.sArg3 = prediction;
		_battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xC0A47C
	public void SendEmot(int id, int playerID)
	{
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x3b;
		ev.id = playerID;
		ev.iArg1 = id;
		_battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xC0A574
	public void SendChat2v2(int id, int playerID)
	{
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x4a;
		ev.id = playerID;
		ev.iArg1 = id;
		_battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xC0A66C
	public void StartGiveUp(int playerID)
	{
		// PORT-CHECK: the compiler-generated closure <>c__DisplayClass199_0 (player1, <StartGiveUp>b__0) is not in the skeleton; a C# lambda with the same body is used
		if (!CanGiveUp())
		{
			SyncEvent denyEv = new SyncEvent();
			denyEv.eventType = 0x19;
			denyEv.id = playerID;
			denyEv.iArg1 = 0x12;
			_battleSyncSystem.PushBattleEvent(denyEv);
		}
		else
		{
			Player ply = null;
			if (_allPlayers.TryGetValue(playerID, out ply))
			{
				if (0 < ply.SurrendCD)
				{
					return;
				}
			}
			Player partner = _allPlayers[(playerID + 2) % 4];
			if (!partner.IsAI)
			{
				if (!partner.AIReplace)
				{
					SyncEvent ev = new SyncEvent();
					ev.eventType = 0x3d;
					ev.id = playerID;
					_battleSyncSystem.PushBattleEvent(ev);
					foreach (KeyValuePair<int, Player> kv in _allPlayers)
					{
						Player player1 = kv.Value;
						if (kv.Key == playerID)
						{
							player1.SurrendCD = 300;
							Actor skillActor = player1.GeneralSkillActor;
							OnTime task = delegate
							{
								player1.SurrendCD = player1.SurrendCD - 1;
							};
							skillActor.AddTimer(1f, 300, task);
						}
						player1.SurrendPlayerID = playerID;
					}
					return;
				}
			}
			GiveUp(playerID % 2);
		}
	}

	// RVA 0xC0AB3C
	public void RefuseGiveUp(int playerID)
	{
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x3e;
		ev.id = playerID;
		_battleSyncSystem.PushBattleEvent(ev);
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			kv.Value.SurrendPlayerID = -1;
		}
	}

	// RVA 0xC0AD1C
	public void ChangeGodAttackType(int playerID, int type)
	{
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x43;
		ev.id = playerID;
		ev.iArg1 = type;
		_battleSyncSystem.PushBattleEvent(ev);
		Actor gow;
		if ((playerID & 1) == 0)
		{
			gow = _leftGOW;
		}
		else
		{
			gow = _rightGOW;
		}
		gow.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x47, (float)type);
		AttackComponent attack = gow.GetComponent<AttackComponent>(ComponentType.AttackComponent);
		Actor sensed = attack.CanSenseTarget(null);
		if (sensed != null)
		{
			if (attack.IsInAttackRange(sensed))
			{
				// inlined AttackComponent.SetTarget (OnActorBecomeFocusEvent when alive, then _target = target)
				attack.SetTarget(sensed);
			}
		}
	}

	// RVA 0xC0AF44
	public void DealHelpRefresh(int playerID, int result)
	{
		Player player;
		if (!_allPlayers.TryGetValue(playerID, out player))
		{
			return;
		}
		int value = (playerID + 2) % 4;
		if (result == 0)
		{
			SkillBase skill;
			if (!player.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue(0xaae6e, out skill))
			{
				return;
			}
			PridictionSkill prediction = (PridictionSkill)skill;
			prediction.PridictionID = value;
			player.GeneralSkillRelease(0xaae6e, playerID, Vector3.Zero, 0);
		}
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x44;
		ev.id = value;
		ev.iArg1 = (result == 0) ? 3 : 2;
		_battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xC0B2C0
	public void Prediction(int playerID)
	{
		Player player;
		if (_allPlayers.TryGetValue(playerID, out player))
		{
			string s = player.Prediction();
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x37;
			ev.id = playerID;
			ev.sArg3 = s;
			if (s.Contains("ffffff"))
			{
				ev.iArg1 = 1;
			}
			_battleSyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xBF3248
	public Projectile AddBullet(Vector3 pos, Player player, int bulletID, int battleLine, List<Actor> targets = default)
	{
		int actorID = _idCount;
		_idCount = actorID + 1;
		Actor actor = ActorFactory.BuildActor(ActorType.Projectile, pos, bulletID, actorID, targets, null);
		actor.Player = player;
		actor.Transform.Position = pos;
		actor.SetBattleLine(battleLine);
		actor.Init();
		return actor.GetComponent<Projectile>(ComponentType.ProjectComponet);
	}

	// RVA 0xC0B45C
	public void AddActorToUpdateList(Actor actor)
	{
		_updateActorList.Add(actor);
	}

	// RVA 0xC0B4CC
	public void RemoveActorFromUpdateList(Actor actor)
	{
		int index = _updateActorList.IndexOf(actor);
		if (index >= 0)
		{
			_updateActorList.RemoveAt(index);
		}
	}

	// RVA 0xC0B53C
	public void SetPlayerFocusActor(int playerID, int actorID)
	{
		Player player = null;
		if (_allPlayers.TryGetValue(playerID, out player))
		{
			Dictionary<int, List<Actor>> byGroup = null;
			if (_battleLineActors.TryGetValue(playerID / 2, out byGroup))
			{
				List<Actor> actors = null;
				if (byGroup.TryGetValue(playerID % 2 + 1, out actors))
				{
					int i = 0;
					Actor actor;
					do
					{
						if (actors.Count <= i)
						{
							return;
						}
						actor = actors[i];
						i = i + 1;
					}
					while (actor.ActorID != actorID);
					player.FocusActor = actor;
				}
			}
		}
	}

	// RVA 0xC0B6F0
	public void CancelPlayerFocusActor(int playerID)
	{
		Player player = null;
		if (_allPlayers.TryGetValue(playerID, out player))
		{
			player.FocusActor = null;
		}
	}

	// RVA 0xC0B790
	public int GetCurrentRound()
	{
		return _currentRound;
	}

	// RVA 0xBF4DF8
	public static int getReinforcementPlayerID(int playerID)
	{
		return (playerID + 2) % 4;
	}

	// RVA 0xC0B798
	public static GroupDef GetGroupDefById(int playerID)
	{
		return (GroupDef)(playerID / 2 + 1);
	}

	// RVA 0xC02CA0
	public static void GetReinforcementAreas(GroupDef groupDef, List<Rectangle> placementArea)
	{
		int rbaseX = 2;
		if (groupDef == GroupDef.Right)
		{
			rbaseX = 0x4b;
		}
		List<Point> rlist = new List<Point>(3);
		rlist.Add(new Point(rbaseX, 2));
		rlist.Add(new Point(rbaseX, 6));
		rlist.Add(new Point(rbaseX, 10));
		List<Point> rpoints = new List<Point>();
		for (int i = 0; i < rlist.Count; i++)
		{
			Point p = rlist[i];
			if (groupDef != GroupDef.Left)
			{
				p = new Point(p.X - _placementGridCount, p.Y);
			}
			rpoints.Add(p);
		}
		foreach (Point pt in rpoints)
		{
			placementArea.Add(new Rectangle(pt.X, pt.Y, _placementGridCount, _placementGridCount));
		}
	}

	// RVA 0xC02490
	public static void GetPlacementAreas(GroupDef groupDef, List<Rectangle> placementArea)
	{
		int dir = 1;
		if (groupDef == GroupDef.Right)
		{
			dir = -1;
		}
		int baseX = 4;
		if (groupDef == GroupDef.Right)
		{
			baseX = 0x49;
		}
		List<Point> listA = new List<Point>(3);
		listA.Add(new Point(baseX, 2));
		listA.Add(new Point(baseX + dir * 8, 6));
		listA.Add(new Point(baseX, 10));
		List<Point> listB = new List<Point>(3);
		int baseXB = baseX + dir * 0xc;
		listB.Add(new Point(baseXB, 2));
		listB.Add(new Point(baseX, 6));
		listB.Add(new Point(baseXB, 10));
		List<Point> listC = new List<Point>(2);
		listC.Add(new Point(baseX, 4));
		listC.Add(new Point(baseX, 8));
		List<Point> points = new List<Point>();
		for (int i = 0; i < listA.Count; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				Point p = new Point(listA[i].X + (j + _placementGridCount * j) * dir, listA[i].Y);
				if (groupDef != GroupDef.Left)
				{
					p = new Point(p.X - _placementGridCount, p.Y);
				}
				points.Add(p);
			}
		}
		for (int i = 0; i < listB.Count; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				Point p = new Point(listB[i].X + (j + _placementGridCount * j) * dir, listB[i].Y);
				if (groupDef != GroupDef.Left)
				{
					p = new Point(p.X - _placementGridCount, p.Y);
				}
				points.Add(p);
			}
		}
		for (int i = 0; i < listC.Count; i++)
		{
			Point p = new Point(listC[i].X, listC[i].Y);
			if (groupDef != GroupDef.Left)
			{
				p = new Point(p.X - _placementGridCount, p.Y);
			}
			points.Add(p);
		}
		foreach (Point pt in points)
		{
			placementArea.Add(new Rectangle(pt.X, pt.Y, _placementGridCount, _placementGridCount));
		}
	}

	// RVA 0xC0B7AC
	protected Actor AddStructure(Vector3 pos, int playerID, int unitID)
	{
		int actorID = _idCount;
		_idCount = actorID + 1;
		Actor actor = ActorFactory.BuildActor(ActorType.Structure, pos, unitID, actorID, null, null);
		Player player = _allPlayers[playerID];
		actor.SetBattleLine(player.PlayerBattleLine);
		int count = player.StructureNum.GetValue(unitID, 0);
		player.StructureNum.AddOrReplace(unitID, count + 1);
		actor.Player = player;
		actor.Transform.Position = pos;
		actor.Init();
		return actor;
	}

	// RVA 0xC03018
	protected void addPlayerResource(int gold)
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			if (p.GoldLevel == 4)
			{
				gold = 500;
			}
			float runeGold = p.MyRuneDic.GetValue(7, 0f);
			p.ChangeMyGold(gold + (int)runeGold, (eGoldChange)0xf);
		}
	}

	// RVA 0xC0B994
	protected void addPlayerGold(int gold)
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player player = kv.Value;
			int g = gold;
			if (_currentRound % 5 == 0)
			{
				float runeA = player.NewMyRune.GetValue<int, float>(0x13, 0f);
				float runeB = player.NewMyRune.GetValue<int, float>(0x23, 0f);
				g = (int)runeA + gold + (int)runeB;
			}
			if (player.GoldLevel == 1)
			{
				player.ChangeMyGold((g << 1) / 3, (eGoldChange)2);
			}
			else if (player.GoldLevel == 2)
			{
				g = g * 3;
				player.ChangeMyGold(g / 4, (eGoldChange)2);
			}
			else if (player.GoldLevel == 4)
			{
				player.ChangeMyGold(g / 2, (eGoldChange)2);
			}
			else
			{
				float runeC = player.MyRuneDic.GetValue<int, float>(0xe, 0f);
				player.ChangeMyGold(g + (int)runeC, (eGoldChange)2);
			}
		}
	}

	// RVA 0xC0BD20
	private void OnAssistRoundEnd()
	{
		int perRound = 100;
		int.TryParse(ConstConfig.Instance.GetData("assist_teammate_perround").value, out perRound);
		int interval = 100;
		if (perRound != 0)
		{
			interval = perRound;
		}
		int round = _currentRound;
		int quotient = 0;
		if (interval != 0)
		{
			quotient = round / interval;
		}
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			foreach (KeyValuePair<int, SkillBase> skillKv in p.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills)
			{
				if (skillKv.Key == 0xaae71)
				{
					AssistTeammateSkill assist = (AssistTeammateSkill)skillKv.Value;
					assist.ClearSelection();
					if (round == quotient * interval)
					{
						assist.AddCount();
					}
				}
			}
		}
	}

	// RVA 0xC0C1DC
	private void FixunitGodBuff()
	{
		int burnRound = 0;
		if (GameMode == eGameMode.FreeCard)
		{
			int.TryParse(ConstConfig.Instance.GetData("freecard_burn_round").value, out burnRound);
			int target = 100;
			if (burnRound != 0)
			{
				target = burnRound;
			}
			if (_currentRound == target)
			{
				_leftGOW.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(_leftGOW, 0x7a121, 0f);
				_rightGOW.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(_rightGOW, 0x7a121, 0f);
			}
		}
	}

	// RVA 0xC0C34C
	public void RereshPlayerIdle()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			kv.Value.RefreshIdleCount();
		}
	}

	// RVA 0xC0C4A0
	protected void AIReplaceBuilding()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			kv.Value.AIReplaceBuilding();
		}
	}

	// RVA 0xBFD55C
	protected void syncBattleRound()
	{
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x1a;
		ev.id = 0;
		ev.iArg1 = _currentRound;
		ev.fArg2 = 0f;
		_battleSyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xBFD678
	protected void syncAllPlayersProduct()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player player = kv.Value;
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x27;
			ev.id = player.ID;
			ev.iArg1 = player.MyProductivity;
			_battleSyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xBFF034
	protected void syncAllPlayersBuyPrediction()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player player = kv.Value;
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x4d;
			ev.id = player.ID;
			ev.iArg1 = player.DiamondNum;
			ev.fArg2 = (float)player.BuyPrediction;
			int warCoin = player.WarCoinNum;
			ev.sArg3 = warCoin.ToString();
			_battleSyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xBFF73C
	protected void syncPlayerHasBreakOut()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player player = kv.Value;
			if (0 < player.GetTotalBreakNum())
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x4f;
				ev.id = player.ID;
				ev.iArg1 = player.GetTotalBreakNum();
				_battleSyncSystem.PushBattleEvent(ev);
			}
		}
	}

	// RVA 0xBFF9A0
	protected void syncNewRunePage()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player player = kv.Value;
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x55;
			ev.id = player.ID;
			ev.iArg1 = player.CurChooseRunePage;
			ev.fArg2 = (float)player.HasChangeRuneNum;
			_battleSyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xBFFC24
	public void syncAssistTeammateCount()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			Dictionary<int, SkillBase> skills = p.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills;
			foreach (KeyValuePair<int, SkillBase> skv in skills)
			{
				if (skv.Key == 0xaae71)
				{
					// PORT-CHECK: the cast target is read from the type check against AssistTeammateSkill; the field at +0x94 is AssistTeammateSkill._remindCount (RemindCount getter, RVA 0xBF14DC, must be translated)
					AssistTeammateSkill assist = (AssistTeammateSkill)skv.Value;
					SyncEvent ev = new SyncEvent();
					ev.eventType = 0x56;
					ev.id = p.ID;
					ev.iArg1 = assist.RemindCount;
					_battleSyncSystem.PushBattleEvent(ev);
				}
			}
		}
	}

	// RVA 0xC00110
	public void syncBanHero()
	{
		Dictionary<int, List<int>> banByGroup = new Dictionary<int, List<int>>();
		banByGroup.Add(1, new List<int>());
		banByGroup.Add(2, new List<int>());
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			banByGroup[(int)p.MyGroup].Add(p.FixUnitBanHero);
		}
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			p.BanedHeroID = banByGroup[(int)p.EnemyGroup];
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			for (int index = 0; index < p.BanedHeroID.Count; index++)
			{
				if (p.BanedHeroID[index] != 0)
				{
					sb.Append(p.BanedHeroID[index] + ",");
				}
			}
			string s = sb.ToString();
			if (!string.IsNullOrEmpty(s))
			{
				// PORT-CHECK: the original discards the result of Remove (strings are immutable), so the trailing ',' stays; kept as is
				s.Remove(s.Length - 1);
			}
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x57;
			ev.id = p.ID;
			ev.sArg3 = s;
			_battleSyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xBFDF18
	protected void syncPlayerSurrend(int playerID)
	{
		Player p;
		if (_allPlayers.TryGetValue(playerID, out p))
		{
			if (p.SurrendPlayerID != -1)
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x41;
				ev.id = p.ID;
				ev.iArg1 = p.SurrendPlayerID;
				_battleSyncSystem.PushBattleEvent(ev);
			}
			if (0 < p.SurrendCD)
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x40;
				ev.id = p.ID;
				ev.iArg1 = p.SurrendCD;
				_battleSyncSystem.PushBattleEvent(ev);
			}
		}
	}

	// RVA 0xBFE180
	protected void syncFriendSkill(int playerID)
	{
		Player p;
		// ((playerID + 2) % 4) with truncating remainder, as the compiler emitted it
		if (_allPlayers.TryGetValue((playerID + 2) % 4, out p))
		{
			Dictionary<int, SkillBase> skills = p.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills;
			int[] abilList = p.GeneralSkillActor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData().AbilList;
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x46;
			ev.id = playerID;
			ev.sArg3 = "";
			foreach (KeyValuePair<int, SkillBase> kv in skills)
			{
				int key = kv.Key;
				// PORT-CHECK: loop exit condition was lost in the decompile; read as for (i = 0; i < abilList.Length; i++) { if (key == abilList[i]) break; if (i == abilList.Length - 1) append; }
				for (int i = 0; i < abilList.Length; i++)
				{
					if (key == abilList[i])
					{
						break;
					}
					if (i == abilList.Length - 1)
					{
						ev.sArg3 = string.Concat((object)ev.sArg3, (object)key, (object)",");
					}
				}
			}
			_battleSyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xBFD8BC
	protected void syncAllPlayersGodState()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			if (p.GodIsDead)
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x28;
				ev.id = p.ID;
				ev.iArg1 = p.GodID;
				ev.fArg2 = 1.0f;
				_battleSyncSystem.PushBattleEvent(ev);
			}
			else
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x28;
				ev.id = p.ID;
				ev.iArg1 = p.GodID;
				ev.fArg2 = 0.0f;
				_battleSyncSystem.PushBattleEvent(ev);
			}
		}
	}

	// RVA 0xBFDC4C
	protected void syncAllPlayersTroopsState()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			SkillBase skill = null;
			Dictionary<int, SkillBase> skills = p.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills;
			// PORT-CHECK: the pseudo-C ignores the TryGetValue result and calls GetCastCount on the out value unconditionally (NullReferenceException when the skill 0xAAE63 is missing)
			skills.TryGetValue(0xaae63, out skill);
			if (skill.GetCastCount() == 1)
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x42;
				ev.id = p.ID;
				_battleSyncSystem.PushBattleEvent(ev);
			}
		}
	}

	// RVA 0xBFE59C
	protected void syncBattleSkill()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			if (!p.IsDummy)
			{
				List<SkillData> list = new List<SkillData>();
				Dictionary<int, SkillBase> skills = p.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills;
				foreach (KeyValuePair<int, SkillBase> skv in skills)
				{
					SkillData sd = new SkillData();
					sd.id = skv.Key;
					sd.cool_time = skv.Value.GetCurCD();
					int magicIndex = skv.Value.MagicBottonIndex;
					int level = skv.Value.SkillLevel;
					sd.args = level + magicIndex * 10;
					list.Add(sd);
				}
				if (0 < list.Count)
				{
					string json = SerializeSkillDataList(list);
					SyncEvent ev = new SyncEvent();
					ev.eventType = 0x4b;
					ev.id = p.ID;
					ev.sArg3 = json;
					_battleSyncSystem.PushBattleEvent(ev);
				}
			}
		}
	}

	// RVA 0xBFEC28
	protected void syncBattleCard()
	{
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			if (!p.IsDummy)
			{
				List<int> cards = p.CurrentBuildingCards;
				string value = "";
				if (0 < cards.Count)
				{
					value = string.Concat((object)cards[0]);
					// PORT-CHECK: loop exit condition was lost in the decompile; read as for (index = 1; index < cards.Count; index++)
					for (int index = 1; index < cards.Count; index++)
					{
						value = string.Concat((object)value, (object)",", (object)cards[index]);
					}
				}
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x49;
				ev.id = p.ID;
				ev.iArg1 = 0;
				ev.fArg2 = 0.0f;
				ev.sArg3 = value;
				_battleSyncSystem.PushBattleEvent(ev);
			}
		}
	}

	// RVA 0xC09050
	protected bool checkBuildingBlockStatus(Map map, Rectangle rect, out int reason)
	{
		reason = 0;
		for (int x = rect.X; x < _placementGridCount + rect.X; x++)
		{
			for (int y = rect.Y; y < _placementGridCount + rect.Y; y++)
			{
				GridNode node = map.GetGridNode(x, y);
				if (!node.Walkable)
				{
					// the original calls GetGridNode / Walkable a second time here
					node = map.GetGridNode(x, y);
					if (node.Walkable)
					{
						if (node.HoldingCount < 1)
						{
							return false;
						}
						reason = node.HoldingActors[0].ActorID;
					}
					else
					{
						reason = -1;
					}
					return false;
				}
			}
		}
		return true;
	}

	// RVA 0xC0C5F4
	protected virtual void onBattleRound()
	{
		_leftTime = _waveInterval;
		if (m_BattleRoundEvent != null)
		{
			m_BattleRoundEvent(_currentRound);
		}
		DataBattle battleData = _battleData;
		int gold = battleData.FirstPay + _currentRound * battleData.PayUp;
		_currentRound = _currentRound + 1;
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			// PORT-CHECK: the key snapshot/reset loops are partly lost in the decompile (try/finally landing pads); read as: copy the keys of PassiveSkillID, then set every entry to 0
			int[] keys = new int[p.PassiveSkillID.Count];
			int idx = 0;
			foreach (KeyValuePair<int, int> pkv in p.PassiveSkillID)
			{
				keys[idx] = pkv.Key;
				idx++;
			}
			for (int i = 0; i < p.PassiveSkillID.Count; i++)
			{
				p.PassiveSkillID[keys[i]] = 0;
			}
		}
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x1a;
		ev.id = 0;
		ev.iArg1 = _currentRound;
		ev.fArg2 = (float)gold;
		_battleSyncSystem.PushBattleEvent(ev);
		AIReplaceBuilding();
		RereshPlayerIdle();
		addPlayerGold(gold);
		OnAssistRoundEnd();
		FixunitGodBuff();
	}

	// RVA 0xC0CBC0
	protected virtual void startBattleRound()
	{
		onBattleRound();
		// PORT-CHECK: the OnTime delegate target is not visible in the decompile (ctor args dropped); onBattleRound assumed (repeats every _waveInterval, _totalBattleRound times); AddTimer is inlined here
		_timerSystem.AddTimer(_waveInterval, _totalBattleRound, new OnTime(onBattleRound), null);
	}

	// RVA 0xC0CC8C
	public void FinishiRuneChoose(int playerID, int runePageIndex, int flag)
	{
		if (flag != 1)
		{
			Player player;
			if (_allPlayers.TryGetValue(playerID, out player))
			{
				if (player.CheckCanChangeRune())
				{
					if (player.PlayerRunePages.ContainsKey(runePageIndex.ToString()))
					{
						Dictionary<string, float> runeList = player.PlayerRunePages[runePageIndex.ToString()];
						player.ChangeNewRunePage(runeList);
						player.CurChooseRunePage = runePageIndex;
						SyncEvent ev = new SyncEvent();
						ev.eventType = 0x54;
						ev.id = playerID;
						ev.iArg1 = runePageIndex;
						_battleSyncSystem.PushBattleEvent(ev);
					}
				}
			}
		}
	}

	// RVA 0xBFC938
	public void setFinishRuneChoose()
	{
		_finishChooseRune = true;
		foreach (KeyValuePair<int, Player> kv in _allPlayers)
		{
			Player p = kv.Value;
			if (!p.FinishRuneChoose)
			{
				int runePage = p.DefaltRunePage;
				p.FinishRuneChoose = true;
				string key = runePage.ToString();
				if (p.PlayerRunePages.ContainsKey(key))
				{
					Dictionary<string, float> runeList = p.PlayerRunePages[key];
					p.SetNewRunePage(runeList);
					p.CurChooseRunePage = runePage;
					SyncEvent ev = new SyncEvent();
					ev.eventType = 0x54;
					ev.id = p.ID;
					ev.iArg1 = runePage;
					_battleSyncSystem.PushBattleEvent(ev);
				}
			}
		}
	}

	// RVA 0xC0CEF0
	public void CancelAIReplace(int playerID)
	{
		Player player;
		if (_allPlayers.TryGetValue(playerID, out player))
		{
			player.AIReplace = false;
			player.RefreshIdleFlag();
			int key = (player.ID + 2) % 4;
			Player other;
			if (_allPlayers.TryGetValue(key, out other))
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x19;
				ev.id = key;
				ev.iArg1 = 0x17;
				_battleSyncSystem.PushBattleEvent(ev);
			}
		}
	}

	// RVA 0xBFD238
	public void NotifyAIReplace(int playerID, bool flag = false)
	{
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x50;
		ev.id = playerID;
		Player p;
		if (_allPlayers.TryGetValue(playerID, out p))
		{
			ev.iArg1 = p.NotifyAIReplaceFlag();
		}
		_battleSyncSystem.PushBattleEvent(ev);
		if (flag)
		{
			// ((playerID + 2) % 4) with truncating remainder, as the compiler emitted it
			int key = (playerID + 2) % 4;
			Player other;
			if (_allPlayers.TryGetValue(key, out other))
			{
				if (!other.IsAI)
				{
					SyncEvent ev2 = new SyncEvent();
					ev2.eventType = 0x19;
					ev2.id = key;
					ev2.iArg1 = 0x18;
					_battleSyncSystem.PushBattleEvent(ev2);
				}
			}
		}
	}

	// RVA 0xC0D0BC
	protected virtual bool checkBattleEnd()
	{
		if (_leftGOW == null || _rightGOW == null)
		{
			return _battleEnd;
		}
		if (_leftGOW.Dead)
		{
			if (_allPlayers.ContainsKey(_leftGOWIndex))
			{
				Player deadPlayer = _allPlayers[_leftGOWIndex];
				SyncEvent deadEv = new SyncEvent();
				deadEv.eventType = 0x28;
				deadEv.id = deadPlayer.ID;
				deadEv.iArg1 = deadPlayer.GodID;
				deadEv.fArg2 = 1f;
				_battleSyncSystem.PushBattleEvent(deadEv);
				deadPlayer.GodIsDead = true;
			}
			Actor deadGow = _leftGOW;
			_leftGOWIndex = _leftGOWIndex + 2;
			int deadActorID = deadGow.ActorID;
			bool hasNext;
			if (_allPlayers.ContainsKey(_leftGOWIndex))
			{
				Player nextPlayer = _allPlayers[_leftGOWIndex];
				int godID = nextPlayer.GodID;
				_leftGOW = AddActor(ActorType.GodOfWar, _leftCenterPos, _leftGOW.Player, godID, 2, CreateActorType.Normal);
				AttriComponent attri = _leftGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				if (attri != null)
				{
					attri.Set((AttriType)0x4c, (float)_leftGOWIndex);
				}
				hasNext = true;
			}
			else
			{
				hasNext = false;
			}
			SyncEvent changeEv = new SyncEvent();
			changeEv.eventType = 0x3c;
			if (hasNext)
			{
				changeEv.id = deadActorID;
				changeEv.iArg1 = 0;
				_battleSyncSystem.PushBattleEvent(changeEv);
			}
			else
			{
				changeEv.id = _leftGOW.ActorID;
				changeEv.iArg1 = 1;
				_battleSyncSystem.PushBattleEvent(changeEv);
				CalGodFinalHpRate();
				SyncEvent endEv = new SyncEvent();
				endEv.eventType = 0x1c;
				endEv.id = 1;
				endEv.iArg1 = _leftGOW.ActorID;
				_battleSyncSystem.PushBattleEvent(endEv);
				_battleEnd = true;
			}
			_winner = 2;
		}
		// PORT-CHECK: the decompiled text lost the test of the right branch (only the call to _rightGOW.Dead remains, its result overwritten); read as else-if (_rightGOW.Dead), mirroring the left branch
		else if (_rightGOW.Dead)
		{
			if (_allPlayers.ContainsKey(_rightGOWIndex))
			{
				Player deadPlayer = _allPlayers[_rightGOWIndex];
				SyncEvent deadEv = new SyncEvent();
				deadEv.eventType = 0x28;
				deadEv.id = deadPlayer.ID;
				deadEv.iArg1 = deadPlayer.GodID;
				deadEv.fArg2 = 1f;
				_battleSyncSystem.PushBattleEvent(deadEv);
				deadPlayer.GodIsDead = true;
			}
			Actor deadGow = _rightGOW;
			_rightGOWIndex = _rightGOWIndex + 2;
			int deadActorID = deadGow.ActorID;
			bool hasNext;
			if (_allPlayers.ContainsKey(_rightGOWIndex))
			{
				Player nextPlayer = _allPlayers[_rightGOWIndex];
				int godID = nextPlayer.GodID;
				_rightGOW = AddActor(ActorType.GodOfWar, _rightCenterPos, _rightGOW.Player, godID, 2, CreateActorType.Normal);
				AttriComponent attri = _rightGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				if (attri != null)
				{
					attri.Set((AttriType)0x4c, (float)_rightGOWIndex);
				}
				hasNext = true;
			}
			else
			{
				hasNext = false;
			}
			SyncEvent changeEv = new SyncEvent();
			changeEv.eventType = 0x3c;
			if (hasNext)
			{
				changeEv.id = deadActorID;
				changeEv.iArg1 = 0;
				_battleSyncSystem.PushBattleEvent(changeEv);
			}
			else
			{
				changeEv.id = _rightGOW.ActorID;
				changeEv.iArg1 = 1;
				_battleSyncSystem.PushBattleEvent(changeEv);
				CalGodFinalHpRate();
				SyncEvent endEv = new SyncEvent();
				endEv.eventType = 0x1c;
				endEv.id = 2;
				endEv.iArg1 = _rightGOW.ActorID;
				_battleSyncSystem.PushBattleEvent(endEv);
				_battleEnd = true;
			}
			_winner = 1;
		}
		return _battleEnd;
	}

	// RVA 0xBFBAEC
	protected void CalGodFinalHpRate()
	{
		float leftHp = _leftGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHp);
		if (_allPlayers.ContainsKey(_leftGOWIndex + 2))
		{
			Player godPlayer = _allPlayers[_leftGOWIndex + 2];
			if (!godPlayer.IsDummy)
			{
				leftHp = leftHp + UnitConfig.Instance.GetData(godPlayer.GodID).HP;
			}
		}
		float leftSum = 0f;
		for (int i = -2; i < 2; i += 2)
		{
			if (_allPlayers.ContainsKey(i + 2))
			{
				Player p = _allPlayers[i + 2];
				if (!p.IsDummy)
				{
					leftSum = leftSum + UnitConfig.Instance.GetData(p.GodID).HP;
				}
			}
		}
		_godHpRate[1] = leftHp / leftSum;
		float rightHp = _rightGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHp);
		if (_allPlayers.ContainsKey(_rightGOWIndex + 2))
		{
			Player godPlayer = _allPlayers[_rightGOWIndex + 2];
			if (!godPlayer.IsDummy)
			{
				rightHp = rightHp + UnitConfig.Instance.GetData(godPlayer.GodID).HP;
			}
		}
		float rightSum = 0f;
		for (int i = -1; i < 2; i += 2)
		{
			if (_allPlayers.ContainsKey(i + 2))
			{
				Player p = _allPlayers[i + 2];
				if (!p.IsDummy)
				{
					rightSum = rightSum + UnitConfig.Instance.GetData(p.GodID).HP;
				}
			}
		}
		_godHpRate[2] = rightHp / rightSum;
	}

	// RVA 0xC0DAE4
	public virtual int CalBattleResult(int playerID)
	{
		int winner = _winner;
		Dictionary<int, float> godHpRate = _godHpRate;
		int side = playerID % 2;
		int key = side + 1;
		int result;
		if (side == winner - 1)
		{
			float rate = godHpRate[key];
			if (0.99f < rate)
			{
				result = 0;
			}
			else
			{
				rate = _godHpRate[key];
				result = 2;
				if (0.1f <= rate)
				{
					result = 1;
				}
			}
		}
		else
		{
			// key - (uVar1 & ~1) + 1 with key >= 0 is key % 2 + 1
			float rate = godHpRate[key % 2 + 1];
			result = 3;
			if (rate < 0.1f)
			{
				result = 4;
			}
		}
		return result;
	}

	// RVA 0xC0DC14
	protected virtual bool CheckFinalRound()
	{
		// PORT-CHECK: the leading round test was lost in the decompile (only the _battleData/_currentRound loads remain); reconstructed from BreakOutBattle/ClanTaskBattle.CheckFinalRound: if (_battleData.FinalRound <= _currentRound) { ... }
		if (_battleData.FinalRound <= _currentRound)
		{
			// PORT-CHECK: the actor of the first AttriComponent lookup is not shown (register reuse); taken as _leftGOW, mirroring the second lookup
			float leftHp = _leftGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHp);
			float leftRate = _leftGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHPRate);
			if (_allPlayers.ContainsKey(_leftGOWIndex + 2))
			{
				Player leftGod = _allPlayers[_leftGOWIndex + 2];
				if (!leftGod.IsDummy)
				{
					leftHp = leftHp + UnitConfig.Instance.GetData(leftGod.GodID).HP;
				}
			}
			float rightHp = _rightGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHp);
			float rightRate = _rightGOW.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHPRate);
			if (_allPlayers.ContainsKey(_rightGOWIndex + 2))
			{
				Player rightGod = _allPlayers[_rightGOWIndex + 2];
				if (!rightGod.IsDummy)
				{
					rightHp = rightHp + UnitConfig.Instance.GetData(rightGod.GodID).HP;
				}
			}
			int winner;
			bool tie = false;
			if ((uint)((int)_GameMode_k__BackingField - 3) < 2u)
			{
				if (leftRate < rightRate)
				{
					winner = 2;
				}
				else if (leftRate <= rightRate)
				{
					winner = 0;
					tie = true;
				}
				else
				{
					winner = 1;
				}
			}
			else
			{
				if (rightHp < leftHp)
				{
					winner = 1;
				}
				else if (rightHp <= leftHp)
				{
					winner = 0;
					tie = true;
				}
				else
				{
					winner = 2;
				}
			}
			if (tie)
			{
				int total = _allPlayers.Count;
				int sumA = _allPlayers[0].MyProductivity;
				int sumB;
				if (total < 5)
				{
					sumB = _allPlayers[1].MyProductivity;
				}
				else
				{
					int p2 = _allPlayers[2].MyProductivity;
					int p1 = _allPlayers[1].MyProductivity;
					sumA = p2 + sumA;
					int p3 = _allPlayers[3].MyProductivity;
					sumB = p3 + p1;
				}
				if (sumB < sumA)
				{
					winner = 1;
				}
				else if (sumA < sumB)
				{
					winner = 2;
				}
				else
				{
					winner = (int)_firstBloodGroup;
				}
			}
			_winner = winner;
			_battleEnd = true;
			AddLastGoldHPState(winner);
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x3c;
			ev.iArg1 = 1;
			Actor gow = (_winner == 1) ? _rightGOW : _leftGOW;
			ev.id = gow.ActorID;
			_battleSyncSystem.PushBattleEvent(ev);
			CalGodFinalHpRate();
			ev = new SyncEvent();
			ev.eventType = 0x1c;
			ev.id = _winner % 2 + 1;
			_battleSyncSystem.PushBattleEvent(ev);
		}
		return _battleEnd;
	}

	// RVA 0xBFCCD0
	protected bool checkCareerBattleEnd()
	{
		// PORT-CHECK: original also looked up BattleDataConfig.GetData(BattleField.Instance.BattleDataID) and dropped the result (BattleField is a client class, not ported)
		if (checkCareerFinalRound())
		{
			return true;
		}
		return checkBattleEnd();
	}

	// RVA 0xC0E26C
	protected bool checkCareerFinalRound()
	{
		// PORT-CHECK: original reads BattleDataConfig.Instance.GetData(BattleField.Instance.BattleDataID) (BattleField is a client class, not ported); _battleData is assumed to be the same DataBattle row
		DataBattle data = _battleData;
		if (_currentRound < data.FinalRound)
		{
			return false;
		}
		int[] winType = data.WinType;
		int[] loseType = data.LoseType;
		for (int i = 0; i < winType.Length; i++)
		{
			if (winType[i] == 3)
			{
				BattleOver(1);
				return true;
			}
		}
		for (int i = 0; i < loseType.Length; i++)
		{
			if (loseType[i] == 3)
			{
				BattleOver(2);
				return true;
			}
		}
		return false;
	}

	// RVA 0xC099F8
	protected int nextActorID()
	{
		int id = _idCount;
		_idCount = id + 1;
		return id;
	}

	// RVA 0xBFC33C
	protected void addActorToBattleLine(int battleLine, int group, Actor actor)
	{
		_battleLineActors[battleLine][group].Add(actor);
		if (m_BattleActorChangeEvent == null)
		{
			return;
		}
		m_BattleActorChangeEvent(battleLine, group, actor.ActorID);
	}

	// RVA 0xBFC260
	protected void removeActorFormBattline(int battleLine, int group, Actor actor)
	{
		_battleLineActors[battleLine][group].Remove(actor);
		if (m_BattleActorChangeEvent == null)
		{
			return;
		}
		m_BattleActorChangeEvent(battleLine, group, actor.ActorID);
	}

	// RVA 0xC007AC
	protected void battleLineActorChange(int battleLine, int group, Actor actor)
	{
		BattleActorChangeEventHandler handler = m_BattleActorChangeEvent;
		if (handler == null)
		{
			return;
		}
		int actorId = actor.ActorID;
		handler(battleLine, group, actorId);
	}

	// RVA 0xC08E78
	protected bool checkReinforcement(Player payPlayer, int reinforcementIndex, DataBuilding buildingConfig)
	{
		if (buildingConfig.PoBulid == 8)
		{
			DYLog.Error("无法安放援助英雄单位, 请求安放援助建筑位置{0}");
		}
		else
		{
			int productivity = payPlayer.MyProductivity;
			if (_battleData.UnlockRein[reinforcementIndex] <= productivity)
			{
				return true;
			}
			SyncEvent ev = new SyncEvent();
			ev.eventType = 0x19;
			ev.id = payPlayer.ID;
			ev.iArg1 = reinforcementIndex + 0x13;
			_battleSyncSystem.PushBattleEvent(ev);
		}
		return false;
	}

	// RVA 0xC09038
	protected List<Rectangle> getReinforcementRectangle(GroupDef groupDef)
	{
		return groupDef == GroupDef.Left ? _leftReinforcePlacementArea : _rightReinforcePlacementArea;
	}

	// RVA 0xC08DA0
	protected bool getOwnPlayer(int playerID, out Player ownPlayer)
	{
		bool found = _allPlayers.TryGetValue((playerID + 2) % 4, out ownPlayer);
		if (!found)
		{
			DYLog.Error("援助玩家不存在");
		}
		return found;
	}

	// RVA 0xC0940C
	protected Actor addValidStructure(Player ownPlayer, Player payPlayer, Rectangle placement, Map map, DataBuilding buildingConfig)
	{
		AABB aabb = map.SetStructureBlock(placement);
		if (m_BattleMapChangedEvent != null)
		{
			m_BattleMapChangedEvent(aabb, placement);
		}
		Vector3 cell = new Vector3(_gridSize, 0f, _gridSize);
		Vector3 gridPos = map.GetGridPosition(placement.X, placement.Y);
		Vector3 corner = gridPos - cell * 0.5f;
		Vector3 offset = (float)(_placementGridCount / 2) * cell;
		offset = offset + cell / 2f;
		Vector3 pos = corner + offset;
		return AddStructure(pos, ownPlayer.ID, buildingConfig.UnitGo);
	}

	// RVA 0xC09694
	protected void initStructure(Player ownPlayer, Player payPlayer, Actor actor, DataBuilding buildingConfig, bool isReforce, int placementIndex)
	{
		int unitID = buildingConfig.ID;
		CreatorComponent creator = actor.GetComponent<CreatorComponent>(ComponentType.CreatorComponent);
		creator.BuildUnitID = unitID;
		creator.Price = buildingConfig.GoldCost + creator.Price;
		creator.IsRein = isReforce;
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x15;
		ev.id = placementIndex;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = actor.Transform.Position.X;
		ev.pos.vZ = actor.Transform.Position.Z;
		ev.iArg1 = unitID;
		ev.fArg2 = (float)(ownPlayer.ID | (payPlayer.ID << 2));
		_battleSyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xC09244
	protected bool changePlayerData(Player ownPlayer, Player payPlayer, DataBuilding buildingConfig)
	{
		int cost = buildingConfig.GoldCost;
		int poBulid = buildingConfig.PoBulid;
		if (poBulid == 8)
		{
			if (!TestSolider)
			{
				if (ownPlayer.CanBuildHero(buildingConfig))
				{
					if (ownPlayer.BuildHeroNum < _heroNum)
					{
						ownPlayer.BuildHeroNum = ownPlayer.BuildHeroNum + 1;
						ownPlayer.AddBuildHero(buildingConfig);
						poBulid = buildingConfig.PoBulid;
					}
					else
					{
						return false;
					}
				}
				else
				{
					return false;
				}
			}
			else
			{
				poBulid = 8;
			}
		}
		payPlayer.ChangeMyGold(-cost, poBulid == 8 ? (eGoldChange)10 : (eGoldChange)8);
		ownPlayer.MyProductivity = ownPlayer.MyProductivity + buildingConfig.GoldCost;
		return true;
	}

	// RVA 0xC08610
	protected float getBuildingCost(DataBuilding buildingConfig, Player player)
	{
		int cost = buildingConfig.GoldCost;
		if (buildingConfig.PoBulid == 8)
		{
			float runeRate = player.MyRuneDic.GetValue(0x1e, 0f);
			// arm64 uses fcvtms here: the cast is a floor, not a truncation
			cost = (int)System.MathF.Floor((100f - runeRate) * 0.01f * (float)cost);
		}
		return (float)cost;
	}

	// RVA 0xC0870C
	protected bool firstCheckBuildingCondi(DataBuilding buildingConfig, Player player, float needMoney)
	{
		int pid = player.ID;
		if (buildingConfig.PoBulid == 8)
		{
			if (player.BanedHeroID.Contains(buildingConfig.BaseSkin))
			{
				SyncEvent ev = new SyncEvent();
				ev.eventType = 0x19;
				ev.id = player.ID;
				ev.iArg1 = 0x1f;
				_battleSyncSystem.PushBattleEvent(ev);
				object[] args = new object[6];
				args[0] = "  test building   ????  ";
				args[1] = buildingConfig.ID;
				args[2] = " - ";
				args[3] = buildingConfig.BaseSkin;
				args[4] = " = ";
				args[5] = player.BanedHeroID[0];
				DYLog.Warn(string.Concat(args));
				return false;
			}
		}
		if (needMoney <= (float)player.MyGold)
		{
			if (buildingConfig.PoBulid != 8)
			{
				return true;
			}
			if (999 < player.MyProductivity)
			{
				if (1999 < player.MyProductivity)
				{
					return true;
				}
				if (player.BuildHeroNum != 1)
				{
					return true;
				}
			}
			SyncEvent heroEv = new SyncEvent();
			heroEv.eventType = 0x19;
			heroEv.id = player.ID;
			heroEv.iArg1 = 5;
			_battleSyncSystem.PushBattleEvent(heroEv);
		}
		else
		{
			SyncEvent goldEv = new SyncEvent();
			goldEv.eventType = 0x19;
			goldEv.id = pid;
			goldEv.iArg1 = 1;
			_battleSyncSystem.PushBattleEvent(goldEv);
			DYLog.Error(string.Format("无法安放建筑, 金钱不足, 当前金钱{0}", player.MyGold));
		}
		return false;
	}

	// RVA 0xC0E410
	public Battle()
	{
		BuyPredictionCast = new int[3] { 20, 50, 100 };
		useAIReplace = true;
		updateSkillLimit = true;
		_battleMap = new Dictionary<int, Map>();
		_totalBattleRound = 100;
		_firstWaveInterval = 1f;
		_waveInterval = 30f;
		_playerIDCounter = 1;
		_leftPlayers = new List<Player>();
		_rightPlayers = new List<Player>();
		_allPlayers = new Dictionary<int, Player>();
		_godHpRate = new Dictionary<int, float>();
		_hasFirstBlood = true;
		_firstBloodGroup = GroupDef.Left;
		_allActors = new Dictionary<int, Actor>();
		_magicActors = new List<Actor>();
		_battleLines = new List<BattleLine>();
		_updateActorList = new List<Actor>();
		_playerAddedBuildings = new Dictionary<int, List<int>>();
		_playerAddedHeroBuildings = new Dictionary<int, List<int>>();
		_playerSkillInfo = new Dictionary<int, List<int>>();
		_focusActorDict = new Dictionary<int, Actor>();
	}

	// @@new Battle: // backing fields of the auto-properties GameMode / LineCapacity (the skeleton declares only the properties)
	// backing fields of the auto-properties GameMode / LineCapacity (the skeleton declares only the properties)
	private eGameMode _GameMode_k__BackingField;
	private int _LineCapacity_k__BackingField;
	// @@end

	// @@new Battle: // PORT-CHECK: stands in for BattleField.Instance.BattleDataID (client class, not ported). BattleField.Start passes that value as Init's battleData argument, so Init records the argument (before the playMode override) here; AddPlayer reads it.
	// PORT-CHECK: stands in for BattleField.Instance.BattleDataID (client class, not ported). BattleField.Start passes that value as Init's battleData argument, so Init records the argument (before the playMode override) here; AddPlayer reads it.
	protected int _battleFieldBattleDataID;
	// @@end

	// @@new Battle: // RVA 0xC0E67C (.cctor)
	// RVA 0xC0E67C (.cctor)
	static Battle()
	{
		mapStartPos = new Vector3(-24.64f, 0f, -4.16f);
		mapGridSize = 0.64f;
		mapWidth = 0x4d;
		mapHeight = 0xd;
		maxBuildingCount = 0x1a;
		_placementGridCount = 1;
	}
	// compiler-generated closure of StartGiveUp (RVAs 0xD2C700 ctor, 0xD2C708 b__0)
	// PORT-CHECK: skeleton has no closure class; if another batch's NEW already declares _003C_003Ec__DisplayClass199_0, keep only one (field: player1)
	private sealed class _003C_003Ec__DisplayClass199_0
	{
		public Player player1;

		public _003C_003Ec__DisplayClass199_0()
		{
		}

		public void _003CStartGiveUp_003Eb__0()
		{
			player1.SurrendCD = player1.SurrendCD - 1;
		}
	}
	// @@end

	// @@new Battle: // read-only view of the stand-in for BattleField.Instance.BattleDataID (field declared by the b01 snippet)
	// read-only view of the stand-in for BattleField.Instance.BattleDataID (field declared by the b01 snippet)
	public int BattleFieldDataID
	{
		get { return _battleFieldBattleDataID; }
	}
	// @@end

	// @@new Battle: // helpers for SummonHellFireSkill's closure (it needs protected Battle members: _idCount, _allActors, addActorToBattleLine)
	// helpers for SummonHellFireSkill's closure (it needs protected Battle members: _idCount, _allActors, addActorToBattleLine)
	internal int HF_NextActorIdRaw()
	{
		int actorID = _idCount;
		_idCount = actorID + 1;
		return actorID;
	}

	internal void HF_RegisterActor(int battleLine, Player player, Actor actor)
	{
		_allActors[actor.ActorID] = actor;
		addActorToBattleLine(battleLine, (int)player.MyGroup, actor);
	}
	// @@end

	// @@new Battle: // b50: TryGetValue on the protected _allPlayers dictionary, for PandaSndSkill (the pseudo-C reads Battle._allPlayers directly)
	// b50: TryGetValue on the protected _allPlayers dictionary, for PandaSndSkill (the pseudo-C reads Battle._allPlayers directly)
	internal bool PandaTryGetPlayerRaw(int playerID, out Player player)
	{
		return _allPlayers.TryGetValue(playerID, out player);
	}
	// @@end

	// @@new Battle: // PORT-CHECK: stands in for Newtonsoft JsonConvert.SerializeObject(List<SkillData>): [{"id":..,"cool_time":..,"args":..},...] (property order, float written as "R" with a forced decimal place); relies on the SkillData cool_time/args getters being translated
	// PORT-CHECK: stands in for Newtonsoft JsonConvert.SerializeObject(List<SkillData>): [{"id":..,"cool_time":..,"args":..},...] (property order, float written as "R" with a forced decimal place); relies on the SkillData cool_time/args getters being translated
	private static string SerializeSkillDataList(List<SkillData> list)
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		sb.Append('[');
		for (int i = 0; i < list.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			SkillData sd = list[i];
			string f = sd.cool_time.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
			if (f.IndexOf('.') < 0 && f.IndexOf('E') < 0 && f.IndexOf('e') < 0 && f.IndexOf('N') < 0 && f.IndexOf('I') < 0)
			{
				f = f + ".0";
			}
			sb.Append("{\"id\":");
			sb.Append(sd.id.ToString(System.Globalization.CultureInfo.InvariantCulture));
			sb.Append(",\"cool_time\":");
			sb.Append(f);
			sb.Append(",\"args\":");
			sb.Append(sd.args.ToString(System.Globalization.CultureInfo.InvariantCulture));
			sb.Append('}');
		}
		sb.Append(']');
		return sb.ToString();
	}
	// @@end
}
