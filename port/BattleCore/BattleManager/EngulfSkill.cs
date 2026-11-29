using System.Collections.Generic;

namespace BattleManager;

public class EngulfSkill : SkillBase
{
	// RVA 0x10F1324
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows Engulf's body inlined (fall-through); written as the call
		Engulf(_owner, _skillTargetList);
	}

	// RVA 0x10F1378
	private void Engulf(Actor owner, List<Actor> targets)
	{
		float engulfHp = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)1);
		_triggerCondition.CD = engulfHp * 0.03125f;
		owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(engulfHp, false);
		// PORT-CHECK: the int read at DataUnit+0xDC (Il2CppClass _2.field_0x14 on DataComponent._unitData) is DataUnit.KillGold; DataComponent.GetData() returns _unitData
		int killGold = targets[0].GetComponent<DataComponent>(ComponentType.DataComponent).GetData().KillGold;
		Player engulfPlayer = owner.Player;
		float extra = targets[0].GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x51);
		engulfPlayer.KillReward(killGold + (int)extra, owner, targets[0], false, false);
		targets[0].OnActorBuryEvent(owner);
		// PORT-CHECK: Player._engulfkill is private; _engulfkill = _engulfkill + 1 is exactly AddEngulfKill(1)
		owner.Player.AddEngulfKill(1);
	}

	// RVA 0x10F1630
	public EngulfSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
