using System.Collections.Generic;

namespace BattleManager;

public class PandaForSkill : SkillBase
{
	// RVA 0xD567AC
	public override void Excute(params object[] args)
	{
		Actor atker = _owner;
		_castCount = _castCount + 1;
		PandaFor(atker, _skillTargetList);
	}

	// RVA 0xD567C0
	private void PandaFor(Actor owner, List<Actor> targets)
	{
		DYLog.Log("点石成金");
		if (targets[0] == null)
		{
			return;
		}
		AttriComponent targetAttri = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent);
		DamageSource src = new DamageSource(owner, 1.0f, (eDamageType)4);
		src.EffectID = _data.EffectTarget;
		targetAttri.TakenDamage(src);
		float rob = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x4c);
		int killGold = targets[0].GetComponent<DataComponent>(ComponentType.DataComponent).GetData().KillGold;
		owner.Battle.PandaTriSkill((int)rob, killGold, owner, targets[0]);
		// PORT-CHECK: the original inlines the delegate invoke of owner.ActorRobGoldEvent (args killGold, 2, (int)rob); assumed equal to OnActorRobGoldEvent
		owner.OnActorRobGoldEvent(killGold, 2, (int)rob);
	}

	// RVA 0xD56A68
	public PandaForSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
