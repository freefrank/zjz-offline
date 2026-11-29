using System.Collections.Generic;

namespace BattleManager;

public class SummonCometSkill : SkillBase
{
	// RVA 0x1134754
	public override void Excute(params object[] args)
	{
		List<Actor> targets = _skillTargetList;
		Actor owner = _owner;
		_castCount = _castCount + 1;
		DYLog.Log("召唤彗星");
		Actor first = targets[0];
		Vector3 pos = first.Transform.Position;
		Battle battle = owner.Battle;
		int summonType = _data.SummonType;
		Player player = owner.Player;
		int dataID = _data.SummonID[0];
		int battleLine = owner.MyBattleLine;
		Actor summoned = battle.AddActor((ActorType)summonType, pos, player, dataID, battleLine, (CreateActorType)0);
		if (_data.SummonSkill[0] != 0)
		{
			SkillComponent skillComp = summoned.GetComponent<SkillComponent>(ComponentType.SkillComponent);
			skillComp.AddSkills(_data.SummonSkill);
		}
		if (_data.SpecialValue != 0.0f)
		{
			int summonedId = summoned.ActorID;
			float effectF = _data.SpecialValue;
			Vector3 effPos = summoned.Transform.Position;
			summoned.OnActorCreateEffectEvent(summonedId, (int)effectF, effPos, 0.0f);
		}
		AttriComponent attri = summoned.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float lifeTime = _data.SummonPosition[0];
		// the pseudo-C inlines AttriComponent.Set(0x36, value): old = _attriData[0x36]; store; if changed -> Actor.OnActorAttriChgEventHandler(0x36, new)
		attri.Set((AttriType)0x36, lifeTime);
	}

	// RVA 0x1134768
	private void SummonComet(Actor owner, List<Actor> targets)
	{
		DYLog.Log("召唤彗星");
		Actor first = targets[0];
		Vector3 pos = first.Transform.Position;
		Battle battle = owner.Battle;
		int summonType = _data.SummonType;
		Player player = owner.Player;
		int dataID = _data.SummonID[0];
		int battleLine = owner.MyBattleLine;
		Actor summoned = battle.AddActor((ActorType)summonType, pos, player, dataID, battleLine, (CreateActorType)0);
		if (_data.SummonSkill[0] != 0)
		{
			SkillComponent skillComp = summoned.GetComponent<SkillComponent>(ComponentType.SkillComponent);
			skillComp.AddSkills(_data.SummonSkill);
		}
		if (_data.SpecialValue != 0.0f)
		{
			int summonedId = summoned.ActorID;
			float effectF = _data.SpecialValue;
			Vector3 effPos = summoned.Transform.Position;
			summoned.OnActorCreateEffectEvent(summonedId, (int)effectF, effPos, 0.0f);
		}
		AttriComponent attri = summoned.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float lifeTime = _data.SummonPosition[0];
		// the pseudo-C inlines AttriComponent.Set(0x36, value): old = _attriData[0x36]; store; if changed -> Actor.OnActorAttriChgEventHandler(0x36, new)
		attri.Set((AttriType)0x36, lifeTime);
	}

	// RVA 0x1130E98
	public SummonCometSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
