using System.Collections.Generic;

namespace BattleManager;

public class ThunderDieSkill : SkillBase
{
	private int maxTick;

	private int curTick;

	// RVA 0xDA62E4
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		ThunderWave(_skillTargetList, _data, args);
	}

	// RVA 0xDA6574
	public override void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		float range = _targetCfg.CheckRange;
		int maxT = maxTick;
		int curT = curTick;
		List<Actor> candidates = _owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent).Targets;
		// PORT-CHECK: loop exit condition lost in pseudo-C; assumed i < candidates.Count
		for (int i = 0; i < candidates.Count; i++)
		{
			Actor a = candidates[i];
			if (!a.Dead)
			{
				Vector3 pa = a.Transform.Position;
				Vector3 po = _owner.Transform.Position;
				Vector3 d;
				d.X = pa.X - po.X;
				d.Y = pa.Y - po.Y;
				d.Z = pa.Z - po.Z;
				// PORT-CHECK: rt_da6824(&vec) assumed to be Vector3.Length()
				float dist = d.Length();
				if ((range * (float)curT) / (float)maxT < dist && dist < (range * (float)(curT + 1)) / (float)maxT)
				{
					_skillTargetList.Add(a);
				}
			}
		}
	}

	// RVA 0xDA62FC
	private void ThunderWave(List<Actor> targets, DataSkill skillData, params object[] args)
	{
		// NOTE: pseudo-C names the fields of ThunderDieSkill shifted: its 'field_0x84' (abs 0x94) is maxTick (set to 3 in the ctor), its '.maxTick' (abs 0x98) is curTick
		var c = new _003C_003Ec__DisplayClass4_0();
		c._003C_003E4__this = this;
		c.args = args;
		c.skillData = skillData;
		DYLog.Log("雷霆之怒，死亡之波");
		GetTarget(c.args);
		// PORT-CHECK: loop head garbled in pseudo-C (no Dead check visible, exit condition lost); assumed i < _skillTargetList.Count
		for (int i = 0; i < _skillTargetList.Count; i++)
		{
			_skillTargetList[i].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(_owner, c.skillData.BuffId[0], 0.0f);
		}
		curTick = curTick + 1;
		// PORT-CHECK: pseudo-C reads this as (float)int at DataSkill+0xE8; same pattern elsewhere is a float field (SpecialValue)
		float interval = c.skillData.SpecialValue;
		Actor owner = _owner;
		int totalCount = maxTick;
		// PORT-CHECK: OnTime delegate target not visible in pseudo-C; assumed c.b__0
		OnTime task = new OnTime(c._003CThunderWave_003Eb__0);
		totalCount = totalCount - 1;
		TimerSystem ts = owner.Battle.TimerSystem;
		ts.AddTimer(interval, totalCount, task, owner);
	}

	// RVA 0xDA68C4
	public ThunderDieSkill()
	{
		maxTick = 3;
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new ThunderDieSkill: // compiler-generated closure <>c__DisplayClass4_0 (ctor 0xDA68BC, <ThunderWave>b__0 0xDA68D4)
	// compiler-generated closure <>c__DisplayClass4_0 (ctor 0xDA68BC, <ThunderWave>b__0 0xDA68D4)
	[System.Serializable]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public ThunderDieSkill _003C_003E4__this;

		public object[] args;

		public DataSkill skillData;

		public _003C_003Ec__DisplayClass4_0()
		{
		}

		internal void _003CThunderWave_003Eb__0()
		{
			DYLog.Log(string.Concat("雷霆之怒，死亡之波，第", (object)_003C_003E4__this.curTick, "下"));
			_003C_003E4__this.GetTarget(args);
			// PORT-CHECK: loop exit condition lost in pseudo-C; assumed i < _skillTargetList.Count
			for (int index = 0; index < _003C_003E4__this._skillTargetList.Count; index++)
			{
				Actor t = _003C_003E4__this._skillTargetList[index];
				t.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(_003C_003E4__this._owner, skillData.BuffId[0], 0.0f);
			}
			_003C_003E4__this.curTick = _003C_003E4__this.curTick + 1;
		}
	}
	// @@end
}
