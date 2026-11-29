using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class UserData : IExtensible
{
	private long _uid;

	private int _order;

	private int _king_id;

	private readonly List<int> _talent_list;

	private readonly List<int> _skill_list;

	private readonly List<int> _building_list;

	private int _is_ai_mode;

	private int _ai_strategy;

	private int _ai_gold_level;

	private int _diamond_num;

	private int _war_coin_num;

	private string _rune_list;

	private string _free_card_data;

	private IExtension extensionObject;

	public long uid
	{
		// RVA 0xD967C0
		get
		{
			return _uid;
		}
		// RVA 0xD967C8
		set
		{
			_uid = value;
		}
	}

	public int order
	{
		// RVA 0xD967D0
		get
		{
			return _order;
		}
		// RVA 0xD967D8
		set
		{
			_order = value;
		}
	}

	public int king_id
	{
		// RVA 0xD967E0
		get
		{
			return _king_id;
		}
		// RVA 0xD967E8
		set
		{
			_king_id = value;
		}
	}

	public List<int> talent_list
	{
		// RVA 0xD967F0
		get
		{
			return _talent_list;
		}
	}

	public List<int> skill_list
	{
		// RVA 0xD967F8
		get
		{
			return _skill_list;
		}
	}

	public List<int> building_list
	{
		// RVA 0xD96800
		get
		{
			return _building_list;
		}
	}

	public int is_ai_mode
	{
		// RVA 0xD96808
		get
		{
			return _is_ai_mode;
		}
		// RVA 0xD96810
		set
		{
			_is_ai_mode = value;
		}
	}

	public int ai_strategy
	{
		// RVA 0xD96818
		get
		{
			return _ai_strategy;
		}
		// RVA 0xD96820
		set
		{
			_ai_strategy = value;
		}
	}

	public int ai_gold_level
	{
		// RVA 0xD96828
		get
		{
			return _ai_gold_level;
		}
		// RVA 0xD96830
		set
		{
			_ai_gold_level = value;
		}
	}

	public int diamond_num
	{
		// RVA 0xD96838
		get
		{
			return _diamond_num;
		}
		// RVA 0xD96840
		set
		{
			_diamond_num = value;
		}
	}

	public int war_coin_num
	{
		// RVA 0xD96848
		get
		{
			return _war_coin_num;
		}
		// RVA 0xD96850
		set
		{
			_war_coin_num = value;
		}
	}

	public string rune_list
	{
		// RVA 0xD96858
		get
		{
			return _rune_list;
		}
		// RVA 0xD96860
		set
		{
			_rune_list = value;
		}
	}

	public string free_card_data
	{
		// RVA 0xD96868
		get
		{
			return _free_card_data;
		}
		// RVA 0xD96870
		set
		{
			_free_card_data = value;
		}
	}

	// RVA 0xD96708
	public UserData()
	{
		_talent_list = new List<int>();
		_skill_list = new List<int>();
		_building_list = new List<int>();
		_rune_list = "";
		_free_card_data = "";
	}

	// RVA 0xD96878
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new UserData: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
