using System.Collections.Generic;

namespace BattleManager;

public class AIPlayer : Player
{
	private Dictionary<int, int> _placedBuilding;

	private List<int> _placedBuildingIndex;

	private int _placedCount;

	private bool _isUseAI;

	private int _aiIndex;

	private int[] _currentStrategy;

	private int[] _strategyArea;

	private int _strategyIndex;

	private int _buildingWaitForUpdate;

	private int _buildingIndex;

	private bool _isAllStrategyOver;

	private List<int> _currentUpdateList;

	protected List<int> _aiBuildingID;

	// RVA 0x238B408
	public AIPlayer(GroupDef mygroup, GroupDef enemyGroup, int AIGold, int AIIndex) : base(default(GroupDef), default(GroupDef), default(int))
	{
		// PORT-CHECK: the skeleton header passes base(default(GroupDef), default(GroupDef), default(int)); the original calls Player(mygroup, enemyGroup, AIGold) (after creating the lists below). The header must become `: base(mygroup, enemyGroup, AIGold)`.
		_placedBuilding = new Dictionary<int, int>();
		_placedBuildingIndex = new List<int>();
		_currentUpdateList = new List<int>();
		_aiBuildingID = new List<int>
		{
			611110, 611210, 611310, 611410, 611510, 611610, 611710, 611810,
			612110, 612210, 612310, 612410, 612510, 612610, 612710, 612810,
			613110, 613210, 613310, 613410, 613510, 613610, 613710, 613810,
			614110, 614210, 614310, 614410, 614510, 614610, 614710, 614810,
			615110, 615210, 615310, 615410, 615510, 615610, 615710, 615810,
			616110, 616210, 616310, 616410, 616510, 616610, 616710, 616810,
			617110, 617210, 617310, 617410, 617510, 617610, 617710,
		};
		_aiIndex = AIIndex;
	}

	// RVA 0x238BE04
	public override void Init(Player target, Battle battle, List<Player> allies, int battleLine)
	{
		base.Init(target, battle, allies, battleLine);
		IsAI = true;
		_currentBuildingCards = _totalBuildingID;
		GetAIStrategy();
		if (!battle.TestSolider)
		{
			if (_isUseAI)
			{
				Battle.TimerSystem.AddTimer(2f, 9999, new OnTime(ReadyBuild));
			}
		}
		else
		{
			_isUseAI = false;
		}
		if (Battle.Is2v2 && Battle.GameMode == eGameMode.Normal)
		{
			Battle.TimerSystem.AddTimer(10f, 9999, new OnTime(UseAssist));
		}
	}

	// RVA 0x238C154
	private void UseAssist()
	{
		int count = _placedBuildingIndex.Count;
		if (0 < count)
		{
			int pick = Battle.random.Range(0, count);
			int index = _placedBuildingIndex[pick];
			if (Buildings.ContainsKey(index))
			{
				int playerID = ID;
				Vector3 pos = Buildings[index].Transform.Position;
				SkillBase skill = null;
				SkillComponent comp = GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
				if (comp.UnitAllSkills.TryGetValue(0xaae71, out skill))
				{
					object[] args = new object[3];
					args[0] = playerID;
					args[1] = pos;
					args[2] = index;
					if (skill.CheckCondition(args))
					{
						MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
						ev.eventType = 0x25;
						ev.id = playerID;
						ev.iArg1 = 0xaae71;
						ev.fArg2 = skill.CurCDTime;
						ev.pos = new MsgDef.Vector3();
						ev.pos.vX = pos.X;
						ev.pos.vY = pos.Y;
						ev.pos.vZ = pos.Z;
						Battle.SyncSystem.PushBattleEvent(ev);
						int round = Battle.GetCurrentRound();
						if (!UseSkillList.ContainsKey(round))
						{
							UseSkillList.Add(round, new List<int>());
						}
						UseSkillList[round].Add(0xaae71);
					}
				}
				else
				{
					DYLog.Warn("没有找到武将技能：" + (object)0xaae71);
				}
			}
		}
	}

	// RVA 0x238C028
	private void GetAIStrategy()
	{
		// PORT-CHECK: original reads BattleDataConfig.GetData(BattleField.Instance.BattleDataID) (BattleField is a client class, not ported); Battle.BattleFieldDataID (NEW below) exposes the stand-in field _battleFieldBattleDataID declared by the b01 snippet
		DataBattle battleData = DataBaseConfig<BattleDataConfig>.Instance.GetData(Battle.BattleFieldDataID);
		if (battleData.AIStrategy != 0)
		{
			_isUseAI = true;
		}
		DataAIstrategy strategy = DataBaseConfig<AIstrategyConfig>.Instance.GetData(_aiIndex);
		_currentStrategy = strategy.UnitN;
		_strategyArea = strategy.Area;
	}

