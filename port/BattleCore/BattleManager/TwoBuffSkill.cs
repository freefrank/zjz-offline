using System.Collections.Generic;

namespace BattleManager;

public class TwoBuffSkill : SkillBase
{
	// RVA 0xDA8DDC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		FrostGhost(_owner, _skillTargetList, _data);
	}

	// RVA 0xDA8DF4
	private void FrostGhost(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("悄悄的带走你的攻击速度，还能增加我的攻击速度。");
		owner.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[0], 0f);
		// the second AddBuff is inlined in the original (identical to BuffComponent.AddBuff)
		BuffComponent targetBuff = targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent);
		targetBuff.AddBuff(owner, skillData.BuffId[1], 0f);
	}

	// RVA 0xDA8F78
	public TwoBuffSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
