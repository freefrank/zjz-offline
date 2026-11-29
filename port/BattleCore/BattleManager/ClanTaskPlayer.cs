using System.Collections.Generic;

namespace BattleManager;

public class ClanTaskPlayer : Player
{
	protected Dictionary<int, int> _placedBuilding;

	protected List<int> _placedBuildingIndex;

	protected int _aiIndex;

	protected int[] _AIunit;

	protected int[] _AIunit_Position;

	protected int[] _heroUnit;

	protected int[] _heroUnit_Position;

	protected List<int> _aiBuildingID;

	// RVA 0xD48384
	public ClanTaskPlayer(GroupDef mygroup, GroupDef enemyGroup, int AIIndex) : base(default(GroupDef), default(GroupDef), default(int))
	{
		_placedBuilding = new Dictionary<int, int>();
		_placedBuildingIndex = new List<int>();
		_aiBuildingID = new List<int>();
		_aiBuildingID.Add(611110);
		_aiBuildingID.Add(611210);
		_aiBuildingID.Add(611310);
		_aiBuildingID.Add(611410);
		_aiBuildingID.Add(611510);
		_aiBuildingID.Add(611610);
		_aiBuildingID.Add(611710);
		_aiBuildingID.Add(611810);
		_aiBuildingID.Add(612110);
		_aiBuildingID.Add(612210);
		_aiBuildingID.Add(612310);
		_aiBuildingID.Add(612410);
		_aiBuildingID.Add(612510);
		_aiBuildingID.Add(612610);
		_aiBuildingID.Add(612710);
		_aiBuildingID.Add(612810);
		_aiBuildingID.Add(613110);
		_aiBuildingID.Add(613210);
		_aiBuildingID.Add(613310);
		_aiBuildingID.Add(613410);
		_aiBuildingID.Add(613510);
		_aiBuildingID.Add(613610);
		_aiBuildingID.Add(613710);
		_aiBuildingID.Add(613810);
		_aiBuildingID.Add(614110);
		_aiBuildingID.Add(614210);
		_aiBuildingID.Add(614310);
		_aiBuildingID.Add(614410);
		_aiBuildingID.Add(614510);
		_aiBuildingID.Add(614610);
		_aiBuildingID.Add(614710);
		_aiBuildingID.Add(614810);
		_aiBuildingID.Add(615110);
		_aiBuildingID.Add(615210);
		_aiBuildingID.Add(615310);
		_aiBuildingID.Add(615410);
		_aiBuildingID.Add(615510);
		_aiBuildingID.Add(615610);
		_aiBuildingID.Add(615710);
		_aiBuildingID.Add(615810);
		_aiBuildingID.Add(616110);
		_aiBuildingID.Add(616210);
		_aiBuildingID.Add(616310);
		_aiBuildingID.Add(616410);
		_aiBuildingID.Add(616510);
		_aiBuildingID.Add(616610);
		_aiBuildingID.Add(616710);
		_aiBuildingID.Add(616810);
		_aiBuildingID.Add(617110);
		_aiBuildingID.Add(617210);
		_aiBuildingID.Add(617310);
		_aiBuildingID.Add(617410);
		_aiBuildingID.Add(617510);
		_aiBuildingID.Add(617610);
		_aiBuildingID.Add(617710);
		_aiBuildingID.Add(617810);
		// PORT-CHECK: the skeleton constructor calls base(default, default, default); the original calls Player(mygroup, enemyGroup, 3), which stores _myGroup, _enemyGroup (private, no setter) and _goldLevel. The skeleton must become `: base(mygroup, enemyGroup, 3)`; _goldLevel is patched here as a stop-gap.
		_goldLevel = 3;
		_aiIndex = AIIndex;
	}

	// RVA 0xD49CF4
	public override void Init(Player target, Battle battle, List<Player> allies, int battleLine)
	{
		base.Init(target, battle, allies, battleLine);
		IsAI = true;
		_currentBuildingCards = _totalBuildingID;
	}

	// RVA 0xD49D34
	public override void InitBuilding(List<int> buildList)
	{
		_totalBuildingID = _aiBuildingID;
	}

	// RVA 0xD49D40
	protected void GetClanAIStrategy(int round)
	{
		// PORT-CHECK: GetConfigByRound may return null; the original then faults on the field reads (null dereference), same as here
		DataClanAI cfg = ClanAIConfig.Instance.GetConfigByRound(1, round);
		_AIunit = cfg.Unit;
		_AIunit_Position = cfg.Unit_Position;
		_heroUnit = cfg.Hero;
		_heroUnit_Position = cfg.Hero_Position;
	}

	// RVA 0xD49E24
	public override bool HasBuliding(int buildID)
	{
		return true;
	}

	// RVA 0xD49E2C
	public override bool CurHasBuilding(int buildID)
	{
		return true;
	}

	// RVA 0xD49E34
	private void placeBuilding(int id, int index)
	{
		// the result of GetData was dropped (call kept: it can throw for an unknown id)
		BuildingDataConfig.Instance.GetData(id);
		Battle.AddStructureWithID(index, ID, id);
		_placedBuilding[index] = id;
		_placedBuildingIndex.Add(index);
	}

	// RVA 0xD49F48
	public override void RefreshAIBuilding(int round)
	{
		Battle.SellAllBuilding(ID);
		GetClanAIStrategy(round);
		// PORT-CHECK: loop exit test was lost in the decompile (while(true)); assumed index < _AIunit.Length
		for (int i = 0; i < _AIunit.Length; i++)
		{
			placeBuilding(_AIunit[i] * 10 + 600000, _AIunit_Position[i]);
		}
		if (_heroUnit.Length == 0)
		{
			return;
		}
		int pick = Battle.random.Range(0, _heroUnit.Length);
		// PORT-CHECK: the decompile reads the hero position from _AIunit_Position (not _heroUnit_Position); kept literally. placeBuilding is inlined in the pseudo-C with the same statements; written as the call.
		placeBuilding(_heroUnit[pick] * 10 + 600000, _AIunit_Position[pick]);
	}

	// RVA 0xD49D30
	protected void InitBuffData()
	{
		throw null;
	}

	// RVA 0xD4A170
	protected void ChangeBuff()
	{
		throw null;
	}
}
