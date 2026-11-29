using System.Collections.Generic;

namespace BattleManager;

public class DeadBackSkill : SkillBase
{
	// RVA 0x10EF540
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines DeadBack(_owner, _skillTargetList) here
		DeadBack(_owner, _skillTargetList);
	}

	// RVA 0x10EF554
	private void DeadBack(Actor owner, List<Actor> targets)
	{
		AttriComponent targetAttri = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float hp = targetAttri.Get((AttriType)1);
		DataSkill skillData = _data;
		float addValue = hp * 0.5f;
		if (600.0f < hp * 0.5f)
		{
			addValue = 600.0f;
		}
		int harmType = skillData.AHarmType;
		DamageSource source = new DamageSource(owner, 0.0f, addValue, harmType, (eDamageType)2);
		source.A1_baseAtkValue = 0.0f;
		targets[0].OnActorUnderAttackEvent(source);
		if (_data.EffectMe == 0)
		{
			return;
		}
		int actorId = owner.ActorID;
		int effectId = _data.EffectMe;
		Vector3 effPos = owner.Transform.Position;
		// the original open-codes the multicast invoke of owner.ActorCreateEffectEvent (args: actorId, effectId, pos, 0f); null event => return
		owner.OnActorCreateEffectEvent(actorId, effectId, effPos, 0f);
	}

	// RVA 0x10EF788
	public DeadBackSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
