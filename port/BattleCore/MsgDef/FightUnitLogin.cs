using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class FightUnitLogin : IExtensible
{
	private int _server_id;

	private IExtension extensionObject;

	public int server_id
	{
		// RVA 0xD95FB0
		get
		{
			return _server_id;
		}
		// RVA 0xD95FB8
		set
		{
			_server_id = value;
		}
	}

	// RVA 0xD95FA8
	public FightUnitLogin()
	{

	}

	// RVA 0xD95FC0
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new FightUnitLogin: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
