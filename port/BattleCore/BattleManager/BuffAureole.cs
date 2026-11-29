
namespace BattleManager;

public class BuffAureole : BuffBase
{
	private float _range;

	// RVA 0xD37A34
	public void SetRange(float range)
	{
		throw null;
	}

	// RVA 0xD37A3C
	public override void OnInit(Actor owner, Actor caster, DataBuff config, float durationTime)
	{
		// PORT-CHECK: body is BuffBase.OnInit (RVA 0xD37A40, see b30) inlined into the override; BuffAureole adds nothing of its own
		_id = config.ID;
		_maxCount = config.MaxCount;
		_owner = owner;
		_caster = caster;
		_config = config;
		_effectTime = 0f;
		_isApply = false;
		_hasStun = false;
		if (durationTime == 0f)
		{
			durationTime = config.BuffDuration;
		}
		_changedDuration = durationTime;
		_ownerAttriComponent = _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float idAttri = _ownerAttriComponent.Get(AttriType.id);
		if (idAttri == 1000f || (idAttri == 1006f && 1U < (uint)(_id - 0xaae61)))
		{
			float runeValue = _owner.Player.NewMyRune.GetValue(0x18, 0f);
			_changedDuration = _changedDuration * (runeValue / 100f + 1f);
		}
		if (_config.BuffEffectTime == 0f)
		{
			OnApply();
		}
		if (_config.UseEffect[0] == 0)
		{
			if (!_config.ChangeRGB)
			{
				return;
			}
		}
		// raises Actor.ActorBuffChgEvent(actorID, id, 1f) (inlined OnActorBuffChgEventHandler)
		_owner.OnActorBuffChgEventHandler(_owner.ActorID, _id, 1f);
	}

	// RVA 0xD37CE8
	public override void Update(float deltaTime)
	{
		if (CheckActive())
		{
			return;
		}
		OnBuffVanish();
	}

	// RVA 0xD37D24
	protected bool CheckActive()
	{
		bool active = false;
		if (_caster != null)
		{
			if (_caster.Dead)
			{
				active = false;
			}
			else
			{
				AttriComponent casterAttri = _caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float mode = casterAttri.Get((AttriType)0x3f);
				float dist;
				if (mode == 4f)
				{
					SkillComponent casterSkill = _caster.GetComponent<SkillComponent>(ComponentType.SkillComponent);
					Vector3 realPos = casterSkill.RealPos;
					Vector3 diff = _owner.Transform.Position - realPos;
					// PORT-CHECK: rt_da8b08(&diff) read as Vector3.Length() (sqrt) and rt_da6824(&diff) below as Vector3.LengthSquared() (compared against the squared range _range)
					float len = diff.Length();
					float radius = _owner.Transform.Radius;
					dist = (len - radius) * (len - radius);
				}
				else
				{
					Vector3 ownerPos = _owner.Transform.Position;
					Vector3 casterPos = _caster.Transform.Position;
					Vector3 diff2 = ownerPos - casterPos;
					dist = diff2.LengthSquared();
				}
				active = dist <= _range;
			}
		}
		return active;
	}

	// RVA 0xD37FFC
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		RemoveAttri();
	}

	// RVA 0xD38028
	public BuffAureole()
	{
		throw null;
	}
}
