using System.Collections.Generic;

namespace BattleManager;

public class HelpRefreshSkill : GeneralSkill
{
	// RVA 0x10F6D64
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
	}

	// RVA 0x10F6DAC
	private void HelpRefresh(Actor owner, List<Actor> targets, DataSkill skillData)
	{

	}

	// RVA 0x10F6DE8
	public HelpRefreshSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
