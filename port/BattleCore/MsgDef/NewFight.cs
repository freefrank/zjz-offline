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
			throw null;
		}
		// RVA 0xD96048
		set
		{
			throw null;
		}
	}

	public int fight_seed
	{
		// RVA 0xD96050
		get
		{
			throw null;
		}
		// RVA 0xD96058
		set
		{
			throw null;
		}
	}

	public List<UserData> user_list
	{
		// RVA 0xD96060
		get
		{
			throw null;
		}
	}

	public int fight_type
	{
		// RVA 0xD96068
		get
		{
			throw null;
		}
		// RVA 0xD96070
		set
		{
			throw null;
		}
	}

	public int play_mode
	{
		// RVA 0xD96078
		get
		{
			throw null;
		}
		// RVA 0xD96080
		set
		{
			throw null;
		}
	}

	// RVA 0xD95FD0
	public NewFight()
	{
		throw null;
	}

	// RVA 0xD96088
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		throw null;
	}
}
