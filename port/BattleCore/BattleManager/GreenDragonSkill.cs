using System.Collections.Generic;

namespace BattleManager;

public class GreenDragonSkill : SkillBase
{
	// RVA 0x10F5AAC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines GreenDragon(_owner, _skillTargetList, _data)
		GreenDragon(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F5AC4
	private void GreenDragon(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		Actor gdTarget = targets[0];
		AttriComponent gdAttri = gdTarget.GetComponent<AttriComponent>((ComponentType)7);
		if (gdAttri.Get((AttriType)0x3f) != 3f)
		{
			DamageSource gdSource = new DamageSource(owner, 1f, (eDamageType)2);
			float gdA = gdAttri.Get((AttriType)2);
			float gdB = gdAttri.Get((AttriType)1);
			float gdC = skillData.AHarmValue;
			gdSource.A3_addtionAtkValue = (gdA - gdB) * gdC * 0.01f;
			float gdLimit = skillData.SpecialValue;
			if (gdLimit < gdSource.A3_addtionAtkValue)
			{
				gdSource.A3_addtionAtkValue = gdLimit;
			}
			gdSource.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
			gdSource.A1_baseAtkValue = 0f;
			gdTarget.OnActorUnderAttackEvent(gdSource);
			if (skillData.EffectTarget != 0)
			{
				int gdActorID = gdTarget.ActorID;
				int gdEffect = skillData.EffectTarget;
				Vector3 gdEffPos = gdTarget.Transform.Position;
				gdTarget.OnActorCreateEffectEvent(gdActorID, gdEffect, gdEffPos, 0f);
			}
			Vector3 gdPos = owner.Transform.Position;
			// PORT-CHECK: rt_da5bb8(0, 0x3f000000, 0, &v) read as the Vector3(x, y, z) constructor (0, 0.5f, 0)
			Vector3 gdOff = new Vector3(0f, 0.5f, 0f);
			gdPos = gdPos + gdOff;
			float gdNum = gdSource.A3_addtionAtkValue;
			owner.OnActorShowDragonEvent(gdNum, gdPos, 1f);
		}
	}

	// RVA 0x10F5E5C
	public GreenDragonSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
