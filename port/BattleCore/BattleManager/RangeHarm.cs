using System.Collections.Generic;

namespace BattleManager;

public class RangeHarm : TargetedProjectile
{
	protected List<Actor> candidates;

	// RVA 0x1123B10
	public RangeHarm(int bulletID) : base(default(int))
	{
		// PORT-CHECK: the skeleton declares ': base(default(int))' but the original calls TargetedProjectile..ctor(bulletID). The initializer must be ': base(bulletID)'.
		_config = ProjectileConfig.Instance.GetData(bulletID);
		_speed = _config.speed;
		candidates = new List<Actor>();
	}

	// RVA 0x1123C70
	protected override void OnHitTarget(Actor target)
	{
		DYLog.Log("范围伤害击中敌人ID " + target.ActorID.ToString());
		float rhArea = _config.Qarea;
		ChooseTarget.ChooseTargetHandler rhChoose = ChooseTarget.ChooseDic[(eTargetType)5];
		Actor rhSelf = _actor;
		rhChoose(ref candidates, rhSelf, 99, rhArea);
		for (int rhIndex = 0; rhIndex < candidates.Count; rhIndex++)
		{
			Actor rhCand = candidates[rhIndex];
			if (_config.buffID[0] != 0)
			{
				BuffComponent rhBuff = rhCand.GetComponent<BuffComponent>((ComponentType)6);
				// PORT-CHECK: loop condition lost in the pseudo-C (read as i < Config.buffID.Length); the caster argument of AddBuff is an unassigned variable in the pseudo-C, read as _caster by analogy with Projectile.OnHitTarget (0xD6233C)
				for (int rhB = 0; rhB < Config.buffID.Length; rhB++)
				{
					rhBuff.AddBuff(_caster, Config.buffID[rhB], 0f);
				}
			}
			Vector3 rhDiff = target.Transform.Position - rhCand.Transform.Position;
			// PORT-CHECK: rt_da6824(&diff, 0) read as Vector3.Length(), as in the other batches
			float rhDist = rhDiff.Length();
			DamageSource rhOld = _damageSource;
			Actor rhAtker = rhOld.Atker;
			float rhReduce = rhOld.NormalReduce;
			eDamageType rhType = _damageSource.Damagetype;
			DamageSource rhSource = new DamageSource(rhAtker, rhReduce, rhType);
			AttriComponent rhAttri = rhCand.GetComponent<AttriComponent>((ComponentType)7);
			float rhArmor = rhAttri.Get((AttriType)0x34);
			eAttackType rhBaseType = _damageSource.A2_baseAtkType;
			if (rhArmor < 1f || (int)rhBaseType != 3)
			{
				if (rhDist != 0f)
				{
					// PORT-CHECK: both comparisons read the same field (Fareal, int) in the pseudo-C, so the inner test can never be true and the Qfact branch is dead; kept literally
					if ((float)_config.Fareal < rhDist)
					{
						if (rhDist <= (float)_config.Fareal)
						{
							float rhV1 = rhSource.A1_baseAtkValue;
							float rhF1 = _config.Qfact;
							rhSource.A3_addtionAtkValue = rhV1 * rhF1;
							rhSource.A4_addtionAtkType = rhSource.A2_baseAtkType;
						}
						else
						{
							float rhV2 = rhSource.A1_baseAtkValue;
							float rhF2 = _config.Hfact;
							rhSource.A3_addtionAtkValue = rhV2 * rhF2;
							rhSource.A4_addtionAtkType = rhSource.A2_baseAtkType;
						}
						rhSource.A1_baseAtkValue = 0f;
					}
				}
				if (rhDist <= _config.AHarmRange)
				{
					rhSource.A4_addtionAtkType = (eAttackType)_config.AHarmType;
					float rhCur = rhSource.A3_addtionAtkValue;
					float rhAdd = _config.AHarmValue;
					rhSource.A3_addtionAtkValue = rhCur + rhAdd;
				}
				rhCand.OnActorUnderAttackEvent(rhSource);
			}
		}
		Destroy();
	}
}
