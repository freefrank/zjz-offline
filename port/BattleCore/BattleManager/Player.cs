using System.Collections.Generic;
using NetworkLib;

namespace BattleManager;

public class Player
{
	private Player _target;

	private IArea _teleportArea;

	private IArea _baseArea;

	private IArea _halfArea;

	private IArea _troopsArea;

	private GroupDef _myGroup;

	private GroupDef _enemyGroup;

	private Vector3 _pos;

	private List<Actor> _actors;

	private Battle _battle;

	private int _myGold;

	private Dictionary<int, int> _structureNum;

	private float _teleportAreaWidth;

	private float _teleportAreaHeight;

	private Actor _generalSkillActor;

	private Dictionary<int, Actor> _buildings;

	private Dictionary<int, Actor> _reinBuildings;

	private int _productivity;

	private int _pridictionCount;

	private float[] _pridictionCD;

	private Dictionary<int, float> _myRuneLevel;

	private Dictionary<int, float> _newMyRune;

	private Dictionary<int, bool> _myMagic;

	private int _breakoutNum;

	private int _allBreakOut;

	private int _isFirstBlood;

	private int _breakoutGetGold;

	private int _killGetGold;

	private int _skillUseGold;

	private Dictionary<int, int> _myAchieve;

	private int _tmpHP;

	private int _playeID;

	private int _playerBattleLine;

	private int _godID;

	private Dictionary<int, List<int>> _unitBuildingCards;

	private List<int> _heroBuildingCards;

	protected List<int> _currentBuildingCards;

	private List<int> _currentHeroCards;

	private string _currentRtnString;

	protected int _goldLevel;

	private int _titleLevel;

	private int _surrendPlayerID;

	private int _surrendCD;

	private Dictionary<int, List<int>> _totalUsingSkill;

	private Dictionary<int, List<int>> _candidateBuild;

	private Dictionary<int, List<int>> _playerBuildList;

	private Dictionary<int, List<int>> _playerUpgradeList;

	private Dictionary<int, List<int>> _playerSellList;

	private Dictionary<int, int> _playerLastBuildCtrl;

	private Dictionary<int, List<int>> _placeBuildingList;

	private Dictionary<string, Dictionary<string, float>> _playerRunePages;

	private int _buyPrediction;

	private int _diamondNum;

	private int _warCoinNum;

	private int _doubleBreaken;

	private bool _idleFlag;

	private int _idleCount;

	private int _idleMaxCount;

	private int _allIdleCount;

	private int _hammerCount;

	private int _chargetroopsCount;

	private int _speedupslowCount;

	private int _chargeCount;

	private int _troopCount;

	private int _boomCount;

	private int _helpBuildingNum;

	private bool _finishRuneChoose;

	private bool _AIReplace;

	private bool _IsAI;

	private int _hasReplace;

	private int _skillProductivity;

	private bool _powerLessCanChangeRune;

	private bool _powerOverCanChangeRune;

	private bool _productFirstOver;

	private int _changeRuneNeedPower;

	private int _hasChangeRuneNum;

	private int _curChooseRunePage;

	private int _defaltRunePage;

	private int _heroNum;

	private Dictionary<int, int> _passiveSkillID;

	protected List<int> _totalBuildingID;

	public Dictionary<int, List<int>> PlaceIndexDef;

	public List<int> IndexListClose;

	public List<int> IndexListLong;

	public int AIPlaceIdleCount;

	private List<Player> _allies;

	private int _predictionCount;

	private int _troopskill;

	private int _engulfkill;

	private int _updatehero;

	private int _totalkill;

	private int _goldblood;

	private int _helpbuidling;

	private int _totalbreaknum;

	private int _userecycle;

	public bool AIReplace
	{
		// RVA 0xD5AE50
		get
		{
			return _AIReplace;
		}
		// RVA 0xD5AE58
		set
		{
			_AIReplace = value;
		}
	}

	public bool FinishRuneChoose
	{
		// RVA 0xD5AE64
		get
		{
			return _finishRuneChoose;
		}
		// RVA 0xD5AE6C
		set
		{
			_finishRuneChoose = value;
		}
	}

	public bool IsAI
	{
		// RVA 0xD5AE78
		get
		{
			return _IsAI;
		}
		// RVA 0xD5AE80
		set
		{
			_IsAI = value;
		}
	}

	public int ID
	{
		// RVA 0xD5AE8C
		get
		{
			return _playeID;
		}
		// RVA 0xD5AE94
		set
		{
			_playeID = value;
		}
	}

	public Player Target
	{
		// RVA 0xD5AE9C
		get
		{
			return _target;
		}
	}

	public IArea TeleportArea
	{
		// RVA 0xD4C774
		get
		{
			return _teleportArea;
		}
	}

	public IArea BaseArea
	{
		// RVA 0xD5AEA4
		get
		{
			return _baseArea;
		}
	}

	public IArea HalfArea
	{
		// RVA 0xD5AEAC
		get
		{
			return _halfArea;
		}
	}

	public IArea TroopsArea
	{
		// RVA 0xD5AEB4
		get
		{
			return _troopsArea;
		}
	}

	public GroupDef MyGroup
	{
		// RVA 0xD527BC
		get
		{
			return _myGroup;
		}
	}

	public GroupDef EnemyGroup
	{
		// RVA 0xD4C76C
		get
		{
			return _enemyGroup;
		}
	}

	public int CurChooseRunePage
	{
		// RVA 0xD5AEBC
		get
		{
			return _curChooseRunePage;
		}
		// RVA 0xD5AEC4
		set
		{
			_curChooseRunePage = value;
		}
	}

	public int HasChangeRuneNum
	{
		// RVA 0xD5AECC
		get
		{
			return _hasChangeRuneNum;
		}
		// RVA 0xD5AED4
		set
		{
			_hasChangeRuneNum = value;
		}
	}

	public int DefaltRunePage
	{
		// RVA 0xD5AEDC
		get
		{
			return _defaltRunePage;
		}
		// RVA 0xD5AEE4
		set
		{
			_defaltRunePage = value;
		}
	}

	public int FixUnitBanHero
	{
		// RVA 0xD5AEEC
		get
		{
			return _FixUnitBanHero_k__BackingField;
		}
		// RVA 0xD5AEF4
		set
		{
			_FixUnitBanHero_k__BackingField = value;
		}
	}

	public int FixUnitCurrPage
	{
		// RVA 0xD5AEFC
		get
		{
			return _FixUnitCurrPage_k__BackingField;
		}
		// RVA 0xD5AF04
		set
		{
			_FixUnitCurrPage_k__BackingField = value;
		}
	}

	public Dictionary<string, Dictionary<string, string>> PlayerFixUnit
	{
		// RVA 0xD5AF0C
		get
		{
			return _PlayerFixUnit_k__BackingField;
		}
		// RVA 0xD5AF14
		set
		{
			_PlayerFixUnit_k__BackingField = value;
		}
	}

	public List<int> BanedHeroID
	{
		// RVA 0xD5AF1C
		get
		{
			return _BanedHeroID_k__BackingField;
		}
		// RVA 0xD5AF24
		set
		{
			_BanedHeroID_k__BackingField = value;
		}
	}

