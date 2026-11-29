using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class UploadLoadingProgress : IExtensible
{
	private int _loading_progress;

	private int _client_id;

	private IExtension extensionObject;

	public int loading_progress
	{
		// RVA 0xD966E0
		get
		{
			return _loading_progress;
		}
		// RVA 0xD92EA8
		set
		{
			_loading_progress = value;
		}
	}

	public int client_id
	{
		// RVA 0xD966E8
		get
		{
			return _client_id;
		}
		// RVA 0xD966F0
		set
		{
			_client_id = value;
		}
	}

	// RVA 0xD92EA0
	public UploadLoadingProgress()
	{

	}

	// RVA 0xD966F8
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new UploadLoadingProgress: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
