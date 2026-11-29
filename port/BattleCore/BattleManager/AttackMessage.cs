
namespace BattleManager;

public class AttackMessage : FSMMessage
{
	public Actor Target
	{
		// RVA 0xBF34F8
		get
		{
			return _Target_k__BackingField;
		}
		// RVA 0xBF34F0
		set
		{
			_Target_k__BackingField = value;
		}
	}

	// RVA 0xBF34C0
	public AttackMessage(Actor target) : base(default(FSMMessageType))
	{
		// base(FSMMessageType.Attack = 0) is the skeleton's base(default(FSMMessageType))
		_Target_k__BackingField = target;
	}

	// @@new AttackMessage: private Actor _Target_k__BackingField;
	private Actor _Target_k__BackingField;
	// @@end
}
