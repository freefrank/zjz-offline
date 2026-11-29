using System.Collections.Generic;

namespace BattleManager;

public class InverseStrategySkill : GeneralSkill
{
	// RVA 0x10F8A88
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		int playerID = (int)args[0];
		int placementIndex = (int)args[2];
		Battle battle = _owner.Player.Battle;
		battle.SellBuilding(placementIndex, playerID, true);
		_owner.Player.InverseStrategyIncUseRecycle();
	}

	// RVA 0x10F8B58
	private void InverseStrategy(Actor owner, List<Actor> targets, DataSkill skillData, int playerID, int flag)
	{
		Battle battle = _owner.Player.Battle;
		battle.SellBuilding(flag, playerID, true);
		_owner.Player.InverseStrategyIncUseRecycle();
	}

	// RVA 0x10F8C34
	public InverseStrategySkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
