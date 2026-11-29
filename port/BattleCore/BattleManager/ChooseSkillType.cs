using System.Collections.Generic;

namespace BattleManager;

public static class ChooseSkillType
{
	public delegate void ChooseSkillTypeHandler(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args);

	public static Dictionary<eSkillType, ChooseSkillTypeHandler> ChooseSkillDic;

	// RVA 0xD3D8C4
	private static void passiveSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3DA90
	private static void harmSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3DF3C
	private static void cureSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3E1E8
	private static void changeAtrSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3E410
	private static void summonSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3EC40
	private static void buffSkill(Actor caster, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3EDD4
	private static void aureoleSkill(Actor caster, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3EF58
	private static void bulletSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3F344
	private static void rangeHarmSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3F874
	private static void rangeAddtionHarmSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}

	// RVA 0xD3FBFC
	private static void statusChangeSkill(Actor owner, List<Actor> targets, DataSkill skillData, params object[] args)
	{
		throw null;
	}
}
