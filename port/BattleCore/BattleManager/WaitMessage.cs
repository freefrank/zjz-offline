
namespace BattleManager;

public class WaitMessage : FSMMessage
{
	public float WaitTime
	{
		// RVA 0xDAF554
		get
		{
			return _WaitTime_k__BackingField;
		}
		// RVA 0xDAF54C
		set
		{
			_WaitTime_k__BackingField = value;
		}
	}

	// RVA 0xDAF514
	public WaitMessage(float time) : base(default(FSMMessageType))
	{
		// the skeleton's base(default(FSMMessageType)) cannot carry the original base(2) (Wait); set it through the property
		MessageType = FSMMessageType.Wait;
		_WaitTime_k__BackingField = time;
	}

	// @@new WaitMessage: private float _WaitTime_k__BackingField;
	private float _WaitTime_k__BackingField;
	// @@end
}
