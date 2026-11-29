using System.Collections.Generic;

namespace BattleManager;

public class DamnedBloodSkill : SkillBase
{
	// RVA 0x10EE8D4
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines DamnedBlood(_owner, _skillTargetList, _data) here
		DamnedBlood(_owner, _skillTargetList, _data);
	}

	// RVA 0x10EE8E8
	private void DamnedBlood(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		if (DamnedBloodOwner == null || DamnedBloodOwner.Dead)
		{
			return;
		}
		AttriComponent attri = DamnedBloodOwner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float specialValue = skillData.SpecialValue;
		// PORT-CHECK: the original inlines AttriComponent.RecoverHp(value, false) (same statements as b08's RecoverHp, including the kill-reward path); delegated to it here because the Player/AttriComponent privates it touches are not accessible from this class
		attri.RecoverHp(specialValue, false);
	}

	// RVA 0x10EE9BC
	public DamnedBloodSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
