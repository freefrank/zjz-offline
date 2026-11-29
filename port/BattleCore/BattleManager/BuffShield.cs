
namespace BattleManager;

public class BuffShield : BuffBase
{
	// RVA 0xD3AED0
	public override void Update(float deltaTime)
	{
		if (!_isDead)
		{
			float duration = _changedDuration;
			float total = _totalTimer + deltaTime;
			_totalTimer = total;
			if (duration != -1f && duration < total)
			{
				_totalTimer = 0f;
				OnBuffVanish();
			}
			float v = 0f;
			// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < _config.AddAttri.Length
			for (int i = 0; i < _config.AddAttri.Length; i++)
			{
				int eType = _config.AddAttri[i];
				if (eType != 0)
				{
					v = _ownerAttriComponent.Get((AttriType)eType);
				}
			}
			if (v <= 1f)
			{
				OnBuffVanish();
			}
		}
	}

	// RVA 0xD3B014
	public override void OnBuffVanish()
	{
		// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < _config.AddAttri.Length
		for (int i = 0; i < _config.AddAttri.Length; i++)
		{
			int eType = _config.AddAttri[i];
			if (eType != 0)
			{
				_ownerAttriComponent.Set((AttriType)eType, 0f);
			}
		}
		if (_isDead)
		{
			return;
		}
		_isDead = true;
		if (_config.UseEffect[0] != 0 || _config.ChangeRGB)
		{
			_owner.OnActorBuffChgEventHandler(_owner.ActorID, _id, -1f);
		}
		DYLog.Log(_config.Name + _owner.ActorID.ToString() + "消失");
	}

	// RVA 0xD3A3A8
	public BuffShield()
	{
		throw null;
	}
}
