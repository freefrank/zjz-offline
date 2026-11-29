using System.Collections.Generic;

namespace BattleManager;

public class NoTargetedProjectile : Projectile
{
	protected float _duration;

	protected Vector3 _dir;

	private List<int> _harmedActorIDs;

	private int _hitFriendNum;

	// RVA 0xD535AC
	public NoTargetedProjectile(int bulletID)
	{
		_config = ProjectileConfig.Instance.GetData(bulletID);
		_hitFriendNum = 0;
		_duration = (float)_config.fireRange / _config.speed;
	}

	// RVA 0xD53780
	public override void InitProjectile(Actor caster, Actor target, eDamageType bulletType)
	{
		base.InitProjectile(caster, target, bulletType);
		_harmedActorIDs = new List<int>();
		// The original tail-jumps into InitMovement (RVA 0xD53B78); its body is repeated here because that RVA is not part of any batch.
		_movement = new LinearMovement();
		Vector3 pos = _caster.Transform.Position;
		Vector3 heading = _caster.Transform.Heading;
		heading = heading * (float)_config.fireRange;
		Vector3 dest = pos + heading;
		int range = _config.fireRange;
		float speed = _config.speed;
		Vector3 initPos = _caster.Transform.Position;
		_movement.Set(new MovementArg(dest, (float)range, speed, 0f, initPos));
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x14;
		ev.id = _actor.ActorID;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = _caster.Transform.Position.X;
		ev.pos.vY = _caster.Transform.Position.Y;
		ev.pos.vZ = _caster.Transform.Position.Z;
		_actor.Battle.SyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xD53B78
	protected void InitMovement(Actor caster)
	{
		// uses the _caster field (the caster parameter is not read), same code as the tail of InitProjectile
		_movement = new LinearMovement();
		Vector3 pos = _caster.Transform.Position;
		Vector3 heading = _caster.Transform.Heading;
		heading = heading * (float)_config.fireRange;
		Vector3 dest = pos + heading;
		int range = _config.fireRange;
		float speed = _config.speed;
		Vector3 initPos = _caster.Transform.Position;
		_movement.Set(new MovementArg(dest, (float)range, speed, 0f, initPos));
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x14;
		ev.id = _actor.ActorID;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = _caster.Transform.Position.X;
		ev.pos.vY = _caster.Transform.Position.Y;
		ev.pos.vZ = _caster.Transform.Position.Z;
		_actor.Battle.SyncSystem.PushBattleEvent(ev);
	}

	// RVA 0xD54074
	protected virtual void Arrived()
	{
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0xc;
		ev.id = _actor.ActorID;
		_actor.Battle.SyncSystem.PushBattleEvent(ev);
		_dead = true;
	}

	// RVA 0xD54194
	public override void Update(float deltaTime)
	{
		_duration = _duration - deltaTime;
		if (_duration <= 0f)
		{
			Arrived();
			_dead = true;
		}
		else
		{
			TransformComponent tf = Transform;
			Vector3 stepped = _movement.Step(deltaTime);
			tf.Position = stepped;
			List<Actor> list1 = CheckTarget();
			List<Actor> list2 = CheckTarget();
			if (list2.Count > 0)
			{
				int index = 0;
				while (true)
				{
					if (list1.Count <= index)
					{
						return;
					}
					Actor a = list1[index];
					if (!_harmedActorIDs.Contains(a.ActorID))
					{
						_harmedActorIDs.Add(a.ActorID);
						bool skip = false;
						bool friendDone = false;
						if (_config.IsNeedDetail)
						{
							int[] attribute;
							int[] checkCon;
							float[] checkNum;
							if (_config.type == 0xb)
							{
								GroupDef g1 = a.Player.MyGroup;
								GroupDef g2 = _caster.Player.MyGroup;
								if (g1 == g2)
								{
									// friendly target: own attribute filter, limited by NormalAtkCount
									if (CheckAttri(a, _config.OwnAttriId, _config.OwnCheckCon, _config.OwnAttriValue) && _hitFriendNum < _config.NormalAtkCount)
									{
										_hitFriendNum = _hitFriendNum + 1;
									}
									else
									{
										skip = true;
									}
									attribute = null;
									checkCon = null;
									checkNum = null;
									friendDone = true;
								}
								else
								{
									attribute = _config.AttriId;
									checkCon = _config.CheckCon;
									checkNum = _config.AttriValue;
								}
							}
							else
							{
								attribute = _config.AttriId;
								checkCon = _config.CheckCon;
								checkNum = _config.AttriValue;
							}
							if (!friendDone && !CheckAttri(a, attribute, checkCon, checkNum))
							{
								skip = true;
							}
						}
						if (!skip)
						{
							OnHitTarget(a);
						}
					}
					index = index + 1;
				}
			}
		}
	}

	// RVA 0xD545BC
	private List<Actor> CheckTarget()
	{
		List<Actor> rtnList = new List<Actor>();
		eTargetType key = _config.type == 0xb ? (eTargetType)6 : (eTargetType)4;
		ChooseTarget.ChooseTargetHandler handler = ChooseTarget.ChooseDic[key];
		handler(ref rtnList, _actor, 5, _config.collisionRadius);
		return rtnList;
	}

	// RVA 0xD54724
	private bool CheckAttri(Actor aCandidate, int[] attribute, int[] checkCon, float[] checkNum)
	{
		AttriComponent attri = aCandidate.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		int i = 0;
		while (true)
		{
			if (attribute.Length <= i)
			{
				return true;
			}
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
			i = i + 1;
		}
	}
}
