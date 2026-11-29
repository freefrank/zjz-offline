using System.Collections.Generic;

namespace BattleManager;

public class PowerAtkSkill : SkillBase
{
	// RVA 0xD61BA4
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		PowerAtk(_owner, _skillTargetList);
	}

	// RVA 0xD61BB8
	private void PowerAtk(Actor owner, List<Actor> targets)
	{
		DYLog.Log("打打打");
		owner.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, _data.BuffId[0], 0f);
		float chance = _data.ChangeAttriNum[0];
		if ((float)owner.Battle.random.Range(0, 100) < chance)
		{
			owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).AddTmpAttris(_data.ChangeAttriId, _data.ChangeAttriNum);
		}
		Actor firstTarget = targets[0];
		DamageSource ds = new DamageSource(owner, 1f, (eDamageType)1);
		// PORT-CHECK: the delegate invoked inline on the first target is Actor.ActorUnderAttackEvent (1 DamageSource arg); OnActorUnderAttackEvent wraps it
		firstTarget.OnActorUnderAttackEvent(ds);
	}

	// RVA 0xD61E24
	public PowerAtkSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
