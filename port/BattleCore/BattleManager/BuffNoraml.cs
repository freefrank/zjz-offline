
namespace BattleManager;

public class BuffNoraml : BuffBase
{
	// RVA 0xD3A3E8
	public override void OnApply()
	{
		AddAttri();
		if (_config.BuffAtkCount != 0)
		{
			DYLog.Log(string.Concat("BUFF 生效", Compat.F2S(_ownerAttriComponent.Get((AttriType)0x38))));
			float cur = _ownerAttriComponent.Get((AttriType)0x38);
			if ((int)cur == -1)
			{
				cur = 1.0f;
			}
			else
			{
				cur = 0.0f;
			}
			_ownerAttriComponent.Set((AttriType)0x38, cur);
		}
		float harm = _config.HarmValue;
		AttriComponent casterAttri = _caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (_config.HarmValue <= 0.0f)
		{
			if (_config.HarmValue < 0.0f)
			{
				if ((int)casterAttri.Get((AttriType)0x3f) == 4)
				{
					float rune = _caster.Player.MyRuneDic.GetValue(0x1f, 0.0f);
					if (rune != 0.0f)
					{
						harm = harm * (rune / 100.0f + 1.0f);
					}
				}
				DYLog.Log(string.Concat((object)_owner.ActorID, (object)"回血：", (object)Compat.F2S(-harm)));
				if (_config.HarmValue <= -1.0f)
				{
					_ownerAttriComponent.RecoverHp(-harm, false);
				}
				else
				{
					float maxHp = _ownerAttriComponent.Get((AttriType)2);
					_ownerAttriComponent.RecoverHp(-(harm * maxHp), false);
					if ((int)_ownerAttriComponent.Get((AttriType)0x65) == 100)
					{
						OnBuffVanish();
					}
				}
			}
		}
		else
		{
			if ((int)casterAttri.Get((AttriType)0x3f) == 4)
			{
				float rune1 = _caster.Player.MyRuneDic.GetValue(0x15, 0.0f);
				float rune2 = _caster.Player.NewMyRune.GetValue(0x19, 0.0f);
				harm = harm * (rune1 / 100.0f + 1.0f) * (rune2 / 100.0f + 1.0f);
			}
			if (!(1.0f <= _config.HarmValue))
			{
				float maxHp = _ownerAttriComponent.Get((AttriType)2);
				harm = harm * maxHp;
			}
			DamageSource ds = new DamageSource(_caster, 0.0f, harm, _config.HarmType, (eDamageType)2);
			_owner.OnActorUnderAttackEvent(ds);
		}
	}

	// RVA 0xD3A904
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		RemoveAttri();
		if (_config.SummonID == 0)
		{
			return;
		}
		// PORT-CHECK: pseudo-C shows Battle.AddActor(ActorType.Creature, ...) inlined (same body as RVA 0xC031F8); the position and creation args below match that inlined code
		Vector3 p = _owner.Transform.Position;
		_owner.Battle.AddActor(ActorType.Creature, p, _owner.Player, _config.SummonID, _owner.MyBattleLine, CreateActorType.Normal);
	}

	// RVA 0xD39328
	public BuffNoraml()
	{
		throw null;
	}
}
