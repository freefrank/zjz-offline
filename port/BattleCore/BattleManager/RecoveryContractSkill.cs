using System.Collections.Generic;

namespace BattleManager;

public class RecoveryContractSkill : SkillBase
{
	private bool isEffective;

	private int effectTime;

	// RVA 0x1124CB0
	public override void Excute(params object[] args)
	{
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("契约恢复");
		BuffComponent buffComp = _owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		List<BuffBase> buffList = buffComp.BuffList;
		for (int index = 0; index < buffList.Count; index++)
		{
			if (buffList[index].ID == data.BuffId[0])
			{
				_003C_003Ec__DisplayClass5_0 c0 = new _003C_003Ec__DisplayClass5_0();
				c0.__4__this = this;
				c0.caster = buffList[index].Caster;
				if (c0.caster != null && !c0.caster.Dead)
				{
					_003C_003Ec__DisplayClass5_1 c1 = new _003C_003Ec__DisplayClass5_1();
					c1.CS_0024_003C_003E8__locals1 = c0;
					c1.casterAttri = c0.caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					c1.casterHpRate = c1.casterAttri.Get((AttriType)0x65);
					if (_triggerCondition.CheckNumber[0] < c1.casterHpRate)
					{
						subHp(c0.caster);
						OnTime task = new OnTime(c1._003CRecoveryContract_003Eb__0);
						_owner.AddTimer(1.0f, (int)(_data.AHarmValue + -1.0f), task);
					}
				}
			}
		}
	}

	// RVA 0x1125094
	private void subHp(Actor caster)
	{
		// PORT-CHECK: Ghidra shows `isEffective` (bool) used as an int counter: IL2CPP packs the derived fields into the base tail padding, so the int counter at that address is effectTime and the bool at 0x84 (field_0x84) is isEffective
		effectTime = effectTime + 1;
		if (_data.AHarmValue <= (float)effectTime)
		{
			isEffective = false;
			delBuff();
		}
		AttriComponent casterAttri = caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float maxHp = _attriComponent.Get((AttriType)2);
		float special = _data.SpecialValue;
		_attriComponent.RecoverHp((maxHp * special) / 100.0f, false);
		float rate = _attriComponent.Get((AttriType)0x65);
		if ((int)rate == 100)
		{
			isEffective = false;
			delBuff();
		}
		float casterMax = casterAttri.Get((AttriType)2);
		special = _data.SpecialValue;
		float newHp = casterAttri.Add((AttriType)1, -((casterMax * special) / 100.0f));
		float newRate = (newHp / casterMax) * 100.0f;
		casterAttri.Set((AttriType)0x65, newRate);
		if (newRate < _triggerCondition.CheckNumber[0])
		{
			isEffective = false;
			delBuff();
		}
		caster.OnActorAfterHurtEvent(caster, 0);
		float targetId = casterAttri.Get((AttriType)0xa2);
		if ((int)targetId < 1)
		{
			return;
		}
		// PORT-CHECK: pseudo-C reads casterAttri._actor (protected in ActorComponent); used caster, which is the same actor
		Actor target = caster.Battle.GetActor((int)targetId);
		if (target == null)
		{
			return;
		}
		if (target.Dead)
		{
			return;
		}
		AttriComponent targetAttri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		targetAttri.Set((AttriType)1, newHp);
		float targetMax = targetAttri.Get((AttriType)2);
		targetAttri.Set((AttriType)0x65, (newHp / targetMax) * 100.0f);
		if (0.0f < newHp)
		{
			return;
		}
		caster.OnActorKill(target);
		if (target.Dead)
		{
			return;
		}
		// PORT-CHECK: the pseudo-C inlines target.OnActorDeadEvent(caster) after re-reading AttriComponent.Get(0x52) (Get is side-effect free here); calling OnActorDeadEvent (private events / _dead are not reachable from this class); its leading _dead test is already false
		target.OnActorDeadEvent(caster);
	}

	// RVA 0x1125308
	private void delBuff()
	{
		BuffComponent buffComp = _owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		List<BuffBase> buffList = buffComp.BuffList;
		for (int index = 0; index < buffList.Count; index++)
		{
			if (buffList[index].ID == _data.BuffId[0])
			{
				// vtable slot 7 of BuffBase (Ghidra mislabels it set_Target) = OnBuffVanish
				buffList[index].OnBuffVanish();
			}
		}
	}

	// RVA 0x1124CC4
	private void RecoveryContract(List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("契约恢复");
		BuffComponent buffComp = _owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		List<BuffBase> buffList = buffComp.BuffList;
		for (int index = 0; index < buffList.Count; index++)
		{
			if (buffList[index].ID == skillData.BuffId[0])
			{
				_003C_003Ec__DisplayClass5_0 c0 = new _003C_003Ec__DisplayClass5_0();
				c0.__4__this = this;
				c0.caster = buffList[index].Caster;
				if (c0.caster != null && !c0.caster.Dead)
				{
					_003C_003Ec__DisplayClass5_1 c1 = new _003C_003Ec__DisplayClass5_1();
					c1.CS_0024_003C_003E8__locals1 = c0;
					c1.casterAttri = c0.caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					c1.casterHpRate = c1.casterAttri.Get((AttriType)0x65);
					if (_triggerCondition.CheckNumber[0] < c1.casterHpRate)
					{
						subHp(c0.caster);
						OnTime task = new OnTime(c1._003CRecoveryContract_003Eb__0);
						_owner.AddTimer(1.0f, (int)(_data.AHarmValue + -1.0f), task);
					}
				}
			}
		}
	}

	// RVA 0x11254A4
	public RecoveryContractSkill()
	{
		// SkillBase() (FriendList, _skillTargetList, _spacialValue) is inlined in the pseudo-C and already done by the base constructor
		isEffective = true;
	}

	// @@new RecoveryContractSkill: // compiler-generated closures of RecoveryContract / Excute (RVAs 0x1125494 and 0x112549C .ctor, 0x1125554 b__0)
	// compiler-generated closures of RecoveryContract / Excute (RVAs 0x1125494 and 0x112549C .ctor, 0x1125554 b__0)
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public RecoveryContractSkill __4__this;

		public Actor caster;

		public _003C_003Ec__DisplayClass5_0()
		{
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_1
	{
		public _003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals1;

		public AttriComponent casterAttri;

		public float casterHpRate;

		public _003C_003Ec__DisplayClass5_1()
		{
		}

		public void _003CRecoveryContract_003Eb__0()
		{
			RecoveryContractSkill skill = CS_0024_003C_003E8__locals1.__4__this;
			if (!skill.isEffective)
			{
				return;
			}
			Actor caster = CS_0024_003C_003E8__locals1.caster;
			if (caster != null && !caster.Dead)
			{
				casterAttri = caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				casterHpRate = casterAttri.Get((AttriType)0x65);
				if (skill._triggerCondition.CheckNumber[0] < casterHpRate)
				{
					// PORT-CHECK: pseudo-C has subHp(caster) inlined here (identical statement sequence, including its second GetComponent<AttriComponent>)
					skill.subHp(caster);
					return;
				}
			}
			skill.isEffective = false;
			// PORT-CHECK: pseudo-C inlines delBuff() here (owner BuffList scan, OnBuffVanish for BuffId[0])
			skill.delBuff();
		}
	}
	// @@end

	// @@new RecoveryContractSkill: // factory writes the private bool isEffective (field offset 0x94) right after construction
	// factory writes the private bool isEffective (field offset 0x94) right after construction
	internal void SetIsEffectiveFlag(bool value)
	{
		isEffective = value;
	}
	// @@end
}
