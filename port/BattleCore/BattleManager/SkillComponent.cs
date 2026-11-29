using System;
using System.Collections.Generic;

namespace BattleManager;

public class SkillComponent : ActorComponent
{
	public delegate bool SkillTriggerHandler(params object[] args);

	public Dictionary<int, SkillBase> UnitAllSkills;

	public Dictionary<int, Timer> SkillTimer;

	private SkillTriggerHandler[] _skillArray;

	private const int BATTLECRY = 1;

	private const int BEFORE_SWING = 2;

	private const int AFTER_TAKEDMG = 3;

	private const int BEFORE_HURT = 4;

	private const int AFTER_HURT = 5;

	private const int DEAD_CRY = 6;

	private const int AUREOLE = 8;

	private const int DOKILL = 7;

	private const int CLICKRELEASE = 9;

	private const int SPRELEASE = 10;

	private float rawFrontSwing;

	private float rawTotalSwing;

	public float FrontSwing
	{
		// RVA 0x112BB78
		get
		{
			return rawFrontSwing;
		}
	}

	public float TotalSwing
	{
		// RVA 0x112BB80
		get
		{
			return rawTotalSwing;
		}
	}

	public Action NextSkill
	{
		// RVA 0x112B020
		get
		{
			return _NextSkill_k__BackingField;
		}
		// RVA 0x112B018
		set
		{
			_NextSkill_k__BackingField = value;
		}
	}

	public Action ProjectileSkill
	{
		// RVA 0x112BB88
		get
		{
			return _ProjectileSkill_k__BackingField;
		}
		// RVA 0x112BB90
		set
		{
			_ProjectileSkill_k__BackingField = value;
		}
	}

	public Vector3 RealPos
	{
		// RVA 0x112BB98
		get
		{
			return _RealPos_k__BackingField;
		}
		// RVA 0x112BBA4
		set
		{
			_RealPos_k__BackingField.X = value.X;
			_RealPos_k__BackingField.Y = value.Y;
			_RealPos_k__BackingField.Z = value.Z;
		}
	}

	// RVA 0x112BBB0
	public override void Init()
	{
		DataUnit unitData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		rawFrontSwing = unitData.CastPt;
		unitData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		rawTotalSwing = unitData.CastBsw + rawFrontSwing;
		unitData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		AddSkills(unitData.AbilList);
		// the pseudo-C has bindActorEvent() inlined here
		bindActorEvent();
	}

	// RVA 0x1126528
	public void AddSkills(int[] skillIds)
	{
		for (int i = 0; i < skillIds.Length; i++)
		{
			int id = skillIds[i];
			if (id == 0)
			{
				continue;
			}
			if (UnitAllSkills.ContainsKey(skillIds[i]))
			{
				continue;
			}
			DataUnit unitData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
			if (unitData.ID == 1000)
			{
				SkillBase skill = SkillFactory.CreateGeneralSkill(skillIds[i]);
				skill.SkillLevel = 1;
				skill.Init(skillIds[i], _actor);
				if (skill._triggerCondition.TriggerType == 8)
				{
					// PORT-CHECK: original stores into slot 9 (not 8) although the test is TriggerType == 8
					_skillArray[9] += skill.CheckCondition;
				}
				UnitAllSkills.Add(skillIds[i], skill);
				if (skill._data.IsPassive)
				{
					Player player = _actor.Player;
					player.PassiveSkillID.Add(skill._data.Id, 0);
					List<int> skillList = new List<int>();
					if (_actor.Battle.PlayerSkillInfo.TryGetValue(_actor.Player.ID, out skillList))
					{
						skillList.Add(skill._data.Id);
						_actor.Battle.SyncPlayerSkillInfo();
					}
					if (skill._data.RealTime)
					{
						Battle battle = _actor.Battle;
						List<Actor> lineActors = battle.GetBattleLineActors(_actor.Player.PlayerBattleLine, _actor.Player.MyGroup);
						// PORT-CHECK: the loop exit was lost by the decompiler; assumed i < Count
						for (int j = 0; j < lineActors.Count; j++)
						{
							Actor a = lineActors[j];
							a.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddPassiveSkills(skill._data.Id);
						}
					}
				}
			}
			else
			{
				SkillBase skill = SkillFactory.CreateSkill(skillIds[i]);
				if (skill == null)
				{
					DYLog.Error(string.Concat("SkillFactory not has skill ID:     ", (object)skillIds[i]));
					return;
				}
				skill.Init(skillIds[i], _actor);
				_skillArray[skill._triggerCondition.TriggerType] += skill.CheckCondition;
				if (id == 0x340F1)
				{
					_skillArray[1] += skill.CheckCondition;
				}
				UnitAllSkills.Add(skillIds[i], skill);
			}
		}
		// PORT-CHECK: outer loop exit was lost by the decompiler; assumed i < skillIds.Length
	}

