using System.Collections.Generic;

namespace BattleManager;

public class BounceCure : TargetedProjectile
{
	protected int _hitCount;

	protected HashSet<Actor> _hitedActors;

	protected List<Actor> _candicates;

	// RVA 0xD35B20
	public BounceCure(int bulletID) : base(default(int))
	{
		// PORT-CHECK: skeleton header is ': base(default(int))' but the original calls TargetedProjectile(bulletID); header must be ': base(bulletID)'
		_config = ProjectileConfig.Instance.GetData(bulletID);
		_speed = _config.speed;
		_hitCount = _config.TargCount;
		_hitedActors = new HashSet<Actor>();
		_candicates = new List<Actor>();
	}

	// RVA 0xD35C38
	protected override void OnHitTarget(Actor target)
	{
		base.OnHitTarget(target);
		_hitedActors.Add(_currentTarget);
		int hitCount = _hitCount;
		int newHitCount = hitCount - 1;
		if (hitCount < 1)
		{
			Arrived();
			return;
		}
		_hitCount = newHitCount;
		if (newHitCount != _config.TargCount)
		{
			if (_config.DamageLoss < 1.0f)
			{
				DamageSource.NormalReduce = DamageSource.NormalReduce * (1.0f - _config.DamageLoss);
			}
		}
		_candicates.Clear();
		DYLog.Log(string.Concat("当前治疗弹射数为 ", (object)_hitCount));
		ChooseTarget.ChooseDic[eTargetType.RangeAlly](ref _candicates, _actor, 0, _config.TargRange);
		System.Comparison<Actor> comparison = _003C_003Ec._003C_003E9__5_0;
		if (comparison == null)
		{
			comparison = new System.Comparison<Actor>(_003C_003Ec._003C_003E9._003CFindNeastTarget_003Eb__5_0);
			_003C_003Ec._003C_003E9__5_0 = comparison;
		}
		Compat.Sort(_candicates, comparison);
		for (int i = 0; ; i++)
		{
			if (_candicates.Count <= i)
			{
				Arrived();
				return;
			}
			Actor cand = _candicates[i];
			if (_actor != cand)
			{
				if (!_hitedActors.Contains(cand))
				{
					_caster.OnActorBulletChgTargetEvent(_actor.ActorID, cand.ActorID);
					FireToTarget(cand, _caster);
					return;
				}
			}
		}
	}

	// RVA 0xD35DB0
	protected void FindNeastTarget()
	{
		_candicates.Clear();
		DYLog.Log(string.Concat("当前治疗弹射数为 ", (object)_hitCount));
		ChooseTarget.ChooseDic[eTargetType.RangeAlly](ref _candicates, _actor, 0, _config.TargRange);
		System.Comparison<Actor> comparison = _003C_003Ec._003C_003E9__5_0;
		if (comparison == null)
		{
			comparison = new System.Comparison<Actor>(_003C_003Ec._003C_003E9._003CFindNeastTarget_003Eb__5_0);
			_003C_003Ec._003C_003E9__5_0 = comparison;
		}
		Compat.Sort(_candicates, comparison);
		for (int i = 0; ; i++)
		{
			if (_candicates.Count <= i)
			{
				Arrived();
				return;
			}
			Actor cand = _candicates[i];
			if (_actor != cand)
			{
				if (!_hitedActors.Contains(cand))
				{
					_caster.OnActorBulletChgTargetEvent(_actor.ActorID, cand.ActorID);
					FireToTarget(cand, _caster);
					return;
				}
			}
		}
	}

	// @@new BounceCure: // compiler-generated lambda holder <>c (cctor 0xD360EC, ctor 0xD36150, <FindNeastTarget>b__5_0 0xD36158)
	// compiler-generated lambda holder <>c (cctor 0xD360EC, ctor 0xD36150, <FindNeastTarget>b__5_0 0xD36158)
	[System.Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static System.Comparison<Actor> _003C_003E9__5_0;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		public _003C_003Ec()
		{
		}

		internal int _003CFindNeastTarget_003Eb__5_0(Actor a, Actor b)
		{
			AttriComponent attrA = a.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			AttriComponent attrB = b.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float va = attrA.Get((AttriType)0x65);
			return va.CompareTo(attrB.Get((AttriType)0x65));
		}
	}
	// @@end
}
