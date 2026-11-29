using System.Collections.Generic;

namespace BattleManager;

public class BounceArrow : TargetedProjectile
{
	protected int _hitCount;

	protected HashSet<Actor> _hitedActors;

	protected List<Actor> _candicates;

	// RVA 0xD34A20
	public BounceArrow(int bulletID) : base(default(int))
	{
		// PORT-CHECK: the skeleton declares ': base(default(int))' for this constructor, but the original calls TargetedProjectile..ctor(bulletID) (same GetData(bulletID) lookup; NRE when the config is missing). The initializer must be ': base(bulletID)'.
		_config = ProjectileConfig.Instance.GetData(bulletID);
		_speed = _config.speed;
		_hitCount = _config.TargCount;
		_hitedActors = new HashSet<Actor>();
		_candicates = new List<Actor>();
	}

	// RVA 0xD34B38
	protected override void OnHitTarget(Actor target)
	{
		// PORT-CHECK: the pseudo-C of the constructor (0xD34A20) contains a copy of this method after a null-deref trap; this body was read from the standalone OnHitTarget decompile.
		base.OnHitTarget(target);
		_hitedActors.Add(_currentTarget);
		int hitCount = _hitCount;
		int remaining = hitCount - 1;
		if (hitCount < 1)
		{
			Arrived();
			return;
		}
		_hitCount = remaining;
		if (remaining != _config.TargCount)
		{
			if (_config.DamageLoss < 1.0f)
			{
				DamageSource.NormalReduce = DamageSource.NormalReduce * (1.0f - _config.DamageLoss);
				DamageSource.A3_addtionAtkValue = DamageSource.A3_addtionAtkValue * (1.0f - _config.DamageLoss);
				DamageSource.Damagetype = (eDamageType)2;
			}
		}
		_candicates.Clear();
		DYLog.Log(string.Concat("当前弹射数为 ", (object)_hitCount));
		ChooseTarget.ChooseTargetHandler chooseHandler = ChooseTarget.ChooseDic[(eTargetType)4];
		chooseHandler(ref _candicates, _actor, 0, _config.TargRange);
		Compat.Sort(_candicates, new System.Comparison<Actor>(_003CFindNeastTarget_003Eb__5_0));
		if (_config.TargType != 1)
		{
			int i = 0;
			while (true)
			{
				// the pseudo-C evaluates List.Count here and discards it
				int unusedCount = _candicates.Count;
				Actor cand = _candicates[i];
				AttriComponent candAttri = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float hideVal = candAttri.Get((AttriType)0x35);
				float invVal = candAttri.Get((AttriType)0x33);
				if (hideVal == 0.0f && invVal == 0.0f)
				{
					if (_actor != cand)
					{
						if (!_hitedActors.Contains(cand))
						{
							AttriComponent candAttri2 = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
							float immuneVal = candAttri2.Get((AttriType)0x34);
							bool fireAtCand = false;
							if ((int)immuneVal != 1)
							{
								fireAtCand = true;
							}
							else if (_config.AHarmType != 3)
							{
								if (_config.AHarmType != 7)
								{
									fireAtCand = true;
								}
							}
							if (fireAtCand)
							{
								_caster.OnActorBulletChgTargetEvent(_actor.ActorID, cand.ActorID);
								FireToTarget(cand, _caster);
								return;
							}
						}
					}
					int count = _candicates.Count;
					if (i != 0 && i == count - 1)
					{
						if (_config.TargType != 3)
						{
							_caster.OnActorBulletChgTargetEvent(_actor.ActorID, _candicates[1].ActorID);
							FireToTarget(_candicates[1], _caster);
							return;
						}
					}
				}
				i = i + 1;
			}
		}
		if (_candicates.Count > 1)
		{
			int tries = -1;
			int idx;
			int cnt;
			do
			{
				Random random = _caster.Battle.random;
				idx = random.Range(1, _candicates.Count);
				Actor cand = _candicates[idx];
				AttriComponent candAttri = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float hideVal = candAttri.Get((AttriType)0x35);
				float invVal = candAttri.Get((AttriType)0x33);
				if (hideVal == 0.0f && invVal == 0.0f)
				{
					if (!_hitedActors.Contains(cand))
					{
						_caster.OnActorBulletChgTargetEvent(_actor.ActorID, cand.ActorID);
						FireToTarget(cand, _caster);
						return;
					}
				}
				_candicates.RemoveAt(idx);
				cnt = _candicates.Count;
				if (cnt == 1)
				{
					break;
				}
				tries = tries + 1;
			}
			while (tries < 9);
		}
		Arrived();
	}