	// RVA 0x112C324
	public void AddPassiveSkills(int skillId)
	{
		DataSkill data = DataBaseConfig<SkillConfig>.Instance.GetData(skillId);
		int key = data.AddSkillID;
		if (key != 0)
		{
			if (!UnitAllSkills.ContainsKey(key))
			{
				AttriComponent attri = _actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float openFlag = attri.Get((AttriType)0x3F);
				if (!data.OpeningEffect || (int)openFlag == 0)
				{
					int roll = _actor.Battle.random.Range(0, 100);
					int passiveCount = 0;
					if (_actor.Player.PassiveSkillID.TryGetValue(skillId, out passiveCount)
						&& (data.PassiveNumMax == -1 || passiveCount < data.PassiveNumMax)
						&& (!data.IsCheck || CheckAttri(_actor, data.AttriId, data.CheckCon, data.AttriValue))
						&& roll <= data.Probability)
					{
						Dictionary<int, int> passiveDic = _actor.Player.PassiveSkillID;
						int cur = passiveDic[skillId];
						passiveDic[skillId] = cur + 1;
						SkillBase skill = SkillFactory.CreateSkill(key);
						skill.Init(key, _actor);
						if (data.EffectMe != 0)
						{
							int actorID = _actor.ActorID;
							Vector3 pos = _actor.Transform.Position;
							_actor.OnActorCreateEffectEvent(actorID, data.EffectMe, pos, 0f);
						}
						if (skill._triggerCondition.TriggerType == 1)
						{
							skill.CheckCondition(null);
						}
						else
						{
							_skillArray[skill._triggerCondition.TriggerType] += skill.CheckCondition;
						}
						UnitAllSkills.Add(key, skill);
					}
				}
			}
		}
	}