	public Linghun LinghunData
	{
		// RVA 0xD5AF2C
		get
		{
			return _LinghunData_k__BackingField;
		}
		// RVA 0xD5AE48
		set
		{
			_LinghunData_k__BackingField = value;
		}
	}

	public Battle Battle
	{
		// RVA 0xD5AF34
		get
		{
			return _battle;
		}
	}

	public Dictionary<int, int> StructureNum
	{
		// RVA 0xD5AF3C
		get
		{
			return _structureNum;
		}
	}

	public bool GodIsDead
	{
		// RVA 0xD5AF44
		get
		{
			return _GodIsDead_k__BackingField;
		}
		// RVA 0xD5AF4C
		set
		{
			_GodIsDead_k__BackingField = value;
		}
	}

	public int TmpHP
	{
		// RVA 0xD5AF58
		get
		{
			return _tmpHP;
		}
		// RVA 0xD5AF60
		set
		{
			_tmpHP = value;
		}
	}

	public Actor GeneralSkillActor
	{
		// RVA 0xD5AF68
		get
		{
			return _generalSkillActor;
		}
		// RVA 0xD5AF70
		set
		{
			_generalSkillActor = value;
		}
	}

	public int PlayerBattleLine
	{
		// RVA 0xD5AF78
		get
		{
			return _playerBattleLine;
		}
	}

	public Dictionary<int, Actor> Buildings
	{
		// RVA 0xD5AF80
		get
		{
			return _buildings;
		}
	}

	public Dictionary<int, Actor> ReinBuildings
	{
		// RVA 0xD5AF88
		get
		{
			return _reinBuildings;
		}
	}

	public int GodID
	{
		// RVA 0xD5AF90
		get
		{
			return _godID;
		}
		// RVA 0xD5AF98
		set
		{
			_godID = value;
		}
	}

	public bool IsDummy
	{
		// RVA 0xD5AFA0
		get
		{
			return _IsDummy_k__BackingField;
		}
		// RVA 0xD5AFA8
		set
		{
			_IsDummy_k__BackingField = value;
		}
	}

	public Actor FocusActor
	{
		// RVA 0xD5AFB4
		get
		{
			return _FocusActor_k__BackingField;
		}
		// RVA 0xD5AFBC
		set
		{
			_FocusActor_k__BackingField = value;
		}
	}

	public Dictionary<int, bool> MyMagic
	{
		// RVA 0xD5AFC4
		get
		{
			return _myMagic;
		}
	}

	public Dictionary<int, int> MyAchieve
	{
		// RVA 0xD5AFCC
		get
		{
			return _myAchieve;
		}
	}

	public int BuildHeroNum
	{
		// RVA 0xD5AFD4
		get
		{
			return _BuildHeroNum_k__BackingField;
		}
		// RVA 0xD5AFDC
		set
		{
			_BuildHeroNum_k__BackingField = value;
		}
	}

	public List<int> CurrentBuildingCards
	{
		// RVA 0xD5AFE4
		get
		{
			return _currentBuildingCards;
		}
	}

	public string CurrentRtnString
	{
		// RVA 0xD5AFEC
		get
		{
			return _currentRtnString;
		}
	}

	public int GoldLevel
	{
		// RVA 0xD5AFF4
		get
		{
			return _goldLevel;
		}
		// RVA 0xD5AFFC
		set
		{
			_goldLevel = value;
		}
	}

	public int IsFirstBlood
	{
		// RVA 0xD5B004
		get
		{
			return _isFirstBlood;
		}
		// RVA 0xD5B00C
		set
		{
			_isFirstBlood = value;
		}
	}

	public int BreakoutNum
	{
		// RVA 0xD5B014
		get
		{
			return _breakoutNum;
		}
		// RVA 0xD5B01C
		set
		{
			_breakoutNum = value;
		}
	}

	public int AllBreakOut
	{
		// RVA 0xD5B024
		get
		{
			return _allBreakOut;
		}
		// RVA 0xD5B02C
		set
		{
			_allBreakOut = value;
		}
	}

	public int BreakoutGetGold
	{
		// RVA 0xD5B034
		get
		{
			return _breakoutGetGold;
		}
		// RVA 0xD5B03C
		set
		{
			_breakoutGetGold = value;
		}
	}

	public int KillGetGold
	{
		// RVA 0xD5B044
		get
		{
			return _killGetGold;
		}
		// RVA 0xD5B04C
		set
		{
			_killGetGold = value;
		}
	}

	public int SkillUseGold
	{
		// RVA 0xD5B054
		get
		{
			return _skillUseGold;
		}
		// RVA 0xD5B05C
		set
		{
			_skillUseGold = value;
		}
	}

	public Dictionary<int, int> PassiveSkillID
	{
		// RVA 0xD5B064
		get
		{
			return _passiveSkillID;
		}
		// RVA 0xD5B06C
		set
		{
			_passiveSkillID = value;
		}
	}

	public Dictionary<int, List<int>> UseSkillList
	{
		// RVA 0xD5B074
		get
		{
			return _totalUsingSkill;
		}
	}

	public Dictionary<int, List<int>> CreateBuildingList
	{
		// RVA 0xD5B07C
		get
		{
			return _playerBuildList;
		}
	}

	public Dictionary<int, List<int>> UpgradeBuildingList
	{
		// RVA 0xD5B084
		get
		{
			return _playerUpgradeList;
		}
	}

	public Dictionary<int, List<int>> SellBuildingList
	{
		// RVA 0xD5B08C
		get
		{
			return _playerSellList;
		}
	}

	public Dictionary<int, int> PlayerLastBuildCtrl
	{
		// RVA 0xD5B094
		get
		{
			return _playerLastBuildCtrl;
		}
	}

	public int BuyPrediction
	{
		// RVA 0xD5B09C
		get
		{
			return _buyPrediction;
		}
		// RVA 0xD5B0A4
		set
		{
			_buyPrediction = value;
		}
	}

	public int DiamondNum
	{
		// RVA 0xD5B0AC
		get
		{
			return _diamondNum;
		}
		// RVA 0xD5B0B4
		set
		{
			_diamondNum = value;
		}
	}

	public int WarCoinNum
	{
		// RVA 0xD5B0BC
		get
		{
			return _warCoinNum;
		}
		// RVA 0xD5B0C4
		set
		{
			_warCoinNum = value;
		}
	}

	public int DoubleBreaken
	{
		// RVA 0xD5B0CC
		get
		{
			return _doubleBreaken;
		}
		// RVA 0xD5B0D4
		set
		{
			_doubleBreaken = value;
		}
	}

	public int TitleLevel
	{
		// RVA 0xD5B0DC
		get
		{
			return _titleLevel;
		}
		// RVA 0xD5B0E4
		set
		{
			_titleLevel = value;
		}
	}

	public int MyGold
	{
		// RVA 0xD5B0EC
		get
		{
			return _myGold;
		}
	}

	public int SurrendPlayerID
	{
		// RVA 0xD5B0F4
		get
		{
			return _surrendPlayerID;
		}
		// RVA 0xD5B0FC
		set
		{
			_surrendPlayerID = value;
		}
	}

	public int SurrendCD
	{
		// RVA 0xD5B104
		get
		{
			return _surrendCD;
		}
		// RVA 0xD5B10C
		set
		{
			_surrendCD = value;
		}
	}

