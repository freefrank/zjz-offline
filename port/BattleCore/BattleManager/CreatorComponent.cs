
namespace BattleManager;

public class CreatorComponent : ActorComponent
{
	private Map _map;

	private int _buildUnitID;

	private bool _created;

	private int _price;

	private bool _isAssisted;

	private bool _isRein;

	private bool _generated;

	public int BuildUnitID
	{
		// RVA 0x10ED398
		get
		{
			return _buildUnitID;
		}
		// RVA 0x10ED3A0
		set
		{
			_buildUnitID = value;
		}
	}

	public int Price
	{
		// RVA 0x10ED3A8
		get
		{
			return _price;
		}
		// RVA 0x10ED3B0
		set
		{
			_price = value;
		}
	}

	public bool Created
	{
		// RVA 0x10ED3B8
		get
		{
			return _created;
		}
		// RVA 0x10ED3C0
		set
		{
			_created = value;
		}
	}

	public bool Generated
	{
		// RVA 0x10ED3CC
		get
		{
			return _generated;
		}
		// RVA 0x10ED3D4
		set
		{
			_generated = value;
		}
	}

	public bool IsAssisted
	{
		// RVA 0x10ED3E0
		get
		{
			return _isAssisted;
		}
		// RVA 0x10ED3E8
		set
		{
			_isAssisted = value;
		}
	}

	public bool IsRein
	{
		// RVA 0x10ED3F4
		get
		{
			return _isRein;
		}
		// RVA 0x10ED3FC
		set
		{
			_isRein = value;
		}
	}

	// RVA 0x10ED408
	public override void Init()
	{
		Battle battle = _actor.Battle;
		battle.BattleRoundEvent += new BattleRoundEventHandler(createCreature);
		_actor.ActorChangeBattleLineEvent += new ActorChangeBattleLineEventHandler(changeBattleMap);
		changeBattleMap();
		_map = _actor.GetBattleMap();
		_transform = _actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
	}

	// RVA 0x10ED574
	public override void Deposed()
	{
		Battle battle = _actor.Battle;
		battle.BattleRoundEvent -= new BattleRoundEventHandler(createCreature);
	}

	// RVA 0x10ED630
	public int GetRefundPrice()
	{
		if (_isRein)
		{
			return _price / 5;
		}
		int refund = _price;
		if (_created)
		{
			// (x + (x < 0 ? 1 : 0)) >> 1 is x / 2 truncating toward zero
			refund = refund / 2;
		}
		return refund;
	}

	// RVA 0x10ED674
	private void createCreature(int round)
	{
		if (!_generated && _buildUnitID != 0)
		{
			_actor.Battle.AddBuildingToDict(_actor.Player.ID, _buildUnitID);
		}
		int createType = _isAssisted ? 2 : (_isRein ? 1 : 0);
		Vector3 actorPos = _actor.Transform.Position;
		Point grid = _map.GetGridByPosition(actorPos);
		Vector3 gridPos = _map.GetGridPosition(grid.X, grid.Y);
		Actor created = _actor.Battle.AddActor(ActorType.Creature, gridPos, _actor.Player, _actor.DataID, _actor.MyBattleLine, (CreateActorType)createType);
		if (_isAssisted)
		{
			// Vector3.Zero is fetched first by the original but its value is dead (the decompiler shows stale Y/Z of it after the interface call)
			GroupDef myGroup = _actor.Player.MyGroup;
			IArea teleportArea = _actor.Player.TeleportArea;
			GroupDef edgeGroup = (myGroup == GroupDef.Left) ? GroupDef.Right : GroupDef.Left;
			// PORT-CHECK: the decompile shows only X coming back from IArea.GetEdge (HFA return; Y/Z appear as stale parts of Vector3.Zero); read as the full Vector3 result, like Battle.AddMagicActor does
			Vector3 edge = teleportArea.GetEdge(edgeGroup);
			Point edgeGrid = _map.GetGridByPosition(edge);
			int playerLine = _actor.Player.PlayerBattleLine;
			int createdID = created.ActorID;
			// (playerLine + 1) - (t & ~1) with t = playerLine + 1 (t + 1 when negative) is (playerLine + 1) % 2
			int newLine = (playerLine + 1) % 2;
			Vector3 createdPos = created.Transform.Position;
			created.OnActorCreateEffectEvent(createdID, 0x645f1, createdPos, 0f);
			created.Battle.ActorChangeBattleLine(created, newLine);
			created.ChangeBattleLine(newLine, edgeGrid);
			int createdID2 = created.ActorID;
			Vector3 createdPos2 = created.Transform.Position;
			created.OnActorCreateEffectEvent(createdID2, 0x645f1, createdPos2, 0f);
			_isAssisted = false;
		}
		_generated = true;
		_created = true;
	}

	// RVA 0x10ED538
	private void changeBattleMap()
	{
		_map = _actor.GetBattleMap();
	}

	// RVA 0x10EDDDC
	public CreatorComponent()
	{
		// empty constructor
	}
}
