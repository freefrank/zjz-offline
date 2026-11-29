
namespace BattleManager;

public class StationTroopsSkill : GeneralSkill
{
	// RVA 0x1133140
	public override void Excute(params object[] args)
	{
		_castCount++;
		StationTroops(_owner, _data, args);
	}

	// RVA 0x1133160
	private void StationTroops(Actor owner, DataSkill skillData, params object[] args)
	{
		SkillBase coolSkill = null;
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.__4__this = this;
		closure.args = args;
		closure.skillData = skillData;
		closure.owner = owner;
		DYLog.Log("屯兵!!!!");
		DataBuff buffData = BuffConfig.Instance.GetData(closure.skillData.BuffId[0]);
		closure.timeSinceStart = 0f;
		float myRune = closure.owner.Player.MyRuneDic.GetValue(0x20, 0f);
		float newRune = closure.owner.Player.NewMyRune.GetValue(0x17, 0f);
		closure.newDuration = 0f;
		float duration = newRune + (myRune / 100f + 1f) * buffData.BuffDuration;
		closure.newDuration = duration;
		closure.owner.AddTimer(0.1f, (int)duration * 10 + -1, new OnTime(closure._003CStationTroops_003Eb__0));
		coolSkill = null;
		// PORT-CHECK: dictionary read at object offset 0x40 of SkillComponent; assumed UnitAllSkills (the only Dictionary<int, SkillBase>)
		SkillComponent generalSkills = closure.owner.Player.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (generalSkills.UnitAllSkills.TryGetValue(0xaae62, out coolSkill))
		{
			coolSkill.IsCoolDown = true;
			coolSkill.CurCDTime = _triggerCondition.CD;
		}
	}

	// RVA 0x1130E9C
	public StationTroopsSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}

	// @@new StationTroopsSkill: // compiler-generated closure of StationTroops (RVAs 0x11334FC ctor, 0x1133504 b__0)
	// compiler-generated closure of StationTroops (RVAs 0x11334FC ctor, 0x1133504 b__0)
	// PORT-CHECK: skeleton has no closure class; if another batch's NEW already declares _003C_003Ec__DisplayClass1_0 in StationTroopsSkill, keep only one
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public DataSkill skillData;

		public StationTroopsSkill __4__this;

		public object[] args;

		public Actor owner;

		public float newDuration;

		public float timeSinceStart;

		public _003C_003Ec__DisplayClass1_0()
		{
		}

		public void _003CStationTroops_003Eb__0()
		{
			__4__this.GetTarget(args);
			// PORT-CHECK: loop condition was dropped by the decompiler; read as index < _skillTargetList.Count (Count is fetched at the loop head)
			for (int index = 0; index < __4__this._skillTargetList.Count; index++)
			{
				BuffComponent buffComp = __4__this._skillTargetList[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
				int count = buffComp.BuffCount.GetValue(skillData.BuffId[0], -1);
				if (count < 1)
				{
					BuffComponent targetBuff = __4__this._skillTargetList[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
					targetBuff.AddBuff(owner, skillData.BuffId[0], (newDuration - timeSinceStart) + 0.1f);
					AIComponent ai = __4__this._skillTargetList[index].GetComponent<AIComponent>(ComponentType.AIComponent);
					ai.FSM.SetActiveState(typeof(IdleState));
				}
			}
			timeSinceStart = timeSinceStart + 0.1f;
		}
	}
	// @@end
}
