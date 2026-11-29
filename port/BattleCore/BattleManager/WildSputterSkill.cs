using System.Collections.Generic;

namespace BattleManager;

public class WildSputterSkill : SkillBase
{
	// RVA 0xDAF9EC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		WildSputter(_owner, _skillTargetList, _data);
	}

	// RVA 0xDAFA04
	private void WildSputter(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("兽王野性溅射。");
		Actor atkTarget = owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		for (int index = 0; index < targets.Count; index++)
		{
			Actor t = targets[index];
			Vector3 pa = atkTarget.Transform.Position;
			Vector3 pt = t.Transform.Position;
			Vector3 d;
			d.X = pa.X - pt.X;
			d.Y = pa.Y - pt.Y;
			d.Z = pa.Z - pt.Z;
			// rt_da6824(&vec) = Vector3.LengthSquared() (no sqrt)
			float dist = d.LengthSquared();
			DamageSource ds = new DamageSource(owner, 1.0f, (eDamageType)2);
			SkillBase linked;
			if (owner.GetComponent<SkillComponent>(ComponentType.SkillComponent).UnitAllSkills.TryGetValue((int)skillData.SpecialValue, out linked))
			{
				// PORT-CHECK: the list read from SkillBase+0x40 is FriendList (Delegate.method_code overlay); indexed with 1
				if (linked.FriendList[1] != null)
				{
					if (!linked.FriendList[1].Dead)
					{
						t.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, skillData.BuffId[0], 0.0f);
					}
				}
			}
			if (dist != 0.0f)
			{
				float fareal = skillData.Fareal;
				if (fareal < dist)
				{
					if (dist <= fareal || skillData.Harea < dist)
					{
						if (dist <= skillData.Qarea)
						{
							ds.A3_addtionAtkValue = ds.A1_baseAtkValue * skillData.Qfact;
							ds.A4_addtionAtkType = ds.A2_baseAtkType;
							ds.A1_baseAtkValue = 0.0f;
						}
					}
					else
					{
						ds.A3_addtionAtkValue = ds.A1_baseAtkValue * skillData.Hfact;
						ds.A4_addtionAtkType = ds.A2_baseAtkType;
						ds.A1_baseAtkValue = 0.0f;
					}
				}
				ds.EffectID = skillData.EffectTarget;
				t.OnActorUnderAttackEvent(ds);
			}
		}
	}

	// RVA 0xDAFEFC
	public WildSputterSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
