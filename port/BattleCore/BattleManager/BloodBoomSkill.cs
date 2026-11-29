using System.Collections.Generic;

namespace BattleManager;

public class BloodBoomSkill : SkillBase
{
	private int _lastrate;

	// RVA 0xD33E78
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines BloodBoom here (identical statements, reading _skillTargetList / _data)
		BloodBoom(_skillTargetList, _data);
	}

	// RVA 0xD33E90
	private void BloodBoom(List<Actor> targets, DataSkill skillData)
	{
		if (targets[0] != null)
		{
			if (!targets[0].Dead)
			{
				BuffComponent firstBuff = targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent);
				firstBuff.AddBuff(_owner, skillData.BuffId[0], 0f);
				BuffComponent secondBuff = targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent);
				secondBuff.AddBuff(_owner, skillData.BuffId[1], 0f);
				int addSkillID = DataBaseConfig<BuffConfig>.Instance.GetData(skillData.BuffId[1]).AddSkillID;
				SkillBase addedSkill = null;
				SkillComponent skillComp = targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent);
				if (skillComp.UnitAllSkills.TryGetValue(addSkillID, out addedSkill))
				{
					// the decompile writes a pointer field at +0x38 of the SkillBase, which is MarkActor
					addedSkill.MarkActor = _owner;
				}
			}
		}
	}

	// RVA 0xD343C0
	public BloodBoomSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
