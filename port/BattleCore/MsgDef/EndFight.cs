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
			return _fight_id;
		}
		// RVA 0xD95BEC
		set
		{
			_fight_id = value;
		}
	}

	public int winner
	{
		// RVA 0xD95BF4
		get
		{
			return _winner;
		}
		// RVA 0xD95BFC
		set
		{
			_winner = value;
		}
	}

	public int duration
	{
		// RVA 0xD95C04
		get
		{
			return _duration;
		}
		// RVA 0xD95C0C
		set
		{
			_duration = value;
		}
	}

	public List<FightStatData> FightDataList
	{
		// RVA 0xD95C14
		get
		{
			return _FightDataList;
		}
	}

	public byte[] inputData
	{
		// RVA 0xD95C1C
		get
		{
			return _inputData;
		}
		// RVA 0xD95C24
		set
		{
			_inputData = value;
		}
	}

	public byte[] outputData
	{
		// RVA 0xD95C2C
		get
		{
			return _outputData;
		}
		// RVA 0xD95C34
		set
		{
			_outputData = value;
		}
	}

	// RVA 0xD95B74
	public EndFight()
	{
		_FightDataList = new List<FightStatData>();
	}

	// RVA 0xD95C3C
	private IExtension global_003A_003AProtoBuf_002EIExtensible_002EGetExtensionObject(bool createIfMissing)
	{
		if (extensionObject == null && createIfMissing)
		{
			extensionObject = new BufferExtension();
		}
		return extensionObject;
	}

	// @@new EndFight: // stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	// stand-in for ProtoBuf.BufferExtension (client protobuf runtime, not ported); only GetExtensionObject creates it
	private sealed class BufferExtension : IExtension
	{
	}
	// @@end
}
