using System.Collections.Generic;

namespace BattleManager;

public class StrikeHeroSkill : SkillBase
{
	// RVA 0x113444C
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows StrikeHero's body inlined (fall-through); written as the call
		StrikeHero(_skillTargetList, _data);
	}

	// RVA 0x1134464
	private void StrikeHero(List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: loop exit test was lost by the decompiler; assumed index < targets.Count
		DYLog.Log("直击英雄");
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			if (target != null && !target.Dead)
			{
				float attri10 = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)10);
				BuffComponent buffComp = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				int buffId;
				if (attri10 == 1.0f)
				{
					buffId = skillData.BuffId[0];
				}
				else
				{
					buffId = skillData.BuffId[1];
				}
				buffComp.AddBuff(_owner, buffId, 0f);
				if ((int)skillData.AHarmValue != 0)
				{
					DamageSource ds = new DamageSource(_owner, 1.0f, (eDamageType)2);
					ds.A3_addtionAtkValue = skillData.AHarmValue;
					ds.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
					ds.A1_baseAtkValue = 0f;
					target.OnActorUnderAttackEvent(ds);
				}
				if (skillData.EffectTarget != 0)
				{
					int actorID = target.ActorID;
					int effectID = skillData.EffectTarget;
					Vector3 pos = target.Transform.Position;
					target.OnActorCreateEffectEvent(actorID, effectID, pos, 0f);
				}
			}
		}
	}

	// RVA 0x1130E8C
	public StrikeHeroSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