	// RVA 0xD34D44
	protected void FindNeastTarget()
	{
		// PORT-CHECK: same code as the tail of OnHitTarget (0xD34B38) after the hit-count bookkeeping
		_candicates.Clear();
		DYLog.Log(string.Concat("当前弹射数为 ", (object)_hitCount));
		ChooseTarget.ChooseTargetHandler chooseHandler = ChooseTarget.ChooseDic[(eTargetType)4];
		chooseHandler(ref _candicates, _actor, 0, _config.TargRange);
		Compat.Sort(_candicates, new System.Comparison<Actor>(_003CFindNeastTarget_003Eb__5_0));
		if (_config.TargType != 1)
		{
			int i = 0;
			while (true)
			{
				int unusedCount = _candicates.Count;
				Actor cand = _candicates[i];
				AttriComponent candAttri = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float hideVal = candAttri.Get((AttriType)0x35);
				float invVal = candAttri.Get((AttriType)0x33);
				if (hideVal == 0.0f && invVal == 0.0f)
				{
					if (_actor != cand)
					{
						if (!_hitedActors.Contains(cand))
						{
							AttriComponent candAttri2 = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
							float immuneVal = candAttri2.Get((AttriType)0x34);
							bool fireAtCand = false;
							if ((int)immuneVal != 1)
							{
								fireAtCand = true;
							}
							else if (_config.AHarmType != 3)
							{
								if (_config.AHarmType != 7)
								{
									fireAtCand = true;
								}
							}
							if (fireAtCand)
							{
								_caster.OnActorBulletChgTargetEvent(_actor.ActorID, cand.ActorID);
								FireToTarget(cand, _caster);
								return;
							}
						}
					}
					int count = _candicates.Count;
					if (i != 0 && i == count - 1)
					{
						if (_config.TargType != 3)
						{
							_caster.OnActorBulletChgTargetEvent(_actor.ActorID, _candicates[1].ActorID);
							FireToTarget(_candicates[1], _caster);
							return;
						}
					}
				}
				i = i + 1;
			}
		}
		if (_candicates.Count > 1)
		{
			int tries = -1;
			int idx;
			int cnt;
			do
			{
				Random random = _caster.Battle.random;
				idx = random.Range(1, _candicates.Count);
				Actor cand = _candicates[idx];
				AttriComponent candAttri = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float hideVal = candAttri.Get((AttriType)0x35);
				float invVal = candAttri.Get((AttriType)0x33);
				if (hideVal == 0.0f && invVal == 0.0f)
				{
					if (!_hitedActors.Contains(cand))
					{
						_caster.OnActorBulletChgTargetEvent(_actor.ActorID, cand.ActorID);
						FireToTarget(cand, _caster);
						return;
					}
				}
				_candicates.RemoveAt(idx);
				cnt = _candicates.Count;
				if (cnt == 1)
				{
					break;
				}
				tries = tries + 1;
			}
			while (tries < 9);
		}
		Arrived();
	}

	// RVA 0xD35948
	private int _003CFindNeastTarget_003Eb__5_0(Actor a, Actor b)
	{
		// PORT-CHECK: rt_da6824 is read as Vector3.LengthSquared (AttackComponent compares the same call against _sceneRangeSqr = range * range); batch b16 read the identical call as Length(). rt_155a774 is float.CompareTo(float).
		float da = (a.Transform.Position - Transform.Position).LengthSquared();
		float db = (b.Transform.Position - Transform.Position).LengthSquared();
		return da.CompareTo(db);
	}
}
