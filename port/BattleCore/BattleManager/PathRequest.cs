
namespace BattleManager;

public struct PathRequest
{
	public Vector3 StartPoint
	{
		// RVA 0xAB6C3C
		get
		{
			return _StartPoint_k__BackingField;
		}
		// RVA 0xAB6C48
		set
		{
			_StartPoint_k__BackingField = value;
		}
	}

	public Vector3 DesPoint
	{
		// RVA 0xAB6C54
		get
		{
			return _DesPoint_k__BackingField;
		}
		// RVA 0xAB6C60
		set
		{
			_DesPoint_k__BackingField = value;
		}
	}

	public Point StartGrid
	{
		// RVA 0xAB6C6C
		get
		{
			return _StartGrid_k__BackingField;
		}
		// RVA 0xAB6C74
		set
		{
			_StartGrid_k__BackingField = value;
		}
	}

	public Point TargetGrid
	{
		// RVA 0xAB6C7C
		get
		{
			return _TargetGrid_k__BackingField;
		}
		// RVA 0xAB6C84
		set
		{
			_TargetGrid_k__BackingField = value;
		}
	}

	public float Radius
	{
		// RVA 0xAB6C8C
		get
		{
			return _Radius_k__BackingField;
		}
		// RVA 0xAB6C94
		set
		{
			_Radius_k__BackingField = value;
		}
	}

	public OnPathComplete PathComplete
	{
		// RVA 0xAB6C9C
		get
		{
			return _PathComplete_k__BackingField;
		}
		// RVA 0xAB6CA4
		set
		{
			_PathComplete_k__BackingField = value;
		}
	}

	public float DesSpace
	{
		// RVA 0xAB6CAC
		get
		{
			return _DesSpace_k__BackingField;
		}
		// RVA 0xAB6CB4
		set
		{
			_DesSpace_k__BackingField = value;
		}
	}

	public int ActorID
	{
		// RVA 0xAB6CBC
		get
		{
			return _ActorID_k__BackingField;
		}
		// RVA 0xAB6CC4
		set
		{
			_ActorID_k__BackingField = value;
		}
	}

	public Map BattleMap
	{
		// RVA 0xAB6CCC
		get
		{
			return _BattleMap_k__BackingField;
		}
		// RVA 0xAB6CD4
		set
		{
			_BattleMap_k__BackingField = value;
		}
	}

	// @@new PathRequest: // backing fields of the auto-properties (the skeleton declares only the properties)
	// backing fields of the auto-properties (the skeleton declares only the properties)
	private Vector3 _StartPoint_k__BackingField;
	private Vector3 _DesPoint_k__BackingField;
	private Point _StartGrid_k__BackingField;
	private Point _TargetGrid_k__BackingField;
	private float _Radius_k__BackingField;
	private OnPathComplete _PathComplete_k__BackingField;
	private float _DesSpace_k__BackingField;
	private int _ActorID_k__BackingField;
	private Map _BattleMap_k__BackingField;
	// @@end
}
