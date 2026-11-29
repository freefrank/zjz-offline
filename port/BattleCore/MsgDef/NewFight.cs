using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class NewFight : IExtensible
{
	private int _fight_id;

	private int _fight_seed;

	private readonly List<UserData> _user_list;

	private int _fight_type;

	private int _play_mode;

	private IExtension extensionObject;

	public int fight_id
	{
		// RVA 0xD96040
		get
		{
			return _fight_id;
		}
		// RVA 0xD96048
		set
		{
			_fight_id = value;
		}
	}

	public int fight_seed
	{
		// RVA 0xD96050
		get
		{
			return _fight_seed;
		}
		// RVA 0xD96058
		set
		{
			_fight_seed = value;
		}
	}

	public List<UserData> user_list
	{
		// RVA 0xD96060
		get
		{
			return _user_list;
		}
	}

	public int fight_type
	{
		// RVA 0xD96068
		get
		{
			return _fight_type;
		}
		// RVA 0xD96070
		set
		{
			_fight_type = value;
		}
	}

	public int play_mode
	{
		// RVA 0xD96078
		get
		{
			return _play_mode;
		}
		// RVA 0xD96080
		set
		{
			_play_mode = value;
		}
	}

	// RVA 0xD95FD0
	public NewFight()
	{
		_user_list = new List<UserData>();
	}

	// RVA 0xD96088
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new NewFight: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
