using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncBattleState : IExtensible
{
	private readonly List<SyncActorState> _syncActors;

	private readonly List<SyncBuilding> _syncBuildings;

	private int _currentRound;

	private int _goldCount;

	private int _foodCount;

	private int _fight_id;

	private int _group;

	private int _productivityCount;

	private int _frameCount;

	private readonly List<int> _card_list;

	private readonly List<SkillData> _skill_list;

	private IExtension extensionObject;

	public List<SyncActorState> syncActors
	{
		// RVA 0xD96370
		get
		{
			return _syncActors;
		}
	}

	public List<SyncBuilding> syncBuildings
	{
		// RVA 0xD96378
		get
		{
			return _syncBuildings;
		}
	}

	public int currentRound
	{
		// RVA 0xD96380
		get
		{
			return _currentRound;
		}
		// RVA 0xD96388
		set
		{
			_currentRound = value;
		}
	}

	public int goldCount
	{
		// RVA 0xD96390
		get
		{
			return _goldCount;
		}
		// RVA 0xD96398
		set
		{
			_goldCount = value;
		}
	}

	public int foodCount
	{
		// RVA 0xD963A0
		get
		{
			return _foodCount;
		}
		// RVA 0xD963A8
		set
		{
			_foodCount = value;
		}
	}

	public int fight_id
	{
		// RVA 0xD963B0
		get
		{
			return _fight_id;
		}
		// RVA 0xD963B8
		set
		{
			_fight_id = value;
		}
	}

	public int group
	{
		// RVA 0xD963C0
		get
		{
			return _group;
		}
		// RVA 0xD963C8
		set
		{
			_group = value;
		}
	}

	public int productivityCount
	{
		// RVA 0xD963D0
		get
		{
			return _productivityCount;
		}
		// RVA 0xD963D8
		set
		{
			_productivityCount = value;
		}
	}

	public int frameCount
	{
		// RVA 0xD963E0
		get
		{
			return _frameCount;
		}
		// RVA 0xD963E8
		set
		{
			_frameCount = value;
		}
	}

	public List<int> card_list
	{
		// RVA 0xD963F0
		get
		{
			return _card_list;
		}
	}

	public List<SkillData> skill_list
	{
		// RVA 0xD963F8
		get
		{
			return _skill_list;
		}
	}

	// RVA 0xD96288
	public SyncBattleState()
	{
		_syncActors = new List<SyncActorState>();
		_syncBuildings = new List<SyncBuilding>();
		_card_list = new List<int>();
		_skill_list = new List<SkillData>();
	}

	// RVA 0xD96400
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new SyncBattleState: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
