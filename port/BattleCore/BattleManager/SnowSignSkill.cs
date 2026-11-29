using System.Collections.Generic;

namespace BattleManager;

public class SnowSignSkill : SkillBase
{
	// RVA 0x1131248
	public override void Excute(params object[] args)
	{
		_castCount++;
		SnowSign(_owner, _skillTargetList);
	}

	// RVA 0x113125C
	private void SnowSign(Actor owner, List<Actor> targets)
	{
		DYLog.Log("冰雪之印");
		if (targets[0] == null)
		{
			return;
		}
		BuffComponent buff = targets[0].GetComponent<BuffComponent>(ComponentType.BuffComponent);
		buff.AddBuff(owner, _data.BuffId[0], 0f);
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float maxHp = attri.Get((AttriType)2);
		float rate = _data.ChangeAttriNum[0];
		attri.RecoverHp(maxHp * rate * 0.01f, false);
		if (_data.EffectTarget == 0)
		{
			return;
		}
		// OnActorCreateEffectEvent(actorID, effectID, pos, 0f) is inlined (tail call) in the original
		owner.OnActorCreateEffectEvent(owner.ActorID, _data.EffectTarget, owner.Transform.Position, 0f);
	}

	// RVA 0x1130E88
	public SnowSignSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
