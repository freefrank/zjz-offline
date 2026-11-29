using System.Collections.Generic;

namespace BattleManager;

public class SkillBase
{
	public int SkillLevel;

	public int JibanSkillID;

	public Actor DamnedBloodOwner;

	public DataSkill _data;

	public DataSkillCondition _triggerCondition;

	public DataTarget _targetCfg;

	public Actor MarkActor;

	public List<Actor> FriendList;

	protected int _castCount;

	protected List<Actor> _skillTargetList;

	protected Actor _owner;

	protected Actor _trueOwner;

	protected float _targetRange;

	protected bool _isCoolDown;

	protected AttriComponent _attriComponent;

	protected SkillComponent _skillComponent;

	protected int _spacialValue;

	protected int _hurtValue;

	protected float _curCDTime;

	protected int _magicBottonIndex;

	protected int _checkProble;

	public Actor Owner
	{
		// RVA 0x112933C
		get
		{
			return _owner;
		}
		// RVA 0x1129344
		set
		{
			_owner = value;
		}
	}

	public bool IsCoolDown
	{
		// RVA 0x112934C
		get
		{
			return _isCoolDown;
		}
		// RVA 0x1129354
		set
		{
			_isCoolDown = value;
		}
	}

	public float CurCDTime
	{
		// RVA 0x1129360
		get
		{
			return _curCDTime;
		}
		// RVA 0x1129368
		set
		{
			_curCDTime = value;
		}
	}

	public int SpacialValue
	{
		// RVA 0x1129370
		get
		{
			return _spacialValue;
		}
		// RVA 0x1129378
		set
		{
			_spacialValue = value;
		}
	}

	public int MagicBottonIndex
	{
		// RVA 0x1129380
		get
		{
			return _magicBottonIndex;
		}
		// RVA 0x1129388
		set
		{
			_magicBottonIndex = value;
		}
	}

	public int CheckProble
	{
		// RVA 0x1129390
		get
		{
			return _checkProble;
		}
		// RVA 0x1129398
		set
		{
			_checkProble = value;
		}
	}

	public int TriggerType
	{
		// RVA 0x11293A0
		get
		{
			return _triggerCondition.TriggerType;
		}
	}

	public Actor TrueOwner
	{
		// RVA 0x11293CC
		get
		{
			return _trueOwner;
		}
		// RVA 0x11293D4
		set
		{
			_trueOwner = value;
		}
	}

	// RVA 0x11293DC
	public void Init(int skillId, Actor owner)
	{
		_owner = owner;
		_attriComponent = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		_skillComponent = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		_data = DataBaseConfig<SkillConfig>.Instance.GetData(skillId);
		_triggerCondition = DataBaseConfig<SkillConditionConfig>.Instance.GetData(_data.Id);
		_checkProble = _triggerCondition.CheckProble;
		if (_data.AddCritRate)
		{
			int baseProble = _checkProble;
			float runeV = _owner.Player.NewMyRune.GetValue<int, float>(6, 0f);
			_checkProble = baseProble + (int)runeV;
		}
		float atkType = _attriComponent.Get((AttriType)0x3f);
		_targetCfg = DataBaseConfig<TargetConfig>.Instance.GetData(_data.Id);
		float rune = owner.Player.MyRuneDic.GetValue<int, float>(0x13, 0f);
		if ((int)atkType == 4 && rune != 0f)
		{
			float oldRange = _targetCfg.CheckRange;
			float k = rune / 100f + 1f;
			// FP-ORDER: (k * (k * oldRange))
			_targetCfg.CheckRange = k * (k * oldRange);
		}
		_data.TargetRange = _targetCfg.CheckRange;
	}

