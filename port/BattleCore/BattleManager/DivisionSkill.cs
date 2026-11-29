using System.Collections.Generic;

namespace BattleManager;

public class DivisionSkill : SkillBase
{
	// RVA 0x10F0938
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows Division's body inlined in Excute; written as the call
		Division(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F0950
	private void Division(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		float special = skillData.SpecialValue;
		float rest = special % 10000.0f;
		float low = skillData.SpecialValue % 100.0f;
		float harmCap = skillData.AHarmValue;
		// PORT-CHECK: the original builds string.Concat("分裂1: ", (int)(special / 10000), "  2:  ", (int)(rest / 100), "  3:  ", (int)low) and drops it (no DYLog call is visible); omitted, no side effects
		AttriComponent ownerAttri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float minAtk = ownerAttri.Get((AttriType)7);
		float maxAtk = ownerAttri.Get((AttriType)8);
		float baseHarm = ((minAtk + maxAtk) * (float)(int)(special / 10000.0f)) / 200.0f;
		// PORT-CHECK: loop exit test lost by the decompiler; the Count call at the loop head suggests index < targets.Count
		for (int index = 0; index < targets.Count; index++)
		{
			if (targets[index] != null)
			{
				if (!targets[index].Dead)
				{
					AttriComponent targetAttri = targets[index].GetComponent<AttriComponent>(ComponentType.AttriComponent);
					Projectile proj = owner.Battle.AddBullet(owner.Transform.Position, owner.Player, _data.BulletID, owner.MyBattleLine, null);
					owner.OnActorCreateBulletEvent(proj.ActorID, proj.Config.id, (float)owner.ActorID, (float)targets[index].ActorID);
					proj.InitProjectile(owner, targets[index], (eDamageType)_data.BulletType);
					float addHarm;
					int atkType;
					if (targetAttri.Get((AttriType)0x65) <= (float)(int)(rest / 100.0f))
					{
						float maxHp = targetAttri.Get((AttriType)2);
						float extra = MonoMath.Min((maxHp * (float)(int)low) / 100.0f, harmCap);
						addHarm = baseHarm + extra;
						atkType = 7;
					}
					else
					{
						atkType = (int)ownerAttri.Get((AttriType)0x3e);
						addHarm = baseHarm;
					}
					proj.SetAddHarm(addHarm, (eAttackType)atkType);
				}
			}
		}
	}

	// RVA 0x10F1110
	public DivisionSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
