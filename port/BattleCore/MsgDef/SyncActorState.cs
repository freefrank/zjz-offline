using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncActorState : IExtensible
{
	private readonly List<int> _buffList;

	private Vector3 _position;

	private Vector3 _heading;

	private Vector3 _waypoint;

	private int _hp;

	private int _maxHP;

	private float _speed;

	private int _actorState;

	private int _moveState;

	private int _actorID;

	private int _typeID;

	private int _group;

	private int _battleLine;

	private float _atkSpeedRate;

	private float _hide;

	private float _defNum;

	private float _atkRate;

	private float _maxAtk;

	private float _defNumRate;

	private IExtension extensionObject;

	public List<int> buffList
	{
		// RVA 0xD96150
		get
		{
			return _buffList;
		}
	}

	public Vector3 position
	{
		// RVA 0xD96158
		get
		{
			return _position;
		}
		// RVA 0xD96160
		set
		{
			_position = value;
		}
	}

	public Vector3 heading
	{
		// RVA 0xD96168
		get
		{
			return _heading;
		}
		// RVA 0xD96170
		set
		{
			_heading = value;
		}
	}

	public Vector3 waypoint
	{
		// RVA 0xD96178
		get
		{
			return _waypoint;
		}
		// RVA 0xD96180
		set
		{
			_waypoint = value;
		}
	}

	public int hp
	{
		// RVA 0xD96188
		get
		{
			return _hp;
		}
		// RVA 0xD96190
		set
		{
			_hp = value;
		}
	}

	public int maxHP
	{
		// RVA 0xD96198
		get
		{
			return _maxHP;
		}
		// RVA 0xD961A0
		set
		{
			_maxHP = value;
		}
	}

	public float speed
	{
		// RVA 0xD961A8
		get
		{
			return _speed;
		}
		// RVA 0xD961B0
		set
		{
			_speed = value;
		}
	}

	public int actorState
	{
		// RVA 0xD961B8
		get
		{
			return _actorState;
		}
		// RVA 0xD961C0
		set
		{
			_actorState = value;
		}
	}

	public int moveState
	{
		// RVA 0xD961C8
		get
		{
			return _moveState;
		}
		// RVA 0xD961D0
		set
		{
			_moveState = value;
		}
	}

	public int actorID
	{
		// RVA 0xD961D8
		get
		{
			return _actorID;
		}
		// RVA 0xD961E0
		set
		{
			_actorID = value;
		}
	}

	public int typeID
	{
		// RVA 0xD961E8
		get
		{
			return _typeID;
		}
		// RVA 0xD961F0
		set
		{
			_typeID = value;
		}
	}

	public int group
	{
		// RVA 0xD961F8
		get
		{
			return _group;
		}
		// RVA 0xD96200
		set
		{
			_group = value;
		}
	}

	public int battleLine
	{
		// RVA 0xD96208
		get
		{
			return _battleLine;
		}
		// RVA 0xD96210
		set
		{
			_battleLine = value;
		}
	}

	public float atkSpeedRate
	{
		// RVA 0xD96218
		get
		{
			return _atkSpeedRate;
		}
		// RVA 0xD96220
		set
		{
			_atkSpeedRate = value;
		}
	}

	public float hide
	{
		// RVA 0xD96228
		get
		{
			return _hide;
		}
		// RVA 0xD96230
		set
		{
			_hide = value;
		}
	}

	public float defNum
	{
		// RVA 0xD96238
		get
		{
			return _defNum;
		}
		// RVA 0xD96240
		set
		{
			_defNum = value;
		}
	}

	public float atkRate
	{
		// RVA 0xD96248
		get
		{
			return _atkRate;
		}
		// RVA 0xD96250
		set
		{
			_atkRate = value;
		}
	}

	public float maxAtk
	{
		// RVA 0xD96258
		get
		{
			return _maxAtk;
		}
		// RVA 0xD96260
		set
		{
			_maxAtk = value;
		}
	}

	public float defNumRate
	{
		// RVA 0xD96268
		get
		{
			return _defNumRate;
		}
		// RVA 0xD96270
		set
		{
			_defNumRate = value;
		}
	}

	// RVA 0xD960E0
	public SyncActorState()
	{
		_buffList = new List<int>();
	}

	// RVA 0xD96278
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new SyncActorState: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
