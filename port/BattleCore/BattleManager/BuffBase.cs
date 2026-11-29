
namespace BattleManager;

public abstract class BuffBase
{
	public float _perTimer;

	public float _totalTimer;

	protected int _id;

	protected Actor _owner;

	protected Actor _caster;

	protected DataBuff _config;

	protected bool _isDead;

	protected bool _isRemoveAttri;

	protected int _maxCount;

	protected AttriComponent _ownerAttriComponent;

	protected float _changedDuration;

	protected float _effectTime;

	protected bool _isApply;

	protected bool _hasStun;

	public int[] BuffEffects
	{
		// RVA 0xD38324
		get
		{
			return _config.UseEffect;
		}
	}

	public bool Dead
	{
		// RVA 0xD38350
		get
		{
			return _isDead;
		}
	}

	public int ID
	{
		// RVA 0xD306DC
		get
		{
			return _id;
		}
	}

	public int MaxCount
	{
		// RVA 0xD38358
		get
		{
			return _maxCount;
		}
	}

	public Actor Caster
	{
		// RVA 0xD38360
		get
		{
			return _caster;
		}
	}

	// RVA 0xD37A40
	public virtual void OnInit(Actor owner, Actor caster, DataBuff config, float durationTime)
	{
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

	// RVA 0xD370B4
	public virtual void OnApply()
	{
		AddAttri();
	}

	// RVA 0xD38368
	public virtual void OnRevertBuff()
	{
		// empty in the original
	}

	// RVA 0xD374B0
	public virtual void OnBuffVanish()
	{
		if (_isDead)
		{
			return;
		}
		_isDead = true;
		if (_config.UseEffect[0] != 0 || _config.ChangeRGB)
		{
			_owner.OnActorBuffChgEventHandler(_owner.ActorID, _id, -1f);
		}
		DYLog.Log(string.Concat(_config.Name, (object)_owner.ActorID, "消失"));
	}

	// RVA 0xD37208
	public virtual void Update(float deltaTime)
	{
		if (!_isDead)
		{
			Actor caster = _caster;
			_perTimer = _perTimer + deltaTime;
			_totalTimer = _totalTimer + deltaTime;
			_effectTime = _effectTime + deltaTime;
			float atkCount = caster.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.buffAtkCount);
			bool doApply = false;
			if (_config.BuffEffectTime <= _effectTime)
			{
				if (_config.BuffEffectTime != 0f && !_isApply)
				{
					_isApply = true;
					doApply = true;
				}
			}
			if (doApply)
			{
				OnApply();
				return;
			}
			if (_changedDuration != -1f && _changedDuration < _totalTimer)
			{
				_perTimer = 0f;
				_totalTimer = 0f;
				OnBuffVanish();
			}
			if (_config.BuffAtkCount != 0)
			{
				if (_config.BuffAtkCount < (int)atkCount)
				{
					OnBuffVanish();
				}
			}
			if (0f < _config.BuffInterval)
			{
				if (_config.BuffInterval < _perTimer && !_isDead)
				{
					_perTimer = 0f;
					DYLog.Log("BUFF间隔生效");
					OnApply();
					return;
				}
			}
		}
	}

	// RVA 0xD383B4
	protected virtual void AddAttri()
	{
		for (int i = 0; i < _config.AddAttri.Length; i++)
		{
			if (_config.AddAttri[i] != 0)
			{
				int attri;
				float val;
				if (!_config.IsBaseAttri)
				{
					if (_config.AddAttri[i] != 0x7a)
					{
						attri = _config.AddAttri[i];
						val = _config.AddNum[i];
					}
					else
					{
						float runeValue = _caster.Player.NewMyRune.GetValue(0x24, 0f);
						val = -runeValue;
						attri = 0x6d;
					}
				}
				else
				{
					attri = _config.AddAttri[i];
					if (_config.AddAttri[i] < 0x65)
					{
						_ownerAttriComponent.GetRawData((AttriType)attri);
						attri = _config.AddAttri[i];
						val = _config.AddNum[i];
					}
					else
					{
						float raw = _ownerAttriComponent.GetRawData((AttriType)(attri - 100));
						float num = _config.AddNum[i];
						attri = _config.AddAttri[i] - 100;
						val = (raw * num) / 100f;
					}
				}
				_ownerAttriComponent.Add((AttriType)attri, val);
			}
		}
	}

	// RVA 0xD38758
	protected virtual void RemoveAttri()
	{
		if (!_isRemoveAttri)
		{
			_isRemoveAttri = true;
			for (int i = 0; i < _config.AddAttri.Length; i++)
			{
				if (_config.AddAttri[i] != 0)
				{
					if (_config.AddAttri[i] != 0x5c)
					{
						int attri;
						float val;
						int cfgAttri = _config.AddAttri[i];
						if (!_config.IsBaseAttri)
						{
							if (cfgAttri != 0x7a)
							{
								attri = _config.AddAttri[i];
								val = -_config.AddNum[i];
							}
							else
							{
								val = _caster.Player.NewMyRune.GetValue(0x24, 0f);
								attri = 0x6d;
							}
						}
						else
						{
							attri = _config.AddAttri[i];
							if (cfgAttri < 0x65)
							{
								_ownerAttriComponent.GetRawData((AttriType)attri);
								attri = _config.AddAttri[i];
								val = -_config.AddNum[i];
							}
							else
							{
								float raw = _ownerAttriComponent.GetRawData((AttriType)(attri - 100));
								float num = _config.AddNum[i];
								attri = _config.AddAttri[i] - 100;
								val = (raw * num) / -100f;
							}
						}
						_ownerAttriComponent.Add((AttriType)attri, val);
					}
				}
			}
		}
	}

	// RVA 0xD37720
	protected void stun()
	{
		_owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
		_owner.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.stun, 1f);
		if (_hasStun)
		{
			return;
		}
		// PORT-CHECK: pseudo-C shows an inlined AttriComponent.Add(0xA0 stunNum, 1.0) (old/new compare + OnActorAttriChgEventHandler); Add itself also does the same
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add(AttriType.stunNum, 1f);
	}

	// RVA 0xD38B5C
	protected void sleep()
	{
		_owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
		_owner.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		// inlined AttriComponent.Set(sleep, 1f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.sleep, 1f);
	}

	// RVA 0xD38CCC
	protected void hide()
	{
		_owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
		_owner.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		// inlined AttriComponent.Set(hide, 1f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.hide, 1f);
	}

	// RVA 0xD38E3C
	protected void petrified()
	{
		_owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
		_owner.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		// inlined AttriComponent.Set(petrified, 1f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.petrified, 1f);
	}

	// RVA 0xD38FAC
	protected void revertHide()
	{
		// inlined AttriComponent.Set(hide, 0f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.hide, 0f);
	}

	// RVA 0xD39030
	protected void revertPetrified()
	{
		// inlined AttriComponent.Set(petrified, 0f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.petrified, 0f);
	}

	// RVA 0xD3790C
	protected void revertStun()
	{
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add(AttriType.stunNum, -1f);
		if (0f < _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get(AttriType.stunNum))
		{
			return;
		}
		// inlined AttriComponent.Set(stun, 0f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.stun, 0f);
	}

	// RVA 0xD390B4
	protected void revertSleep()
	{
		// inlined AttriComponent.Set(sleep, 0f)
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set(AttriType.sleep, 0f);
	}

	// RVA 0xD3763C
	protected BuffBase()
	{
		// empty in the original
	}
}
