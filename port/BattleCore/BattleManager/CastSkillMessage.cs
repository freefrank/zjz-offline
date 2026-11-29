
namespace BattleManager;

public class CastSkillMessage : FSMMessage
{
	public Actor Src
	{
		// RVA 0xD3C74C
		get
		{
			return _Src_k__BackingField;
		}
		// RVA 0xD3C73C
		set
		{
			_Src_k__BackingField = value;
		}
	}

	public int SkillID
	{
		// RVA 0xD3C754
		get
		{
			return _SkillID_k__BackingField;
		}
		// RVA 0xD3C744
		set
		{
			_SkillID_k__BackingField = value;
		}
	}

	// RVA 0xD3C6FC
	public CastSkillMessage(Actor src, int skillID) : base(default(FSMMessageType))
	{
		// the skeleton's base(default(FSMMessageType)) cannot carry the original base(1) (CastSkill); set it through the property
		MessageType = FSMMessageType.CastSkill;
		_Src_k__BackingField = src;
		_SkillID_k__BackingField = skillID;
	}

	// @@new CastSkillMessage: private Actor _Src_k__BackingField;
	private Actor _Src_k__BackingField;
	// @@end

	// @@new CastSkillMessage: private int _SkillID_k__BackingField;
	private int _SkillID_k__BackingField;
	// @@end
}
