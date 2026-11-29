using System.Collections.Generic;

namespace BattleManager;

public class TouchHurtArrow : TargetedProjectile
{
	private List<int> _harmedActorIDs;

	// RVA 0xDA7910
	public TouchHurtArrow(int bulletID) : base(default(int))
	{
		// PORT-CHECK: the skeleton declares ": base(default(int))" but the original forwards bulletID (TargetedProjectile..ctor(bulletID)); the base initializer must be ": base(bulletID)"
		_harmedActorIDs = new List<int>();
	}

	// RVA 0xDA7994
	public override void Update(float deltaTime)
	{
		if (_needMove)
		{
			if (_currentTarget != null)
			{
				int targetLine = _currentTarget.MyBattleLine;
				int casterLine = _caster.MyBattleLine;
				if (targetLine == casterLine)
				{
					Vector3 tp = _currentTarget.Transform.Position;
					float impactY = _impactY;
					Vector3 up = Vector3.Up;
					_nextPosition.X = tp.X + impactY * up.X;
					_nextPosition.Y = tp.Y + impactY * up.Y;
					_nextPosition.Z = tp.Z + impactY * up.Z;
				}
			}
			_movement.SetDestination(_nextPosition);
			// PORT-CHECK: Y/Z of the Step() result are lost in the decompile (struct returned in s0-s2); same shape as TargetedProjectile.Update, which stores the whole result through set_Position
			Transform.Position = _movement.Step(deltaTime);
			List<Actor> hit = CheckTarget();
			if (0 < hit.Count)
			{
				// PORT-CHECK: loop exit test was lost by the decompiler; assumed index < hit.Count
				for (int index = 0; index < hit.Count; index++)
				{
					Actor a = hit[index];
					if (!_harmedActorIDs.Contains(a.ActorID))
					{
						_harmedActorIDs.Add(a.ActorID);
						OnHitTarget(a);
					}
				}
			}
			Vector3 diff = Transform.Position - _nextPosition;
			float dist = diff.Length();
			if (dist <= 0.001f)
			{
				_needMove = false;
				OnHitTarget(_currentTarget);
			}
		}
	}

	// RVA 0xDA7F68
	protected override void OnHitTarget(Actor target)
	{
		if (_currentTarget == target)
		{
			Destroy();
		}
		else
		{
			_damageSource.A3_addtionAtkValue = _config.TouchHarmValue;
		}
		// the pseudo-C invokes the ActorUnderAttackEvent delegate list of target inline (Actor.OnActorUnderAttackEvent does the same)
		target.OnActorUnderAttackEvent(_damageSource);
	}

	// RVA 0xDA7E54
	private List<Actor> CheckTarget()
	{
		List<Actor> found = new List<Actor>();
		ChooseTarget.ChooseTargetHandler handler = ChooseTarget.ChooseDic[(eTargetType)4];
		Actor owner = _actor;
		float range = _config.collisionRadius;
		handler(ref found, owner, 5, range);
		return found;
	}
}
