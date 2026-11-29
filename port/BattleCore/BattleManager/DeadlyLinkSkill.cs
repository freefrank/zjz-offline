using System.Collections.Generic;

namespace BattleManager;

public class DeadlyLinkSkill : SkillBase
{
	// RVA 0x10EF790
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines DeadlyLink here (identical statements, reading _skillTargetList / _data)
		DeadlyLink(_skillTargetList, _data);
	}

	// RVA 0x10EFFF4
	public override void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		Actor curTarget = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		List<Actor> neighbours = _owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Targets;
		for (int n = 0; n < _targetCfg.TargetNum; n++)
		{
			Actor best = null;
			// PORT-CHECK: inner loop condition dropped by the decompiler; read as index < neighbours.Count
			for (int index = 0; index < neighbours.Count; index++)
			{
				_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
				closure.aCandidate = neighbours[index];
				if (curTarget != closure.aCandidate)
				{
					if (!closure.aCandidate.Dead)
					{
						if (checkCanAtkSpell(closure.aCandidate, _targetCfg))
						{
							if (_skillTargetList.Exists(new System.Predicate<Actor>(closure._003CGetTarget_003Eb__0)))
							{
							}
							else
							{
								Vector3 pos = closure.aCandidate.Transform.Position;
								Vector3 ownerPos = _owner.Transform.Position;
								Vector3 diff = pos - ownerPos;
								// PORT-CHECK: rt_da6824(&diff) read as Vector3.Length()
								float dist = diff.Length();
								if (dist < _targetCfg.CheckRange)
								{
									if (best == null)
									{
										best = closure.aCandidate;
									}
									else
									{
										AttriComponent candAttri = closure.aCandidate.GetComponent<AttriComponent>(ComponentType.AttriComponent);
										float candMin = candAttri.GetRawData(AttriType.minAtk);
										float candMax = candAttri.GetRawData(AttriType.maxAtk);
										AttriComponent bestAttri = best.GetComponent<AttriComponent>(ComponentType.AttriComponent);
										float bestMin = bestAttri.GetRawData(AttriType.minAtk);
										float bestMax = bestAttri.GetRawData(AttriType.maxAtk);
										if (bestMin + bestMax < candMin + candMax)
										{
											best = closure.aCandidate;
										}
									}
								}
							}
						}
					}
				}
			}
			if (best != null)
			{
				_skillTargetList.Add(best);
			}
		}
	}

	// RVA 0x10F0560
	private static bool checkCanAtkSpell(Actor target, DataTarget con)
	{
		AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float spellImmunity = attri.Get(AttriType.spellImmunity);
		float invincible = attri.Get(AttriType.invincible);
		float spectre = attri.Get(AttriType.spectre);
		if ((int)spellImmunity == 1)
		{
			if (!con.IsAtkSpellImmu)
			{
				return false;
			}
		}
		if ((int)invincible == 1)
		{
			if (!con.IsAtkInvincibility)
			{
				return false;
			}
		}
		return (int)spectre != 1;
	}

	// RVA 0x10EF7A8
	private void DeadlyLink(List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass3_0 closure = new _003C_003Ec__DisplayClass3_0();
		// PORT-CHECK: loop condition was dropped by the decompiler; read as i < targets.Count (Count is fetched at the loop head)
		for (int index = 0; index < targets.Count; index++)
		{
			BuffComponent buff = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
			buff.AddBuff(_owner, skillData.BuffId[0], 0f);
		}
		AttackComponent attack = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent);
		closure.curtarget = attack.Target;
		BuffComponent targetBuff = closure.curtarget.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		targetBuff.AddBuff(_owner, skillData.BuffId[0], 0f);
		closure.ownerID = _owner.ActorID;
		List<Actor> value = new List<Actor>();
		foreach (Actor linked in _skillTargetList)
		{
			value.Add(linked);
		}
		closure.curtarget.GetComponent<AttriComponent>(ComponentType.AttriComponent).linkActors.Add(closure.ownerID, value);
		closure.curtarget.GetComponent<AttriComponent>(ComponentType.AttriComponent).linkPercent = skillData.SpecialValue;
		float duration = DataBaseConfig<BuffConfig>.Instance.GetData(skillData.BuffId[0]).BuffDuration;
		closure.curtarget.AddTimer(duration, 1, new OnTime(closure._003CDeadlyLink_003Eb__0));
		if (!targets[0].Dead)
		{
			if (targets.Count > 1)
			{
				Actor caster = targets[0];
				targets.RemoveAt(0);
				Actor target = targets[0];
				targets.RemoveAt(0);
				Battle battle = caster.Battle;
				Vector3 pos = caster.Transform.Position;
				Player player = caster.Player;
				int bulletID = _data.BulletID;
				int battleLine = caster.MyBattleLine;
				Projectile bullet = battle.AddBullet(pos, player, bulletID, battleLine, targets);
				int bulletActorID = bullet.ActorID;
				int configID = bullet.Config.id;
				caster.OnActorCreateBulletEvent(bulletActorID, configID, (float)caster.ActorID, (float)target.ActorID);
				bullet.InitProjectile(caster, target, (eDamageType)_data.BulletType);
			}
		}
	}

	// RVA 0x10F06B8
	public DeadlyLinkSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new DeadlyLinkSkill: private sealed class _003C_003Ec__DisplayClass1_0
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor aCandidate;

		// RVA 0x10F0558 (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x10F06C0
		public bool _003CGetTarget_003Eb__0(Actor x)
		{
			return aCandidate == x;
		}
	}
	// @@end

	// @@new DeadlyLinkSkill: private sealed class _003C_003Ec__DisplayClass3_0
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public Actor curtarget;

		public int ownerID;

		// RVA 0x10F06B0 (.ctor)
		public _003C_003Ec__DisplayClass3_0()
		{
		}

		// RVA 0x10F06D0
		public void _003CDeadlyLink_003Eb__0()
		{
			// inlined Dictionary<int, List<Actor>>.Remove(ownerID) on AttriComponent.linkActors
			curtarget.GetComponent<AttriComponent>(ComponentType.AttriComponent).linkActors.Remove(ownerID);
		}
	}
	// @@end
}
