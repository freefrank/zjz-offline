
namespace BattleManager;

public class SyncProjectileState
{
	public Vector3 Position
	{
		// RVA 0x1138AF4
		get
		{
			return _Position_k__BackingField;
		}
		// RVA 0x1138B00
		set
		{
			_Position_k__BackingField.X = value.X;
			_Position_k__BackingField.Y = value.Y;
			_Position_k__BackingField.Z = value.Z;
		}
	}

	public Vector3 Heading
	{
		// RVA 0x1138B0C
		get
		{
			return _Heading_k__BackingField;
		}
		// RVA 0x1138B18
		set
		{
			_Heading_k__BackingField.X = value.X;
			_Heading_k__BackingField.Y = value.Y;
			_Heading_k__BackingField.Z = value.Z;
		}
	}

	public ProjectileType ProjectileType
	{
		// RVA 0x1138B24
		get
		{
			return _ProjectileType_k__BackingField;
		}
		// RVA 0x1138B2C
		set
		{
			_ProjectileType_k__BackingField = value;
		}
	}

	public ActorState State
	{
		// RVA 0x1138B34
		get
		{
			return _State_k__BackingField;
		}
		// RVA 0x1138B3C
		set
		{
			_State_k__BackingField = value;
		}
	}

	// RVA 0x1138B44
	public SyncProjectileState()
	{
		// empty constructor
	}

	// @@new SyncProjectileState: private Vector3 _Position_k__BackingField;
	private Vector3 _Position_k__BackingField;
	private Vector3 _Heading_k__BackingField;
	private ProjectileType _ProjectileType_k__BackingField;
	private ActorState _State_k__BackingField;
	// @@end
}
