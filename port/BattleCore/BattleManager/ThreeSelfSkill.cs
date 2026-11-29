using System.Collections.Generic;

namespace BattleManager;

public class ThreeSelfSkill : SkillBase
{
	// RVA 0xDA5748
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines ThreeSelf(_owner, _skillTargetList, _data)
		ThreeSelf(_owner, _skillTargetList, _data);
	}

	// RVA 0xDA5760
	private void ThreeSelf(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("分出3个净魂技能 " + skillData.Name);
		// PORT-CHECK: loop conditions were lost in the pseudo-C; read as u < SummonID.Length and i < SummonCount[u]
		for (int tsU = 0; tsU < skillData.SummonID.Length; tsU++)
		{
			for (int tsI = 0; tsI < skillData.SummonCount[tsU]; tsI++)
			{
				Vector3 tsCur = owner.Transform.Position;
				float tsX = tsCur.X;
				float tsY = tsCur.Y;
				float tsZ = tsCur.Z;
				int tsRx = owner.Battle.random.Range(-1, 1);
				int tsRz = owner.Battle.random.Range(-1, 1);
				Vector3 tsPos = new Vector3(tsX + (float)tsRx, tsY + 0f, tsZ + (float)tsRz);
				Actor tsActor = owner.Battle.AddActor((ActorType)0, tsPos, owner.Player, skillData.SummonID[tsU], owner.MyBattleLine, (CreateActorType)0);
				AttriComponent tsNew = tsActor.GetComponent<AttriComponent>((ComponentType)7);
				AttriComponent tsSrc = owner.GetComponent<AttriComponent>((ComponentType)7);
				float tsHp = tsSrc.Get((AttriType)7);
				tsNew.Set((AttriType)7, (tsHp * skillData.SpecialValue) / 100f);
				float tsAtk = tsSrc.Get((AttriType)8);
				tsNew.Set((AttriType)8, (tsAtk * skillData.SpecialValue) / 100f);
				tsNew.Set((AttriType)skillData.ChangeAttriId[0], skillData.ChangeAttriNum[0]);
			}
		}
	}

	// RVA 0xDA5BD4
	public ThreeSelfSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
