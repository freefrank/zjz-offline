using System.Collections.Generic;

namespace BattleManager;

public class SpectreSkill : SkillBase
{
	// RVA 0x1132710
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		Spectre(_owner, _skillTargetList);
	}

	// RVA 0x1132724
	private void Spectre(Actor owner, List<Actor> targets)
	{
		AttriComponent targetAttri = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if ((int)targetAttri.Get((AttriType)0x3f) == 0)
		{
			float summonID = targetAttri.Get((AttriType)0x1c);
			DYLog.Log("想死？没那么容易，活过来为我战斗吧！！！" + Compat.F2S(summonID));
			Vector3 pos = targets[0].Transform.Position;
			targets[0].OnActorAfterDeadEvent(owner);
			targets[0].OnActorBuryEvent(owner);
			Battle battle = owner.Battle;
			Player player = owner.Player;
			Actor revived = battle.AddActor(ActorType.Creature, pos, player, (int)summonID, owner.MyBattleLine, CreateActorType.Normal);
			AttriComponent revivedAttri = revived.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			// PORT-CHECK: loop exit was dropped by the decompiler; read as i < ChangeAttriId.Length
			for (int i = 0; i < _data.ChangeAttriId.Length; i++)
			{
				revivedAttri.Set((AttriType)_data.ChangeAttriId[i], _data.ChangeAttriNum[i]);
			}
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x2b;
			ev.id = revived.ActorID;
			revived.Battle.SyncSystem.PushBattleEvent(ev);
			ev = new MsgDef.SyncEvent();
			ev.eventType = 0x34;
			ev.id = revived.ActorID;
			revived.Battle.SyncSystem.PushBattleEvent(ev);
		}
	}

	// RVA 0x1130E68
	public SpectreSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
