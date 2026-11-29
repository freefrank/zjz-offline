using System.Collections.Generic;

namespace BattleManager;

public static class ChooseTarget
{
	public delegate void ChooseDetailTargetHandler(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args);

	public delegate void ChooseTargetHandler(ref List<Actor> rtnList, Actor owner, int count, float range);

	public static Dictionary<eTargetType, ChooseTargetHandler> ChooseDic;

	public static Dictionary<eTargetDetailType, ChooseDetailTargetHandler> ChooseDetailDic;

	// RVA 0xD40EEC
	private static bool checkCanAtkSpell(Actor target, Actor owner, DataTarget con)
	{
		throw null;
	}

	// RVA 0xD4103C
	private static bool CheckCanAddBuff(Actor target, DataTarget con)
	{
		throw null;
	}

	// RVA 0xD4124C
	private static bool CheckKickBuff(Actor target, DataTarget con)
	{
		throw null;
	}

	// RVA 0xD41330
	private static void getCurTarget(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		throw null;
	}

	// RVA 0xD413E0
	private static void getSelfTarget(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		throw null;
	}

	// RVA 0xD41450
	private static void getRangeAlly(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		throw null;
	}

	// RVA 0xD41698
	private static void getTargetRangeEnemy(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		throw null;
	}

	// RVA 0xD41AD8
	private static void getAll(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		throw null;
	}

	// RVA 0xD41EB0
	private static void getRangeEnemy(ref List<Actor> rtnList, Actor owner, int count, float range)
	{
		throw null;
	}

	// RVA 0xD421B8
	private static void getCurTarget(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD427C0
	private static void getMarkActor(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD428DC
	private static void getMastedr(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD429EC
	private static void getEnemyRangeFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD42344
	private static bool CheckRejectBuff(Actor target, DataTarget con)
	{
		throw null;
	}

	// RVA 0xD436D8
	private static void getRangeEnemy(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD447E4
	private static void getSelf(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD44898
	private static void getRangeFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD45650
	private static void getOneEnemyAndFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD45728
	private static void getRangeEnemyAndFriend(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD45988
	private static void getRepeatRangeEnemy(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD45D08
	private static void getInBaseArea(ref List<Actor> rtnList, Actor owner, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD424AC
	public static bool CheckAttri(Actor aCandidate, int[] attribute, int[] checkCon, float[] checkNum)
	{
		throw null;
	}

	// RVA 0xD42D38
	public static void procEnemyHalf(ref List<Actor> tempList, Actor owner, Actor aCandidate, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD44290
	public static void procRangeCenter(ref List<Actor> tempList, Actor owner, Actor aCandidate, DataTarget con, params object[] args)
	{
		throw null;
	}

	// RVA 0xD42ECC
	public static void procPriority(ref List<Actor> rtnList, ref List<Actor> tempList, Actor aCandidate, DataTarget con)
	{
		throw null;
	}

	// RVA 0xD42FE0
	private static void chooseTargetByNum(ref List<Actor> rtnList, ref List<Actor> tempList, Actor owner, DataTarget con)
	{
		throw null;
	}

	// RVA 0xD45B94
	private static void chooseRepeatTargetByNum(ref List<Actor> rtnList, ref List<Actor> tempList, Actor owner, int maxnum, bool isSort)
	{
		throw null;
	}
}
