
namespace BattleManager;

public class FSMMessage
{
	public FSMMessageType MessageType
	{
		// RVA 0x10F1858
		get
		{
			return _MessageType_k__BackingField;
		}
		// RVA 0x10F1850
		set
		{
			_MessageType_k__BackingField = value;
		}
	}

	// RVA 0x10F1824
	public FSMMessage(FSMMessageType msgType)
	{
		_MessageType_k__BackingField = msgType;
	}

	// @@new FSMMessage: private FSMMessageType _MessageType_k__BackingField;
	private FSMMessageType _MessageType_k__BackingField;
	// @@end
}
