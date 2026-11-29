using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncFrameEventData : IExtensible
{
	private int _fight_id;

	private byte[] _data;

	private readonly List<int> _client_list;

	private IExtension extensionObject;

	public int fight_id
	{
		// RVA 0xD96688
		get
		{
			return _fight_id;
		}
		// RVA 0xD96690
		set
		{
			_fight_id = value;
		}
	}

	public byte[] data
	{
		// RVA 0xD94DC8
		get
		{
			return _data;
		}
		// RVA 0xD96698
		set
		{
			_data = value;
		}
	}

	public List<int> client_list
	{
		// RVA 0xD966A0
		get
		{
			return _client_list;
		}
	}

	// RVA 0xD96618
	public SyncFrameEventData()
	{
		_client_list = new List<int>();
	}

	// RVA 0xD966A8
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new SyncFrameEventData: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
