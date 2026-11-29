using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class FightInputList : IExtensible
{
	private readonly List<FightEvent> _eventList;

	private IExtension extensionObject;

	public List<FightEvent> eventList
	{
		// RVA 0xD95D3C
		get
		{
			return _eventList;
		}
	}

	// RVA 0xD95CCC
	public FightInputList()
	{
		_eventList = new List<FightEvent>();
	}

	// RVA 0xD95D44
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new FightInputList: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
