using System.Collections.Generic;

namespace BattleManager;

public class DarkArrowSkill : SkillBase
{
	// RVA 0x10EE9C4
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines DarkArrow(_owner, _skillTargetList) here
		DarkArrow(_owner, _skillTargetList);
	}

	// RVA 0x10EE9D8
	private void DarkArrow(Actor owner, List<Actor> targets)
	{
		if (targets[0] == null)
		{
			return;
		}
		Vector3 spawnPos = targets[0].Transform.Position;
		Battle battle = owner.Battle;
		Player player = owner.Player;
		int dataID = _data.SummonID[0];
		int battleLine = owner.MyBattleLine;
		battle.AddActor((ActorType)0, spawnPos, player, dataID, battleLine, (CreateActorType)0);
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

	// RVA 0x10EEC64
	public DarkArrowSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
