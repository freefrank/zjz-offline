using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncBattleStateData : IExtensible
{
	private int _fight_id;

	private int _group;

	private byte[] _data;

	private long _uid;

	private int _client_id;

	private IExtension extensionObject;

	public int fight_id
	{
		// RVA 0xD96418
		get
		{
			return _fight_id;
		}
		// RVA 0xD96420
		set
		{
			_fight_id = value;
		}
	}

	public int group
	{
		// RVA 0xD96428
		get
		{
			return _group;
		}
		// RVA 0xD96430
		set
		{
			_group = value;
		}
	}

	public byte[] data
	{
		// RVA 0xD95258
		get
		{
			return _data;
		}
		// RVA 0xD96438
		set
		{
			_data = value;
		}
	}

	public long uid
	{
		// RVA 0xD96440
		get
		{
			return _uid;
		}
		// RVA 0xD96448
		set
		{
			_uid = value;
		}
	}

	public int client_id
	{
		// RVA 0xD96450
		get
		{
			return _client_id;
		}
		// RVA 0xD96458
		set
		{
			_client_id = value;
		}
	}

	// RVA 0xD96410
	public SyncBattleStateData()
	{
		// empty constructor
	}

	// RVA 0xD96460
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new SyncBattleStateData: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
