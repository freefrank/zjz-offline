using System.Collections.Generic;

namespace BattleManager;

public class MirrorSkill : SkillBase
{
	// RVA 0xD4B614
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines Mirror(_owner, _skillTargetList, _data)
		Mirror(_owner, _skillTargetList, _data);
	}

	// RVA 0xD4B62C
	private void Mirror(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("施放恶魔分身技能 " + skillData.Name);
		// PORT-CHECK: loop conditions were lost in the pseudo-C; read as u < SummonID.Length and i < SummonCount[u]
		for (int miU = 0; miU < skillData.SummonID.Length; miU++)
		{
			for (int miI = 0; miI < skillData.SummonCount[miU]; miI++)
			{
				Vector3 miPos = owner.Transform.Position;
				int miRx = owner.Battle.random.Range(-1, 1);
				int miRz = owner.Battle.random.Range(-1, 1);
				// PORT-CHECK: rt_da5bb8(x, 0, z, &v) read as the Vector3(x, y, z) constructor
				Vector3 miOff = new Vector3((float)miRx, 0f, (float)miRz);
				miPos = miPos + miOff;
				Actor miActor = owner.Battle.AddActor((ActorType)0, miPos, owner.Player, skillData.SummonID[miU], owner.MyBattleLine, (CreateActorType)0);
				owner.OnActorCreateEffectEvent(miActor.ActorID, skillData.EffectMe, miPos, 0f);
				AttriComponent miNew = miActor.GetComponent<AttriComponent>((ComponentType)7);
				AttriComponent miSrc = owner.GetComponent<AttriComponent>((ComponentType)7);
				miNew.Set((AttriType)1, miSrc.Get((AttriType)1));
				miNew.Set((AttriType)7, miSrc.Get((AttriType)7) * 0.5f);
				miNew.Set((AttriType)8, miSrc.Get((AttriType)8) * 0.5f);
				miNew.Set((AttriType)0x37, 2f);
			}
		}
	}

	// RVA 0xD4BAE8
	public MirrorSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
