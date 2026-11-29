using System.Collections.Generic;

namespace BattleManager;

public class ReefElementSkill : SkillBase
{
	// RVA 0x11262C0
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows ReefElement's body inlined (fall-through); the targets argument is never read by ReefElement, _skillTargetList passed
		ReefElement(_owner, _skillTargetList, _data);
	}

	// RVA 0x11262D8
	private void ReefElement(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("暗礁元素。");
		int structureNum = owner.Player.StructureNum.GetValue<int, int>((int)skillData.SpecialValue, 0);
		SkillComponent skillComp = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		int[] skillIds = new int[2];
		if ((structureNum & 1) == 0)
		{
			skillIds[0] = skillData.SummonSkill[2];
			skillIds[1] = skillData.SummonSkill[3];
		}
		else
		{
			skillIds[0] = skillData.SummonSkill[0];
			skillIds[1] = skillData.SummonSkill[1];
		}
		// PORT-CHECK: the pseudo-C shows SkillComponent.AddSkills(int[]) (RVA 0x1126528) inlined here, same body statement for statement; written as the call
		skillComp.AddSkills(skillIds);
	}

	// RVA 0x1126EF8
	public ReefElementSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
