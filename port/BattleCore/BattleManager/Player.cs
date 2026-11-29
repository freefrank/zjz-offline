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
			throw null;
		}
		// RVA 0xD5AE58
		set
		{
			throw null;
		}
	}

	public bool FinishRuneChoose
	{
		// RVA 0xD5AE64
		get
		{
			throw null;
		}
		// RVA 0xD5AE6C
		set
		{
			throw null;
		}
	}

	public bool IsAI
	{
		// RVA 0xD5AE78
		get
		{
			throw null;
		}
		// RVA 0xD5AE80
		set
		{
			throw null;
		}
	}

	public int ID
	{
		// RVA 0xD5AE8C
		get
		{
			throw null;
		}
		// RVA 0xD5AE94
		set
		{
			throw null;
		}
	}

	public Player Target
	{
		// RVA 0xD5AE9C
		get
		{
			throw null;
		}
	}

	public IArea TeleportArea
	{
		// RVA 0xD4C774
		get
		{
			throw null;
		}
	}

	public IArea BaseArea
	{
		// RVA 0xD5AEA4
		get
		{
			throw null;
		}
	}

	public IArea HalfArea
	{
		// RVA 0xD5AEAC
		get
		{
			throw null;
		}
	}

	public IArea TroopsArea
	{
		// RVA 0xD5AEB4
		get
		{
			throw null;
		}
	}

	public GroupDef MyGroup
	{
		// RVA 0xD527BC
		get
		{
			throw null;
		}
	}

	public GroupDef EnemyGroup
	{
		// RVA 0xD4C76C
		get
		{
			throw null;
		}
	}

	public int CurChooseRunePage
	{
		// RVA 0xD5AEBC
		get
		{
			throw null;
		}
		// RVA 0xD5AEC4
		set
		{
			throw null;
		}
	}

	public int HasChangeRuneNum
	{
		// RVA 0xD5AECC
		get
		{
			throw null;
		}
		// RVA 0xD5AED4
		set
		{
			throw null;
		}
	}

	public int DefaltRunePage
	{
		// RVA 0xD5AEDC
		get
		{
			throw null;
		}
		// RVA 0xD5AEE4
		set
		{
			throw null;
		}
	}

	public int FixUnitBanHero
	{
		// RVA 0xD5AEEC
		get
		{
			throw null;
		}
		// RVA 0xD5AEF4
		set
		{
			throw null;
		}
	}

	public int FixUnitCurrPage
	{
		// RVA 0xD5AEFC
		get
		{
			throw null;
		}
		// RVA 0xD5AF04
		set
		{
			throw null;
		}
	}

	public Dictionary<string, Dictionary<string, string>> PlayerFixUnit
	{
		// RVA 0xD5AF0C
		get
		{
			throw null;
		}
		// RVA 0xD5AF14
		set
		{
			throw null;
		}
	}

	public List<int> BanedHeroID
	{
		// RVA 0xD5AF1C
		get
		{
			throw null;
		}
		// RVA 0xD5AF24
		set
		{
			throw null;
		}
	}

	public Linghun LinghunData
	{
		// RVA 0xD5AF2C
		get
		{
			throw null;
		}
		// RVA 0xD5AE48
		set
		{
			throw null;
		}
	}

	public Battle Battle
	{
		// RVA 0xD5AF34
		get
		{
			throw null;
		}
	}

	public Dictionary<int, int> StructureNum
	{
		// RVA 0xD5AF3C
		get
		{
			throw null;
		}
	}

	public bool GodIsDead
	{
		// RVA 0xD5AF44
		get
		{
			throw null;
		}
		// RVA 0xD5AF4C
		set
		{
			throw null;
		}
	}

	public int TmpHP
	{
		// RVA 0xD5AF58
		get
		{
			throw null;
		}
		// RVA 0xD5AF60
		set
		{
			throw null;
		}
	}

	public Actor GeneralSkillActor
	{
		// RVA 0xD5AF68
		get
		{
			throw null;
		}
		// RVA 0xD5AF70
		set
		{
			throw null;
		}
	}

	public int PlayerBattleLine
	{
		// RVA 0xD5AF78
		get
		{
			throw null;
		}
	}

	public Dictionary<int, Actor> Buildings
	{
		// RVA 0xD5AF80
		get
		{
			throw null;
		}
	}

	public Dictionary<int, Actor> ReinBuildings
	{
		// RVA 0xD5AF88
		get
		{
			throw null;
		}
	}

	public int GodID
	{
		// RVA 0xD5AF90
		get
		{
			throw null;
		}
		// RVA 0xD5AF98
		set
		{
			throw null;
		}
	}

	public bool IsDummy
	{
		// RVA 0xD5AFA0
		get
		{
			throw null;
		}
		// RVA 0xD5AFA8
		set
		{
			throw null;
		}
	}

	public Actor FocusActor
	{
		// RVA 0xD5AFB4
		get
		{
			throw null;
		}
		// RVA 0xD5AFBC
		set
		{
			throw null;
		}
	}

	public Dictionary<int, bool> MyMagic
	{
		// RVA 0xD5AFC4
		get
		{
			throw null;
		}
	}

	public Dictionary<int, int> MyAchieve
	{
		// RVA 0xD5AFCC
		get
		{
			throw null;
		}
	}

	public int BuildHeroNum
	{
		// RVA 0xD5AFD4
		get
		{
			throw null;
		}
		// RVA 0xD5AFDC
		set
		{
			throw null;
		}
	}

	public List<int> CurrentBuildingCards
	{
		// RVA 0xD5AFE4
		get
		{
			throw null;
		}
	}

	public string CurrentRtnString
	{
		// RVA 0xD5AFEC
		get
		{
			throw null;
		}
	}

	public int GoldLevel
	{
		// RVA 0xD5AFF4
		get
		{
			throw null;
		}
		// RVA 0xD5AFFC
		set
		{
			throw null;
		}
	}

	public int IsFirstBlood
	{
		// RVA 0xD5B004
		get
		{
			throw null;
		}
		// RVA 0xD5B00C
		set
		{
			throw null;
		}
	}

	public int BreakoutNum
	{
		// RVA 0xD5B014
		get
		{
			throw null;
		}
		// RVA 0xD5B01C
		set
		{
			throw null;
		}
	}

	public int AllBreakOut
	{
		// RVA 0xD5B024
		get
		{
			throw null;
		}
		// RVA 0xD5B02C
		set
		{
			throw null;
		}
	}

	public int BreakoutGetGold
	{
		// RVA 0xD5B034
		get
		{
			throw null;
		}
		// RVA 0xD5B03C
		set
		{
			throw null;
		}
	}

	public int KillGetGold
	{
		// RVA 0xD5B044
		get
		{
			throw null;
		}
		// RVA 0xD5B04C
		set
		{
			throw null;
		}
	}

	public int SkillUseGold
	{
		// RVA 0xD5B054
		get
		{
			throw null;
		}
		// RVA 0xD5B05C
		set
		{
			throw null;
		}
	}

	public Dictionary<int, int> PassiveSkillID
	{
		// RVA 0xD5B064
		get
		{
			throw null;
		}
		// RVA 0xD5B06C
		set
		{
			throw null;
		}
	}

	public Dictionary<int, List<int>> UseSkillList
	{
		// RVA 0xD5B074
		get
		{
			throw null;
		}
	}

	public Dictionary<int, List<int>> CreateBuildingList
	{
		// RVA 0xD5B07C
		get
		{
			throw null;
		}
	}

	public Dictionary<int, List<int>> UpgradeBuildingList
	{
		// RVA 0xD5B084
		get
		{
			throw null;
		}
	}

	public Dictionary<int, List<int>> SellBuildingList
	{
		// RVA 0xD5B08C
		get
		{
			throw null;
		}
	}

	public Dictionary<int, int> PlayerLastBuildCtrl
	{
		// RVA 0xD5B094
		get
		{
			throw null;
		}
	}

	public int BuyPrediction
	{
		// RVA 0xD5B09C
		get
		{
			throw null;
		}
		// RVA 0xD5B0A4
		set
		{
			throw null;
		}
	}

	public int DiamondNum
	{
		// RVA 0xD5B0AC
		get
		{
			throw null;
		}
		// RVA 0xD5B0B4
		set
		{
			throw null;
		}
	}

	public int WarCoinNum
	{
		// RVA 0xD5B0BC
		get
		{
			throw null;
		}
		// RVA 0xD5B0C4
		set
		{
			throw null;
		}
	}

	public int DoubleBreaken
	{
		// RVA 0xD5B0CC
		get
		{
			throw null;
		}
		// RVA 0xD5B0D4
		set
		{
			throw null;
		}
	}

	public int TitleLevel
	{
		// RVA 0xD5B0DC
		get
		{
			throw null;
		}
		// RVA 0xD5B0E4
		set
		{
			throw null;
		}
	}

	public int MyGold
	{
		// RVA 0xD5B0EC
		get
		{
			throw null;
		}
	}

	public int SurrendPlayerID
	{
		// RVA 0xD5B0F4
		get
		{
			throw null;
		}
		// RVA 0xD5B0FC
		set
		{
			throw null;
		}
	}

	public int SurrendCD
	{
		// RVA 0xD5B104
		get
		{
			throw null;
		}
		// RVA 0xD5B10C
		set
		{
			throw null;
		}
	}

	public int SkillProductivity
	{
		// RVA 0xD5B114
		get
		{
			throw null;
		}
		// RVA 0xD5B11C
		set
		{
			throw null;
		}
	}

	public int MyProductivity
	{
		// RVA 0xD5B124
		get
		{
			throw null;
		}
		// RVA 0xD5B12C
		set
		{
			throw null;
		}
	}

	public Dictionary<int, float> MyRuneDic
	{
		// RVA 0xD5B380
		get
		{
			throw null;
		}
	}

	public Dictionary<string, Dictionary<string, float>> PlayerRunePages
	{
		// RVA 0xD5B388
		get
		{
			throw null;
		}
		// RVA 0xD5B390
		set
		{
			throw null;
		}
	}

	public bool CanUseRune
	{
		// RVA 0xD5B398
		get
		{
			throw null;
		}
		// RVA 0xD5B3A0
		set
		{
			throw null;
		}
	}

	public Dictionary<int, float> NewMyRune
	{
		// RVA 0xD5B3AC
		get
		{
			throw null;
		}
	}

	public List<Player> Allies
	{
		// RVA 0xD5B3B4
		get
		{
			throw null;
		}
	}

	// RVA 0xD5A364
	public Player(GroupDef mygroup, GroupDef enemyGroup, int goldLevel = 3)
	{
		throw null;
	}

	// RVA 0xD5B3BC
	public virtual void Init(Player target, Battle battle, List<Player> allies, int battleline)
	{
		throw null;
	}

	// RVA 0xD5C270
	public void InitRuneData(List<int> runeList)
	{
		throw null;
	}

	// RVA 0xD5C518
	public void SetNewRunePage(Dictionary<string, float> runeList)
	{
		throw null;
	}

	// RVA 0xD5C6EC
	public void ChangeNewRunePage(Dictionary<string, float> runeList)
	{
		throw null;
	}

	// RVA 0xD5C908
	public void InitMagicData(List<int> MagicList)
	{
		throw null;
	}

	// RVA 0xD5C9EC
	public virtual void InitBuilding(List<int> buildList)
	{
		throw null;
	}

	// RVA 0xD5CFE8
	public void InitFixUnitData(string fixUnitList)
	{
		throw null;
	}

	// RVA 0xD5D4EC
	public virtual bool CurHasBuilding(int buildID)
	{
		throw null;
	}

	// RVA 0xD5D4F4
	public virtual bool HasBuliding(int buildID)
	{
		throw null;
	}

	// RVA 0xD5D4FC
	public void GeneralSkillRelease(int skillID, int playerID, Vector3 clickPos, int flag)
	{
		throw null;
	}

	// RVA 0xD5DCC8
	public void GeneralSkillAdd(int skillID, float x, float y)
	{
		throw null;
	}

	// RVA 0xD5DFF0
	public void UpgradeSkill(int skillID)
	{
		throw null;
	}

	// RVA 0xD5E18C
	public void KillReward(int baseReward, Actor source, Actor _actor, bool isTroops = false, bool is2v2Mid = false)
	{
		throw null;
	}

	// RVA 0xD5E574
	private void getCurrentCards()
	{
		throw null;
	}

	// RVA 0xD5CE04
	public string Prediction()
	{
		throw null;
	}

	// RVA 0xD5CB20
	public string FixUnitFirstPrediction(Dictionary<string, string> list)
	{
		throw null;
	}

	// RVA 0xD5F7DC
	public int GetPredictionCount()
	{
		throw null;
	}

	// RVA 0xD5F7EC
	public void AddTroopskill(int num)
	{
		throw null;
	}

	// RVA 0xD5F808
	public void AddEngulfKill(int num)
	{
		throw null;
	}

	// RVA 0xD5F818
	public void SetUpdataHeroFlag()
	{
		throw null;
	}

	// RVA 0xD5F824
	public void AddGoldBlood(int num)
	{
		throw null;
	}

	// RVA 0xD5F834
	public void AddHelpBuilding(int num)
	{
		throw null;
	}

	// RVA 0xD5F850
	public void AddTotalBreakNum(int num)
	{
		throw null;
	}

	// RVA 0xD5F860
	public int GetTotalBreakNum()
	{
		throw null;
	}

	// RVA 0xD5F868
	public int GetTotalUpdateNum()
	{
		throw null;
	}

	// RVA 0xD5F9D8
	public int GetTotalPlaceNum()
	{
		throw null;
	}

	// RVA 0xD5FB48
	public void AddRecycleNum(int num)
	{
		throw null;
	}

	// RVA 0xD5FB58
	public Dictionary<MsgFormat.eStatID, int> GetStatData()
	{
		throw null;
	}

	// RVA 0xD5FE94
	public void AddBuildHero(DataBuilding buildingConfig)
	{
		throw null;
	}

	// RVA 0xD5FF78
	public bool CanBuildHero(DataBuilding buildingConfig)
	{
		throw null;
	}

	// RVA 0xD5E80C
	private void GetRandomCards()
	{
		throw null;
	}

	// RVA 0xD60060
	private void initBulidDic()
	{
		throw null;
	}

	// RVA 0xD56358
	public void ChangeMyGold(int value, eGoldChange type)
	{
		throw null;
	}

	// RVA 0xD6027C
	public void StaticPlayerData(string eType, bool isAdd, int round, int param, float leftTime, bool is2v2)
	{
		throw null;
	}

	// RVA 0xD60280
	public int GetplaceIndex(int buildingID)
	{
		throw null;
	}

	// RVA 0xD606CC
	public bool UpgradeBuilding(int index, int buildingID)
	{
		throw null;
	}

	// RVA 0xD5BB64
	public void InitPlaceBuilding()
	{
		throw null;
	}

	// RVA 0xD60860
	public int GetAIReplaceBuildingID()
	{
		throw null;
	}

	// RVA 0xD60F88
	public void AIPrediction()
	{
		throw null;
	}

	// RVA 0xD61218
	public void AIReplaceBuilding()
	{
		throw null;
	}

	// RVA 0xD5F7C4
	public void RefreshIdleFlag()
	{
		throw null;
	}

	// RVA 0xD6188C
	public void ResetIdleFlag()
	{
		throw null;
	}

	// RVA 0xD61894
	public void RefreshIdleCount()
	{
		throw null;
	}

	// RVA 0xD61968
	public int NotifyAIReplaceFlag()
	{
		throw null;
	}

	// RVA 0xD6197C
	public int GetIdleCount()
	{
		throw null;
	}

	// RVA 0xD61984
	public int GetAllIdleCount()
	{
		throw null;
	}

	// RVA 0xD6198C
	public bool CheckCanChangeRune()
	{
		throw null;
	}

	// RVA 0xD619AC
	public virtual void RefreshAIBuilding(int round)
	{
		throw null;
	}
}
