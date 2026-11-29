using System.Collections.Generic;

namespace BattleManager;

public class GridNode
{
	private List<Actor> _holdingActors;

	private short _holdingCount;

	private short _gridStates;

	private const int blockBit = 1;

	public short Cost
	{
		// RVA 0x10F5E64
		get
		{
			return _Cost_k__BackingField;
		}
		// RVA 0x10F5E6C
		set
		{
			_Cost_k__BackingField = value;
		}
	}

	public short X
	{
		// RVA 0x10F5E74
		get
		{
			return _X_k__BackingField;
		}
		// RVA 0x10F5E7C
		set
		{
			_X_k__BackingField = value;
		}
	}

	public short Y
	{
		// RVA 0x10F5E84
		get
		{
			return _Y_k__BackingField;
		}
		// RVA 0x10F5E8C
		set
		{
			_Y_k__BackingField = value;
		}
	}

	public Vector3 Position
	{
		// RVA 0x10F5E94
		get
		{
			return _Position_k__BackingField;
		}
		// RVA 0x10F5EA0
		set
		{
			_Position_k__BackingField.X = value.X;
			_Position_k__BackingField.Y = value.Y;
			_Position_k__BackingField.Z = value.Z;
		}
	}

	public bool Walkable
	{
		// RVA 0x10F5EAC
		get
		{
			if ((((byte)_gridStates >> 1) & 1) == 0)
			{
				return HoldingCount < 1;
			}
			return false;
		}
	}

	public bool Blocked
	{
		// RVA 0x10F5ED8
		get
		{
			return (((byte)_gridStates >> 1) & 1) != 0;
		}
		// RVA 0x10F5F44
		set
		{
			unchecked
			{
				ushort uVar2 = (ushort)_gridStates;
				ushort uVar1 = (ushort)(uVar2 | 2);
				if (!value)
				{
					uVar1 = (ushort)(uVar2 & 0xfffd);
				}
				_gridStates = (short)uVar1;
			}
		}
	}

	public int HoldingCount
	{
		// RVA 0x10F5EE4
		get
		{
			return _holdingActors.Count;
		}
	}

	public List<Actor> HoldingActors
	{
		// RVA 0x10F5F64
		get
		{
			return _holdingActors;
		}
		// RVA 0x10F5F6C
		set
		{
			_holdingActors = value;
		}
	}

	// RVA 0x10F5F74
	public GridNode()
	{
		_holdingActors = new List<Actor>(1);
	}

	// @@new GridNode: private short _Cost_k__BackingField;
	private short _Cost_k__BackingField;
	private short _X_k__BackingField;
	private short _Y_k__BackingField;
	private Vector3 _Position_k__BackingField;
	// @@end
}
