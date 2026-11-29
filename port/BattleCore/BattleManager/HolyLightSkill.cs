using System.Collections.Generic;

namespace BattleManager;

public class HolyLightSkill : GeneralSkill
{
	// RVA 0x10F6DF0
	public override void Excute(params object[] args)
	{
		_castCount++;
		HolyLight(_owner, _skillTargetList, _data, args);
	}

	// RVA 0x10F6E10
	private void HolyLight(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.__4__this = this;
		closure.args = args;
		closure.skillData = skillData;
		if (targets.Count > 0)
		{
			Actor target = CheckAttri(targets);
			AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float heal = CureAddByRune(closure.skillData.AHarmValue);
			attri.RecoverHp(heal, false);
			if (closure.skillData.EffectTarget != 0)
			{
				target.OnActorCreateEffectEvent(target.ActorID, closure.skillData.EffectTarget, target.Transform.Position, 0f);
			}
		}
		// PORT-CHECK: the float read at DataSkill+0xE8 is taken to be SpecialValue (offset computed from the skeleton field order)
		float times = closure.skillData.SpecialValue;
		OnTime task = new OnTime(closure._003CHolyLight_003Eb__0);
		int totalCount = (int)times - 1;
		// TimerSystem.AddTimer inlined in the original (new Timer(0.4f, totalCount, _timeSinceStart, task, owner); _timerList.Add)
		owner.Battle.TimerSystem.AddTimer(0.4f, totalCount, task, owner);
	}

	// RVA 0x10F7090
	public Actor CheckAttri(List<Actor> rtnList)
	{
		// PORT-CHECK: the pseudo-C lost the loop exit (while(true) without a return); read as: loop while index < rtnList.Count, then return the best actor
		int index = 0;
		float best = 0f;
		Actor chosen = null;
		while (index < rtnList.Count)
		{
			Actor cand = rtnList[index];
			AttriComponent attri = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float maxHp = attri.Get((AttriType)2);
			float curHp = attri.Get((AttriType)1);
			float diff = maxHp - curHp;
			if (diff <= best)
			{
				cand = chosen;
				diff = best;
			}
			best = diff;
			index = index + 1;
			chosen = cand;
		}
		return chosen;
	}

	// RVA 0x10F71D8
	public HolyLightSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new HolyLightSkill: // compiler-generated closure of HolyLight (RVAs 0x10F7088 .ctor, 0x10F71E0 b__0); not in the skeleton
	// compiler-generated closure of HolyLight (RVAs 0x10F7088 .ctor, 0x10F71E0 b__0); not in the skeleton
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public HolyLightSkill __4__this;

		public object[] args;

		public DataSkill skillData;

		// RVA 0x10F7088
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x10F71E0
		public void _003CHolyLight_003Eb__0()
		{
			__4__this.GetTarget(args);
			if (__4__this._skillTargetList.Count < 1)
			{
				return;
			}
			Actor target = __4__this.CheckAttri(__4__this._skillTargetList);
			AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float heal = __4__this.CureAddByRune(skillData.AHarmValue);
			attri.RecoverHp(heal, false);
			if (skillData.EffectTarget == 0)
			{
				return;
			}
			// OnActorCreateEffectEvent inlined (tail call) in the original
			target.OnActorCreateEffectEvent(target.ActorID, skillData.EffectTarget, target.Transform.Position, 0f);
		}
	}
	// @@end
}