	public int SkillProductivity
	{
		// RVA 0xD5B114
		get
		{
			return _skillProductivity;
		}
		// RVA 0xD5B11C
		set
		{
			_skillProductivity = value;
		}
	}

	public int MyProductivity
	{
		// RVA 0xD5B124
		get
		{
			return _productivity;
		}
		// RVA 0xD5B12C
		set
		{
			int v = value & (value >> 0x1f ^ -1);
			if (_productivity != v)
			{
				MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
				ev.eventType = 0x27;
				ev.id = _playeID;
				ev.iArg1 = v;
				_battle.SyncSystem.PushBattleEvent(ev);
			}
			_productivity = v;
			if (v < _changeRuneNeedPower || _productFirstOver)
			{
				return;
			}
			_powerLessCanChangeRune = false;
			_hasChangeRuneNum = 0;
			_productFirstOver = true;
			MsgDef.SyncEvent ev2 = new MsgDef.SyncEvent();
			ev2.eventType = 0x55;
			ev2.id = _playeID;
			ev2.iArg1 = _curChooseRunePage;
			ev2.fArg2 = (float)_hasChangeRuneNum;
			_battle.SyncSystem.GetBattleEvents().events.Add(ev2);
		}
	}

	public Dictionary<int, float> MyRuneDic
	{
		// RVA 0xD5B380
		get
		{
			return _myRuneLevel;
		}
	}

	public Dictionary<string, Dictionary<string, float>> PlayerRunePages
	{
		// RVA 0xD5B388
		get
		{
			return _playerRunePages;
		}
		// RVA 0xD5B390
		set
		{
			_playerRunePages = value;
		}
	}

	public bool CanUseRune
	{
		// RVA 0xD5B398
		get
		{
			return _CanUseRune_k__BackingField;
		}
		// RVA 0xD5B3A0
		set
		{
			_CanUseRune_k__BackingField = value;
		}
	}

	public Dictionary<int, float> NewMyRune
	{
		// RVA 0xD5B3AC
		get
		{
			return _newMyRune;
		}
	}

	public List<Player> Allies
	{
		// RVA 0xD5B3B4
		get
		{
			return _allies;
		}
	}

	// RVA 0xD5A364
	public Player(GroupDef mygroup, GroupDef enemyGroup, int goldLevel = 3)
	{
		_actors = new List<Actor>();
		_buildings = new Dictionary<int, Actor>();
		_reinBuildings = new Dictionary<int, Actor>();
		// PORT-CHECK: _pridictionCD initial data is the static array blob 81314FA6... read from global-metadata.dat at 0x590DB4 (5 floats: 0, 240, 360, 480, 9999)
		_pridictionCD = new float[] { 0f, 240f, 360f, 480f, 9999f };
		_myRuneLevel = new Dictionary<int, float>();
		_newMyRune = new Dictionary<int, float>();
		_myMagic = new Dictionary<int, bool>();
		_myAchieve = new Dictionary<int, int>();
		_tmpHP = 1000;
		_unitBuildingCards = new Dictionary<int, List<int>>();
		_heroBuildingCards = new List<int>();
		_currentBuildingCards = new List<int>();
		_currentHeroCards = new List<int>();
		_currentRtnString = string.Empty;
		_totalUsingSkill = new Dictionary<int, List<int>>();
		_candidateBuild = new Dictionary<int, List<int>>();
		_playerBuildList = new Dictionary<int, List<int>>();
		_playerUpgradeList = new Dictionary<int, List<int>>();
		_playerSellList = new Dictionary<int, List<int>>();
		_playerLastBuildCtrl = new Dictionary<int, int>();
		_placeBuildingList = new Dictionary<int, List<int>>();
		_playerRunePages = new Dictionary<string, Dictionary<string, float>>();
		_changeRuneNeedPower = 1000;
		_powerLessCanChangeRune = true;
		_powerOverCanChangeRune = true;
		_curChooseRunePage = 1;
		_defaltRunePage = 1;
		_passiveSkillID = new Dictionary<int, int>();
		List<int> totalIds = new List<int>();
		totalIds.Add(0x95326);
		totalIds.Add(0x9538a);
		totalIds.Add(0x953ee);
		totalIds.Add(0x95452);
		totalIds.Add(0x954b6);
		totalIds.Add(0x9551a);
		totalIds.Add(0x9557e);
		totalIds.Add(0x955e2);
		_totalBuildingID = totalIds;
		Dictionary<int, List<int>> placeDef = new Dictionary<int, List<int>>();
		List<int> pl = new List<int>();
		pl.Add(0x17);
		pl.Add(9);
		pl.Add(0x11);
		placeDef.Add(1, pl);
		pl = new List<int>();
		pl.Add(0x16);
		pl.Add(8);
		pl.Add(0x10);
		placeDef.Add(2, pl);
		pl = new List<int>();
		pl.Add(0x15);
		pl.Add(7);
		pl.Add(0xf);
		placeDef.Add(3, pl);
		pl = new List<int>();
		pl.Add(6);
		placeDef.Add(4, pl);
		pl = new List<int>();
		pl.Add(0xe);
		pl.Add(5);
		pl.Add(4);
		placeDef.Add(5, pl);
		pl = new List<int>();
		pl.Add(0xd);
		pl.Add(3);
		placeDef.Add(6, pl);
		pl = new List<int>();
		pl.Add(0xc);
		pl.Add(0x14);
		pl.Add(2);
		placeDef.Add(7, pl);
		pl = new List<int>();
		pl.Add(0xb);
		pl.Add(0x13);
		pl.Add(1);
		placeDef.Add(8, pl);
		pl = new List<int>();
		pl.Add(10);
		pl.Add(0x19);
		pl.Add(0x12);
		pl.Add(0x18);
		pl.Add(0);
		placeDef.Add(9, pl);
		PlaceIndexDef = placeDef;
		IndexListClose = new List<int>();
		IndexListLong = new List<int>();
		AIPlaceIdleCount = 5;
		_myGroup = mygroup;
		_enemyGroup = enemyGroup;
		_goldLevel = goldLevel;
		_LinghunData_k__BackingField = new Linghun();
	}

