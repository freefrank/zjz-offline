using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SkillData : IExtensible
{
	private int _id;

	private float _cool_time;

	private int _args;

	private IExtension extensionObject;

	public int id
	{
		// RVA 0xD960A0
		get
		{
			return _id;
		}
		// RVA 0xD960A8
		set
		{
			_id = value;
		}
	}

	public float cool_time
	{
		// RVA 0xD960B0
		get
		{
			return _cool_time;
		}
		// RVA 0xD960B8
		set
		{
			_cool_time = value;
		}
	}

	public int args
	{
		// RVA 0xD960C0
		get
		{
			return _args;
		}
		// RVA 0xD960C8
		set
		{
			_args = value;
		}
	}

	// RVA 0xD96098
	public SkillData()
	{

	}

	// RVA 0xD960D0
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		// network-only (ProtoBuf extension storage); see SyncEvent
		return extensionObject;
	}
}
