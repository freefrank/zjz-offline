using System.Collections.Generic;

namespace BattleManager;

public class BlackDragonSkill : SkillBase
{
	// RVA 0xD32F54
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		BlackDragon(_owner, _skillTargetList, _data);
	}

	// RVA 0xD32F6C
	private void BlackDragon(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.owner = owner;
		closure.skillData = skillData;
		closure.__4__this = this;
		closure.targetSkillTimer = targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent).SkillTimer;
		if (!closure.targetSkillTimer.ContainsKey(_data.Id))
		{
			DYLog.Log("黑龙灼烧");
			targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(closure.owner, closure.skillData.BuffId[0], 0.0f);
			targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent).AddSkills(new int[] { (int)_data.SpecialValue });
			SkillBase skill = null;
			if (targets[0].GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue((int)_data.SpecialValue, out skill))
			{
				skill.TrueOwner = closure.owner;
				closure.atarget = targets[0];
				Timer timer = closure.atarget.AddTimer(5.0f, 1, new OnTime(closure._003CBlackDragon_003Eb__0));
				closure.targetSkillTimer.Add(_data.Id, timer);
			}
		}
	}

	// RVA 0xD333C0
	public BlackDragonSkill()
	{
		// SkillBase::.ctor is tail-called (FriendList, _skillTargetList(0x20), _spacialValue = -1); nothing else
	}

	// @@new BlackDragonSkill: private sealed class _003C_003Ec__DisplayClass1_0
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public Actor atarget;

		public DataSkill skillData;

		public BlackDragonSkill __4__this;

		public Dictionary<int, Timer> targetSkillTimer;

		// RVA 0xD333B8 (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0xD333C8
		public void _003CBlackDragon_003Eb__0()
		{
			if (owner.Dead)
			{
				return;
			}
			AttriComponent attri = atarget.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float hp = attri.Get((AttriType)1);
			if (hp < skillData.AHarmValue)
			{
				attri.Set((AttriType)1, 0.0f);
				attri.Set((AttriType)0x65, 0.0f);
				DataUnit unit = atarget.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
				if (unit.KillGold >= 1)
				{
					Player player = owner.Player;
					int baseReward = unit.KillGold + (int)attri.Get((AttriType)0x51);
					player.KillReward(baseReward, owner, atarget, false, false);
				}
				atarget.OnActorDeadEvent(owner, true);
				attri.ShareHp(0.0f, owner);
			}
			else
			{
				DamageSource source = new DamageSource(owner, 1.0f, skillData.AHarmValue, skillData.AHarmType, (eDamageType)2);
				source.A1_baseAtkValue = 0.0f;
				source.EffectID = DataBaseConfig<SkillConfig>.Instance.GetData((int)__4__this._data.SpecialValue).EffectMe;
				attri.TakenDamage(source);
			}
			targetSkillTimer.Remove(__4__this._data.Id);
			// tail call SkillComponent.RemoveASkill((int)SpecialValue)
			atarget.GetComponent<SkillComponent>(ComponentType.SkillComponent).RemoveASkill((int)__4__this._data.SpecialValue);
		}
	}
	// @@end
}