	// RVA 0xD5B3BC
	public virtual void Init(Player target, Battle battle, List<Player> allies, int battleline)
	{
		int.TryParse(ConstConfig.Instance.GetData("switch_runepage_power").value, out _changeRuneNeedPower);
		_target = target;
		_allies = allies;
		_breakoutNum = 0;
		_allBreakOut = 0;
		_titleLevel = 0;
		_surrendPlayerID = -1;
		_surrendCD = 0;
		_playerBattleLine = battleline;
		_hasChangeRuneNum = 0;
		_IsAI = false;
		_buyPrediction = 0;
		_diamondNum = 0;
		_warCoinNum = 0;
		_doubleBreaken = 0;
		InitPlaceBuilding();
		Map map = battle.GetBattleLineMap(_playerBattleLine);
		short mapW = map.Width;
		short mapH = map.Height;
		float gridSize = map.GridSize;
		float height = gridSize * (float)(int)mapH;
		_teleportAreaWidth = gridSize * 12f;
		_teleportAreaHeight = height;
		float tx;
		float tz;
		if (_myGroup == GroupDef.Left)
		{
			Vector3 dl = map.DownLeft;
			tz = dl.Z;
			tx = dl.X;
		}
		else
		{
			Vector3 ur = map.UpRight;
			float tw = _teleportAreaWidth;
			Vector3 dl2 = map.DownLeft;
			// rt_da5bb8 = Vector3 ctor(x, y, z); only X and Z are used afterwards
			Vector3 tp = new Vector3(ur.X - tw, dl2.Y, dl2.Z);
			tz = tp.Z;
			tx = tp.X;
		}
		_teleportArea = new RectangleArea(tx, tz, _teleportAreaWidth, _teleportAreaHeight);
		float half = gridSize * 0.5f;
		DataBattle bd = BattleDataConfig.Instance.GetData(1);
		float ax;
		float az;
		if (_myGroup == GroupDef.Left)
		{
			Vector3 p = map.GetGridPosition(0, 0);
			Vector3 off = new Vector3(half, half, half);
			Vector3 r = p - off;
			az = r.Z;
			ax = r.X;
		}
		else
		{
			int hr = bd.HomeRange;
			Vector3 p = map.GetGridPosition((mapW - 1) - hr, 0);
			Vector3 off = new Vector3(half, half, half);
			Vector3 r = p - off;
			az = r.Z;
			ax = r.X;
		}
		_baseArea = new RectangleArea(ax, az, gridSize * (float)bd.HomeRange, height);
		if (_myGroup == GroupDef.Left)
		{
			Vector3 p = map.GetGridPosition(0, 0);
			Vector3 off = new Vector3(half, half, half);
			Vector3 r = p - off;
			az = r.Z;
			ax = r.X;
		}
		else
		{
			int hr = bd.HalfRange;
			Vector3 p = map.GetGridPosition((mapW - 1) - hr, 0);
			Vector3 off = new Vector3(half, half, half);
			Vector3 r = p - off;
			az = r.Z;
			ax = r.X;
		}
		_halfArea = new RectangleArea(ax, az, gridSize * (float)bd.HalfRange, height);
		if (_myGroup == GroupDef.Left)
		{
			Vector3 p = map.GetGridPosition(0, 0);
			Vector3 off = new Vector3(half, half, half);
			Vector3 r = p - off;
			az = r.Z;
			ax = r.X;
		}
		else
		{
			int tr = bd.TroopsRange;
			Vector3 p = map.GetGridPosition(mapW - tr, 0);
			Vector3 off = new Vector3(half, half, half);
			Vector3 r = p - off;
			az = r.Z;
			ax = r.X;
		}
		_troopsArea = new RectangleArea(ax, az, gridSize * (float)bd.TroopsRange, height);
		_battle = battle;
		_structureNum = new Dictionary<int, int>();
		_generalSkillActor = battle.AddGeneralSkillActor(ActorType.GeneralSkillActor, this, 1000, _playerBattleLine);
	}

	// RVA 0xD5C270
	public void InitRuneData(List<int> runeList)
	{
		// PORT-CHECK: loop conditions were lost in the decompile; read as index < runeList.Count and j < data.AddID.Length
		for (int index = 0; index < runeList.Count; index++)
		{
			int runeId = runeList[index];
			DataRune data = RuneConfig.Instance.GetData(runeId);
			for (int j = 0; j < data.AddID.Length; j++)
			{
				int addId = data.AddID[j];
				float addNum = data.AddNum[j];
				bool dbg = _battle.IsDebug;
				float v = addNum * 50f;
				if (!dbg)
				{
					v = addNum;
				}
				if (!_myRuneLevel.ContainsKey(addId))
				{
					_myRuneLevel.Add(addId, 0f);
				}
				_myRuneLevel[addId] = v + _myRuneLevel[addId];
			}
		}
	}

	// RVA 0xD5C518
	public void SetNewRunePage(Dictionary<string, float> runeList)
	{
		foreach (KeyValuePair<string, float> kv in runeList)
		{
			_newMyRune[System.Convert.ToInt32(kv.Key)] = kv.Value;
		}
	}

	// RVA 0xD5C6EC
	public void ChangeNewRunePage(Dictionary<string, float> runeList)
	{
		_newMyRune.Clear();
		_hasChangeRuneNum = _hasChangeRuneNum + 1;
		if (!_powerLessCanChangeRune)
		{
			_powerOverCanChangeRune = false;
		}
		else
		{
			_powerLessCanChangeRune = false;
		}
		foreach (KeyValuePair<string, float> kv in runeList)
		{
			_newMyRune[System.Convert.ToInt32(kv.Key)] = kv.Value;
		}
	}

	// RVA 0xD5C908
	public void InitMagicData(List<int> MagicList)
	{
		// PORT-CHECK: loop condition lost in the decompile; read as index < MagicList.Count
		for (int index = 0; index < MagicList.Count; index++)
		{
			_myMagic.Add(MagicList[index], true);
		}
	}

	// RVA 0xD5C9EC
	public virtual void InitBuilding(List<int> buildList)
	{
		int page = 0;
		_totalBuildingID = buildList;
		if ((int)_battle.GameMode == 4)
		{
			page = _FixUnitCurrPage_k__BackingField;
			if (_PlayerFixUnit_k__BackingField.ContainsKey(page.ToString()))
			{
				page = _FixUnitCurrPage_k__BackingField;
				FixUnitFirstPrediction(_PlayerFixUnit_k__BackingField[page.ToString()]);
				_battle.AddPlayerBuildingCard(this);
				return;
			}
		}
		Prediction();
		_battle.AddPlayerBuildingCard(this);
	}

	// RVA 0xD5CFE8
	public void InitFixUnitData(string fixUnitList)
	{
		int page = 0;
		if ((int)_battle.GameMode == 4)
		{
			if (fixUnitList.Length > 0)
			{
				Newtonsoft.Json.Linq.JObject jo = Newtonsoft.Json.Linq.JObject.Parse(fixUnitList);
				if (jo.Count > 0)
				{
					_PlayerFixUnit_k__BackingField = new Dictionary<string, Dictionary<string, string>>();
					// JObject.GetEnumerator(): IEnumerator<KeyValuePair<string, JToken>>
					foreach (KeyValuePair<string, Newtonsoft.Json.Linq.JToken> kv in jo)
					{
						string key = kv.Key;
						Newtonsoft.Json.Linq.JToken tok = kv.Value;
						if (key == "card_group")
						{
							_PlayerFixUnit_k__BackingField = tok.ToObject<Dictionary<string, Dictionary<string, string>>>();
						}
						else if (key == "pick_group")
						{
							_FixUnitCurrPage_k__BackingField = tok.ToObject<int>();
						}
					}
				}
				_FixUnitBanHero_k__BackingField = 0;
				page = _FixUnitCurrPage_k__BackingField;
				Dictionary<string, Dictionary<string, string>> fix = _PlayerFixUnit_k__BackingField;
				if (fix[page.ToString()].ContainsKey("11"))
				{
					page = _FixUnitCurrPage_k__BackingField;
					string ban = fix[page.ToString()]["11"];
					if (!string.IsNullOrEmpty(ban))
					{
						_FixUnitBanHero_k__BackingField = int.Parse(ban);
					}
					page = _FixUnitCurrPage_k__BackingField;
					fix[page.ToString()].Remove("11");
				}
			}
		}
	}

	// RVA 0xD5D4EC
	public virtual bool CurHasBuilding(int buildID)
	{
		return true;
	}

