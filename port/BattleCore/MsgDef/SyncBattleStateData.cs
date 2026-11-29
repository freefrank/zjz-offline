using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncBattleStateData : IExtensible
{
	private int _fight_id;

	private int _group;

	private byte[] _data;

	private long _uid;

	private int _client_id;

	private IExtension extensionObject;

	public int fight_id
	{
		// RVA 0xD96418
		get
		{
			throw null;
		}
		// RVA 0xD96420
		set
		{
			throw null;
		}
	}

	public int group
	{
		// RVA 0xD96428
		get
		{
			throw null;
		}
		// RVA 0xD96430
		set
		{
			throw null;
		}
	}

	public byte[] data
	{
		// RVA 0xD95258
		get
		{
			throw null;
		}
		// RVA 0xD96438
		set
		{
			throw null;
		}
	}

	public long uid
	{
		// RVA 0xD96440
		get
		{
			throw null;
		}
		// RVA 0xD96448
		set
		{
			throw null;
		}
	}

	public int client_id
	{
		// RVA 0xD96450
		get
		{
			throw null;
		}
		// RVA 0xD96458
		set
		{
			throw null;
		}
	}

	// RVA 0xD96410
	public SyncBattleStateData()
	{
		throw null;
	}

	// RVA 0xD96460
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		throw null;
	}
}
