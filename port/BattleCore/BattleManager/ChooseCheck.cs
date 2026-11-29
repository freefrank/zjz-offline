using System.Collections.Generic;

namespace BattleManager;

public static class ChooseCheck
{
	public delegate bool CheckCondtionHandler(Actor owner, Actor target, DataSkillCondition con, params object[] args);

	public static Dictionary<eSkillTrigger, CheckCondtionHandler> Dic;

	// RVA 0xD3CDC0
	private static bool checkAddtion(Actor checker, DataSkillCondition con)
	{
		if (con.IsNeedDetail == false)
		{
			return true;
		}
		AttriComponent attri = checker.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		for (int i = 0; ; i++)
		{
			if (con.CheckAttribute.Length <= i)
			{
				return true;
			}
			int eType = con.CheckAttribute[i];
			int checkCon = con.CheckCon[i];
			float number = con.CheckNumber[i];
			if (checkCon == 1)
			{
				float cur = attri.Get((AttriType)eType);
				if (cur <= number)
				{
					return false;
				}
			}
			else if (checkCon == 0)
			{
				float cur = attri.Get((AttriType)eType);
				if (cur != number)
				{
					return false;
				}
			}
			else
			{
				if (checkCon != -1)
				{
					return false;
				}
				float cur = attri.Get((AttriType)eType);
				if (number <= cur)
				{
					return false;
				}
			}
		}
	}
}
