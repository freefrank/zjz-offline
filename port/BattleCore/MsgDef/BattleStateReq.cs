using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class BattleStateReq : IExtensible
{
	private int _fight_id;

	private int _group;

	private long _uid;

	private IExtension extensionObject;

	public int fight_id
	{
		// RVA 0xD95B0C
		get
		{
			return _fight_id;
		}
		// RVA 0xD95B14
		set
		{
			_fight_id = value;
		}
	}

	public int group
	{
		// RVA 0xD95B1C
		get
		{
			return _group;
		}
		// RVA 0xD95B24
		set
		{
			_group = value;
		}
	}

	public long uid
	{
		// RVA 0xD95B2C
		get
		{
			return _uid;
		}
		// RVA 0xD95B34
		set
		{
			_uid = value;
		}
	}

	// RVA 0xD95B04
	public BattleStateReq()
	{
		// empty constructor
	}

	// RVA 0xD95B3C
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new BattleStateReq: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