	// RVA 0xD5D4F4
	public virtual bool HasBuliding(int buildID)
	{
		return true;
	}

	// RVA 0xD5D4FC
	public void GeneralSkillRelease(int skillID, int playerID, Vector3 clickPos, int flag)
	{
		SkillBase skill = null;
		SkillComponent comp = _generalSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (!comp.UnitAllSkills.TryGetValue(skillID, out skill))
		{
			DYLog.Warn("没有找到武将技能：" + skillID);
			return;
		}
		object[] args = new object[3];
		args[0] = playerID;
		args[1] = clickPos;
		args[2] = flag;
		if (!skill.CheckCondition(args))
		{
			if ((skillID != 0xaae6e) || (flag != 1))
			{
				if (skillID != 0xaae72)
				{
					return;
				}
				if (flag != 1)
				{
					return;
				}
			}
			int[] cast = _battle.BuyPredictionCast;
			int castIdx = _buyPrediction;
			int coin = _warCoinNum;
			int rest = coin - cast[castIdx];
			if (rest == 0 || coin < cast[castIdx])
			{
				_warCoinNum = 0;
				_diamondNum = rest + _diamondNum;
			}
			else
			{
				_warCoinNum = rest;
			}
			_buyPrediction = _buyPrediction + 1;
			MsgDef.SyncEvent bev = new MsgDef.SyncEvent();
			bev.eventType = 0x4c;
			bev.id = playerID;
			bev.iArg1 = _buyPrediction;
			_battle.SyncSystem.PushBattleEvent(bev);
			return;
		}
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x25;
		ev.id = playerID;
		ev.iArg1 = skillID;
		ev.fArg2 = skill.CurCDTime;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = clickPos.X;
		ev.pos.vY = clickPos.Y;
		ev.pos.vZ = clickPos.Z;
		_battle.SyncSystem.PushBattleEvent(ev);
		bool isTroop;
		bool isSlow;
		int hammer;
		if (skillID == 0xaae62)
		{
			isTroop = false;
			_chargeCount = _chargeCount + 1;
			hammer = 0;
			isSlow = false;
			_chargetroopsCount = _chargetroopsCount + 1;
		}
		else if (skillID == 0xaae61)
		{
			isTroop = true;
			_troopCount = _troopCount + 1;
			hammer = 0;
			isSlow = false;
			_chargetroopsCount = _chargetroopsCount + 1;
		}
		else
		{
			isSlow = skillID == 0xaba41;
			if (skillID == 0xaae6f)
			{
				isTroop = false;
				_hammerCount = _hammerCount + 1;
				hammer = 0xf;
			}
			else if ((skillID == 0xaba4b) || (skillID == 0xaba41))
			{
				hammer = 0;
				isTroop = false;
				_speedupslowCount = _speedupslowCount + 1;
			}
			else
			{
				hammer = 0;
				isTroop = false;
			}
		}
		if (((skillID != 0xaae62) && (!isTroop)) && (!isSlow) && (skillID != 0xaba4b) && (hammer == 0))
		{
			int round = _battle.GetCurrentRound();
			if (!_totalUsingSkill.ContainsKey(round))
			{
				_totalUsingSkill.Add(round, new List<int>());
			}
			_totalUsingSkill[round].Add(skillID);
		}
	}

	// RVA 0xD5DCC8
	public void GeneralSkillAdd(int skillID, float x, float y)
	{
		SkillBase skill = null;
		int[] skillIds = new int[1];
		skillIds[0] = skillID;
		_generalSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddSkills(skillIds);
		skill = null;
		SkillComponent comp = _generalSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (comp.UnitAllSkills.TryGetValue(skillID, out skill))
		{
			skill.MagicBottonIndex = (int)y;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x26;
			ev.id = _playeID;
			ev.iArg1 = skillID;
			ev.pos = new MsgDef.Vector3();
			ev.pos.vX = x;
			ev.pos.vY = y;
			_battle.SyncSystem.PushBattleEvent(ev);
		}
		else
		{
			DYLog.Warn("新添加的技能没有找到：" + skillID);
		}
	}

