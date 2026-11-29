using System.Collections.Generic;

namespace BattleManager;

public class GroundFissureSkill : GeneralSkill
{
	// RVA 0x10F5FE8
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows GroundFissure's body inlined (fall-through); written as the call
		GroundFissure(_owner, _skillTargetList, _data, args);
	}

	// RVA 0x10F6008
	private void GroundFissure(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		// PORT-CHECK: loop exit test was lost by the decompiler; assumed index < targets.Count
		// PORT-CHECK: rt_da6824(&diff) is Vector3.LengthSquared (verified in the binary: LengthSquared 0xAB79B0 tail-branches to 0xDA6824; Length 0xAB79A8 goes to 0xDA8B08), so the Fareal/Harea/Qarea thresholds are compared against squared distance
		// PORT-CHECK: rt_ab3730 is the unbox of args[1] to Vector3
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			Vector3 diff = (Vector3)args[1] - target.Transform.Position;
			float distSq = diff.LengthSquared();
			DamageSource ds = new DamageSource(owner, 0f, skillData.AHarmValue, skillData.AHarmType, (eDamageType)2);
			float fareal = skillData.Fareal;
			if (fareal < distSq)
			{
				if (distSq <= fareal || skillData.Harea < distSq)
				{
					if (!(skillData.Qarea < distSq))
					{
						ds.A3_addtionAtkValue = skillData.Qfact * ds.A3_addtionAtkValue;
					}
				}
				else
				{
					ds.A3_addtionAtkValue = skillData.Hfact * ds.A3_addtionAtkValue;
				}
			}
			target.OnActorUnderAttackEvent(ds);
		}
	}

	// RVA 0x10F62C8
	public GroundFissureSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