	// RVA 0x11299BC
	public virtual bool CheckCondition(params object[] args)
	{
		float mana = _attriComponent.Get((AttriType)4);
		if (_triggerCondition.MaxCastCount != -1)
		{
			if (_triggerCondition.MaxCastCount <= _castCount)
			{
				return false;
			}
		}
		if (!_isCoolDown)
		{
			if (_triggerCondition.Mana <= (float)(int)mana)
			{
				GetTarget(args);
				if (_triggerCondition.TriggerType == 6)
				{
					Actor a0 = (Actor)args[0];
					if (a0 != null)
					{
						if (a0.DataID == 1000)
						{
							if (_data.Id == 0x35984)
							{
								return false;
							}
							if (_data.Id == 0x38094)
							{
								return false;
							}
							if (_data.Id == 0x3a7a4)
							{
								return false;
							}
							if (_data.Id == 0x3f81c)
							{
								return false;
							}
						}
					}
					if (_owner.DataID == 0x7a0)
					{
						return false;
					}
					if (_owner.DataID == 0xb88)
					{
						return false;
					}
					if (_owner.DataID == 0xb8a)
					{
						return false;
					}
					if (_owner.DataID == 0xb8d)
					{
						return false;
					}
					if (_owner.DataID == 0x177c)
					{
						return false;
					}
				}
				if (_triggerCondition.TriggerType == 5)
				{
					if (1 < args.Length)
					{
						_hurtValue = (int)args[1];
						float hurtLimit = _attriComponent.Get((AttriType)0x5a);
						if (_hurtValue < (int)hurtLimit)
						{
							return false;
						}
					}
				}
				if (checkCouldCast())
				{
					readyCast();
				}
				return true;
			}
		}
		return false;
	}

