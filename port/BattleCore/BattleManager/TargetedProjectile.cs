
namespace BattleManager;

public class TargetedProjectile : Projectile
{
	protected bool _needMove;

	protected Actor _currentTarget;

	protected float _duration;

	protected Vector3 _nextPosition;

	protected float _speed;

	protected float _impactY;

	public Actor CurrentTarget
	{
		// RVA 0x1138D1C
		get
		{
			return _currentTarget;
		}
	}

	// RVA 0x1138D24
	public override void FireToTarget(Actor target, Actor src)
	{
		_currentTarget = target;
		_needMove = true;
		DataUnit targetUnit = DataBaseConfig<UnitConfig>.Instance.GetData(_currentTarget.DataID);
		_impactY = targetUnit.ImpactY;
	}

	// RVA 0x1123BD4
	public TargetedProjectile(int bulletID)
	{
		_config = DataBaseConfig<ProjectileConfig>.Instance.GetData(bulletID);
		_speed = _config.speed;
	}

	// RVA 0x1138DE0
	public override void InitProjectile(Actor caster, Actor target, eDamageType bulletType)
	{
		base.InitProjectile(caster, target, bulletType);
		FireToTarget(target, caster);
		// the tail of this function (tail call / inlined) is InitMovement
		InitMovement();
	}

	// RVA 0x11394EC
	public override void Update(float deltaTime)
	{
		if (_needMove)
		{
			if (_currentTarget != null)
			{
				if (_currentTarget.MyBattleLine == _caster.MyBattleLine)
				{
					Vector3 targetPos = _currentTarget.Transform.Position;
					float impactY = _impactY;
					Vector3 up = Vector3.Up;
					Vector3 lift = impactY * up;
					Vector3 next = targetPos + lift;
					_nextPosition.X = next.X;
					_nextPosition.Y = next.Y;
					_nextPosition.Z = next.Z;
				}
			}
			_movement.SetDestination(_nextPosition);
			Transform.Position = _movement.Step(deltaTime);
			Vector3 diff = Transform.Position - _nextPosition;
			// PORT-CHECK: literal 0.001 compared with a float; assumed float literal 0.001f
			if (diff.LengthSquared() <= 0.001f)
			{
				_needMove = false;
				OnHitTarget(_currentTarget);
			}
		}
	}

	// RVA 0x1139850
	protected virtual void Arrived()
	{
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0xc;
		ev.id = _actor.ActorID;
		_actor.Battle.SyncSystem.PushBattleEvent(ev);
		_dead = true;
	}

	// RVA 0x1131C8C
	protected override void OnHitTarget(Actor target)
	{
		base.OnHitTarget(target);
		if (_config.TargCount < 1)
		{
			_dead = true;
		}
	}

	// RVA 0x1138E30
	protected void InitMovement()
	{
		// InitMovement: not in the batch list, but its body is the tail of InitProjectile's chunk
		if (_config.moveType == 1)
		{
			_movement = new LinearMovement();
		}
		else
		{
			_movement = new ParabolaMovement();
		}
		if (_currentTarget != null)
		{
			DataUnit casterUnit = DataBaseConfig<UnitConfig>.Instance.GetData(_caster.DataID);
			var localToWorld = _caster.Transform.LocalToWorld;
			Vector2 launch = new Vector2(casterUnit.LaunchX, casterUnit.LaunchZ);
			Vector2 launchWorld = localToWorld.TransformVector2Ds(launch);
			float launchY = 0f;
			if (_config.id != 0xabec9)
			{
				if (_config.id != 0xabeca)
				{
					if (_config.id != 0xabecb)
					{
						launchY = casterUnit.LaunchY;
					}
				}
			}
			// PORT-CHECK: Vector3 z component (second lane of the Vector2 result) is not visible in the pseudo-C; assumed launchWorld.Y
			Vector3 startPos = new Vector3(launchWorld.X, launchY, launchWorld.Y);
			DataUnit targetUnit = DataBaseConfig<UnitConfig>.Instance.GetData(_currentTarget.DataID);
			_impactY = targetUnit.ImpactY;
			float missiLearc = casterUnit.MissiLearc;
			Vector3 targetPos1 = _currentTarget.Transform.Position;
			float impactY = _impactY;
			Vector3 targetPos2 = _currentTarget.Transform.Position;
			Vector3 endPos = new Vector3(targetPos1.X, impactY, targetPos2.Z);
			Transform.Position = startPos;
			// PORT-CHECK: MovementArg ctor (RVA 0xD4CF20) args: Dest = endPos, dis = 0, speed = config.speed, height = MissiLearc; initPos lane registers lost, assumed startPos
			MovementArg arg = new MovementArg(endPos, 0f, _config.speed, missiLearc, startPos);
			_movement.Set(arg);
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x14;
			ev.id = _actor.ActorID;
			ev.pos = new MsgDef.Vector3();
			ev.pos.vX = Transform.Position.X;
			ev.pos.vY = Transform.Position.Y;
			ev.pos.vZ = Transform.Position.Z;
			_actor.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}
}
