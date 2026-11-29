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
		throw null;
	}

	// RVA 0xD49CF4
	public override void Init(Player target, Battle battle, List<Player> allies, int battleLine)
	{
		throw null;
	}

	// RVA 0xD49D34
	public override void InitBuilding(List<int> buildList)
	{
		throw null;
	}

	// RVA 0xD49D40
	protected void GetClanAIStrategy(int round)
	{
		throw null;
	}

	// RVA 0xD49E24
	public override bool HasBuliding(int buildID)
	{
		throw null;
	}

	// RVA 0xD49E2C
	public override bool CurHasBuilding(int buildID)
	{
		throw null;
	}

	// RVA 0xD49E34
	private void placeBuilding(int id, int index)
	{
		throw null;
	}

	// RVA 0xD49F48
	public override void RefreshAIBuilding(int round)
	{
		throw null;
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
