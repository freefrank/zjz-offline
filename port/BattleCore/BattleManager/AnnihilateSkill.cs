using System.Collections.Generic;

namespace BattleManager;

public class AnnihilateSkill : SkillBase
{
	// RVA 0xBF116C
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		DYLog.Log("消失吧！！！湮灭。");
		List<Actor> targets = _skillTargetList;
		Actor owner = _owner;
		Actor first = targets[0];
		int actorID = targets[0].ActorID;
		int effectID = _data.EffectTarget;
		Vector3 pos = targets[0].Transform.Position;
		first.OnActorCreateEffectEvent(actorID, effectID, pos, 0f);
		DataUnit unit = targets[0].GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		Player player = owner.Player;
		int killGold = unit.KillGold;
		float extra = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x51);
		player.KillReward(killGold + (int)extra, owner, targets[0], false, false);
		// inlined body of Actor.OnActorBuryEvent (sets state 10, fires events, _dead = true, ShareHp(0, source), Destroy())
		targets[0].OnActorBuryEvent(owner);
	}

	// RVA 0xBF11D4
	private void Annihilate(Actor owner, List<Actor> targets)
	{
		Actor first = targets[0];
		int actorID = targets[0].ActorID;
		int effectID = _data.EffectTarget;
		Vector3 pos = targets[0].Transform.Position;
		first.OnActorCreateEffectEvent(actorID, effectID, pos, 0f);
		DataUnit unit = targets[0].GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		Player player = owner.Player;
		int killGold = unit.KillGold;
		float extra = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x51);
		player.KillReward(killGold + (int)extra, owner, targets[0], false, false);
		// inlined body of Actor.OnActorBuryEvent (sets state 10, fires events, _dead = true, ShareHp(0, source), Destroy())
		targets[0].OnActorBuryEvent(owner);
	}

	// RVA 0xBF14D4
	public AnnihilateSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
