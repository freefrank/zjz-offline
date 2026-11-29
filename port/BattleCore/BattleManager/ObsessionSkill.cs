using System.Collections.Generic;

namespace BattleManager;

public class ObsessionSkill : GeneralSkill
{
	// RVA 0xD54A38
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows Obsession's body inlined (fall-through); written as the call
		Obsession(_owner, _skillTargetList, _data);
	}

	// RVA 0xD54A50
	private void Obsession(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: loop exit tests were lost by the decompiler; assumed index < targets.Count and i < skillData.BuffId.Length; the BuffComponent source is an uninitialised variable in the pseudo-C, read as target.GetComponent<BuffComponent>(6) inside the inner loop (same shape as other skills)
		DYLog.Log("冲冲冲。。。。");
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			for (int i = 0; i < skillData.BuffId.Length; i++)
			{
				target.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[i], 0f);
			}
			if (skillData.EffectTarget != 0)
			{
				int actorID = target.ActorID;
				int effectID = skillData.EffectTarget;
				Vector3 pos = target.Transform.Position;
				target.OnActorCreateEffectEvent(actorID, effectID, pos, 0f);
			}
			target.GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
			target.GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
		}
	}

	// RVA 0xD54D74
	public ObsessionSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
