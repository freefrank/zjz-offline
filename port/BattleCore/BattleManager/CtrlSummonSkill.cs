using System.Collections.Generic;

namespace BattleManager;

public class CtrlSummonSkill : SkillBase
{
	// RVA 0x10EDDE4
	public override void Excute(params object[] args)
	{
		// the pseudo-C has CtrlSummon() inlined here (owner = _owner, targets = _skillTargetList)
		List<Actor> targets = _skillTargetList;
		Actor owner = _owner;
		_castCount = _castCount + 1;
		CtrlSummon(owner, targets, _data);
	}

	// RVA 0x10EDDF8
	private void CtrlSummon(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		Battle battle = owner.Battle;
		Actor target = targets[0];
		battle.ChangeGroup(owner, target);
		targets[0].GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		Actor evActor = targets[0];
		int actorId = targets[0].ActorID;
		// PORT-CHECK: uses this._data (not the skillData parameter), as the pseudo-C does
		int effectId = _data.EffectTarget;
		Vector3 pos = targets[0].Transform.Position;
		// the pseudo-C invokes the multicast delegate of evActor inline with (pos, 0, actorId, effectId): Actor.OnActorCreateEffectEvent(actorID, effectID, pos, arg2 = 0f)
		evActor.OnActorCreateEffectEvent(actorId, effectId, pos, 0.0f);
	}

	// RVA 0x10EE108
	public CtrlSummonSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
