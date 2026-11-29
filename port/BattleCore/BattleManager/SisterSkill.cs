using System.Collections.Generic;

namespace BattleManager;

public class SisterSkill : SkillBase
{
	// RVA 0x1128324
	public override void Excute(params object[] args)
	{
		List<Actor> targets = _skillTargetList;
		Actor owner = _owner;
		DataSkill skillData = _data;
		_castCount = _castCount + 1;
		Sister(owner, targets, skillData);
	}

	// RVA 0x112833C
	private void Sister(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("妹妹链接");
		if (targets[0] == null)
		{
			return;
		}
		if (targets[0].Dead)
		{
			return;
		}
		targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[0], 0.0f);
		targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(-skillData.AHarmValue, false);
		AttriComponent ownerAttri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		Link(owner, targets[0], skillData);
		Actor linked = owner.Battle.GetActor((int)ownerAttri.Get((AttriType)0xa2));
		if (linked == null)
		{
			return;
		}
		if (linked.Dead)
		{
			return;
		}
		// the original inlines Link(linked, targets[0], skillData) here
		Link(linked, targets[0], skillData);
	}

	// RVA 0x1128610
	private void Link(Actor act, Actor target, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass2_0 c = new _003C_003Ec__DisplayClass2_0();
		c.target = target;
		c.attri = act.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (c.attri.SisterActors.Count >= 2)
		{
			int removeIdx;
			if (c.attri.SisterActors[0] == null || c.attri.SisterActors[0].Dead)
			{
				removeIdx = 0;
			}
			else
			{
				if (c.attri.SisterActors[1] != null && !c.attri.SisterActors[1].Dead)
				{
					return;
				}
				removeIdx = 1;
			}
			c.attri.SisterActors.RemoveAt(removeIdx);
		}
		c.attri.SisterActors.Add(c.target);
		c.attri.SisterPercent = skillData.SpecialValue;
		float duration = DataBaseConfig<BuffConfig>.Instance.GetData(skillData.BuffId[0]).BuffDuration;
		OnTime task = new OnTime(c._003CLink_003Eb__0);
		act.Battle.TimerSystem.AddTimer(duration, 1, task, act);
	}

	// RVA 0x11289A8
	public SisterSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new SisterSkill: // compiler-generated closure of Link (RVAs 0x11289A0 ctor, 0x11289AC b__0)
	// compiler-generated closure of Link (RVAs 0x11289A0 ctor, 0x11289AC b__0)
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public AttriComponent attri;

		public Actor target;

		public _003C_003Ec__DisplayClass2_0()
		{
		}

		public void _003CLink_003Eb__0()
		{
			attri.SisterActors.Remove(target);
		}
	}
	// @@end
}
