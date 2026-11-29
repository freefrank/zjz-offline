using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MsgDef;

[Serializable]
public class EndFight : IExtensible
{
	private int _fight_id;

	private int _winner;

	private int _duration;

	private readonly List<FightStatData> _FightDataList;

	private byte[] _inputData;

	private byte[] _outputData;

	private IExtension extensionObject;

	public int fight_id
	{
		// RVA 0xD95BE4
		get
		{
			throw null;
		}
		// RVA 0xD95BEC
		set
		{
			throw null;
		}
	}

	public int winner
	{
		// RVA 0xD95BF4
		get
		{
			throw null;
		}
		// RVA 0xD95BFC
		set
		{
			throw null;
		}
	}

	public int duration
	{
		// RVA 0xD95C04
		get
		{
			throw null;
		}
		// RVA 0xD95C0C
		set
		{
			throw null;
		}
	}

	public List<FightStatData> FightDataList
	{
		// RVA 0xD95C14
		get
		{
			throw null;
		}
	}

	public byte[] inputData
	{
		// RVA 0xD95C1C
		get
		{
			throw null;
		}
		// RVA 0xD95C24
		set
		{
			throw null;
		}
	}

	public byte[] outputData
	{
		// RVA 0xD95C2C
		get
		{
			throw null;
		}
		// RVA 0xD95C34
		set
		{
			throw null;
		}
	}

	// RVA 0xD95B74
	public EndFight()
	{
		throw null;
	}

	// RVA 0xD95C3C
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		throw null;
	}
}
