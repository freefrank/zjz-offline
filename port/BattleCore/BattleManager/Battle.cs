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
			throw null;
		}
		// RVA 0xBFAAD8
		set
		{
			throw null;
		}
	}

	[field: Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	public int LineCapacity
	{
		// RVA 0xBFAAE0
		get
		{
			throw null;
		}
		// RVA 0xBFAAE8
		set
		{
			throw null;
		}
	}

	public List<Player> LeftPlayers
	{
		// RVA 0xBFAAF0
		get
		{
			throw null;
		}
	}

	public List<Player> RightPlayers
	{
		// RVA 0xBFAAF8
		get
		{
			throw null;
		}
	}

	public DataBattle BattleData
	{
		// RVA 0xBF5864
		get
		{
			throw null;
		}
	}

	public Dictionary<int, List<int>> PlayerAddedBuildings
	{
		// RVA 0xBFAB00
		get
		{
			throw null;
		}
	}

	public Dictionary<int, List<int>> PlayerAddedHeroBuildings
	{
		// RVA 0xBFAB08
		get
		{
			throw null;
		}
	}

	public Dictionary<int, Dictionary<int, List<Actor>>> BattleLineActor
	{
		// RVA 0xBFAB10
		get
		{
			throw null;
		}
	}

	public Dictionary<int, List<int>> PlayerSkillInfo
	{
		// RVA 0xBFAB18
		get
		{
			throw null;
		}
		// RVA 0xBFAB20
		set
		{
			throw null;
		}
	}

	public TimerSystem TimerSystem
	{
		// RVA 0xBFAB28
		get
		{
			throw null;
		}
	}

	public PathSystem PathSystem
	{
		// RVA 0xBFAB30
		get
		{
			throw null;
		}
	}

	public BattleSyncSystem SyncSystem
	{
		// RVA 0xBF1058
		get
		{
			throw null;
		}
	}

	public int MapWidth
	{
		// RVA 0xBFAB38
		get
		{
			throw null;
		}
	}

	public int MapHeight
	{
		// RVA 0xBFAB40
		get
		{
			throw null;
		}
	}

	public bool HasFirstBlood
	{
		// RVA 0xBF585C
		get
		{
			throw null;
		}
	}

	public bool BattleEnd
	{
		// RVA 0xBFAB54
		get
		{
			throw null;
		}
		// RVA 0xBFAB48
		set
		{
			throw null;
		}
	}

	public int Winner
	{
		// RVA 0xBFAB5C
		get
		{
			throw null;
		}
		// RVA 0xBFAB64
		set
		{
			throw null;
		}
	}

	public int FightID
	{
		// RVA 0xBFAB6C
		get
		{
			throw null;
		}
		// RVA 0xBFAB74
		set
		{
			throw null;
		}
	}

	public int FightType
	{
		// RVA 0xBFAB7C
		get
		{
			throw null;
		}
		// RVA 0xBFAB84
		set
		{
			throw null;
		}
	}

	public bool IsDebug
	{
		// RVA 0xBFAB8C
		get
		{
			throw null;
		}
		// RVA 0xBFAB94
		set
		{
			throw null;
		}
	}

	public int PlayMode
	{
		// RVA 0xBFABA0
		get
		{
			throw null;
		}
		// RVA 0xBFABA8
		set
		{
			throw null;
		}
	}

	public Actor LeftGOW
	{
		// RVA 0xBFABB0
		get
		{
			throw null;
		}
	}

	public Actor RightGOW
	{
		// RVA 0xBFABB8
		get
		{
			throw null;
		}
	}

	public List<BattleLine> BattleLines
	{
		// RVA 0xBFABC0
		get
		{
			throw null;
		}
	}

	public int FrameCount
	{
		// RVA 0xBFABC8
		get
		{
			throw null;
		}
	}

	public Dictionary<int, Actor> FocusActorDict
	{
		// RVA 0xBFABD0
		get
		{
			throw null;
		}
	}

	public bool Is2v2
	{
		// RVA 0xBFABD8
		get
		{
			throw null;
		}
	}

	public int HeroNum
	{
		// RVA 0xBFABE0
		get
		{
			throw null;
		}
	}

	public event BattleTickEventHandler BattleTickEvent
	{
		// RVA 0xBFA9DC
		add
		{
		}
		// RVA 0xBFABE8
		remove
		{
		}
	}

	public event BattleRoundEventHandler BattleRoundEvent
	{
		// RVA 0xBFACD8
		add
		{
		}
		// RVA 0xBFADC8
		remove
		{
		}
	}

	public event BattleMapChangedEventHandler BattleMapChangedEvent
	{
		// RVA 0xBFAEB8
		add
		{
		}
		// RVA 0xBFAFA8
		remove
		{
		}
	}

	public event BattleActorChangeEventHandler BattleActorChangeEvent
	{
		// RVA 0xBFB098
		add
		{
		}
		// RVA 0xBFB188
		remove
		{
		}
	}

	// RVA 0xBF465C
	public Actor GetActor(int actorID)
	{
		throw null;
	}

	// RVA 0xBFB278
	public void SetFocusActor(int actorID, int playerID)
	{
		throw null;
	}

	// RVA 0xBF4E14
	public Player GetPlayer(int playerID)
	{
		throw null;
	}

	// RVA 0xBFB3E8
	public Map GetBattleLineMap(int battleLine)
	{
		throw null;
	}

	// RVA 0xBFB470
	public Dictionary<int, Map> GetBattleMaps()
	{
		throw null;
	}

	// RVA 0xBFB478
	public List<Actor> GetBattleLineActors(int battleLine, GroupDef groupDef)
	{
		throw null;
	}

	// RVA 0xBFB510
	public List<Actor> GetMagicActors()
	{
		throw null;
	}

	// RVA 0xBFB518
	public void AddLastGoldHPState(int winner)
	{
		throw null;
	}

	// RVA 0xBFB81C
	public virtual bool SpecialBreakout()
	{
		throw null;
	}

	// RVA 0xBFB824
	public virtual void GiveUp(int group)
	{
		throw null;
	}

	// RVA 0xBFBF60
	protected virtual bool CanGiveUp()
	{
		throw null;
	}

	// RVA 0xBFBFA0
	public void BattleOver(int winGroup)
	{
		throw null;
	}

	// RVA 0xBFC160
	public void ForceEnd()
	{
		throw null;
	}

	// RVA 0xBFC174
	public virtual void ActorChangeBattleLine(Actor actor, int nextBattleLine)
	{
		throw null;
	}

	// RVA 0xBFC418
	public virtual void FirstBlood(Player player)
	{
		throw null;
	}

	// RVA 0xBFC738
	public void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xBFD188
	protected void battlerReconnect(int playerID)
	{
		throw null;
	}

	// RVA 0xBFD4A4
	public virtual SyncBattleState GetCurrentBattleState(int playerID)
	{
		throw null;
	}

	// RVA 0xBFCDB4
	public void ClearDeadActor()
	{
		throw null;
	}

	// RVA 0xC0081C
	public void CheckTitle()
	{
		throw null;
	}

	// RVA 0xC00D58
	public void AddTotalBreakout(int playerID)
	{
		throw null;
	}

	// RVA 0xC01744
	public virtual void Init(List<UserData> UserList = default, int seed = 0, int ai = 0, int battleData = 1, int gameMode = 1)
	{
		throw null;
	}

	// RVA 0xC039CC
	protected virtual void addPlayerToBattle(List<UserData> UserList, int ai)
	{
		throw null;
	}

	// RVA 0xC03EF4
	protected void initLocalBattle(int ai)
	{
		throw null;
	}

	// RVA 0xC04288
	public void AddPlayerBuildingCard(Player player)
	{
		throw null;
	}

	// RVA 0xC043D8
	public virtual void AddPlayer(Player player, Player target, List<Player> allies, BattleLine battleLine = (BattleLine)(0), UserData userData = default)
	{
		throw null;
	}

	// RVA 0xC04F70
	public virtual void UseSkill(int skillID, int playerID, Vector3 pos, int flag)
	{
		throw null;
	}

	// RVA 0xC05528
	public void BuySkill(int skillID, int playerID, float x, float y)
	{
		throw null;
	}

	// RVA 0xC05BA8
	public bool ValidUpdatekill(Player player, int skillID)
	{
		throw null;
	}

	// RVA 0xC05DA0
	public void UpgradeSkill(int skillID, int playerID)
	{
		throw null;
	}

	// RVA 0xC05E7C
	public void PandaSndSkill(int playerID, int probability)
	{
		throw null;
	}

	// RVA 0xBF9D90
	public void PandaTriSkill(int playerID, int killGold, Actor atker, Actor defer)
	{
		throw null;
	}

	// RVA 0xC05F54
	public void UpgradeGroupSkill(int oldSkillID, int newSkillID, int playerID, bool realTime)
	{
		throw null;
	}

	// RVA 0xBFF30C
	public void SyncPlayerSkillInfo()
	{
		throw null;
	}

	// RVA 0xC062E8
	public void SellBuilding(int placementIndex, int playerID, bool isAllPrice = false)
	{
		throw null;
	}

	// RVA 0xBF18AC
	public void AssistTeammate(int placementIndex, int playerID)
	{
		throw null;
	}

	// RVA 0xC06D8C
	public void SellAllBuilding(int playerID)
	{
		throw null;
	}

	// RVA 0xC07324
	public void UpgradeStructure(int placementIndex, int upgradeIndex, int playerID)
	{
		throw null;
	}

	// RVA 0xC07CA0
	public void AddBuildingToDict(int playerID, int typeID)
	{
		throw null;
	}

	// RVA 0xC07FD4
	public bool CheckOpenAIReplace()
	{
		throw null;
	}

	// RVA 0xC08000
	public Actor AddStructureWithID(int placementIndex, int playerID, int buildingID)
	{
		throw null;
	}

	// RVA 0xC031F8
	public Actor AddActor(ActorType type, Vector3 pos, Player player, int dataID, int battleLine, CreateActorType createActorType = CreateActorType.Normal)
	{
		throw null;
	}

	// RVA 0xC09A0C
	public Actor AddGeneralSkillActor(ActorType type, Player player, int dataID, int battleLine)
	{
		throw null;
	}

	// RVA 0xC09F14
	public void ChangeGroup(Actor owner, Actor target)
	{
		throw null;
	}

	// RVA 0xC0A180
	public void GetUnitCard(int playerID)
	{
		throw null;
	}

	// RVA 0xC0A47C
	public void SendEmot(int id, int playerID)
	{
		throw null;
	}

	// RVA 0xC0A574
	public void SendChat2v2(int id, int playerID)
	{
		throw null;
	}

	// RVA 0xC0A66C
	public void StartGiveUp(int playerID)
	{
		throw null;
	}

	// RVA 0xC0AB3C
	public void RefuseGiveUp(int playerID)
	{
		throw null;
	}

	// RVA 0xC0AD1C
	public void ChangeGodAttackType(int playerID, int type)
	{
		throw null;
	}

	// RVA 0xC0AF44
	public void DealHelpRefresh(int playerID, int result)
	{
		throw null;
	}

	// RVA 0xC0B2C0
	public void Prediction(int playerID)
	{
		throw null;
	}

	// RVA 0xBF3248
	public Projectile AddBullet(Vector3 pos, Player player, int bulletID, int battleLine, List<Actor> targets = default)
	{
		throw null;
	}

	// RVA 0xC0B45C
	public void AddActorToUpdateList(Actor actor)
	{
		throw null;
	}

	// RVA 0xC0B4CC
	public void RemoveActorFromUpdateList(Actor actor)
	{
		throw null;
	}

	// RVA 0xC0B53C
	public void SetPlayerFocusActor(int playerID, int actorID)
	{
		throw null;
	}

	// RVA 0xC0B6F0
	public void CancelPlayerFocusActor(int playerID)
	{
		throw null;
	}

	// RVA 0xC0B790
	public int GetCurrentRound()
	{
		throw null;
	}

	// RVA 0xBF4DF8
	public static int getReinforcementPlayerID(int playerID)
	{
		throw null;
	}

	// RVA 0xC0B798
	public static GroupDef GetGroupDefById(int playerID)
	{
		throw null;
	}

	// RVA 0xC02CA0
	public static void GetReinforcementAreas(GroupDef groupDef, List<Rectangle> placementArea)
	{
		throw null;
	}

	// RVA 0xC02490
	public static void GetPlacementAreas(GroupDef groupDef, List<Rectangle> placementArea)
	{
		throw null;
	}

	// RVA 0xC0B7AC
	protected Actor AddStructure(Vector3 pos, int playerID, int unitID)
	{
		throw null;
	}

	// RVA 0xC03018
	protected void addPlayerResource(int gold)
	{
		throw null;
	}

	// RVA 0xC0B994
	protected void addPlayerGold(int gold)
	{
		throw null;
	}

	// RVA 0xC0BD20
	private void OnAssistRoundEnd()
	{
		throw null;
	}

	// RVA 0xC0C1DC
	private void FixunitGodBuff()
	{
		throw null;
	}

	// RVA 0xC0C34C
	public void RereshPlayerIdle()
	{
		throw null;
	}

	// RVA 0xC0C4A0
	protected void AIReplaceBuilding()
	{
		throw null;
	}

	// RVA 0xBFD55C
	protected void syncBattleRound()
	{
		throw null;
	}

	// RVA 0xBFD678
	protected void syncAllPlayersProduct()
	{
		throw null;
	}

	// RVA 0xBFF034
	protected void syncAllPlayersBuyPrediction()
	{
		throw null;
	}

	// RVA 0xBFF73C
	protected void syncPlayerHasBreakOut()
	{
		throw null;
	}

	// RVA 0xBFF9A0
	protected void syncNewRunePage()
	{
		throw null;
	}

	// RVA 0xBFFC24
	public void syncAssistTeammateCount()
	{
		throw null;
	}

	// RVA 0xC00110
	public void syncBanHero()
	{
		throw null;
	}

	// RVA 0xBFDF18
	protected void syncPlayerSurrend(int playerID)
	{
		throw null;
	}

	// RVA 0xBFE180
	protected void syncFriendSkill(int playerID)
	{
		throw null;
	}

	// RVA 0xBFD8BC
	protected void syncAllPlayersGodState()
	{
		throw null;
	}

	// RVA 0xBFDC4C
	protected void syncAllPlayersTroopsState()
	{
		throw null;
	}

	// RVA 0xBFE59C
	protected void syncBattleSkill()
	{
		throw null;
	}

	// RVA 0xBFEC28
	protected void syncBattleCard()
	{
		throw null;
	}

	// RVA 0xC09050
	protected bool checkBuildingBlockStatus(Map map, Rectangle rect, out int reason)
	{
		throw null;
	}

	// RVA 0xC0C5F4
	protected virtual void onBattleRound()
	{
		throw null;
	}

	// RVA 0xC0CBC0
	protected virtual void startBattleRound()
	{
		throw null;
	}

	// RVA 0xC0CC8C
	public void FinishiRuneChoose(int playerID, int runePageIndex, int flag)
	{
		throw null;
	}

	// RVA 0xBFC938
	public void setFinishRuneChoose()
	{
		throw null;
	}

	// RVA 0xC0CEF0
	public void CancelAIReplace(int playerID)
	{
		throw null;
	}

	// RVA 0xBFD238
	public void NotifyAIReplace(int playerID, bool flag = false)
	{
		throw null;
	}

	// RVA 0xC0D0BC
	protected virtual bool checkBattleEnd()
	{
		throw null;
	}

	// RVA 0xBFBAEC
	protected void CalGodFinalHpRate()
	{
		throw null;
	}

	// RVA 0xC0DAE4
	public virtual int CalBattleResult(int playerID)
	{
		throw null;
	}

	// RVA 0xC0DC14
	protected virtual bool CheckFinalRound()
	{
		throw null;
	}

	// RVA 0xBFCCD0
	protected bool checkCareerBattleEnd()
	{
		throw null;
	}

	// RVA 0xC0E26C
	protected bool checkCareerFinalRound()
	{
		throw null;
	}

	// RVA 0xC099F8
	protected int nextActorID()
	{
		throw null;
	}

	// RVA 0xBFC33C
	protected void addActorToBattleLine(int battleLine, int group, Actor actor)
	{
		throw null;
	}

	// RVA 0xBFC260
	protected void removeActorFormBattline(int battleLine, int group, Actor actor)
	{
		throw null;
	}

	// RVA 0xC007AC
	protected void battleLineActorChange(int battleLine, int group, Actor actor)
	{
		throw null;
	}

	// RVA 0xC08E78
	protected bool checkReinforcement(Player payPlayer, int reinforcementIndex, DataBuilding buildingConfig)
	{
		throw null;
	}

	// RVA 0xC09038
	protected List<Rectangle> getReinforcementRectangle(GroupDef groupDef)
	{
		throw null;
	}

	// RVA 0xC08DA0
	protected bool getOwnPlayer(int playerID, out Player ownPlayer)
	{
		throw null;
	}

	// RVA 0xC0940C
	protected Actor addValidStructure(Player ownPlayer, Player payPlayer, Rectangle placement, Map map, DataBuilding buildingConfig)
	{
		throw null;
	}

	// RVA 0xC09694
	protected void initStructure(Player ownPlayer, Player payPlayer, Actor actor, DataBuilding buildingConfig, bool isReforce, int placementIndex)
	{
		throw null;
	}

	// RVA 0xC09244
	protected bool changePlayerData(Player ownPlayer, Player payPlayer, DataBuilding buildingConfig)
	{
		throw null;
	}

	// RVA 0xC08610
	protected float getBuildingCost(DataBuilding buildingConfig, Player player)
	{
		throw null;
	}

	// RVA 0xC0870C
	protected bool firstCheckBuildingCondi(DataBuilding buildingConfig, Player player, float needMoney)
	{
		throw null;
	}

	// RVA 0xC0E410
	public Battle()
	{
		throw null;
	}
}
