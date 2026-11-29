using System.Collections.Generic;

namespace BattleManager;

public class BloodBoomDeadSkill : SkillBase
{
	private int _lastrate;

	// RVA 0xD33C84
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		BloodBoomDead(_skillTargetList, _data);
	}

	// RVA 0xD33C9C
	private void BloodBoomDead(List<Actor> targets, DataSkill skillData)
	{
		if (targets[0] == null)
		{
			return;
		}
		if (targets[0].Dead)
		{
			return;
		}
		AttriComponent ownerAttri = _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float maxHp = ownerAttri.Get((AttriType)2);
		float specialValue = skillData.SpecialValue;
		Actor target = targets[0];
		float amount = (maxHp * specialValue) / 100.0f;
		AttriComponent targetAttri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		targetAttri.Add((AttriType)0x9f, amount);
		// tail call AttriComponent.RecoverHp(amount, false) (the pseudo-C shows its body inlined)
		targetAttri.RecoverHp(amount, false);
	}

	// RVA 0xD33E70
	public BloodBoomDeadSkill()
	{
		// SkillBase::.ctor is tail-called; nothing else
	}
}
