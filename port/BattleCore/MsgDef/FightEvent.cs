using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class FightEvent : IExtensible
{
	private int _event_type;

	private int _id;

	private int _flag;

	private Vector3 _pos;

	private int _fight_id;

	private int _group;

	private int _client_id;

	private long _uid;

	private int _frameCount;

	private IExtension extensionObject;

	public int event_type
	{
		// RVA 0xD95C4C
		get
		{
			return _event_type;
		}
		// RVA 0xD92FAC
		set
		{
			_event_type = value;
		}
	}

	public int id
	{
		// RVA 0xD95C54
		get
		{
			return _id;
		}
		// RVA 0xD92FBC
		set
		{
			_id = value;
		}
	}

	public int flag
	{
		// RVA 0xD95C5C
		get
		{
			return _flag;
		}
		// RVA 0xD92FB4
		set
		{
			_flag = value;
		}
	}

	public Vector3 pos
	{
		// RVA 0xD95C64
		get
		{
			return _pos;
		}
		// RVA 0xD92FC4
		set
		{
			_pos = value;
		}
	}

	public int fight_id
	{
		// RVA 0xD95C6C
		get
		{
			return _fight_id;
		}
		// RVA 0xD95C74
		set
		{
			_fight_id = value;
		}
	}

	public int group
	{
		// RVA 0xD95C7C
		get
		{
			return _group;
		}
		// RVA 0xD95C84
		set
		{
			_group = value;
		}
	}

	public int client_id
	{
		// RVA 0xD95C8C
		get
		{
			return _client_id;
		}
		// RVA 0xD95C94
		set
		{
			_client_id = value;
		}
	}

	public long uid
	{
		// RVA 0xD95C9C
		get
		{
			return _uid;
		}
		// RVA 0xD95CA4
		set
		{
			_uid = value;
		}
	}

	public int frameCount
	{
		// RVA 0xD95CAC
		get
		{
			return _frameCount;
		}
		// RVA 0xD95CB4
		set
		{
			_frameCount = value;
		}
	}

	// RVA 0xD92FA4
	public FightEvent()
	{
		// empty constructor
	}

	// RVA 0xD95CBC
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new FightEvent: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
