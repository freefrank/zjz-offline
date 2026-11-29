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
			throw null;
		}
	}

	public Vector3 position
	{
		// RVA 0xD96158
		get
		{
			throw null;
		}
		// RVA 0xD96160
		set
		{
			throw null;
		}
	}

	public Vector3 heading
	{
		// RVA 0xD96168
		get
		{
			throw null;
		}
		// RVA 0xD96170
		set
		{
			throw null;
		}
	}

	public Vector3 waypoint
	{
		// RVA 0xD96178
		get
		{
			throw null;
		}
		// RVA 0xD96180
		set
		{
			throw null;
		}
	}

	public int hp
	{
		// RVA 0xD96188
		get
		{
			throw null;
		}
		// RVA 0xD96190
		set
		{
			throw null;
		}
	}

	public int maxHP
	{
		// RVA 0xD96198
		get
		{
			throw null;
		}
		// RVA 0xD961A0
		set
		{
			throw null;
		}
	}

	public float speed
	{
		// RVA 0xD961A8
		get
		{
			throw null;
		}
		// RVA 0xD961B0
		set
		{
			throw null;
		}
	}

	public int actorState
	{
		// RVA 0xD961B8
		get
		{
			throw null;
		}
		// RVA 0xD961C0
		set
		{
			throw null;
		}
	}

	public int moveState
	{
		// RVA 0xD961C8
		get
		{
			throw null;
		}
		// RVA 0xD961D0
		set
		{
			throw null;
		}
	}

	public int actorID
	{
		// RVA 0xD961D8
		get
		{
			throw null;
		}
		// RVA 0xD961E0
		set
		{
			throw null;
		}
	}

	public int typeID
	{
		// RVA 0xD961E8
		get
		{
			throw null;
		}
		// RVA 0xD961F0
		set
		{
			throw null;
		}
	}

	public int group
	{
		// RVA 0xD961F8
		get
		{
			throw null;
		}
		// RVA 0xD96200
		set
		{
			throw null;
		}
	}

	public int battleLine
	{
		// RVA 0xD96208
		get
		{
			throw null;
		}
		// RVA 0xD96210
		set
		{
			throw null;
		}
	}

	public float atkSpeedRate
	{
		// RVA 0xD96218
		get
		{
			throw null;
		}
		// RVA 0xD96220
		set
		{
			throw null;
		}
	}

	public float hide
	{
		// RVA 0xD96228
		get
		{
			throw null;
		}
		// RVA 0xD96230
		set
		{
			throw null;
		}
	}

	public float defNum
	{
		// RVA 0xD96238
		get
		{
			throw null;
		}
		// RVA 0xD96240
		set
		{
			throw null;
		}
	}

	public float atkRate
	{
		// RVA 0xD96248
		get
		{
			throw null;
		}
		// RVA 0xD96250
		set
		{
			throw null;
		}
	}

	public float maxAtk
	{
		// RVA 0xD96258
		get
		{
			throw null;
		}
		// RVA 0xD96260
		set
		{
			throw null;
		}
	}

	public float defNumRate
	{
		// RVA 0xD96268
		get
		{
			throw null;
		}
		// RVA 0xD96270
		set
		{
			throw null;
		}
	}

	// RVA 0xD960E0
	public SyncActorState()
	{
		throw null;
	}

	// RVA 0xD96278
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		throw null;
	}
}