	// RVA 0x1129D74
	public virtual void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		int targetType = _targetCfg.TargetType;
		if (((uint)targetType & 0xfffffffe) != 8)
		{
			ChooseTarget.ChooseDetailTargetHandler handler = ChooseTarget.ChooseDetailDic[(eTargetDetailType)targetType];
			handler(ref _skillTargetList, _owner, _targetCfg, System.Array.Empty<string>());
			return;
		}
		// PORT-CHECK: the decompiler output after the il2cpp_throw_null_reference / _Unwind_Resume block is landing-pad noise; only the main path is ported
		if (args[0] == null)
		{
			return;
		}
		Actor cand = (Actor)args[0];
		AttriComponent candAttri = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float candType = candAttri.Get((AttriType)0x3f);
		if (candType == 4f)
		{
			return;
		}
		bool attriOk;
		if (!_targetCfg.IsCheck)
		{
			attriOk = true;
		}
		else
		{
			attriOk = ChooseTarget.CheckAttri(cand, _targetCfg.AttriID, _targetCfg.CheckCon, _targetCfg.AttriValue);
		}
		float spellImmu = candAttri.Get((AttriType)0x34);
		float invincible = candAttri.Get((AttriType)0x33);
		float unTargetable = candAttri.Get((AttriType)0x3d);
		bool immuOk;
		if ((int)spellImmu == 1)
		{
			immuOk = _targetCfg.IsAtkSpellImmu;
		}
		else
		{
			immuOk = true;
		}
		if ((int)invincible == 1)
		{
			immuOk = immuOk & _targetCfg.IsAtkInvincibility;
		}
		if (!(attriOk & (int)unTargetable != 1 & immuOk))
		{
			return;
		}
		_skillTargetList.Add(cand);
	}

	// RVA 0x112A1A0
	public virtual void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		ChooseSkillType.ChooseSkillTypeHandler skillHandler = ChooseSkillType.ChooseSkillDic[(eSkillType)_data.SkillType];
		skillHandler(_owner, _skillTargetList, _data, args);
	}

	// RVA 0x112A290
	public virtual void Update(float deltaTime)
	{
		if (_isCoolDown)
		{
			float left = _curCDTime - deltaTime;
			_curCDTime = left;
			if (left <= 0.0001f)
			{
				_isCoolDown = false;
				_curCDTime = 0f;
			}
		}
	}

	// RVA 0x112A2C4
	public float GetCurCD()
	{
		return _curCDTime;
	}

	// RVA 0x112A2CC
	public int GetCastCount()
	{
		return _castCount;
	}

	// RVA 0x112A2D4
	protected virtual bool checkCouldCast()
	{
		// PORT-CHECK: decompiled output lost the loop bounds and several break targets; loops reconstructed from the shapes of the sibling cases
		_003C_003Ec__DisplayClass51_0 closure = new _003C_003Ec__DisplayClass51_0();
		if (_skillTargetList.Count == 0)
		{
			return false;
		}
		closure.triCon = _triggerCondition;
		bool probOk;
		switch (closure.triCon.CheckType)
		{
			case 1:
			{
				int v1 = (int)_attriComponent.Get((AttriType)0x28);
				probOk = false;
				if (v1 != 0)
				{
					int c1 = _checkProble;
					int q1 = 0;
					if (c1 != 0)
					{
						q1 = v1 / c1;
					}
					probOk = v1 == q1 * c1;
				}
				break;
			}
			case 2:
			{
				int roll = _owner.Battle.random.Range(0, 100);
				probOk = roll <= _checkProble;
				break;
			}
			case 3:
			{
				int v3 = (int)_attriComponent.Get((AttriType)0x29);
				probOk = false;
				if (v3 != 0)
				{
					int c3 = _checkProble;
					int q3 = 0;
					if (c3 != 0)
					{
						q3 = v3 / c3;
					}
					if (v3 == q3 * c3)
					{
						_attriComponent.Set((AttriType)0x29, 0f);
						probOk = true;
					}
				}
				break;
			}
			case 4:
			{
				int v4 = (int)_attriComponent.Get((AttriType)0x54);
				if (v4 == 0)
				{
					probOk = false;
				}
				else
				{
					int c4 = _checkProble;
					int q4 = 0;
					if (c4 != 0)
					{
						q4 = v4 / c4;
					}
					probOk = v4 == q4 * c4;
				}
				break;
			}
			default:
				probOk = true;
				break;
		}
		System.Func<Actor, bool> check = new System.Func<Actor, bool>(closure._003CcheckCouldCast_003Eb__0);
		bool detailOk;
		if (!closure.triCon.IsNeedDetail)
		{
			detailOk = true;
		}
		else
		{
			detailOk = false;
			switch (closure.triCon.CheckTargetType)
			{
				case 1:
				{
					Actor t1 = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
					detailOk = check(t1);
					break;
				}
				case 2:
					detailOk = check(_owner);
					break;
				case 3:
				{
					List<Actor> allies3 = _owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Allies;
					int matched = 0;
					for (int i3 = 0; i3 < allies3.Count; i3++)
					{
						Actor ally3 = allies3[i3];
						if (closure.triCon.CheckRange <= 0f || CheckInRange(ally3))
						{
							bool ok3 = check(ally3);
							matched = matched + (ok3 ? 1 : 0);
						}
					}
					detailOk = 0 < matched;
					break;
				}
				case 5:
				{
					int structId = closure.triCon.CheckAttribute[0];
					int structCon = closure.triCon.CheckCon[0];
					float structNum = closure.triCon.CheckNumber[0];
					int structCount = _owner.Player.StructureNum.GetValue<int, int>(structId, 0);
					DYLog.Log(string.Concat((object)structId, "建筑数量：", (object)structCount));
					if (structCon == -1)
					{
						detailOk = (float)structCount <= structNum;
					}
					else if (structCon == 0)
					{
						detailOk = structNum == (float)structCount;
					}
					else if (structCon == 1)
					{
						detailOk = structNum <= (float)structCount;
					}
					break;
				}
				case 6:
				{
					// PORT-CHECK: first-iteration actor in the pseudo-C is an uninitialised var (owner); loop exit/true-break reconstructed (any matching target -> true)
					List<Actor> targets6 = _owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Targets;
					for (int i6 = 0; i6 < targets6.Count; i6++)
					{
						Vector3 d6 = _owner.Transform.Position - targets6[i6].Transform.Position;
						float dist6 = d6.Length();
						int con6 = closure.triCon.CheckCon[0];
						if (con6 == 1)
						{
							if (closure.triCon.CheckNumber[0] <= dist6)
							{
								detailOk = true;
								break;
							}
						}
						else if (con6 == 0)
						{
							if (dist6 == closure.triCon.CheckNumber[0])
							{
								detailOk = true;
								break;
							}
						}
						else if (con6 == -1)
						{
							if (dist6 <= closure.triCon.CheckNumber[0])
							{
								detailOk = true;
								break;
							}
						}
					}
					break;
				}
				case 8:
				{
					Vector3 d8 = _owner.Transform.Position - _skillTargetList[0].Transform.Position;
					float dist8 = d8.Length();
					int con8 = closure.triCon.CheckCon[0];
					if (con8 == 1)
					{
						detailOk = closure.triCon.CheckNumber[0] <= dist8;
					}
					else if (con8 == 0)
					{
						detailOk = dist8 == closure.triCon.CheckNumber[0];
					}
					else if (con8 == -1)
					{
						detailOk = dist8 <= closure.triCon.CheckNumber[0];
					}
					break;
				}
				case 9:
				{
					List<Actor> allies9 = _owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Allies;
					for (int i9 = 0; i9 < allies9.Count; i9++)
					{
						if (allies9[i9].DataID == _owner.DataID)
						{
							if (allies9[i9].ActorID != _owner.ActorID)
							{
								detailOk = true;
								break;
							}
						}
					}
					break;
				}
				default:
					break;
			}
		}
		return probOk & detailOk;
	}

	// RVA 0x11291D4
	public bool CheckInRange(Actor _caster)
	{
		Vector3 diff = _owner.Transform.Position - _caster.Transform.Position;
		float len = diff.Length();
		return len <= _triggerCondition.CheckRange;
	}

	// RVA 0x1127924
	protected void readyCast()
	{
		if (!_data.IsNeedSwing)
		{
			onExcute();
			return;
		}
		_skillComponent.NextSkill = null;
		_skillComponent.NextSkill = (System.Action)System.Delegate.Combine(_skillComponent.NextSkill, new System.Action(_003CreadyCast_003Eb__53_0));
		AIComponent ai = _owner.GetComponent<AIComponent>(ComponentType.AIComponent);
		FiniteStateMachine fsm = ai.FSM;
		fsm.HandlerMessage(new CastSkillMessage(_owner, _data.Id));
		if (_data.EffectMe != 0)
		{
			_owner.OnActorCreateEffectEvent(_owner.ActorID, _data.EffectMe, _owner.Transform.Position, 0f);
		}
	}

	// RVA 0x112B028
	protected virtual void onExcute()
	{
		int tt = _targetCfg.TargetType;
		if (tt == 1 || tt == 0xb || _targetCfg.TargetNum == 1)
		{
			if (_data.IsNeedSwing || _triggerCondition.TriggerType == 3)
			{
				bool refocus = false;
				if (_skillTargetList.Count > 0)
				{
					if (_skillTargetList[0].Dead)
					{
						refocus = true;
					}
				}
				if (!refocus && _skillTargetList.Count > 0)
				{
					if (!CheckRejectBuff(_skillTargetList[0], _targetCfg))
					{
						refocus = true;
					}
				}
				if (refocus)
				{
					AttackComponent atk = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent);
					Actor sensed = atk.CanSenseTarget(null);
					// inlined AttackComponent.SetTarget (same body in pseudo-C)
					atk.SetTarget(sensed);
					return;
				}
			}
		}
		if (((uint)tt & 0xfffffffe) != 8)
		{
			// PORT-CHECK: loop condition lost in pseudo-C; assumed i < Count with unconditional i++ (no i-- after RemoveAt)
			for (int i = 0; i < _skillTargetList.Count; i++)
			{
				if (_skillTargetList[i].Dead)
				{
					_skillTargetList.RemoveAt(i);
				}
			}
		}
		if (_data.RuneBuffId[0] != 0)
		{
			for (int i = 0; i < _skillTargetList.Count; i++)
			{
				// PORT-CHECK: inner loop bound lost; assumed j < RuneBuffId.Length
				for (int j = 0; j < _data.RuneBuffId.Length; j++)
				{
					BuffComponent buffComp = _skillTargetList[i].GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buffComp.AddBuff(_owner, _data.RuneBuffId[j], 0f);
				}
			}
		}
		SetCDAfterSkillExcute();
		Excute(System.Array.Empty<string>());
		if (_data.IsNeedSwing)
		{
			return;
		}
		if (_data.EffectMe == 0)
		{
			return;
		}
		_owner.OnActorCreateEffectEvent(_owner.ActorID, _data.EffectMe, _owner.Transform.Position, 0f);
	}

	// RVA 0x112B728
	protected virtual void SetCDAfterSkillExcute()
	{
		if (0f < _triggerCondition.CD)
		{
			_isCoolDown = true;
			float baseCd = _triggerCondition.CD;
			float cdReduce = _attriComponent.Get((AttriType)0x40);
			float cd = baseCd * (100f - cdReduce) * 0.01f;
			if (cd <= 0.1f)
			{
				cd = 0.1f;
			}
			_curCDTime = cd;
			if (cd <= 1000f)
			{
				MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
				ev.eventType = 0x39;
				ev.id = _owner.ActorID;
				ev.iArg1 = _data.Id;
				ev.fArg2 = _curCDTime;
				_owner.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
			}
		}
	}

	// RVA 0x112B5B4
	private static bool CheckRejectBuff(Actor target, DataTarget con)
	{
		if (con.RejectBuff.Length != 0)
		{
			if (con.RejectBuff[0] != 0)
			{
				BuffComponent buff = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				if (buff != null)
				{
					// PORT-CHECK: dictionary var is uninitialised in pseudo-C; BuffCount (same field CheckKickBuff reads) assumed; loop bound assumed RejectBuff.Length
					for (int i = 0; i < con.RejectBuff.Length; i++)
					{
						int cnt = buff.BuffCount.GetValue<int, int>(con.RejectBuff[i], 0);
						if (0 < cnt)
						{
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	// RVA 0x11254B0
	public SkillBase()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// RVA 0x112B944
	private void _003CreadyCast_003Eb__53_0()
	{
		onExcute();
	}

	// @@new SkillBase: // compiler-generated closure of checkCouldCast (RVAs 0x112B010 ctor, 0x112B950 b__0)
	// compiler-generated closure of checkCouldCast (RVAs 0x112B010 ctor, 0x112B950 b__0)
	// PORT-CHECK: skeleton has no closure class; if another batch's NEW already declares _003C_003Ec__DisplayClass51_0, keep only one (field: triCon)
	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public DataSkillCondition triCon;

		public _003C_003Ec__DisplayClass51_0()
		{
		}

		public bool _003CcheckCouldCast_003Eb__0(Actor o)
		{
			AttriComponent attri = o.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			for (int i = 0; i < triCon.CheckAttribute.Length; i++)
			{
				int eType = triCon.CheckAttribute[i];
				int con = triCon.CheckCon[i];
				float num = triCon.CheckNumber[i];
				if (con == 1)
				{
					float v = attri.Get((AttriType)eType);
					if (v <= num)
					{
						return false;
					}
				}
				else if (con == 0)
				{
					float v = attri.Get((AttriType)eType);
					if (v != num)
					{
						return false;
					}
				}
				else
				{
					if (con != -1)
					{
						return false;
					}
					float v = attri.Get((AttriType)eType);
					if (num <= v)
					{
						return false;
					}
				}
			}
			return true;
		}
	}
	// @@end
}
