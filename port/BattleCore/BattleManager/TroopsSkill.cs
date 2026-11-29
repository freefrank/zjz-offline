using System.Collections.Generic;

namespace BattleManager;

public class TroopsSkill : GeneralSkill
{
	// RVA 0xDA8868
	protected override bool checkCouldCast()
	{
		base.checkCouldCast();
		return true;
	}

	// RVA 0xDA8884
	public override void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		NeighbourComponent tgNeighbour = _owner.GetComponent<NeighbourComponent>((ComponentType)1);
		List<Actor> tgList = tgNeighbour.Targets;
		for (int tgIndex = 0; tgIndex < tgList.Count; tgIndex++)
		{
			Actor tgActor = tgList[tgIndex];
			if (!tgActor.Dead)
			{
				Vector3 tgPos = tgActor.Transform.Position;
				Vector3 tgArg = (Vector3)args[1];
				Vector3 tgDiff = new Vector3(tgPos.X - tgArg.X, tgPos.Y - tgArg.Y, tgPos.Z - tgArg.Z);
				// PORT-CHECK: rt_da8b08(&diff) read as Vector3.Length() (same helper as in Vector3.MoveTowards)
				float tgDist = tgDiff.Length();
				tgDist = tgDist - tgActor.Transform.Radius;
				if (tgDist * tgDist <= _targetCfg.CheckRange)
				{
					_skillTargetList.Add(tgActor);
				}
			}
		}
	}

	// RVA 0xDA8BE8
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		DYLog.Log("驻守!!!!");
		for (int trIndex = 0; trIndex < _skillTargetList.Count; trIndex++)
		{
			Actor trTarget = _skillTargetList[trIndex];
			AttriComponent trAttri = trTarget.GetComponent<AttriComponent>((ComponentType)7);
			DamageSource trSource = new DamageSource(_owner, 1f, (eDamageType)4);
			trSource.EffectID = _data.EffectTarget;
			trAttri.TakenDamage(trSource);
		}
		// Player.AddTroopskill(n) adds n to _troopskill and 1 to _boomCount, exactly the two statements of the original
		_owner.Player.AddTroopskill(_skillTargetList.Count);
	}

	// RVA 0xDA8C00
	private void Troops(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("驻守!!!!");
		for (int tsIndex = 0; tsIndex < targets.Count; tsIndex++)
		{
			Actor tsTarget = targets[tsIndex];
			AttriComponent tsAttri = tsTarget.GetComponent<AttriComponent>((ComponentType)7);
			DamageSource tsSource = new DamageSource(owner, 1f, (eDamageType)4);
			tsSource.EffectID = skillData.EffectTarget;
			tsAttri.TakenDamage(tsSource);
		}
		owner.Player.AddTroopskill(targets.Count);
	}

	// RVA 0xDA8DD4
	public TroopsSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
