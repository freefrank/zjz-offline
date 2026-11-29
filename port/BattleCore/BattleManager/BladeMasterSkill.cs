using System.Collections.Generic;

namespace BattleManager;

public class BladeMasterSkill : SkillBase
{
	// RVA 0xD337DC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		BladeMaster(_owner, _skillTargetList);
	}

	// RVA 0xD337F0
	private void BladeMaster(Actor owner, List<Actor> targets)
	{
		DYLog.Log("剑圣分身");
		Vector3 pos = owner.Transform.Position;
		Battle battle = owner.Battle;
		Player player = owner.Player;
		Actor summon = battle.AddActor(ActorType.Creature, pos, player, _data.SummonID[0], owner.MyBattleLine, CreateActorType.Normal);
		AttriComponent summonAttri = summon.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		// PORT-CHECK: loop exit was dropped by the decompiler; read as i < ChangeAttriId.Length (max_length was loaded in the body)
		for (int i = 0; i < _data.ChangeAttriId.Length; i++)
		{
			summonAttri.Set((AttriType)_data.ChangeAttriId[i], _data.ChangeAttriNum[i]);
		}
		if (_data.SummonSkill[0] != 0)
		{
			summon.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddSkills(_data.SummonSkill);
		}
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x2b;
		ev.id = summon.ActorID;
		summon.Battle.SyncSystem.PushBattleEvent(ev);
		ev = new MsgDef.SyncEvent();
		ev.eventType = 0x34;
		ev.id = summon.ActorID;
		// inlined: _frameEvents.events.Add(ev)
		summon.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xD33C7C
	public BladeMasterSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
