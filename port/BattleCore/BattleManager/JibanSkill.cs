using System.Collections.Generic;

namespace BattleManager;

public class JibanSkill : SkillBase
{
	// RVA 0x10F9100
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines Jiban(_owner, _skillTargetList)
		Jiban(_owner, _skillTargetList);
	}

	// RVA 0x10F9114
	private void Jiban(Actor owner, List<Actor> targets)
	{
		SkillBase jbSkill = null;
		Actor jbTarget = targets[0];
		jbTarget.GetComponent<AttriComponent>((ComponentType)7).Set((AttriType)0x53, (float)owner.ActorID);
		owner.GetComponent<AttriComponent>((ComponentType)7).Set((AttriType)0x5d, (float)jbTarget.ActorID);
		SkillComponent jbComp = jbTarget.GetComponent<SkillComponent>((ComponentType)5);
		int[] jbIds = new int[1];
		jbIds[0] = (int)_data.SpecialValue;
		jbComp.AddSkills(jbIds);
		jbSkill = null;
		SkillComponent jbComp2 = jbTarget.GetComponent<SkillComponent>((ComponentType)5);
		// pseudo-C reads SkillComponent offset 0x40 = UnitAllSkills; the store goes to SkillBase offset 0x14 = JibanSkillID
		if (jbComp2.UnitAllSkills.TryGetValue((int)_data.SpecialValue, out jbSkill))
		{
			jbSkill.JibanSkillID = _data.Id;
		}
		if (_data.EffectTarget != 0)
		{
			int jbActorID = jbTarget.ActorID;
			int jbEffect = _data.EffectTarget;
			Vector3 jbPos = jbTarget.Transform.Position;
			jbTarget.OnActorCreateEffectEvent(jbActorID, jbEffect, jbPos, 0f);
		}
	}

	// RVA 0x10F9450
	public JibanSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
