using System.Collections.Generic;

namespace BattleManager;

public class GnomeManaShieldSkill : SkillBase
{
	// RVA 0x10F4B2C
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows GnomeManaShield's body inlined (fall-through); written as the call
		GnomeManaShield(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F4B44
	private void GnomeManaShield(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: the pseudo-C is AttriComponent.Add(0x3b, value) inlined (read _attriData[0x3b], add, store, fire OnActorAttriChgEventHandler(0x3b, new) if changed); written as the call (eType is neither 0x34 nor 0xf)
		Actor shieldTarget = targets[0];
		shieldTarget.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add((AttriType)0x3b, skillData.SpecialValue);
	}

	// RVA 0x10F4C10
	public GnomeManaShieldSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
