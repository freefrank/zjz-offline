using System.Collections.Generic;

namespace BattleManager;

public static class ChooseTarget
{
	public delegate void ChooseDetailTargetHandler(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args);

	public delegate void ChooseTargetHandler(ref List<Actor> rtnList, Actor owner, int count, float range);

	public static Dictionary<eTargetType, ChooseTargetHandler> ChooseDic;

	public static Dictionary<eTargetDetailType, ChooseDetailTargetHandler> ChooseDetailDic;

	// RVA 0xD40EEC
	private static bool checkCanAtkSpell(Actor target, Actor owner, DataTarget con)
	{
		float spellImmu = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.spellImmunity);
		float invincible = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.invincible);
		float spectre = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.spectre);
		if ((int)spellImmu == 1 && !con.IsAtkSpellImmu)
		{
			return false;
		}
		if ((int)invincible == 1 && !con.IsAtkInvincibility)
		{
			return false;
		}
		return (int)spectre != 1;
	}

	// RVA 0xD4103C
	private static bool CheckCanAddBuff(Actor target, DataTarget con)
	{
		DataSkill skill = SkillConfig.Instance.GetData(con.Id);
		int buffId = skill.BuffId[0];
		if (skill.SkillType == 7)
		{
			DataProjectile projectile = ProjectileConfig.Instance.GetData(skill.BulletID);
			if (projectile.buffID[0] != 0)
			{
				buffId = projectile.buffID[0];
			}
		}
		if (buffId != 0)
		{
			DataBuff buff = BuffConfig.Instance.GetData(buffId);
			if (buff.MaxCount == 1 && buff.NoRefresh)
			{
				BuffComponent buffComp = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				if (buffComp.BuffCount.GetValue(buffId, 0) != 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	// RVA 0xD4124C
	private static bool CheckKickBuff(Actor target, DataTarget con)
	{
		int kickBuff = con.KickBuff;
		if (kickBuff == 0)
		{
			return true;
		}
		BuffConfig.Instance.GetData(kickBuff);
		BuffComponent kickComp = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		return kickComp.BuffCount.GetValue(kickBuff, 0) == 0;
	}

	// RVA 0xD41330
	private static void getCurTarget(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		Actor curTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		rtnList.Add(curTarget);
	}

	// RVA 0xD413E0
	private static void getSelfTarget(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		rtnList.Add(owner);
	}

	// RVA 0xD41450
	private static void getRangeAlly(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		List<Actor> allies = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Allies;
		for (int index = 0; index < allies.Count; index++)
		{
			Actor ally = allies[index];
			if (!ally.Dead)
			{
				float distSqr = (ally.Transform.Position - owner.Transform.Position).LengthSquared();
				if (distSqr <= range)
				{
					rtnList.Add(ally);
				}
			}
		}
	}

	// RVA 0xD41698
	private static void getTargetRangeEnemy(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		List<Actor> targets = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Targets;
		// PORT-CHECK: the original emits a castclass (throws InvalidCast on mismatch) followed by an isinst; behaviour is that of a plain cast
		TargetedProjectile projectileComp = (TargetedProjectile)owner.GetComponent<Projectile>(ComponentType.ProjectComponet);
		Actor projTarget = projectileComp.CurrentTarget;
		for (int index = 0; index < targets.Count; index++)
		{
			Actor candidate = targets[index];
			if (!candidate.Dead)
			{
				float distSqr = (candidate.Transform.Position - projTarget.Transform.Position).LengthSquared();
				if (distSqr <= range)
				{
					rtnList.Add(candidate);
				}
			}
		}
		// closure <>c__DisplayClass10_0.<getTargetRangeEnemy>b__0 (RVA 0xD46658): distance-squared to owner, ascending
		Compat.Sort(rtnList, (Actor a, Actor b) =>
		{
			float da = (a.Transform.Position - owner.Transform.Position).LengthSquared();
			float db = (b.Transform.Position - owner.Transform.Position).LengthSquared();
			return da.CompareTo(db);
		});
	}

	// RVA 0xD41AD8
	private static void getAll(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		List<Actor> allTargets = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Targets;
		for (int index = 0; index < allTargets.Count; index++)
		{
			Actor candidate = allTargets[index];
			if (!candidate.Dead)
			{
				float distSqr = (candidate.Transform.Position - owner.Transform.Position).LengthSquared();
				if (distSqr <= range)
				{
					rtnList.Add(candidate);
				}
			}
		}
		List<Actor> allAllies = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Allies;
		for (int index = 0; index < allAllies.Count; index++)
		{
			Actor candidate = allAllies[index];
			if (!candidate.Dead)
			{
				float distSqr = (candidate.Transform.Position - owner.Transform.Position).LengthSquared();
				if (distSqr <= range)
				{
					rtnList.Add(candidate);
				}
			}
		}
	}

	// RVA 0xD41EB0
	private static void getRangeEnemy(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		List<Actor> enemies = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Targets;
		for (int index = 0; index < enemies.Count; index++)
		{
			Actor candidate = enemies[index];
			if (!candidate.Dead)
			{
				float distSqr = (candidate.Transform.Position - owner.Transform.Position).LengthSquared();
				if (distSqr <= range)
				{
					rtnList.Add(candidate);
				}
			}
		}
		// closure <>c__DisplayClass12_0.<getRangeEnemy>b__0 (RVA 0xD46850): distance-squared to owner, ascending
		Compat.Sort(rtnList, (Actor a, Actor b) =>
		{
			float da = (a.Transform.Position - owner.Transform.Position).LengthSquared();
			float db = (b.Transform.Position - owner.Transform.Position).LengthSquared();
			return da.CompareTo(db);
		});
	}

	// RVA 0xD421B8
	private static void getCurTarget(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		Actor curTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		if (curTarget != null && !curTarget.Dead && checkCanAtkSpell(curTarget, owner, con) && CheckRejectBuff(curTarget, con))
		{
			if (con.IsCheck && !CheckAttri(curTarget, con.AttriID, con.CheckCon, con.AttriValue))
			{
				return;
			}
			rtnList.Add(curTarget);
		}
	}

	// RVA 0xD427C0
	private static void getMarkActor(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		SkillBase markSkill = null;
		if (owner.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue(con.MarkSkill, out markSkill))
		{
			Actor markActor = markSkill.MarkActor;
			if (markActor != null && !markActor.Dead)
			{
				rtnList.Add(markActor);
			}
		}
	}

	// RVA 0xD428DC
	private static void getMastedr(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		float masterId = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.master);
		Actor master = owner.Battle.GetActor((int)masterId);
		if (master == null || master.Dead)
		{
			return;
		}
		rtnList.Add(master);
	}

	// RVA 0xD429EC
	private static void getEnemyRangeFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		List<Actor> allies = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Allies;
		List<Actor> tempList = new List<Actor>();
		for (int index = 0; index < allies.Count; index++)
		{
			Actor candidate = allies[index];
			if (con.IsSelfOut && candidate.ActorID == owner.ActorID)
			{
				continue;
			}
			if (!CheckCanAddBuff(candidate, con))
			{
				continue;
			}
			if (!CheckRejectBuff(candidate, con))
			{
				continue;
			}
			if (!CheckKickBuff(candidate, con))
			{
				continue;
			}
			if (candidate.Dead)
			{
				continue;
			}
			if (!checkCanAtkSpell(candidate, owner, con))
			{
				continue;
			}
			if (con.IsCheck && !CheckAttri(candidate, con.AttriID, con.CheckCon, con.AttriValue))
			{
				continue;
			}
			procEnemyHalf(ref tempList, owner, candidate, con, args);
			if (tempList.Contains(candidate))
			{
				procPriority(ref rtnList, ref tempList, candidate, con);
			}
		}
		chooseTargetByNum(ref rtnList, ref tempList, owner, con);
	}

	// RVA 0xD42344
	private static bool CheckRejectBuff(Actor target, DataTarget con)
	{
		if (con.RejectBuff.Length != 0 && con.RejectBuff[0] != 0)
		{
			BuffComponent buffComp = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
			if (buffComp != null)
			{
				for (int i = 0; i < con.RejectBuff.Length; i++)
				{
					if (buffComp.BuffCount.GetValue(con.RejectBuff[i], 0) > 0)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	// RVA 0xD436D8
	private static void getRangeEnemy(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		List<Actor> targets = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Targets;
		List<Actor> tempList = new List<Actor>();
		Actor best = null;
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			if (!CheckCanAddBuff(target, con))
			{
				continue;
			}
			if (!CheckRejectBuff(target, con))
			{
				continue;
			}
			if (!CheckKickBuff(target, con))
			{
				continue;
			}
			if (target.Dead)
			{
				continue;
			}
			if (!checkCanAtkSpell(target, owner, con))
			{
				continue;
			}
			if (con.IsCheck && !CheckAttri(target, con.AttriID, con.CheckCon, con.AttriValue))
			{
				continue;
			}
			procRangeCenter(ref tempList, owner, target, con, args);
			if (con.PriorityAttri[0] == 0xC9 && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					AttriComponent ca = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float c1 = ca.GetRawData(AttriType.minAtk);
					float c2 = ca.GetRawData(AttriType.minAtk);
					float c3 = ca.GetRawData(AttriType.atkSpeed);
					AttriComponent ba = best.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float b1 = ba.GetRawData(AttriType.minAtk);
					float b2 = ba.GetRawData(AttriType.minAtk);
					float b3 = ba.GetRawData(AttriType.atkSpeed);
					float candValue = (c2 + c1) / c3;
					float bestValue = (b2 + b1) / b3;
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCA && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					AttriComponent ca = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float candValue = ca.GetRawData(AttriType.minAtk) + ca.GetRawData(AttriType.maxAtk);
					AttriComponent ba = best.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float bestValue = ba.GetRawData(AttriType.minAtk) + ba.GetRawData(AttriType.maxAtk);
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCB && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					float candValue = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).GetRawData(AttriType.maxHp);
					float bestValue = best.GetComponent<AttriComponent>(ComponentType.AttriComponent).GetRawData(AttriType.maxHp);
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCC && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					AttriComponent ca = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float cMax = ca.Get(AttriType.maxHp);
					float cCur = ca.Get(AttriType.curHp);
					AttriComponent ba = best.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float bMax = ba.Get(AttriType.maxHp);
					float bCur = ba.Get(AttriType.curHp);
					float bestValue = bMax - bCur;
					float candValue = cMax - cCur;
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCD && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					float candValue = (target.Transform.Position - owner.Transform.Position).LengthSquared();
					float bestValue = (best.Transform.Position - owner.Transform.Position).LengthSquared();
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCE && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					float candValue = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHPRate);
					float bestValue = best.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHPRate);
					if (candValue < bestValue)
					{
						best = target;
					}
				}
			}
			else if (tempList.Contains(target))
			{
				procPriority(ref rtnList, ref tempList, target, con);
			}
		}
		if (best != null)
		{
			rtnList.Add(best);
		}
		else
		{
			chooseTargetByNum(ref rtnList, ref tempList, owner, con);
		}
	}

	// RVA 0xD447E4
	private static void getSelf(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		if (CheckRejectBuff(owner, con))
		{
			rtnList.Add(owner);
		}
	}

	// RVA 0xD44898
	private static void getRangeFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		List<Actor> allies = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Allies;
		List<Actor> tempList = new List<Actor>();
		List<Actor> sortedList = new List<Actor>();
		Actor best = null;
		for (int index = 0; index < allies.Count; index++)
		{
			Actor target = allies[index];
			if (con.IsSelfOut && target.ActorID == owner.ActorID)
			{
				continue;
			}
			if (!CheckCanAddBuff(target, con))
			{
				continue;
			}
			if (!CheckRejectBuff(target, con))
			{
				continue;
			}
			if (!CheckKickBuff(target, con))
			{
				continue;
			}
			if (target.Dead)
			{
				continue;
			}
			if (!checkCanAtkSpell(target, owner, con))
			{
				continue;
			}
			if (con.IsCheck && !CheckAttri(target, con.AttriID, con.CheckCon, con.AttriValue))
			{
				continue;
			}
			procRangeCenter(ref tempList, owner, target, con, args);
			if (con.PriorityAttri[0] == 0xC9 && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					AttriComponent ca = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float c1 = ca.GetRawData(AttriType.minAtk);
					float c2 = ca.GetRawData(AttriType.minAtk);
					float c3 = ca.GetRawData(AttriType.atkSpeed);
					AttriComponent ba = best.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float b1 = ba.GetRawData(AttriType.minAtk);
					float b2 = ba.GetRawData(AttriType.minAtk);
					float b3 = ba.GetRawData(AttriType.atkSpeed);
					float candValue = (c2 + c1) / c3;
					float bestValue = (b2 + b1) / b3;
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCA && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					AttriComponent ca = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float candValue = ca.GetRawData(AttriType.minAtk) + ca.GetRawData(AttriType.maxAtk);
					AttriComponent ba = best.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float bestValue = ba.GetRawData(AttriType.minAtk) + ba.GetRawData(AttriType.maxAtk);
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCB && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					float candValue = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).GetRawData(AttriType.maxHp);
					float bestValue = best.GetComponent<AttriComponent>(ComponentType.AttriComponent).GetRawData(AttriType.maxHp);
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCC && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					AttriComponent ca = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float cMax = ca.Get(AttriType.maxHp);
					float cCur = ca.Get(AttriType.curHp);
					AttriComponent ba = best.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float bMax = ba.Get(AttriType.maxHp);
					float bCur = ba.Get(AttriType.curHp);
					float bestValue = bMax - bCur;
					float candValue = cMax - cCur;
					if (candValue > bestValue)
					{
						best = target;
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCD && tempList.Contains(target))
			{
				// keeps sortedList ordered by missing hp (maxHp - curHp), largest first, at most TargetNum entries
				if (sortedList.Count == 0)
				{
					sortedList.Add(target);
				}
				else
				{
					for (int i = 0; i < sortedList.Count; i++)
					{
						Actor sortedActor = sortedList[i];
						AttriComponent sa = sortedActor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
						float sMax = sa.Get(AttriType.maxHp);
						float sCur = sa.Get(AttriType.curHp);
						AttriComponent ta = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
						float tMax = ta.Get(AttriType.maxHp);
						float tCur = ta.Get(AttriType.curHp);
						float tMissing = tMax - tCur;
						float sMissing = sMax - sCur;
						if (sMissing < tMissing)
						{
							sortedList.Insert(i, target);
							if (sortedList.Count > con.TargetNum)
							{
								sortedList.RemoveAt(sortedList.Count - 1);
							}
							break;
						}
						if (i == sortedList.Count - 1 && sortedList.Count < con.TargetNum)
						{
							sortedList.Add(target);
							break;
						}
					}
				}
			}
			else if (con.PriorityAttri[0] == 0xCE && tempList.Contains(target))
			{
				if (best == null)
				{
					best = target;
				}
				else
				{
					float candValue = target.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHPRate);
					float bestValue = best.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.curHPRate);
					if (candValue < bestValue)
					{
						best = target;
					}
				}
			}
			else if (tempList.Contains(target))
			{
				procPriority(ref rtnList, ref tempList, target, con);
			}
		}
		if (best != null)
		{
			rtnList.Add(best);
		}
		else if (sortedList.Count != 0)
		{
			for (int i = 0; i < sortedList.Count; i++)
			{
				rtnList.Add(sortedList[i]);
			}
		}
		else
		{
			chooseTargetByNum(ref rtnList, ref tempList, owner, con);
		}
	}

	// RVA 0xD45650
	private static void getOneEnemyAndFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		Actor ownerTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		rtnList.Add(ownerTarget);
		rtnList.Add(owner);
	}

	// RVA 0xD45728
	private static void getRangeEnemyAndFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		NeighbourComponent neighbour = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent);
		List<Actor> allyList = neighbour.Allies;
		for (int index = 0; index < allyList.Count; index++)
		{
			Actor candidate = allyList[index];
			if (!candidate.Dead && checkCanAtkSpell(candidate, owner, con))
			{
				procRangeCenter(ref rtnList, owner, candidate, con, args);
			}
		}
		List<Actor> targetList = neighbour.Targets;
		for (int index = 0; index < targetList.Count; index++)
		{
			Actor candidate = targetList[index];
			if (!candidate.Dead && checkCanAtkSpell(candidate, owner, con))
			{
				procRangeCenter(ref rtnList, owner, candidate, con, args);
			}
		}
	}

	// RVA 0xD45988
	private static void getRepeatRangeEnemy(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		List<Actor> temp = null;
		NeighbourComponent nc = owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent);
		List<Actor> targets = nc.Targets;
		temp = new List<Actor>();
		for (int i = 0; i < targets.Count; i++)
		{
			Actor target = targets[i];
			if (!target.Dead)
			{
				if (checkCanAtkSpell(target, owner, con))
				{
					procRangeCenter(ref temp, owner, target, con, args);
				}
			}
		}
		int num = (con == null) ? 0 : con.TargetNum; // PORT-CHECK: null con path reads a bogus static; con is never null in practice
		chooseRepeatTargetByNum(ref rtnList, ref temp, owner, num, false);
	}

	// RVA 0xD45D08
	private static void getInBaseArea(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		List<Actor> temp = null;
		Battle battle = owner.Battle;
		int line = owner.Player.PlayerBattleLine;
		GroupDef group = owner.Player.MyGroup;
		List<Actor> actors = battle.GetBattleLineActors(line, group);
		temp = new List<Actor>();
		for (int i = 0; i < actors.Count; i++)
		{
			Actor a = actors[i];
			if (a.Dead)
			{
				continue;
			}
			if (!checkCanAtkSpell(a, owner, con))
			{
				continue;
			}
			if (con.IsCheck)
			{
				if (!CheckAttri(a, con.AttriID, con.CheckCon, con.AttriValue))
				{
					continue;
				}
			}
			IArea baseArea = owner.Player.BaseArea;
			Vector3 pos = a.Transform.Position;
			if (baseArea.IsInArea(pos))
			{
				temp.Add(a);
			}
		}
		chooseTargetByNum(ref rtnList, ref temp, owner, con);
	}

	// RVA 0xD424AC
	public static bool CheckAttri(Actor aCandidate, int[] attribute, int[] checkCon, float[] checkNum)
	{
		AttriComponent attri = aCandidate.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		for (int i = 0; i < attribute.Length; i++)
		{
			switch (checkCon[i])
			{
			case 0:
				if (attri.Get((AttriType)attribute[i]) != checkNum[i])
				{
					return false;
				}
				break;
			case 1:
				if (attri.Get((AttriType)attribute[i]) <= checkNum[i])
				{
					return false;
				}
				break;
			case 2:
				if (attri.Get((AttriType)attribute[i]) == checkNum[i])
				{
					return false;
				}
				break;
			case -1:
				if (checkNum[i] <= attri.Get((AttriType)attribute[i]))
				{
					return false;
				}
				break;
			default:
				return false;
			}
		}
		return true;
	}

	// RVA 0xD42D38
	public static void procEnemyHalf(ref List<Actor> tempList, Actor owner, Actor aCandidate, DataTarget con, params object[] args)
	{
		IArea halfArea = owner.Player.HalfArea;
		Vector3 candidatePos = aCandidate.Transform.Position;
		if (halfArea.IsInArea(candidatePos))
		{
			return;
		}
		tempList.Add(aCandidate);
	}

	// RVA 0xD44290
	public static void procRangeCenter(ref List<Actor> tempList, Actor owner, Actor aCandidate, DataTarget con, params object[] args)
	{
		DataUnit ownerData = owner.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		float rangeValue;
		if (ownerData.ID == 1000)
		{
			Vector3 candPos = aCandidate.Transform.Position;
			// PORT-CHECK: args[1] is unboxed as Vector3 (InvalidCast / IndexOutOfRange as in the original)
			Vector3 centerPos = (Vector3)args[1];
			float len = (candPos - centerPos).Length();
			float diff = len - aCandidate.Transform.Radius;
			rangeValue = diff * diff;
		}
		else if (con.IsSelfCore)
		{
			AttriComponent ownerAttri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			if (ownerAttri.Get(AttriType.unitSpType) == 4f)
			{
				Vector3 realPos = owner.GetComponent<SkillComponent>(ComponentType.SkillComponent).RealPos;
				Vector3 candPos = aCandidate.Transform.Position;
				float len = (candPos - realPos).Length();
				float diff = len - aCandidate.Transform.Radius;
				rangeValue = diff * diff;
			}
			else
			{
				Vector3 candPos = aCandidate.Transform.Position;
				Vector3 ownerPos = owner.Transform.Position;
				rangeValue = (candPos - ownerPos).LengthSquared();
			}
		}
		else
		{
			Actor atkTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
			if (atkTarget == null)
			{
				return;
			}
			Vector3 candPos = aCandidate.Transform.Position;
			Vector3 targetPos = atkTarget.Transform.Position;
			rangeValue = (candPos - targetPos).LengthSquared();
		}
		if (rangeValue <= con.CheckRange)
		{
			tempList.Add(aCandidate);
		}
	}

	// RVA 0xD42ECC
	public static void procPriority(ref List<Actor> rtnList, ref List<Actor> tempList, Actor aCandidate, DataTarget con)
	{
		if (con.HasPriority && CheckAttri(aCandidate, con.PriorityAttri, con.PriorityCheckCon, con.PriorityValue))
		{
			tempList.Remove(aCandidate);
			rtnList.Add(aCandidate);
		}
	}

	// RVA 0xD42FE0
	private static void chooseTargetByNum(ref List<Actor> rtnList, ref List<Actor> tempList, Actor owner, DataTarget con)
	{
		if (con.TargetNum != -1 && (con.TargetNum < tempList.Count || con.HasPriority))
		{
			if (con.HasPriority)
			{
				while (rtnList.Count > con.TargetNum)
				{
					if (rtnList.Contains(owner))
					{
						rtnList.Remove(owner);
					}
					else
					{
						rtnList.RemoveAt(owner.Battle.random.Range(0, rtnList.Count));
					}
				}
				while (rtnList.Count < con.TargetNum)
				{
					if (tempList.Count == 0)
					{
						return;
					}
					int pick = owner.Battle.random.Range(0, tempList.Count);
					rtnList.Add(tempList[pick]);
					tempList.RemoveAt(pick);
				}
				return;
			}
			if (!con.IsSort)
			{
				while (rtnList.Count < con.TargetNum)
				{
					if (tempList.Count == 0)
					{
						return;
					}
					if (tempList.Contains(owner))
					{
						tempList.Remove(owner);
					}
					int pick = owner.Battle.random.Range(0, tempList.Count);
					rtnList.Add(tempList[pick]);
					tempList.RemoveAt(pick);
				}
				return;
			}
			// closure <>c__DisplayClass29_0.<chooseTargetByNum>b__0 (RVA 0xD46A48): distance-squared to owner, ascending
			Compat.Sort(tempList, (Actor a, Actor b) =>
			{
				float da = (a.Transform.Position - owner.Transform.Position).LengthSquared();
				float db = (b.Transform.Position - owner.Transform.Position).LengthSquared();
				return da.CompareTo(db);
			});
			for (int i = 0; i < con.TargetNum; i++)
			{
				rtnList.Add(tempList[i]);
			}
			return;
		}
		foreach (Actor remaining in tempList)
		{
			rtnList.Add(remaining);
		}
	}

	// RVA 0xD45B94
	private static void chooseRepeatTargetByNum(ref List<Actor> rtnList, ref List<Actor> tempList, Actor owner, int maxnum, bool isSort)
	{
		// PORT-CHECK: loop condition recovered from disassembly: while (rtnList.Count < maxnum) { if (tempList.Count == 0) return; ... }
		while (rtnList.Count < maxnum)
		{
			if (tempList.Count == 0)
			{
				return;
			}
			int idx = owner.Battle.random.Range(0, tempList.Count);
			Actor picked = tempList[idx];
			rtnList.Add(picked);
		}
	}

	// @@new ChooseTarget: // RVA 0xD460E0 (.cctor)
	// RVA 0xD460E0 (.cctor)
	static ChooseTarget()
	{
		Dictionary<eTargetType, ChooseTargetHandler> dic = new Dictionary<eTargetType, ChooseTargetHandler>();
		dic.Add(eTargetType.CurTarget, new ChooseTargetHandler(getCurTarget));
		dic.Add(eTargetType.Self, new ChooseTargetHandler(getSelfTarget));
		dic.Add(eTargetType.RangeAlly, new ChooseTargetHandler(getRangeAlly));
		dic.Add(eTargetType.RangeEnemy, new ChooseTargetHandler(getRangeEnemy));
		dic.Add(eTargetType.TargetRangeEnemy, new ChooseTargetHandler(getTargetRangeEnemy));
		dic.Add(eTargetType.GetAll, new ChooseTargetHandler(getAll));
		ChooseDic = dic;
		Dictionary<eTargetDetailType, ChooseDetailTargetHandler> ddic = new Dictionary<eTargetDetailType, ChooseDetailTargetHandler>();
		ddic.Add(eTargetDetailType.CurTarget, new ChooseDetailTargetHandler(getCurTarget));
		ddic.Add(eTargetDetailType.RangeEnemy, new ChooseDetailTargetHandler(getRangeEnemy));
		ddic.Add(eTargetDetailType.Self, new ChooseDetailTargetHandler(getSelf));
		ddic.Add(eTargetDetailType.RangeFriend, new ChooseDetailTargetHandler(getRangeFriend));
		ddic.Add(eTargetDetailType.OneEnemyAndFriend, new ChooseDetailTargetHandler(getOneEnemyAndFriend));
		ddic.Add(eTargetDetailType.RangeEnemyAndFriend, new ChooseDetailTargetHandler(getRangeEnemyAndFriend));
		ddic.Add(eTargetDetailType.RepeatRangeEnemy, new ChooseDetailTargetHandler(getRepeatRangeEnemy));
		ddic.Add(eTargetDetailType.InBaseArea, new ChooseDetailTargetHandler(getInBaseArea));
		ddic.Add(eTargetDetailType.MarkActor, new ChooseDetailTargetHandler(getMarkActor));
		ddic.Add(eTargetDetailType.Mastedr, new ChooseDetailTargetHandler(getMastedr));
		ddic.Add(eTargetDetailType.EnemyRangeFriend, new ChooseDetailTargetHandler(getEnemyRangeFriend));
		ChooseDetailDic = ddic;
	}
	// @@end

	// @@new ChooseTarget: public sealed class _003C_003Ec__DisplayClass10_0
	public sealed class _003C_003Ec__DisplayClass10_0
	{
		public Actor owner;

		// RVA 0xD41AD0 (.ctor)
		public _003C_003Ec__DisplayClass10_0()
		{
		}

		// RVA 0xD46658
		public int _003CgetTargetRangeEnemy_003Eb__0(Actor a, Actor b)
		{
			float da = (a.Transform.Position - owner.Transform.Position).Length();
			float db = (b.Transform.Position - owner.Transform.Position).Length();
			return da.CompareTo(db);
		}
	}
	// @@end

	// @@new ChooseTarget: public sealed class _003C_003Ec__DisplayClass12_0
	public sealed class _003C_003Ec__DisplayClass12_0
	{
		public Actor owner;

		// RVA 0xD421B0 (.ctor)
		public _003C_003Ec__DisplayClass12_0()
		{
		}

		// RVA 0xD46850
		public int _003CgetRangeEnemy_003Eb__0(Actor a, Actor b)
		{
			float da = (a.Transform.Position - owner.Transform.Position).Length();
			float db = (b.Transform.Position - owner.Transform.Position).Length();
			return da.CompareTo(db);
		}
	}
	// @@end

	// @@new ChooseTarget: public sealed class _003C_003Ec__DisplayClass29_0
	public sealed class _003C_003Ec__DisplayClass29_0
	{
		public Actor owner;

		// RVA 0xD460D8 (.ctor)
		public _003C_003Ec__DisplayClass29_0()
		{
		}

		// RVA 0xD46A48
		public int _003CchooseTargetByNum_003Eb__0(Actor a, Actor b)
		{
			float da = (a.Transform.Position - owner.Transform.Position).Length();
			float db = (b.Transform.Position - owner.Transform.Position).Length();
			return da.CompareTo(db);
		}
	}
	// @@end
}
