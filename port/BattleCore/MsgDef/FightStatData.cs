using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class FightStatData : IExtensible
{
	private int _order;

	private int _hero_id;

	private bool _is_win;

	private int _result_type;

	private int _productivity;

	private readonly List<int> _building_list;

	private int _breakoutGetGold;

	private int _killGetGold;

	private int _skillUseGold;

	private int _IsFirstBlood;

	private string _achievement;

	private string _UseSkillList;

	private string _CreateBuildingList;

	private string _UpgradeBuildingList;

	private string _SellBuildingList;

	private int _IdleCount;

	private int _AllIdleCount;

	private int _buyPrediction;

	private string _StatData;

	private string _LastBuildData;

	private int _hero_id2;

	private IExtension extensionObject;

	public int order
	{
		// RVA 0xD95E4C
		get
		{
			return _order;
		}
		// RVA 0xD95E54
		set
		{
			_order = value;
		}
	}

	public int hero_id
	{
		// RVA 0xD95E5C
		get
		{
			return _hero_id;
		}
		// RVA 0xD95E64
		set
		{
			_hero_id = value;
		}
	}

	public bool is_win
	{
		// RVA 0xD95E6C
		get
		{
			return _is_win;
		}
		// RVA 0xD95E74
		set
		{
			_is_win = value;
		}
	}

	public int result_type
	{
		// RVA 0xD95E80
		get
		{
			return _result_type;
		}
		// RVA 0xD95E88
		set
		{
			_result_type = value;
		}
	}

	public int productivity
	{
		// RVA 0xD95E90
		get
		{
			return _productivity;
		}
		// RVA 0xD95E98
		set
		{
			_productivity = value;
		}
	}

	public List<int> building_list
	{
		// RVA 0xD95EA0
		get
		{
			return _building_list;
		}
	}

	public int breakoutGetGold
	{
		// RVA 0xD95EA8
		get
		{
			return _breakoutGetGold;
		}
		// RVA 0xD95EB0
		set
		{
			_breakoutGetGold = value;
		}
	}

	public int killGetGold
	{
		// RVA 0xD95EB8
		get
		{
			return _killGetGold;
		}
		// RVA 0xD95EC0
		set
		{
			_killGetGold = value;
		}
	}

	public int skillUseGold
	{
		// RVA 0xD95EC8
		get
		{
			return _skillUseGold;
		}
		// RVA 0xD95ED0
		set
		{
			_skillUseGold = value;
		}
	}

	public int IsFirstBlood
	{
		// RVA 0xD95ED8
		get
		{
			return _IsFirstBlood;
		}
		// RVA 0xD95EE0
		set
		{
			_IsFirstBlood = value;
		}
	}

	public string achievement
	{
		// RVA 0xD95EE8
		get
		{
			return _achievement;
		}
		// RVA 0xD95EF0
		set
		{
			_achievement = value;
		}
	}

	public string UseSkillList
	{
		// RVA 0xD95EF8
		get
		{
			return _UseSkillList;
		}
		// RVA 0xD95F00
		set
		{
			_UseSkillList = value;
		}
	}

	public string CreateBuildingList
	{
		// RVA 0xD95F08
		get
		{
			return _CreateBuildingList;
		}
		// RVA 0xD95F10
		set
		{
			_CreateBuildingList = value;
		}
	}

	public string UpgradeBuildingList
	{
		// RVA 0xD95F18
		get
		{
			return _UpgradeBuildingList;
		}
		// RVA 0xD95F20
		set
		{
			_UpgradeBuildingList = value;
		}
	}

	public string SellBuildingList
	{
		// RVA 0xD95F28
		get
		{
			return _SellBuildingList;
		}
		// RVA 0xD95F30
		set
		{
			_SellBuildingList = value;
		}
	}

	public int IdleCount
	{
		// RVA 0xD95F38
		get
		{
			return _IdleCount;
		}
		// RVA 0xD95F40
		set
		{
			_IdleCount = value;
		}
	}

	public int AllIdleCount
	{
		// RVA 0xD95F48
		get
		{
			return _AllIdleCount;
		}
		// RVA 0xD95F50
		set
		{
			_AllIdleCount = value;
		}
	}

	public int buyPrediction
	{
		// RVA 0xD95F58
		get
		{
			return _buyPrediction;
		}
		// RVA 0xD95F60
		set
		{
			_buyPrediction = value;
		}
	}

	public string StatData
	{
		// RVA 0xD95F68
		get
		{
			return _StatData;
		}
		// RVA 0xD95F70
		set
		{
			_StatData = value;
		}
	}

	public string LastBuildData
	{
		// RVA 0xD95F78
		get
		{
			return _LastBuildData;
		}
		// RVA 0xD95F80
		set
		{
			_LastBuildData = value;
		}
	}

	public int hero_id2
	{
		// RVA 0xD95F88
		get
		{
			return _hero_id2;
		}
		// RVA 0xD95F90
		set
		{
			_hero_id2 = value;
		}
	}

	// RVA 0xD95DDC
	public FightStatData()
	{
		_building_list = new List<int>();
	}

	// RVA 0xD95F98
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new FightStatData: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
