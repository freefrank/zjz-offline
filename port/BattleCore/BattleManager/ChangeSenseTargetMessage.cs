
namespace BattleManager;

public class ChangeSenseTargetMessage : FSMMessage
{
	// RVA 0xD3C75C
	public ChangeSenseTargetMessage() : base(default(FSMMessageType))
	{
		// base ctor with FSMMessageType.ChangeSenseTarget (4); the skeleton's base(default(FSMMessageType)) cannot carry it
		MessageType = FSMMessageType.ChangeSenseTarget;
	}
}
