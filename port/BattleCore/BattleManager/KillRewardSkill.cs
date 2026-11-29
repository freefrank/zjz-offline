using System.Collections.Generic;

namespace BattleManager;

public class KillRewardSkill : SkillBase
{
	// RVA 0x10F9BAC
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows KillReward's body inlined (fall-through); written as the call
		KillReward(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F9BC0
	private void KillReward(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: KillGold is DataUnit+0xDC (Il2CppClass _2.field_0x14 on DataComponent._unitData)
		int killGold = targets[0].GetComponent<DataComponent>(ComponentType.DataComponent).GetData().KillGold;
		// PORT-CHECK: the string.Concat result is not consumed in the pseudo-C (Log call dropped by the decompiler, or removed); DYLog is a no-op in the port
		DYLog.Log(string.Concat("杀一个顶两个，钱多多。", (object)killGold));
		owner.Player.ChangeMyGold(killGold, (eGoldChange)0x13);
		SyncEvent ev = new SyncEvent();
		ev.eventType = 0x21;
		ev.id = owner.ActorID;
		ev.iArg1 = owner.Player.ID;
		ev.fArg2 = (float)killGold;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = owner.Transform.Position.X;
		ev.pos.vZ = owner.Transform.Position.Z;
		owner.Battle.SyncSystem.PushBattleEvent(ev);
	}

	// RVA 0x10F9F4C
	public KillRewardSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
