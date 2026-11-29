using System.Collections.Generic;

namespace BattleManager;

public class AddtionArrow : TargetedProjectile
{
	protected List<Actor> candidates;

	// RVA 0xBE9708
	public AddtionArrow(int bulletID) : base(default(int))
	{
		// PORT-CHECK: the skeleton header passes base(default(int)); the original calls TargetedProjectile(bulletID) first. The header must become `: base(bulletID)`.
		_config = DataBaseConfig<ProjectileConfig>.Instance.GetData(bulletID);
		_speed = _config.speed;
		candidates = new List<Actor>();
	}

	// RVA 0xBF0354
	protected override void OnHitTarget(Actor target)
	{
		int targetId = target.ActorID;
		DYLog.Log("大炮子弹击中敌人ID " + (object)targetId);
		int count;
		if (_config.AHarmCount == -1)
		{
			count = 0x14;
		}
		else
		{
			count = _config.AHarmCount;
		}
		float range = _config.AHarmRange;
		ChooseTarget.ChooseTargetHandler chooser = ChooseTarget.ChooseDic[(eTargetType)4];
		chooser(ref candidates, _actor, count, range);
		// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < candidates.Count
		for (int index = 0; index < candidates.Count; index++)
		{
			Actor cand = candidates[index];
			if (!cand.Dead)
			{
				float reduce = 1.0f;
				if (cand != target)
				{
					reduce = 0.0f;
				}
				_damageSource.NormalReduce = reduce;
				if (cand.ActorID == target.ActorID)
				{
					int tid = target.ActorID;
					DYLog.Log("target" + (object)tid);
					Actor atker = _damageSource.Atker;
					float nr = _damageSource.NormalReduce;
					float a3 = _damageSource.A3_addtionAtkValue;
					int a4 = (int)_damageSource.A4_addtionAtkType;
					eDamageType dt = _damageSource.Damagetype;
					DamageSource ds = new DamageSource(atker, nr, a3, a4, dt);
					cand.OnActorUnderAttackEvent(ds);
				}
				else
				{
					cand.OnActorUnderAttackEvent(_damageSource);
				}
			}
		}
		Destroy();
	}
}
