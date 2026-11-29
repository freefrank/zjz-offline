using System.Collections.Generic;

namespace BattleManager;

public class ReviveSkill : SkillBase
{
	// RVA 0x1126EFC
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		DataSkill skillData = _data;
		_castCount = _castCount + 1;
		Revive(owner, _skillTargetList, skillData);
	}

	// RVA 0x1126F14
	private void Revive(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("领主让单位重生一次。");
		Vector3 pos = owner.Transform.Position;
		Actor revived = owner.Battle.AddActor((ActorType)0, pos, owner.Player, owner.DataID, owner.MyBattleLine, (CreateActorType)0);
		AttriComponent attri = revived.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float v = skillData.SummonPosition[0];
		attri.Set((AttriType)0x36, v);
		float maxHp = attri.Get((AttriType)2);
		attri.Set((AttriType)2, maxHp * skillData.SpecialValue);
		// the pseudo-C feeds the maxHp read BEFORE the multiplication into curHp
		attri.Set((AttriType)1, skillData.SpecialValue * maxHp);
		if (skillData.EffectMe == 0)
		{
			return;
		}
		int ownerID = owner.ActorID;
		int effectMe = skillData.EffectMe;
		Vector3 epos = owner.Transform.Position;
		owner.OnActorCreateEffectEvent(ownerID, effectMe, epos, 0f);
	}

	// RVA 0x112727C
	public ReviveSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
