using System.Collections.Generic;

namespace BattleManager;

public class RobGoldSkill : SkillBase
{
	// RVA 0x1127280
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log(string.Concat((object)owner.Player.MyGold, (object)"抢钱啦，抢钱啦，110在哪里~~~~~~", (object)owner.Player.ID));
		owner.Player.ChangeMyGold((int)data.SpecialValue, (eGoldChange)3);
		_skillTargetList[0].Player.ChangeMyGold(-(int)data.SpecialValue, (eGoldChange)0xe);
		owner.OnActorRobGoldEvent((int)data.SpecialValue, 1, owner.Player.ID);
	}

	// RVA 0x1127298
	private void RobGold(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log(string.Concat((object)owner.Player.MyGold, (object)"抢钱啦，抢钱啦，110在哪里~~~~~~", (object)owner.Player.ID));
		owner.Player.ChangeMyGold((int)skillData.SpecialValue, (eGoldChange)3);
		targets[0].Player.ChangeMyGold(-(int)skillData.SpecialValue, (eGoldChange)0xe);
		owner.OnActorRobGoldEvent((int)skillData.SpecialValue, 1, owner.Player.ID);
	}

	// RVA 0x11274BC
	public RobGoldSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
