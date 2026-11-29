using System.Collections.Generic;

namespace BattleManager;

public class FlySnakeSkill : SkillBase
{
	// RVA 0x10F2840
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows FlySnake's body inlined (fall-through); written as the call
		FlySnake(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F2858
	private void FlySnake(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		Actor snakeTarget = targets[0];
		AttriComponent targetAttri = snakeTarget.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (targetAttri.Get((AttriType)0x3f) != 3.0f)
		{
			DamageSource ds = new DamageSource(owner, 1.0f, (eDamageType)2);
			float maxHp = targetAttri.Get((AttriType)2);
			ds.A3_addtionAtkValue = maxHp * skillData.AHarmValue * 0.01f;
			if (0.0f < skillData.SpecialValue)
			{
				float attri14 = targetAttri.Get((AttriType)0x14);
				if ((int)attri14 == 2)
				{
					float a3 = ds.A3_addtionAtkValue;
					float maxHp2 = targetAttri.Get((AttriType)2);
					ds.A3_addtionAtkValue = a3 + maxHp2 * skillData.SpecialValue * 0.01f;
				}
			}
			ds.A1_baseAtkValue = 0f;
			ds.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
			ds.EffectID = skillData.EffectTarget;
			snakeTarget.OnActorUnderAttackEvent(ds);
			Vector3 ownerPos = owner.Transform.Position;
			// PORT-CHECK: rt_da5bb8(0, 0x3f000000, 0, &v) read as new Vector3(0f, 0.5f, 0f)
			Vector3 offset = new Vector3(0f, 0.5f, 0f);
			Vector3 showPos = ownerPos + offset;
			owner.OnActorShowDragonEvent(ds.A3_addtionAtkValue, showPos, 1.0f);
		}
	}

	// RVA 0x10F2B18
	public FlySnakeSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
