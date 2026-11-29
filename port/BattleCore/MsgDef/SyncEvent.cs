using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncEvent : IExtensible
{
	private int _eventType;

	private int _id;

	private int _iArg1;

	private float _fArg2;

	private Vector3 _pos;

	private string _sArg3;

	private IExtension extensionObject;

	public int eventType
	{
		// RVA 0xD96520
		get
		{
			return _eventType;
		}
		// RVA 0xD96528
		set
		{
			_eventType = value;
		}
	}

	public int id
	{
		// RVA 0xD96530
		get
		{
			return _id;
		}
		// RVA 0xD96538
		set
		{
			_id = value;
		}
	}

	public int iArg1
	{
		// RVA 0xD96540
		get
		{
			return _iArg1;
		}
		// RVA 0xD96548
		set
		{
			_iArg1 = value;
		}
	}

	public float fArg2
	{
		// RVA 0xD96550
		get
		{
			return _fArg2;
		}
		// RVA 0xD96558
		set
		{
			_fArg2 = value;
		}
	}

	public Vector3 pos
	{
		// RVA 0xD96560
		get
		{
			return _pos;
		}
		// RVA 0xD96568
		set
		{
			_pos = value;
		}
	}

	public string sArg3
	{
		// RVA 0xD96570
		get
		{
			return _sArg3;
		}
		// RVA 0xD96578
		set
		{
			_sArg3 = value;
		}
	}

	// RVA 0xD964C8
	public SyncEvent()
	{
		_sArg3 = "";
	}

	// RVA 0xD96580
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		// network-only (ProtoBuf extension storage); the shim IExtension has no BufferExtension implementation
		// PORT-CHECK: original creates a BufferExtension when createIfMissing and the field is null; not representable with the shim, never used by the simulation
		return extensionObject;
	}
}
