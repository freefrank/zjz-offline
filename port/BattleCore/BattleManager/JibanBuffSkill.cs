using System.Collections.Generic;

namespace BattleManager;

public class JibanBuffSkill : SkillBase
{
	// RVA 0x10F8C3C
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines JibanBuff here (identical statements, reading _owner / _data)
		JibanBuff(_owner, _skillTargetList);
	}

	// RVA 0x10F8C50
	private void JibanBuff(Actor owner, List<Actor> targets)
	{
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float linkedID = attri.Get((AttriType)0x5d);
		if ((int)linkedID != 0)
		{
			Actor linked = owner.Battle.GetActor((int)linkedID);
			if (linked != null && !linked.Dead)
			{
				BuffComponent linkedBuff = linked.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				linkedBuff.AddBuff(owner, _data.BuffId[0], 0f);
			}
		}
		BuffComponent ownerBuff = owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		// the original inlines BuffComponent.AddBuff(owner, BuffId[0], 0f) here (identical statements)
		ownerBuff.AddBuff(owner, _data.BuffId[0], 0f);
	}

	// RVA 0x10F8E30
	public JibanBuffSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
