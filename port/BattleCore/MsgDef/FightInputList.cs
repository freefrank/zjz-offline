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
			throw null;
		}
	}

	// RVA 0xD95CCC
	public FightInputList()
	{
		throw null;
	}

	// RVA 0xD95D44
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		throw null;
	}
}