	// RVA 0xD5DFF0
	public void UpgradeSkill(int skillID)
	{
		int maxLevel = 0;
		SkillComponent comp = _generalSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (comp.UpgradeSkill(skillID, ref maxLevel))
		{
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x30;
			ev.id = _playeID;
			ev.iArg1 = skillID;
			ev.fArg2 = (float)maxLevel;
			_battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0xD5E18C
	public void KillReward(int baseReward, Actor source, Actor _actor, bool isTroops = false, bool is2v2Mid = false)
	{
		int killGoldRate = _battle.BattleData.KillGoldRate;
		BattleManager.Random rnd = source.Battle.random;
		int roll = rnd.Range(0, 99);
		float runeChance = _myRuneLevel.GetValue(0xd, 0f);
		int reward = killGoldRate * baseReward << ((float)roll < runeChance ? 1 : 0);
		ChangeMyGold(reward, (eGoldChange)(isTroops ? 5 : 1));
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x21;
		ev.id = _actor.ActorID;
		int killerId;
		if (is2v2Mid)
		{
			if (source == null)
			{
				killerId = -1;
			}
			else
			{
				killerId = Battle.getReinforcementPlayerID(source.Player._playeID);
			}
		}
		else if (source == null)
		{
			killerId = -1;
		}
		else
		{
			killerId = source.Player._playeID;
		}
		ev.iArg1 = killerId;
		ev.fArg2 = (float)reward;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = _actor.Transform.Position.X;
		ev.pos.vZ = _actor.Transform.Position.Z;
		_battle.SyncSystem.PushBattleEvent(ev);
		_totalkill = _totalkill + 1;
	}

	// RVA 0xD5E574
	private void getCurrentCards()
	{
		List<int> cards = new List<int>();
		int n = 0;
		do
		{
			List<int> unitCards = _unitBuildingCards[n];
			int pick = _battle.random.Range(0, unitCards.Count);
			cards.Add(unitCards[pick]);
			n = n + 1;
		} while (n != 7);
		_currentBuildingCards = cards;
		int swaps = 2;
		do
		{
			int idx = _battle.random.Range(0, _heroBuildingCards.Count);
			int heroId = _heroBuildingCards[idx];
			int first = _heroBuildingCards[0];
			_heroBuildingCards[idx] = first;
			_heroBuildingCards[0] = heroId;
			_heroBuildingCards.Add(heroId);
			swaps = swaps - 1;
		} while (swaps != 0);
	}

	// RVA 0xD5CE04
	public string Prediction()
	{
		GetRandomCards();
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		// PORT-CHECK: loop condition lost in the decompile; read as index < _currentBuildingCards.Count
		for (int index = 0; index < _currentBuildingCards.Count; index++)
		{
			int shown;
			if (_currentBuildingCards[index] == 0)
			{
				shown = 0;
			}
			else
			{
				shown = DataBaseConfig<BuildingDataConfig>.Instance.GetData(_currentBuildingCards[index]).ID;
			}
			sb.AppendFormat("{0},", (object)shown);
		}
		string rtn = sb.ToString();
		_currentRtnString = rtn;
		_predictionCount = _predictionCount + 1;
		if (!_AIReplace)
		{
			_idleFlag = true;
		}
		return rtn;
	}

	// RVA 0xD5CB20
	public string FixUnitFirstPrediction(Dictionary<string, string> list)
	{
		_currentBuildingCards.Clear();
		for (int slot = 1; slot < 0xb; slot++)
		{
			int cardId;
			if (list.ContainsKey(slot.ToString()))
			{
				cardId = int.Parse(list[slot.ToString()]);
			}
			else
			{
				cardId = 0;
			}
			_currentBuildingCards.Add(cardId);
		}
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		// PORT-CHECK: loop condition lost in the decompile; read as index < _currentBuildingCards.Count
		for (int index = 0; index < _currentBuildingCards.Count; index++)
		{
			int shown;
			if (_currentBuildingCards[index] == 0)
			{
				shown = 0;
			}
			else
			{
				shown = DataBaseConfig<BuildingDataConfig>.Instance.GetData(_currentBuildingCards[index]).ID;
			}
			sb.AppendFormat("{0},", (object)shown);
		}
		string rtn = sb.ToString();
		_currentRtnString = rtn;
		_predictionCount = _predictionCount + 1;
		if (!_AIReplace)
		{
			_idleFlag = true;
		}
		return rtn;
	}

	// RVA 0xD5F7DC
	public int GetPredictionCount()
	{
		int v = _predictionCount - 1;
		return v & ~(v >> 31);
	}

	// RVA 0xD5F7EC
	public void AddTroopskill(int num)
	{
		_troopskill = _troopskill + num;
		_boomCount = _boomCount + 1;
	}

	// RVA 0xD5F808
	public void AddEngulfKill(int num)
	{
		_engulfkill = _engulfkill + num;
	}

	// RVA 0xD5F818
	public void SetUpdataHeroFlag()
	{
		_updatehero = 1;
	}

	// RVA 0xD5F824
	public void AddGoldBlood(int num)
	{
		_goldblood += num;
	}

	// RVA 0xD5F834
	public void AddHelpBuilding(int num)
	{
		_helpbuidling += num;
		_helpBuildingNum++;
	}

	// RVA 0xD5F850
	public void AddTotalBreakNum(int num)
	{
		_totalbreaknum = _totalbreaknum + num;
	}

	// RVA 0xD5F860
	public int GetTotalBreakNum()
	{
		return _totalbreaknum;
	}

	// RVA 0xD5F868
	public int GetTotalUpdateNum()
	{
		int total = 0;
		foreach (KeyValuePair<int, List<int>> kv in _playerUpgradeList)
		{
			total = kv.Value.Count + total;
		}
		return total;
	}

	// RVA 0xD5F9D8
	public int GetTotalPlaceNum()
	{
		int total = 0;
		foreach (KeyValuePair<int, List<int>> kv in _playerBuildList)
		{
			total = kv.Value.Count + total;
		}
		return total;
	}

	// RVA 0xD5FB48
	public void AddRecycleNum(int num)
	{
		_userecycle = _userecycle + num;
	}

	// RVA 0xD5FB58
	public Dictionary<MsgFormat.eStatID, int> GetStatData()
	{
		Dictionary<MsgFormat.eStatID, int> d = new Dictionary<MsgFormat.eStatID, int>();
		int pc = _predictionCount - 1;
		d[(MsgFormat.eStatID)1] = pc & ~(pc >> 31);
		d[(MsgFormat.eStatID)2] = _troopskill;
		d[(MsgFormat.eStatID)3] = _engulfkill;
		d[(MsgFormat.eStatID)4] = _updatehero;
		d[(MsgFormat.eStatID)5] = _totalkill;
		d[(MsgFormat.eStatID)6] = _goldblood;
		d[(MsgFormat.eStatID)7] = _helpbuidling;
		d[(MsgFormat.eStatID)8] = _totalbreaknum;
		d[(MsgFormat.eStatID)9] = _hammerCount;
		d[(MsgFormat.eStatID)0xb] = _speedupslowCount;
		d[(MsgFormat.eStatID)10] = _chargetroopsCount;
		d[(MsgFormat.eStatID)0xc] = _hasReplace;
		d[(MsgFormat.eStatID)0xf] = GetTotalUpdateNum();
		d[(MsgFormat.eStatID)0xe] = GetTotalPlaceNum();
		d[(MsgFormat.eStatID)0xd] = _userecycle;
		d[(MsgFormat.eStatID)0x10] = _chargeCount;
		d[(MsgFormat.eStatID)0x11] = _troopCount;
		d[(MsgFormat.eStatID)0x12] = _boomCount;
		d[(MsgFormat.eStatID)0x13] = _helpBuildingNum;
		return d;
	}

	// RVA 0xD5FE94
	public void AddBuildHero(DataBuilding buildingConfig)
	{
		if (_candidateBuild.Count < 1)
		{
			return;
		}
		List<int> heroList = _candidateBuild[8];
		heroList.Remove(buildingConfig.ID);
	}

	// RVA 0xD5FF78
	public bool CanBuildHero(DataBuilding buildingConfig)
	{
		if (_candidateBuild.ContainsKey(8))
		{
			List<int> heroList = _candidateBuild[8];
			int id = buildingConfig.ID;
			// List.Contains(id) inlined with the default int comparer
			for (int i = 0; i < heroList.Count; i++)
			{
				if (heroList[i] == id)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	// RVA 0xD5E80C
	private void GetRandomCards()
	{
		if (_candidateBuild.Count < 1)
		{
			initBulidDic();
		}
		List<int> pool = new List<int>();
		pool.Add(1);
		pool.Add(2);
		pool.Add(3);
		pool.Add(4);
		pool.Add(5);
		pool.Add(6);
		pool.Add(7);
		List<int> picked = new List<int>();
		int pickNum = 2;
		if (0x1c < _totalBuildingID.Count)
		{
			pickNum = 5;
		}
		int pi = 0;
		do
		{
			int r = _battle.random.Range(1, pool.Count + 1);
			int c = pool[r - 1];
			picked.Add(c);
			pool.RemoveAt(r - 1);
			pi++;
		} while (pi < pickNum);
		List<int> result = new List<int>();
		foreach (KeyValuePair<int, List<int>> kv in _candidateBuild)
		{
			int idx;
			// PORT-CHECK: control flow rebuilt from the arm64 disassembly (Ghidra lost the branch conditions)
			if (_currentBuildingCards.Count >= 1 && picked.Contains(kv.Key))
			{
				int card = kv.Value[_battle.random.Range(0, kv.Value.Count)];
				while (true)
				{
					int oldCard = _currentBuildingCards[kv.Key - 1];
					if (card != oldCard)
					{
						break;
					}
					if (kv.Value.Count < 2)
					{
						break;
					}
					card = kv.Value[_battle.random.Range(0, kv.Value.Count)];
				}
				result.Add(card);
				continue;
			}
			if (kv.Value.Count > 0)
			{
				idx = _battle.random.Range(0, kv.Value.Count);
				result.Add(kv.Value[idx]);
			}
			else
			{
				result.Add(0);
				idx = 0;
			}
			if (kv.Key != 8)
			{
				continue;
			}
			if (kv.Value.Count <= 1)
			{
				result.Add(0);
				result.Add(0);
				continue;
			}
			bool againstCurrent = false;
			if (kv.Value.Count >= 3)
			{
				againstCurrent = _currentBuildingCards.Contains(kv.Value[idx]);
			}
			if (againstCurrent)
			{
				int i2 = _battle.random.Range(0, kv.Value.Count);
				for (int n = 0; n < 100; n++)
				{
					if (!_currentBuildingCards.Contains(kv.Value[i2]))
					{
						break;
					}
					i2 = _battle.random.Range(0, kv.Value.Count);
				}
				result.Add(kv.Value[i2]);
			}
			else
			{
				int i2 = _battle.random.Range(0, kv.Value.Count);
				for (int n = 0; n < 100; n++)
				{
					if (!result.Contains(kv.Value[i2]))
					{
						break;
					}
					i2 = _battle.random.Range(0, kv.Value.Count);
				}
				result.Add(kv.Value[i2]);
			}
			if (_heroNum < 9)
			{
				result.Add(0);
			}
			else
			{
				int i3 = _battle.random.Range(0, kv.Value.Count);
				for (int n = 0; n < 100; n++)
				{
					if (!result.Contains(kv.Value[i3]))
					{
						break;
					}
					i3 = _battle.random.Range(0, kv.Value.Count);
				}
				result.Add(kv.Value[i3]);
			}
		}
		if (BuildHeroNum < _battle.HeroNum)
		{
			if (0 < BuildHeroNum)
			{
				int hi = 8;
				int hk;
				do
				{
					result[hi] = 0;
					hk = hi - 7;
					hi++;
				} while (hk < BuildHeroNum);
			}
		}
		else
		{
			result[7] = 0;
			result[8] = 0;
			result[9] = 0;
		}
		_currentBuildingCards = result;
	}

	// RVA 0xD60060
	private void initBulidDic()
	{
		if (_candidateBuild.Count < 1)
		{
			for (int k = 1; k != 9; k++)
			{
				_candidateBuild.Add(k, new List<int>());
			}
		}
		// PORT-CHECK: loop exit condition recovered from disassembly (i < _totalBuildingID.Count)
		for (int i = 0; i < _totalBuildingID.Count; i++)
		{
			DataBuilding cfg = BuildingDataConfig.Instance.GetData(_totalBuildingID[i]);
			_candidateBuild[cfg.PoBulid].Add(cfg.ID);
		}
		_heroNum = _candidateBuild[8].Count;
	}

	// RVA 0xD56358
	public void ChangeMyGold(int value, eGoldChange type)
	{
		if (value == 0 || _IsDummy_k__BackingField)
		{
			return;
		}
		int total = _myGold + value;
		_myGold = total;
		_myGold = MathHelper.Max(total, 0);
		int t = (int)type;
		if ((uint)t < 0x11u)
		{
			uint bit = 1u << (t & 0x1f);
			if ((bit & 0x22u) == 0u)
			{
				if ((bit & 0x10010u) == 0u)
				{
					if (((1u << (t & 0x1f)) & 0x3000u) != 0u)
					{
						_skillUseGold = _skillUseGold - value;
					}
				}
				else
				{
					_breakoutGetGold = _breakoutGetGold + value;
				}
			}
			else
			{
				_killGetGold = _killGetGold + value;
			}
		}
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0xf;
		ev.id = _playeID;
		ev.iArg1 = _myGold;
		ev.fArg2 = (float)t;
		_battle.SyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xD6027C
	public void StaticPlayerData(string eType, bool isAdd, int round, int param, float leftTime, bool is2v2)
	{
		return;
	}

	// RVA 0xD60280
	public int GetplaceIndex(int buildingID)
	{
		if (buildingID == 0)
		{
			return -1;
		}
		DataBuilding building = DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildingID);
		if (_myGold < building.GoldCost)
		{
			return -1;
		}
		DataUnit unit = DataBaseConfig<UnitConfig>.Instance.GetData(building.UnitGo);
		List<int> indexList = IndexListClose;
		if (unit.WeaponType == 2)
		{
			indexList = IndexListLong;
		}
		// PORT-CHECK: the enumerator Current calls were lost in the decompile; read as foreach key in indexList -> PlaceIndexDef[key] list of placement indices
		foreach (int key in indexList)
		{
			if (PlaceIndexDef.ContainsKey(key))
			{
				foreach (int placementIndex in PlaceIndexDef[key])
				{
					Actor placed = _battle.AddStructureWithID(placementIndex, _playeID, buildingID);
					if (placed != null)
					{
						return placementIndex;
					}
				}
			}
		}
		int fallback = 0;
		while (true)
		{
			Actor placed2 = _battle.AddStructureWithID(fallback, _playeID, buildingID);
			if (placed2 != null)
			{
				break;
			}
			bool over = 0x18 < fallback;
			fallback = fallback + 1;
			if (over)
			{
				return -1;
			}
		}
		return fallback;
	}

	// RVA 0xD606CC
	public bool UpgradeBuilding(int index, int buildingID)
	{
		DataBuilding building = DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildingID);
		if (building == null)
		{
			DYLog.Warn("UpgradeBuilding ID err:" + buildingID);
		}
		else if ((0x9c3 < (uint)(_productivity - 1000) || building.IfHero != 1) && building.Upgrade != null)
		{
			int[] upgrade = building.Upgrade;
			int upgradeIndex = building.AiBuliding;
			if (upgrade.Length <= upgradeIndex)
			{
				upgradeIndex = 0;
			}
			int id = upgrade[upgradeIndex];
			if (id != 0)
			{
				DataBuilding upgraded = DataBaseConfig<BuildingDataConfig>.Instance.GetData(id);
				if (upgraded != null)
				{
					if (_myGold < upgraded.GoldCost)
					{
						return false;
					}
					_battle.UpgradeStructure(index, upgradeIndex, _playeID);
				}
			}
		}
		return true;
	}

	// RVA 0xD5BB64
	public void InitPlaceBuilding()
	{
		if (!_IsDummy_k__BackingField)
		{
			for (int i = 0; i < 4; i++)
			{
				string s = ConstConfig.Instance.GetData("placeBuildingList_" + (i + 1)).value;
				List<int> lst = Newtonsoft.Json.JsonConvert.DeserializeObject<List<int>>(s);
				_placeBuildingList.Add(i + 1, lst);
			}
			IndexListClose = Newtonsoft.Json.JsonConvert.DeserializeObject<List<int>>(ConstConfig.Instance.GetData("IndexListClose").value);
			IndexListLong = Newtonsoft.Json.JsonConvert.DeserializeObject<List<int>>(ConstConfig.Instance.GetData("IndexListLong").value);
			AIPlaceIdleCount = int.Parse(ConstConfig.Instance.GetData("PunishIdleCount").value);
		}
	}

	// RVA 0xD60860
	public int GetAIReplaceBuildingID()
	{
		Dictionary<int, int> counts = new Dictionary<int, int>();
		// PORT-CHECK: loop condition lost in the decompile (Count is evaluated each pass); read as i <= _placeBuildingList.Count (keys are 1..4)
		for (int i = 1; i <= _placeBuildingList.Count; i++)
		{
			counts.Add(i, 0);
		}
		foreach (KeyValuePair<int, Actor> bkv in _buildings)
		{
			int unitID = bkv.Value.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
			foreach (KeyValuePair<int, List<int>> pkv in _placeBuildingList)
			{
				if (pkv.Value.Contains((unitID % 1000) / 100))
				{
					int cur = counts[pkv.Key];
					counts[pkv.Key] = cur + 1;
				}
			}
		}
		int bestKey = 1;
		int bestVal = 99;
		foreach (KeyValuePair<int, int> ckv in counts)
		{
			if (ckv.Value < bestVal)
			{
				bestKey = ckv.Key;
				bestVal = ckv.Value;
			}
			else if (ckv.Value == bestVal)
			{
				if (ckv.Key < bestKey)
				{
					bestKey = ckv.Key;
					bestVal = ckv.Value;
				}
			}
		}
		int pick = _battle.random.Range(0, _placeBuildingList[bestKey].Count - 1);
		int cardNo = _placeBuildingList[bestKey][pick];
		return _currentBuildingCards[cardNo - 1];
	}

	// RVA 0xD60F88
	public void AIPrediction()
	{
		if (_battle.random.Range(0, 100) < 0x1f)
		{
			SkillBase skill = null;
			// PORT-CHECK: dictionary read at field offset 0x20 of SkillComponent = UnitAllSkills; vtable slot 6 of PridictionSkill = Excute(params object[]); args array = { playerID, null, 0 }
			if (_generalSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue(0xaae6e, out skill))
			{
				PridictionSkill ps = (PridictionSkill)skill;
				if (ps.RemindCount < 1)
				{
					return;
				}
				object[] args = new object[3];
				args[0] = _playeID;
				args[2] = 0;
				ps.Excute(args);
			}
		}
	}

	// RVA 0xD61218
	public void AIReplaceBuilding()
	{
		if (_IsDummy_k__BackingField)
		{
			return;
		}
		if (!_AIReplace)
		{
			return;
		}
		if (!_battle.useAIReplace)
		{
			return;
		}
		// original test: (~(_IsAI + 3u) & 3) != 0 -> return, i.e. returns when _IsAI is true
		if (_IsAI)
		{
			return;
		}
		if (999 < _productivity)
		{
			if (_BuildHeroNum_k__BackingField < _battle.HeroNum)
			{
				if (_currentBuildingCards.Count > 7)
				{
					int slot = _battle.random.Range(7, _currentBuildingCards.Count);
					int cardID = _currentBuildingCards[slot];
					if (cardID == 0)
					{
						cardID = _currentBuildingCards[7];
					}
					DataBaseConfig<BuildingDataConfig>.Instance.GetData(cardID);
					int place = GetplaceIndex(cardID);
					if (place < 0)
					{
						return;
					}
					if (!UpgradeBuilding(place, cardID))
					{
						return;
					}
				}
			}
			if (0xdab < _productivity)
			{
				if (_battle.HeroNum <= _BuildHeroNum_k__BackingField && _updatehero == 0)
				{
					// PORT-CHECK: UpgradeBuilding may touch _buildings while it is enumerated (Mono Dictionary version check differs from .NET 10 on overwrite)
					foreach (KeyValuePair<int, Actor> hkv in _buildings)
					{
						int heroUnitID = hkv.Value.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
						DataBuilding hdata = DataBaseConfig<BuildingDataConfig>.Instance.GetData(heroUnitID);
						if (hdata == null || hdata.IfHero != 1)
						{
							continue;
						}
						if (!UpgradeBuilding(hkv.Key, heroUnitID))
						{
							return;
						}
					}
				}
			}
		}
		foreach (KeyValuePair<int, Actor> bkv in _buildings)
		{
			int buildUnitID = bkv.Value.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
			if (799 < buildUnitID % 1000)
			{
				continue;
			}
			if (!UpgradeBuilding(bkv.Key, buildUnitID))
			{
				return;
			}
		}
		AIPrediction();
		int tries = 0;
		while (true)
		{
			int newID = GetAIReplaceBuildingID();
			DataBaseConfig<BuildingDataConfig>.Instance.GetData(newID);
			int newPlace = GetplaceIndex(newID);
			if (newPlace < 0)
			{
				return;
			}
			bool upgradedOk = UpgradeBuilding(newPlace, newID);
			if (3 < tries)
			{
				return;
			}
			tries = tries + 1;
			if (!upgradedOk)
			{
				return;
			}
		}
	}

	// RVA 0xD5F7C4
	public void RefreshIdleFlag()
	{
		if (!_AIReplace)
		{
			_idleFlag = true;
		}
	}

	// RVA 0xD6188C
	public void ResetIdleFlag()
	{
		_idleFlag = false;
	}

	// RVA 0xD61894
	public void RefreshIdleCount()
	{
		int count;
		if (!_idleFlag && !_IsDummy_k__BackingField)
		{
			count = _idleCount + 1;
			_idleCount = count;
			_allIdleCount = _allIdleCount + 1;
		}
		else
		{
			count = 0;
			_idleCount = 0;
		}
		if (_idleMaxCount < count)
		{
			_idleMaxCount = count;
		}
		if (AIPlaceIdleCount <= count && !_AIReplace)
		{
			if (_battle.CheckOpenAIReplace())
			{
				_AIReplace = true;
				_hasReplace = 1;
				_battle.NotifyAIReplace(_playeID, true);
			}
		}
		_idleFlag = false;
	}

	// RVA 0xD61968
	public int NotifyAIReplaceFlag()
	{
		return _idleCount == AIPlaceIdleCount ? 1 : 0;
	}

	// RVA 0xD6197C
	public int GetIdleCount()
	{
		return _idleMaxCount;
	}

	// RVA 0xD61984
	public int GetAllIdleCount()
	{
		return _allIdleCount;
	}

	// RVA 0xD6198C
	public bool CheckCanChangeRune()
	{
		return _powerLessCanChangeRune || _powerOverCanChangeRune;
	}

	// RVA 0xD619AC
	public virtual void RefreshAIBuilding(int round)
	{
		return;
	}

	// @@new Player: internal void IncTotalKillFromAttri()
	internal void IncTotalKillFromAttri()
	{
		_totalkill = _totalkill + 1;
	}
	// @@end

	// @@new Player: // backing fields of the auto-properties (the skeleton declares only the properties)
	// backing fields of the auto-properties (the skeleton declares only the properties)
	private int _FixUnitBanHero_k__BackingField;
	private int _FixUnitCurrPage_k__BackingField;
	private Dictionary<string, Dictionary<string, string>> _PlayerFixUnit_k__BackingField;
	private List<int> _BanedHeroID_k__BackingField;
	private Linghun _LinghunData_k__BackingField;
	private bool _GodIsDead_k__BackingField;
	private bool _IsDummy_k__BackingField;
	private int _BuildHeroNum_k__BackingField;
	private bool _CanUseRune_k__BackingField;
	// @@end

	// @@new Player: // b50: _userecycle is private; InverseStrategySkill increments it (inlined field access in the pseudo-C)
	// b50: _userecycle is private; InverseStrategySkill increments it (inlined field access in the pseudo-C)
	internal void InverseStrategyIncUseRecycle()
	{
		_userecycle = _userecycle + 1;
	}
	// @@end

	// @@new Player: // backing field of the auto-property FocusActor (the skeleton declares only the property)
	// backing field of the auto-property FocusActor (the skeleton declares only the property)
	private Actor _FocusActor_k__BackingField;
	// @@end
}