	// RVA 0x112E5BC
	public bool CheckAttri(Actor actor, int[] attribute, int[] checkCon, float[] checkNum)
	{
		AttriComponent attri = actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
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
			i++;
		}
	}

	// RVA 0x112E8D0
	public bool UpgradeSkill(int skillID, ref int maxLevel)
	{
		SkillBase skill = null;
		if (!UnitAllSkills.TryGetValue(skillID, out skill))
		{
			return false;
		}
		GeneralSkill general = null;
		ResouceLackType lack = ResouceLackType.LackCastCount;
		if (skill != null)
		{
			general = (GeneralSkill)skill;
			int oldID = skill._data.Id;
			int nextID = skill._data.NextSkillID;
			if (nextID != 0)
			{
				DataSkill nextData = DataBaseConfig<SkillConfig>.Instance.GetData(nextID);
				int cost = nextData.CastGold;
				float discount = _actor.Player.MyRuneDic.GetValue(0x1B, 0f);
				if (discount != 0f)
				{
					cost = (int)((discount / -100f + 1f) * (float)cost);
				}
				discount = _actor.Player.NewMyRune.GetValue(0x15, 0f);
				cost = (int)((discount / -100f + 1f) * (float)cost);
				if (cost <= _actor.Player.MyGold)
				{
					skill.Init(nextID, _actor);
					if (skill._data.IsPassive)
					{
						Dictionary<int, int> passiveDic = _actor.Player.PassiveSkillID;
						passiveDic.Remove(oldID);
						passiveDic = _actor.Player.PassiveSkillID;
						passiveDic.Add(skill._data.Id, 0);
						List<int> skillList = new List<int>();
						if (_actor.Battle.PlayerSkillInfo.TryGetValue(_actor.Player.ID, out skillList))
						{
							skillList.Remove(oldID);
							skillList.Add(skill._data.Id);
							_actor.Battle.SyncPlayerSkillInfo();
						}
						if (skill._data.IsAllGroup)
						{
							_actor.Battle.UpgradeGroupSkill(oldID, skill._data.Id, _actor.Player.ID, skill._data.RealTime);
						}
						if (skill._data.RealTime)
						{
							List<Actor> lineActors = _actor.Battle.GetBattleLineActors(_actor.Player.PlayerBattleLine, _actor.Player.MyGroup);
							// PORT-CHECK: the loop exit was lost by the decompiler; assumed i < Count
							for (int i = 0; i < lineActors.Count; i++)
							{
								Actor a = lineActors[i];
								a.GetComponent<SkillComponent>(ComponentType.SkillComponent).RemoveASkill(oldID);
								a.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddPassiveSkills(skill._data.Id);
							}
						}
					}
					skill.SkillLevel = skill.SkillLevel + 1;
					_actor.Player.ChangeMyGold(-cost, (eGoldChange)0xD);
					Player p = _actor.Player;
					p.MyProductivity = p.MyProductivity + cost;
					p = _actor.Player;
					p.SkillProductivity = p.SkillProductivity + cost;
					if (skill._data.NextSkillID == 0)
					{
						maxLevel = 1;
						return true;
					}
					return true;
				}
				lack = ResouceLackType.LackGold;
			}
			else
			{
				lack = ResouceLackType.LackCastCount;
			}
		}
		general.SendShowLackTips(lack);
		return false;
	}

	// RVA 0x112F29C
	public void RemoveASkill(int skillID)
	{
		SkillBase skill = null;
		if (UnitAllSkills.TryGetValue(skillID, out skill))
		{
			_skillArray[skill._triggerCondition.TriggerType] -= skill.CheckCondition;
			UnitAllSkills.Remove(skillID);
		}
	}

	// RVA 0x112F4C0
	public override void Update(float deltaTime)
	{
		// PORT-CHECK: Mono's Dictionary bumps its version on Remove/Clear (InvalidOperationException during enumeration); .NET 10 does not
		foreach (SkillBase s in UnitAllSkills.Values)
		{
			s.Update(deltaTime);
		}
	}

	// RVA 0x112BCF4
	private void bindActorEvent()
	{
		// PORT-CHECK: the constructor target methods of the handler delegates are not visible in the pseudo-C; mapped by name/signature
		_actor.ActorBuildDoneEvent += onActorApperEvent;
		_actor.ActorBeforeSwingEvent += onActorBeforeSwingEvent;
		_actor.ActorAfterApplyDamageEvent += onActorAfterApplyDamageEvent;
		_actor.ActorBeforeHurtEvent += onActorBeforeHurtEvent;
		_actor.ActorAfterHurtEvent += onActorAfterHurtEvent;
		_actor.ActorAfterDeadEvent += onActorDeadEvent;
		_actor.ActorKillEvent += onActorKillEvent;
		_actor.ActorUpdateEvent += onAcotrUpdateEvent;
		// second ActorUpdateEvent handler (inlined Delegate.Combine on the backing field)
		_actor.ActorUpdateEvent += onGeneralSkillAcotrUpdateEvent;
	}

	// RVA 0x112F61C
	public void CastSkill()
	{
		if (_NextSkill_k__BackingField != null)
		{
			_NextSkill_k__BackingField();
		}
		_NextSkill_k__BackingField = null;
	}

	// RVA 0x112F64C
	public void CastProjectileSkill()
	{
		if (_ProjectileSkill_k__BackingField != null)
		{
			_ProjectileSkill_k__BackingField();
		}
		_ProjectileSkill_k__BackingField = null;
	}

	// RVA 0x112F67C
	private void onActorBeforeSwingEvent()
	{
		if (_skillArray[2] == null)
		{
			return;
		}
		SkillTriggerHandler handler = _skillArray[2];
		handler(Array.Empty<object>());
	}

	// RVA 0x112FEAC
	private void onActorAfterHurtEvent(Actor source, int damage)
	{
		if (_skillArray[5] != null)
		{
			SkillTriggerHandler handler = _skillArray[5];
			object[] args = new object[2];
			args[0] = source;
			args[1] = damage;
			handler(args);
		}
	}

	// RVA 0x1130048
	private void onActorBeforeApplyDamageEvent(DamageResult result)
	{
		// empty in the original
	}

	// RVA 0x113004C
	private void onActorAfterApplyDamageEvent(DamageResult result)
	{
		if (_skillArray[3] == null)
		{
			return;
		}
		SkillTriggerHandler handler = _skillArray[3];
		handler(Array.Empty<object>());
	}

	// RVA 0x1130124
	private void onActorBeforeHurtEvent(DamageSource source)
	{
		if (_skillArray[4] == null)
		{
			return;
		}
		SkillTriggerHandler handler = _skillArray[4];
		object[] args = new object[2];
		args[0] = source.Atker;
		args[1] = source;
		handler(args);
	}

	// RVA 0x11302C4
	private void onAcotrUpdateEvent(float delta)
	{
		if (_skillArray[8] != null)
		{
			SkillTriggerHandler handler = _skillArray[8];
			object[] args = new object[1];
			args[0] = delta;
			handler(args);
		}
	}

	// RVA 0x1130420
	private void onActorDeadEvent(Actor source)
	{
		if (_skillArray[6] == null)
		{
			return;
		}
		SkillTriggerHandler handler = _skillArray[6];
		object[] args = new object[1];
		args[0] = source;
		handler(args);
	}

	// RVA 0x1130558
	private void onActorApperEvent()
	{
		if (_skillArray[1] == null)
		{
			return;
		}
		SkillTriggerHandler handler = _skillArray[1];
		// the original passes a null args array
		handler((object[])null);
	}

	// RVA 0x11305F8
	private void onActorKillEvent(Actor deader)
	{
		if (_skillArray[7] == null)
		{
			return;
		}
		SkillTriggerHandler handler = _skillArray[7];
		object[] args = new object[1];
		args[0] = deader;
		handler(args);
	}

	// RVA 0x1130730
	private void onGeneralSkillAcotrUpdateEvent(float delta)
	{
		if (_skillArray[9] != null)
		{
			SkillTriggerHandler handler = _skillArray[9];
			object[] args = new object[3];
			args[0] = _actor.Player.ID;
			Vector3 pos = _actor.Transform.Position;
			args[1] = pos;
			args[2] = 0;
			handler(args);
		}
	}

	// RVA 0x11309B8
	public SkillComponent()
	{
		UnitAllSkills = new Dictionary<int, SkillBase>();
		SkillTimer = new Dictionary<int, Timer>();
		_skillArray = new SkillTriggerHandler[11];
	}

	// @@new SkillComponent: // backing fields of the auto-properties NextSkill / ProjectileSkill / RealPos (the skeleton declares only the properties)
	// backing fields of the auto-properties NextSkill / ProjectileSkill / RealPos (the skeleton declares only the properties)
	private Action _NextSkill_k__BackingField;
	private Action _ProjectileSkill_k__BackingField;
	private Vector3 _RealPos_k__BackingField;
	// @@end
}
