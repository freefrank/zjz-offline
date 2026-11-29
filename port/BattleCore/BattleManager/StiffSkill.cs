using System.Collections.Generic;

namespace BattleManager;

public class StiffSkill : SkillBase
{
	private Actor _sourceActor;

	// RVA 0x113384C
	public override void Excute(params object[] args)
	{
		List<Actor> targetList = _skillTargetList;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("刚烈");
		for (int i = 0; i < targetList.Count; i++)
		{
			Actor target = targetList[i];
			DamageSource source = new DamageSource(_owner, 1f, (eDamageType)2);
			source.A3_addtionAtkValue = data.SpecialValue;
			source.A4_addtionAtkType = (eAttackType)6;
			source.A1_baseAtkValue = 0f;
			if (_sourceActor == target)
			{
				source.EffectID = data.EffectTarget;
			}
			target.OnActorUnderAttackEvent(source);
		}
	}

	// RVA 0x1133A4C
	public override void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		if (args.Length > 1)
		{
			Actor src = (Actor)args[0];
			_sourceActor = src;
			NeighbourComponent neighbour = _owner.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent);
			List<Actor> all = neighbour.Targets;
			List<Actor> cand = new List<Actor>();
			for (int i = 0; i < all.Count; i++)
			{
				Actor a = all[i];
				Vector3 diff = a.Transform.Position - _sourceActor.Transform.Position;
				// PORT-CHECK: rt_da6824(&diff) read as Vector3.Length()
				float dist = diff.Length();
				if (dist <= _targetCfg.CheckRange)
				{
					cand.Add(a);
				}
			}
			if (_targetCfg.TargetNum != -1 && _targetCfg.TargetNum < cand.Count)
			{
				// PORT-CHECK: loop condition lost in decompile; reconstructed as _skillTargetList.Count < TargetNum
				while (_skillTargetList.Count < _targetCfg.TargetNum)
				{
					if (cand.Count == 0)
					{
						return;
					}
					int idx = _owner.Battle.random.Range(0, cand.Count);
					_skillTargetList.Add(cand[idx]);
					cand.RemoveAt(idx);
				}
				return;
			}
			foreach (Actor a in cand)
			{
				_skillTargetList.Add(a);
			}
		}
	}

	// RVA 0x1133864
	private void Stiff(List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("刚烈");
		for (int i = 0; i < targets.Count; i++)
		{
			Actor target = targets[i];
			DamageSource source = new DamageSource(_owner, 1f, (eDamageType)2);
			source.A3_addtionAtkValue = skillData.SpecialValue;
			source.A4_addtionAtkType = (eAttackType)6;
			source.A1_baseAtkValue = 0f;
			if (_sourceActor == target)
			{
				source.EffectID = skillData.EffectTarget;
			}
			target.OnActorUnderAttackEvent(source);
		}
	}

	// RVA 0x1130E90
	public StiffSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
