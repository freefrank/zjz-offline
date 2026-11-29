using System.Collections.Generic;

namespace BattleManager;

public class AngrySkill : SkillBase
{
	// RVA 0xBF0A8C
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		Angry(_skillTargetList, _data);
	}

	// RVA 0xBF0E04
	protected override void SetCDAfterSkillExcute()
	{
		if (0.0f < _triggerCondition.CD)
		{
			float cd = _triggerCondition.CD;
			_isCoolDown = true;
			AttriComponent ownerAttri = _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float fixedCd = ownerAttri.Get((AttriType)0x58);
			if ((int)fixedCd != 0)
			{
				cd = (float)(int)ownerAttri.Get((AttriType)0x58);
			}
			float cdReduce = _attriComponent.Get((AttriType)0x40);
			cd = cd * (100.0f - cdReduce) * 0.01f;
			if (cd <= 0.1f)
			{
				cd = 0.1f;
			}
			_curCDTime = cd;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x39;
			ev.id = _owner.ActorID;
			ev.iArg1 = _data.Id;
			ev.fArg2 = _curCDTime;
			_owner.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
		}
	}

	// RVA 0xBF0AA4
	private void Angry(List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("怒不可遏");
		AttriComponent ownerAttri = _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		// PORT-CHECK: the loop exit tests were lost by the decompiler; assumed i < targets.Count and k < skillData.BuffId.Length
		for (int i = 0; i < targets.Count; i++)
		{
			Actor target = targets[i];
			DamageSource ds = new DamageSource(_owner, 1.0f, (eDamageType)2);
			ds.A3_addtionAtkValue = skillData.AHarmValue;
			ds.A4_addtionAtkType = (eAttackType)skillData.AHarmType;
			ds.A1_baseAtkValue = 0.0f;
			ds.EffectID = skillData.EffectTarget;
			target.OnActorUnderAttackEvent(ds);
			if ((int)ownerAttri.Get((AttriType)0x57) == 3 || (int)ownerAttri.Get((AttriType)0x58) != 0)
			{
				ownerAttri.Set((AttriType)0x57, 0.0f);
				for (int k = 0; k < skillData.BuffId.Length; k++)
				{
					BuffComponent buffComp = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buffComp.AddBuff(_owner, skillData.BuffId[k], 0.0f);
				}
			}
		}
		// PORT-CHECK: after the loop the pseudo-C shows AttriComponent.RecoverHp(hp, isJiban) (RVA 0xBEFA7C) inlined with hp = SpecialValue and isJiban = false (the linked-actor branch has no isJiban test); written as the call
		ownerAttri.RecoverHp(skillData.SpecialValue, false);
	}

	// RVA 0xBF1164
	public AngrySkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
