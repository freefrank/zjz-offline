using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class CloseFightUnit : IExtensible
{
	private int _flag;

	private IExtension extensionObject;

	public int flag
	{
		// RVA 0xD95B54
		get
		{
			return _flag;
		}
		// RVA 0xD95B5C
		set
		{
			_flag = value;
		}
	}

	// RVA 0xD95B4C
	public CloseFightUnit()
	{

	}

	// RVA 0xD95B64
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new CloseFightUnit: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
