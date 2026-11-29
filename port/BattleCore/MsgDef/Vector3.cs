using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class Vector3 : IExtensible
{
	private float _vX;

	private float _vY;

	private float _vZ;

	private IExtension extensionObject;

	public float vX
	{
		// RVA 0xD96890
		get
		{
			throw null;
		}
		// RVA 0xD96898
		set
		{
			_vX = value;
		}
	}

	public float vY
	{
		// RVA 0xD968A0
		get
		{
			throw null;
		}
		// RVA 0xD968A8
		set
		{
			_vY = value;
		}
	}

	public float vZ
	{
		// RVA 0xD968B0
		get
		{
			throw null;
		}
		// RVA 0xD968B8
		set
		{
			_vZ = value;
		}
	}

	// RVA 0xD96888
	public Vector3()
	{

	}

	// RVA 0xD968C0
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		// network-only (ProtoBuf extension storage); see SyncEvent
		return extensionObject;
	}
}
