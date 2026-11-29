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
		throw null;
	}

	// RVA 0x238BE04
	public override void Init(Player target, Battle battle, List<Player> allies, int battleLine)
	{
		throw null;
	}

	// RVA 0x238C154
	private void UseAssist()
	{
		throw null;
	}

	// RVA 0x238C028
	private void GetAIStrategy()
	{
		throw null;
	}

	// RVA 0x238C404
	public override bool HasBuliding(int buildID)
	{
		throw null;
	}

	// RVA 0x238C40C
	public override bool CurHasBuilding(int buildID)
	{
		throw null;
	}

	// RVA 0x238C414
	public void ReadyBuild()
	{
		throw null;
	}

	// RVA 0x238C840
	private void AIStrategyStart()
	{
		throw null;
	}

	// RVA 0x238C424
	private void AIStrategyRandom()
	{
		throw null;
	}

	// RVA 0x238CE7C
	private bool placeBuilding(int id, int index)
	{
		throw null;
	}

	// RVA 0x238CFD8
	public override void InitBuilding(List<int> buildList)
	{
		throw null;
	}
}
