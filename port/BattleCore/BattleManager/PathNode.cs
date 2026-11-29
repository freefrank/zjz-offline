using Priority_Queue;

namespace BattleManager;

public class PathNode : FastPriorityQueueNode
{
	public PathNode parent;

	private uint g;

	private uint h;

	public uint G
	{
		// RVA 0xD58DBC
		get
		{
			return g;
		}
		// RVA 0xD58AB8
		set
		{
			g = value;
		}
	}

	public uint H
	{
		// RVA 0xD58E34
		get
		{
			return h;
		}
		// RVA 0xD585C0
		set
		{
			h = value;
		}
	}

	public uint F
	{
		// RVA 0xD58E3C
		get
		{
			return h + g;
		}
	}

	public int X
	{
		// RVA 0xD588E8
		get
		{
			return _X_k__BackingField;
		}
		// RVA 0xD580A0
		set
		{
			_X_k__BackingField = value;
		}
	}

	public int Y
	{
		// RVA 0xD588F0
		get
		{
			return _Y_k__BackingField;
		}
		// RVA 0xD580A8
		set
		{
			_Y_k__BackingField = value;
		}
	}

	public bool Opened
	{
		// RVA 0xD58C24
		get
		{
			return _Opened_k__BackingField;
		}
		// RVA 0xD58AAC
		set
		{
			_Opened_k__BackingField = value;
		}
	}

	public bool Closed
	{
		// RVA 0xD58C1C
		get
		{
			return _Closed_k__BackingField;
		}
		// RVA 0xD5853C
		set
		{
			_Closed_k__BackingField = value;
		}
	}

	public Vector3 Position
	{
		// RVA 0xD59C58
		get
		{
			return _Position_k__BackingField;
		}
		// RVA 0xD584A4
		set
		{
			_Position_k__BackingField.X = value.X;
			_Position_k__BackingField.Y = value.Y;
			_Position_k__BackingField.Z = value.Z;
		}
	}

	public bool IsOnGrid
	{
		// RVA 0xD593C4
		get
		{
			return _IsOnGrid_k__BackingField;
		}
		// RVA 0xD580B0
		set
		{
			_IsOnGrid_k__BackingField = value;
		}
	}

	// RVA 0xD58098
	public PathNode()
	{
		// empty constructor
	}

	// @@new PathNode: private int _X_k__BackingField;
	private int _X_k__BackingField;
	private int _Y_k__BackingField;
	private bool _Opened_k__BackingField;
	private bool _Closed_k__BackingField;
	private Vector3 _Position_k__BackingField;
	private bool _IsOnGrid_k__BackingField;
	// @@end
}
