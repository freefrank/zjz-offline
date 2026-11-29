using System;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class SyncBuilding : IExtensible
{
	private Vector3 _pos;

	private int _buildingID;

	private int _group;

	private int _index;

	private IExtension extensionObject;

	public Vector3 pos
	{
		// RVA 0xD96478
		get
		{
			return _pos;
		}
		// RVA 0xD96480
		set
		{
			_pos = value;
		}
	}

	public int buildingID
	{
		// RVA 0xD96488
		get
		{
			return _buildingID;
		}
		// RVA 0xD96490
		set
		{
			_buildingID = value;
		}
	}

	public int group
	{
		// RVA 0xD96498
		get
		{
			return _group;
		}
		// RVA 0xD964A0
		set
		{
			_group = value;
		}
	}

	public int index
	{
		// RVA 0xD964A8
		get
		{
			return _index;
		}
		// RVA 0xD964B0
		set
		{
			_index = value;
		}
	}

	// RVA 0xD96470
	public SyncBuilding()
	{

	}

	// RVA 0xD964B8
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		// network-only (ProtoBuf extension storage); see SyncEvent
		return extensionObject;
	}
}
