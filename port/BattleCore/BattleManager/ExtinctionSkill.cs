using System.Collections.Generic;

namespace BattleManager;

public class ExtinctionSkill : SkillBase
{
	private int _lastrate;

	// RVA 0x10F1638
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines Extinction here (identical statements, reading _skillTargetList / _data)
		Extinction(_skillTargetList, _data);
	}

	// RVA 0x10F1650
	private void Extinction(List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: loop condition was dropped by the decompiler; read as i < targets.Count (Count is fetched at the loop head)
		for (int i = 0; i < targets.Count; i++)
		{
			BuffComponent targetBuff = targets[i].GetComponent<BuffComponent>(ComponentType.BuffComponent);
			targetBuff.AddBuff(_owner, skillData.BuffId[0], 0f);
		}
		BuffComponent ownerBuff = _owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		// the original inlines BuffComponent.AddBuff(_owner, BuffId[1], 0f) on the owner here (identical statements)
		ownerBuff.AddBuff(_owner, skillData.BuffId[1], 0f);
	}

	// RVA 0x10F181C
	public ExtinctionSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
