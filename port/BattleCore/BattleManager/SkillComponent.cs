using System;
using System.Collections.Generic;

namespace BattleManager;

public class SkillComponent : ActorComponent
{
	public delegate bool SkillTriggerHandler(params object[] args);

	public Dictionary<int, SkillBase> UnitAllSkills;

	public Dictionary<int, Timer> SkillTimer;

	private SkillTriggerHandler[] _skillArray;

	private const int BATTLECRY = 1;

	private const int BEFORE_SWING = 2;

	private const int AFTER_TAKEDMG = 3;

	private const int BEFORE_HURT = 4;

	private const int AFTER_HURT = 5;

	private const int DEAD_CRY = 6;

	private const int AUREOLE = 8;

	private const int DOKILL = 7;

	private const int CLICKRELEASE = 9;

	private const int SPRELEASE = 10;

	private float rawFrontSwing;

	private float rawTotalSwing;

	public float FrontSwing
	{
		// RVA 0x112BB78
		get
		{
			throw null;
		}
	}

	public float TotalSwing
	{
		// RVA 0x112BB80
		get
		{
			throw null;
		}
	}

	public Action NextSkill
	{
		// RVA 0x112B020
		get
		{
			throw null;
		}
		// RVA 0x112B018
		set
		{
			throw null;
		}
	}

	public Action ProjectileSkill
	{
		// RVA 0x112BB88
		get
		{
			throw null;
		}
		// RVA 0x112BB90
		set
		{
			throw null;
		}
	}

	public Vector3 RealPos
	{
		// RVA 0x112BB98
		get
		{
			throw null;
		}
		// RVA 0x112BBA4
		set
		{
			throw null;
		}
	}

	// RVA 0x112BBB0
	public override void Init()
	{
		throw null;
	}

	// RVA 0x1126528
	public void AddSkills(int[] skillIds)
	{
		throw null;
	}

	// RVA 0x112C324
	public void AddPassiveSkills(int skillId)
	{
		throw null;
	}

	// RVA 0x112E5BC
	public bool CheckAttri(Actor actor, int[] attribute, int[] checkCon, float[] checkNum)
	{
		throw null;
	}

	// RVA 0x112E8D0
	public bool UpgradeSkill(int skillID, ref int maxLevel)
	{
		throw null;
	}

	// RVA 0x112F29C
	public void RemoveASkill(int skillID)
	{
		throw null;
	}

	// RVA 0x112F4C0
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0x112BCF4
	private void bindActorEvent()
	{
		throw null;
	}

	// RVA 0x112F61C
	public void CastSkill()
	{
		throw null;
	}

	// RVA 0x112F64C
	public void CastProjectileSkill()
	{
		throw null;
	}

	// RVA 0x112F67C
	private void onActorBeforeSwingEvent()
	{
		throw null;
	}

	// RVA 0x112FEAC
	private void onActorAfterHurtEvent(Actor source, int damage)
	{
		throw null;
	}

	// RVA 0x1130048
	private void onActorBeforeApplyDamageEvent(DamageResult result)
	{
		throw null;
	}

	// RVA 0x113004C
	private void onActorAfterApplyDamageEvent(DamageResult result)
	{
		throw null;
	}

	// RVA 0x1130124
	private void onActorBeforeHurtEvent(DamageSource source)
	{
		throw null;
	}

	// RVA 0x11302C4
	private void onAcotrUpdateEvent(float delta)
	{
		throw null;
	}

	// RVA 0x1130420
	private void onActorDeadEvent(Actor source)
	{
		throw null;
	}

	// RVA 0x1130558
	private void onActorApperEvent()
	{
		throw null;
	}

	// RVA 0x11305F8
	private void onActorKillEvent(Actor deader)
	{
		throw null;
	}

	// RVA 0x1130730
	private void onGeneralSkillAcotrUpdateEvent(float delta)
	{
		throw null;
	}

	// RVA 0x11309B8
	public SkillComponent()
	{
		throw null;
	}
}
