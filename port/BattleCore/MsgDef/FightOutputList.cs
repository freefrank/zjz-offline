using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class FightOutputList : IExtensible
{
	private readonly List<SyncFrameEventData> _eventList;

	private IExtension extensionObject;

	public List<SyncFrameEventData> eventList
	{
		// RVA 0xD95DC4
		get
		{
			return _eventList;
		}
	}

	// RVA 0xD95D54
	public FightOutputList()
	{
		_eventList = new List<SyncFrameEventData>();
	}

	// RVA 0xD95DCC
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new FightOutputList: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
