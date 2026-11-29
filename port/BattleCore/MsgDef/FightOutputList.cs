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
			throw null;
		}
	}

	// RVA 0xD95D54
	public FightOutputList()
	{
		throw null;
	}

	// RVA 0xD95DCC
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		throw null;
	}
}
