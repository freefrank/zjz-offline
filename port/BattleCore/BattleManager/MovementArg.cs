
namespace BattleManager;

public struct MovementArg
{
	public Vector3 Dest
	{
		// RVA 0xAB6B84
		get
		{
			return _Dest_k__BackingField;
		}
		// RVA 0xAB6B90
		set
		{
			_Dest_k__BackingField = value;
		}
	}

	public float Dis
	{
		// RVA 0xAB6B9C
		get
		{
			return _Dis_k__BackingField;
		}
		// RVA 0xAB6BA4
		set
		{
			_Dis_k__BackingField = value;
		}
	}

	public float Speed
	{
		// RVA 0xAB6BAC
		get
		{
			return _Speed_k__BackingField;
		}
		// RVA 0xAB6BB4
		set
		{
			_Speed_k__BackingField = value;
		}
	}

	public float Height
	{
		// RVA 0xAB6BBC
		get
		{
			return _Height_k__BackingField;
		}
		// RVA 0xAB6BC4
		set
		{
			_Height_k__BackingField = value;
		}
	}

	public Vector3 InitPos
	{
		// RVA 0xAB6BCC
		get
		{
			return _InitPos_k__BackingField;
		}
		// RVA 0xAB6BD8
		set
		{
			_InitPos_k__BackingField = value;
		}
	}

	// RVA 0xAB6B64
	public MovementArg(Vector3 dir, float dis, float speed, float height, Vector3 initPos)
	{
		_Dest_k__BackingField = dir;
		_Dis_k__BackingField = dis;
		_Speed_k__BackingField = speed;
		_Height_k__BackingField = height;
		_InitPos_k__BackingField = initPos;
	}

	// @@new MovementArg: // unboxed layout: Dest +0x00, Dis +0x0C, Speed +0x10, Height +0x14, InitPos +0x18
	// unboxed layout: Dest +0x00, Dis +0x0C, Speed +0x10, Height +0x14, InitPos +0x18
	private Vector3 _Dest_k__BackingField;
	private float _Dis_k__BackingField;
	private float _Speed_k__BackingField;
	private float _Height_k__BackingField;
	private Vector3 _InitPos_k__BackingField;
	// @@end
}
