using System.Collections.Generic;

namespace BattleManager;

public class OverloadSkill : SkillBase
{
	// RVA 0xD56290
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("再给我8个金币，不然我不干了。");
		Player ply = owner.Player;
		float sv = data.SpecialValue;
		int delta = -(int)sv;
		// PORT-CHECK: the pseudo-C inlines Player.ChangeMyGold(delta, (eGoldChange)0x12): return if delta == 0 or IsDummy, add to _myGold clamped at 0 via MathHelper.Max, push SyncEvent(0xf, id, gold, 18.0) to the frame events; type 18 skips the 0x11-range accounting
		ply.ChangeMyGold(delta, (eGoldChange)0x12);
	}

	// RVA 0xD562A8
	private void Overload(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("再给我8个金币，不然我不干了。");
		Player ply = owner.Player;
		float sv = skillData.SpecialValue;
		int delta = -(int)sv;
		// PORT-CHECK: the pseudo-C inlines Player.ChangeMyGold(delta, (eGoldChange)0x12): return if delta == 0 or IsDummy, add to _myGold clamped at 0 via MathHelper.Max, push SyncEvent(0xf, id, gold, 18.0) to the frame events; type 18 skips the 0x11-range accounting
		ply.ChangeMyGold(delta, (eGoldChange)0x12);
	}

	// RVA 0xD56538
	public OverloadSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
