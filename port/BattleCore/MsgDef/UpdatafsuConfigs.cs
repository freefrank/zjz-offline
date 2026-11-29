using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class UpdatafsuConfigs : IExtensible
{
	private int _flag;

	private IExtension extensionObject;

	public int flag
	{
		// RVA 0xD966C0
		get
		{
			return _flag;
		}
		// RVA 0xD966C8
		set
		{
			_flag = value;
		}
	}

	// RVA 0xD966B8
	public UpdatafsuConfigs()
	{

	}

	// RVA 0xD966D0
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new UpdatafsuConfigs: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