	// RVA 0x238C404
	public override bool HasBuliding(int buildID)
	{
		return true;
	}

	// RVA 0x238C40C
	public override bool CurHasBuilding(int buildID)
	{
		return true;
	}

	// RVA 0x238C414
	public void ReadyBuild()
	{
		// the first branch of the original is the same code as AIStrategyRandom (0x238C424): checked line by line against the pseudo-C
		if (_isAllStrategyOver)
		{
			AIStrategyRandom();
			return;
		}
		if (_buildingWaitForUpdate == 0)
		{
			if (_currentStrategy.Length <= _strategyIndex)
			{
				_isAllStrategyOver = true;
				return;
			}
			List<int> placeList = new List<int>();
			int area = _strategyArea[_strategyIndex];
			if (!PlaceIndexDef.TryGetValue(area, out placeList))
			{
				return;
			}
			int pick = Battle.random.Range(0, placeList.Count);
			int placeIndex = placeList[pick];
			int buildingID = _currentStrategy[_strategyIndex] * 10 + 600000;
			_currentUpdateList.Clear();
			_currentUpdateList.Add(buildingID);
			int depth = 0;
			while (true)
			{
				DataBuilding cfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildingID);
				if (4 < depth || cfg.FrontBuliding == 0)
				{
					break;
				}
				cfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildingID);
				buildingID = cfg.FrontBuliding;
				_currentUpdateList.Add(buildingID);
				depth = depth + 1;
			}
			if (!placeBuilding(buildingID, placeIndex))
			{
				return;
			}
			int wait;
			if (_currentUpdateList.Count < 2)
			{
				wait = 0;
			}
			else
			{
				wait = _currentUpdateList[_currentUpdateList.Count - 1];
			}
			_buildingWaitForUpdate = wait;
			_currentUpdateList.RemoveAt(_currentUpdateList.Count - 1);
			_buildingIndex = placeIndex;
			_strategyIndex = _strategyIndex + 1;
			// the shared tail of the original: RemoveAt(placeList, pick) removes the used slot from the list stored in PlaceIndexDef (the out parameter aliases the dictionary's list)
			placeList.RemoveAt(pick);
		}
		else
		{
			int bIdx = _buildingIndex;
			int waitID = _buildingWaitForUpdate;
			DataBuilding waitCfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(waitID);
			List<int> upd = _currentUpdateList;
			int last = upd[upd.Count - 1];
			uint upgradeIndex = 0;
			for (uint i = 0; (int)i < waitCfg.Upgrade.Length; i++)
			{
				if (waitCfg.Upgrade[i] == last)
				{
					upgradeIndex = i;
				}
			}
			DataBuilding lastCfg = DataBaseConfig<BuildingDataConfig>.Instance.GetData(last);
			if (lastCfg == null)
			{
				_buildingWaitForUpdate = 0;
				return;
			}
			int cost = lastCfg.GoldCost;
			if (MyGold < cost)
			{
				return;
			}
			Battle.UpgradeStructure(bIdx, (int)upgradeIndex, ID);
			int count = _currentUpdateList.Count;
			List<int> upd2 = _currentUpdateList;
			_buildingWaitForUpdate = 1 < count ? last : 0;
			upd2.RemoveAt(upd2.Count - 1);
		}
	}

	// RVA 0x238C840
	private void AIStrategyStart()
	{
		// the clean pseudo-C dropped the loop-exit tests (4 < depth || FrontBuliding == 0, Upgrade.Length <= u); taken from data/re/decomp
		List<int> area = null;
		if (_buildingWaitForUpdate == 0)
		{
			if (_currentStrategy.Length <= _strategyIndex)
			{
				_isAllStrategyOver = true;
				return;
			}
			area = new List<int>();
			if (!PlaceIndexDef.TryGetValue(_strategyArea[_strategyIndex], out area))
			{
				return;
			}
			int areaPick = Battle.random.Range(0, area.Count);
			int placeIndex = area[areaPick];
			int buildID = _currentStrategy[_strategyIndex] * 10 + 600000;
			_currentUpdateList.Clear();
			_currentUpdateList.Add(buildID);
			int depth = 0;
			while (true)
			{
				DataBuilding cur = DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildID);
				if (4 < depth || cur.FrontBuliding == 0)
				{
					break;
				}
				cur = DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildID);
				buildID = cur.FrontBuliding;
				_currentUpdateList.Add(buildID);
				depth = depth + 1;
			}
			if (!placeBuilding(buildID, placeIndex))
			{
				return;
			}
			int wait;
			if (_currentUpdateList.Count < 2)
			{
				wait = 0;
			}
			else
			{
				wait = _currentUpdateList[_currentUpdateList.Count - 1];
			}
			_buildingWaitForUpdate = wait;
			_currentUpdateList.RemoveAt(_currentUpdateList.Count - 1);
			_buildingIndex = placeIndex;
			_strategyIndex = _strategyIndex + 1;
			// shared tail of the decompiled code: RemoveAt(list, iVar4) with iVar4 = the random pick, list = the placement-area list
			area.RemoveAt(areaPick);
		}
		else
		{
			int placeIndex = _buildingIndex;
			DataBuilding waitData = DataBaseConfig<BuildingDataConfig>.Instance.GetData(_buildingWaitForUpdate);
			int lastID = _currentUpdateList[_currentUpdateList.Count - 1];
			int u = 0;
			int upgradeIndex = 0;
			while (u < waitData.Upgrade.Length)
			{
				int found = u;
				if (waitData.Upgrade[u] != lastID)
				{
					found = upgradeIndex;
				}
				u = u + 1;
				upgradeIndex = found;
			}
			DataBuilding lastData = DataBaseConfig<BuildingDataConfig>.Instance.GetData(lastID);
			if (lastData == null)
			{
				_buildingWaitForUpdate = 0;
				return;
			}
			if (MyGold < lastData.GoldCost)
			{
				return;
			}
			Battle.UpgradeStructure(placeIndex, upgradeIndex, ID);
			int remain = _currentUpdateList.Count;
			_buildingWaitForUpdate = 1 < remain ? lastID : 0;
			_currentUpdateList.RemoveAt(_currentUpdateList.Count - 1);
		}
	}

	// RVA 0x238C424
	private void AIStrategyRandom()
	{
		// the Ghidra text lost the loop-exit test of the first loop; `i < Count` is read from the same loop in ReadyBuild (0x238C414)
		int total = _totalBuildingID.Count;
		float placed = (float)_placedCount;
		float roll = Battle.random.Range(0f, 1f);
		if (1f - placed / (placed + 1f) <= roll)
		{
			for (int i = 0; i < _placedBuildingIndex.Count; i++)
			{
				int index = _placedBuildingIndex[i];
				Actor building;
				if (Buildings.TryGetValue(index, out building))
				{
					int unitID = building.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
					DataBuilding data = DataBaseConfig<BuildingDataConfig>.Instance.GetData(unitID);
					if (data.Upgrade != null)
					{
						int upgradeIndex = Battle.random.Range(0, data.Upgrade.Length);
						int upgradeID = data.Upgrade[upgradeIndex];
						if (upgradeID != 0)
						{
							DataBuilding upgradeData = DataBaseConfig<BuildingDataConfig>.Instance.GetData(upgradeID);
							if (upgradeData != null && upgradeData.GoldCost <= MyGold)
							{
								Battle.UpgradeStructure(index, upgradeIndex, ID);
								return;
							}
						}
					}
				}
			}
			return;
		}
		int tries = -1;
		while (true)
		{
			int placeIndex = Battle.random.Range(0, 0x1a);
			if (!_placedBuilding.ContainsKey(placeIndex))
			{
				int buildID = _totalBuildingID[Battle.random.Range(0, total)];
				if (placeBuilding(buildID, placeIndex))
				{
					return;
				}
			}
			tries = tries + 1;
			if (8 < tries)
			{
				return;
			}
		}
	}

	// RVA 0x238CE7C
	private bool placeBuilding(int id, int index)
	{
		DataBuilding data = DataBaseConfig<BuildingDataConfig>.Instance.GetData(id);
		if (MyGold < data.GoldCost)
		{
			return false;
		}
		Actor actor = Battle.AddStructureWithID(index, ID, id);
		if (actor == null)
		{
			return false;
		}
		_placedBuilding[index] = id;
		_placedBuildingIndex.Add(index);
		_placedCount = _placedCount + 1;
		return true;
	}

	// RVA 0x238CFD8
	public override void InitBuilding(List<int> buildList)
	{
		_totalBuildingID = _aiBuildingID;
	}
}
