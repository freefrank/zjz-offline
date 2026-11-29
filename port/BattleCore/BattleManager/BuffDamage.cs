
namespace BattleManager;

public class BuffDamage : BuffAureole
{
	// RVA 0xD39E58
	public override void OnApply()
	{
		DYLog.Log("造成伤害");
		AddAttri();
		float harm = _config.HarmValue;
		AttriComponent casterAttr = _caster.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (_config.HarmValue <= 0f)
		{
			if (_config.HarmValue < 0f)
			{
				if ((int)casterAttr.Get((AttriType)0x3f) == 4)
				{
					float runeHeal = _caster.Player.MyRuneDic.GetValue(0x1f, 0f);
					if (runeHeal != 0f)
					{
						harm = harm * (runeHeal / 100f + 1f);
					}
				}
				DYLog.Log(_owner.ActorID.ToString() + "回血：" + Compat.F2S(harm));
				_ownerAttriComponent.RecoverHp(-harm, false);
			}
			return;
		}
		if ((int)casterAttr.Get((AttriType)0x3f) == 4)
		{
			float runeA = _caster.Player.MyRuneDic.GetValue(0x15, 0f);
			float runeB = _caster.Player.NewMyRune.GetValue(0x19, 0f);
			harm = harm * (runeA / 100f + 1f) * (runeB / 100f + 1f);
		}
		// PORT-CHECK: Ghidra shows AttriComponent.TakenDamage (RVA 0xBF6190) inlined here on _ownerAttriComponent; the body matches the translated 0xBF6190 step by step, so it is written as the call.
		DamageSource source = new DamageSource(_caster, 0f, harm, _config.HarmType, (eDamageType)2);
		_ownerAttriComponent.TakenDamage(source);
	}

	// RVA 0xD3A1D8
	public override void Update(float deltaTime)
	{
		bool active = CheckActive();
		if (!active)
		{
			OnBuffVanish();
		}
		float changed = _changedDuration;
		float newTotal = _totalTimer + deltaTime;
		_perTimer = _perTimer + deltaTime;
		_totalTimer = newTotal;
		if (changed != -1f && changed < newTotal)
		{
			DYLog.Log(Compat.F2S(newTotal) + "时间" + Compat.F2S(_perTimer));
			_totalTimer = 0f;
			OnBuffVanish();
		}
		if (0f < _config.BuffInterval)
		{
			if (_config.BuffInterval < _perTimer)
			{
				_perTimer = 0f;
				DYLog.Log("BUFF间隔生效");
				OnApply();
			}
		}
	}

	// RVA 0xD3A344
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		RemoveAttri();
	}

	// RVA 0xD3A370
	public BuffDamage()
	{
		throw null;
	}
}
