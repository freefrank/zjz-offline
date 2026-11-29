using System.Collections.Generic;

namespace BattleManager;

public static class ChooseCheck
{
	public delegate bool CheckCondtionHandler(Actor owner, Actor target, DataSkillCondition con, params object[] args);

	public static Dictionary<eSkillTrigger, CheckCondtionHandler> Dic;

	// RVA 0xD3CDC0
	private static bool checkAddtion(Actor checker, DataSkillCondition con)
	{
		throw null;
	}
}
