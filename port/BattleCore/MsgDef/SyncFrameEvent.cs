using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncFrameEvent : IExtensible
{
	private readonly List<SyncEvent> _events;

	private IExtension extensionObject;

	public List<SyncEvent> events
	{
		// RVA 0xD96600
		get
		{
			throw null;
		}
	}

	// RVA 0xD96590
	public SyncFrameEvent()
	{
		throw null;
	}

	// RVA 0xD96608
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		throw null;
	}
}
