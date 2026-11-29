using System.Collections.Generic;

namespace BattleManager;

public class AbsorbSpiritSkill : SkillBase
{
	// RVA 0x238D870
	public override void Excute(params object[] args)
	{
		List<Actor> targets = _skillTargetList;
		Actor owner = _owner;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("吸吸吸，把你吸干。");
		owner.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, data.BuffId[0], 0f);
		targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, data.BuffId[1], 0f);
		// PORT-CHECK: the original inlines BuffComponent.AddBuff(owner, BuffId[2], 0f) on targets[0]'s BuffComponent (body identical to 0xD316A4)
		targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, data.BuffId[2], 0f);
	}

	// RVA 0x238D888
	private void AbsorbSpirit(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("吸吸吸，把你吸干。");
		owner.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[0], 0f);
		targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[1], 0f);
		// PORT-CHECK: the original inlines BuffComponent.AddBuff(owner, BuffId[2], 0f) on targets[0]'s BuffComponent (body identical to 0xD316A4)
		targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[2], 0f);
	}

	// RVA 0x238DAA4
	public AbsorbSpiritSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
