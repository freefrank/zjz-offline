using System.Collections.Generic;

namespace BattleManager;

public class OgreMultiHarmSkill : SkillBase
{
	// RVA 0xD55030
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows OgreMultiHarm's body inlined in Excute (owner/_skillTargetList/_data read before the _castCount increment); written as the call
		OgreMultiHarm(_owner, _skillTargetList, _data);
	}

	// RVA 0xD55048
	private void OgreMultiHarm(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.skillData = skillData;
		closure.owner = owner;
		DYLog.Log("一下，两下，三下，哈哈哈，人品大爆发。");
		closure.aTarget = targets[0];
		closure.dmg = new DamageSource(closure.owner, 1.0f, (eDamageType)2);
		closure.dmg.A1_baseAtkValue = 0.0f;
		// PORT-CHECK: DataSkill field offsets read from Il2CppClass-typed accesses in the pseudo-C (A3 = AHarmValue @0xdc, A4 = AHarmType @0xd8, EffectID = EffectTarget @0xe4, compare field = SpecialValue @0xe8), same triple as the sibling skills
		closure.dmg.A3_addtionAtkValue = closure.skillData.AHarmValue;
		closure.dmg.A4_addtionAtkType = (eAttackType)closure.skillData.AHarmType;
		closure.dmg.EffectID = closure.skillData.EffectTarget;
		AttriComponent ownerAttri = closure.owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if ((int)ownerAttri.Get((AttriType)0x4e) == 0)
		{
			Vector3 basePos = closure.aTarget.Transform.Position;
			// PORT-CHECK: rt_da5bb8 is the Vector3 ctor (x=0, y=0x3f000000=0.5f, z=0); its result is read back from the stack as value2
			Vector3 offset = new Vector3(0.0f, 0.5f, 0.0f);
			Vector3 showPos = basePos + offset;
			closure.owner.OnActorShowDragonEvent(1.0f, showPos, 2.0f);
			closure.aTarget.OnActorUnderAttackEvent(closure.dmg);
			if (closure.skillData.BuffId[0] != 0)
			{
				// PORT-CHECK: loop exit test lost by the decompiler; assumed i < BuffId.Length
				for (int i = 0; i < closure.skillData.BuffId.Length; i++)
				{
					BuffComponent buff = closure.aTarget.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buff.AddBuff(closure.owner, closure.skillData.BuffId[i], 0.0f);
				}
			}
		}
		else
		{
			int roll = closure.owner.Battle.random.Range(0, 100);
			int count;
			if ((int)closure.skillData.SpecialValue == 2)
			{
				count = 2;
				if (roll < 0x32)
				{
					count = 3;
				}
			}
			else if (roll < 0x19)
			{
				count = 3;
			}
			else
			{
				count = 1;
				if (roll < 0x32)
				{
					count = 2;
				}
			}
			Vector3 basePos = closure.aTarget.Transform.Position;
			Vector3 offset = new Vector3(0.0f, 0.5f, 0.0f);
			Vector3 showPos = basePos + offset;
			closure.owner.OnActorShowDragonEvent((float)count, showPos, 2.0f);
			closure.aTarget.OnActorUnderAttackEvent(closure.dmg);
			if (closure.skillData.BuffId[0] != 0)
			{
				// PORT-CHECK: loop exit test lost by the decompiler; assumed i < BuffId.Length
				for (int i = 0; i < closure.skillData.BuffId.Length; i++)
				{
					BuffComponent buff = closure.aTarget.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buff.AddBuff(closure.owner, closure.skillData.BuffId[i], 0.0f);
				}
			}
			if (1 < count)
			{
				Actor timerOwner = closure.owner;
				OnTime task = new OnTime(closure._003COgreMultiHarm_003Eb__0);
				timerOwner.AddTimer(0.5f, count - 1, task);
			}
		}
	}

	// RVA 0xD557BC
	public OgreMultiHarmSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new OgreMultiHarmSkill: // compiler-generated closure of OgreMultiHarm (RVAs 0xD557B4 ctor, 0xD557C4 b__0)
	// compiler-generated closure of OgreMultiHarm (RVAs 0xD557B4 ctor, 0xD557C4 b__0)
	// PORT-CHECK: skeleton has no closure class; fields named from the b__0 body (aTarget, dmg, skillData, owner)
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor aTarget;

		public DamageSource dmg;

		public DataSkill skillData;

		public Actor owner;

		// RVA 0xD557B4 (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0xD557C4
		public void _003COgreMultiHarm_003Eb__0()
		{
			Actor target = aTarget;
			if (target != null)
			{
				target.OnActorUnderAttackEvent(dmg);
				if (skillData.BuffId[0] != 0)
				{
					// PORT-CHECK: loop exit test lost by the decompiler; assumed i < BuffId.Length
					for (int i = 0; i < skillData.BuffId.Length; i++)
					{
						BuffComponent buff = target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
						buff.AddBuff(owner, skillData.BuffId[i], 0.0f);
					}
				}
			}
		}
	}
	// @@end
}
