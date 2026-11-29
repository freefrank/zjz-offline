using System.Collections.Generic;

namespace BattleManager;

public class SKillStoneSkin : SkillBase
{
	// RVA 0x1127790
	public override bool CheckCondition(params object[] args)
	{
		if (_triggerCondition.MaxCastCount != -1)
		{
			if (_triggerCondition.MaxCastCount <= _castCount)
			{
				return false;
			}
		}
		if (_isCoolDown == false)
		{
			_skillTargetList.Clear();
			// PORT-CHECK: FocusComponent field at +0x28 read as AckSource (the only Actor field of the class)
			Actor focus = _owner.GetComponent<FocusComponent>(ComponentType.ForcusComponent).AckSource;
			if (focus != null)
			{
				AttriComponent focusAttri = focus.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				if (focusAttri.Get((AttriType)10) == 1.0f)
				{
					_skillTargetList.Add(focus);
				}
			}
			if (0 < _skillTargetList.Count)
			{
				readyCast();
				return true;
			}
		}
		return false;
	}

	// RVA 0x1127C08
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows StunSkill's body inlined in Excute; written as the call
		StunSkill(_owner, _skillTargetList, _data);
	}

	// RVA 0x1127C20
	private void StunSkill(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		for (int index = 0; index < targets.Count; index++)
		{
			// PORT-CHECK: inner loop exit test lost by the decompiler; assumed j < skillData.BuffId.Length
			for (int j = 0; j < skillData.BuffId.Length; j++)
			{
				AttriComponent targetAttri = targets[index].GetComponent<AttriComponent>(ComponentType.AttriComponent);
				if (checkCouldCast())
				{
					if ((int)targetAttri.Get((AttriType)10) == 1)
					{
						targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[j], 0.0f);
						targets[index].GetComponent<AttackComponent>(ComponentType.AttackComponent).SetTarget(null);
						targets[index].GetComponent<AIComponent>(ComponentType.AIComponent).FSM.SetActiveState(typeof(IdleState));
						targets[index].GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x3c, 1.0f);
						if (skillData.EffectTarget != 0)
						{
							Actor effectOwner = targets[index];
							int actorID = targets[index].ActorID;
							int effectID = skillData.EffectTarget;
							Vector3 pos = targets[index].Transform.Position;
							effectOwner.OnActorCreateEffectEvent(actorID, effectID, pos, 0.0f);
						}
					}
				}
			}
		}
	}

	// RVA 0x11280B4
	public SKillStoneSkin()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
