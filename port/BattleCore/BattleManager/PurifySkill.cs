using System.Collections.Generic;

namespace BattleManager;

public class PurifySkill : SkillBase
{
	// RVA 0xD63B20
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		Purify(_owner, _skillTargetList, _data);
	}

	// RVA 0xD63B38
	private void Purify(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("净化吧！！！");
		Actor target = targets[0];
		BuffComponent buffComp = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		List<BuffBase> buffList = buffComp.BuffList;
		// PORT-CHECK: loop exit condition lost in pseudo-C; assumed i < buffList.Count
		for (int i = 0; i < buffList.Count; i++)
		{
			DataBuff cfg = BuffConfig.Instance.GetData(buffList[i].ID);
			if (cfg.CanDispel)
			{
				// vtable slot 7 of BuffBase
				buffList[i].OnBuffVanish();
			}
		}
		AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if ((int)attri.Get((AttriType)0x3f) == 1)
		{
			DamageSource ds = new DamageSource(owner, 0.0f, 300.0f, 8, (eDamageType)2);
			attri.TakenDamage(ds);
		}
		if (skillData.EffectTarget != 0)
		{
			target.OnActorCreateEffectEvent(target.ActorID, skillData.EffectTarget, target.Transform.Position, 0.0f);
		}
		// inlined BuffComponent.AddBuff(owner, skillData.BuffId[0], 0f) on the target's BuffComponent
		target.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[0], 0.0f);
	}

	// RVA 0xD63EDC
	public PurifySkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
