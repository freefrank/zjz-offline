using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class AttriComponent : ActorComponent
{
	private class IntFloat
	{
		public int k;

		public float v;

		// RVA 0xBF4FDC
		public IntFloat(int k, float v)
		{
			throw null;
		}
	}

	protected float[] _attriData;

	protected float[] _rawData;

	private List<IntFloat> _tmpAtriList;

	private DamageResult _dmgResult;

	private DataUnit _myData;

	public Dictionary<int, List<Actor>> linkActors;

	public float linkPercent;

	public List<Actor> SisterActors;

	public float SisterPercent;

	// RVA 0xBF4498
	public override void Init()
	{
		throw null;
	}

	// RVA 0xBEF6A4
	public float Get(AttriType eType)
	{
		throw null;
	}

	// RVA 0xBF1060
	public float Set(AttriType eType, float value)
	{
		throw null;
	}

	// RVA 0xBEFFEC
	public float Add(AttriType eType, float value)
	{
		throw null;
	}

	// RVA 0xBF08F4
	public void ShareHp(float targetHp, Actor caster)
	{
		throw null;
	}

	// RVA 0xBF4AA0
	public void SubHp(float hp)
	{
		throw null;
	}

	// RVA 0xBF4E84
	public void AddTmpAttris(int[] eType, float[] values)
	{
		throw null;
	}

	// RVA 0xBF37C4
	public void SubTmpAtkAttris()
	{
		throw null;
	}

	// RVA 0xBF5018
	public void SubTmpDefAttris()
	{
		throw null;
	}

	// RVA 0xBF5154
	private void PerSecond()
	{
		throw null;
	}

	// RVA 0xBEFA7C
	public void RecoverHp(float hp, bool isJiban = false)
	{
		throw null;
	}

	// RVA 0xBF5228
	private void OnActorBreakoutEvent()
	{
		throw null;
	}

	// RVA 0xBF586C
	private void OnActorBuildDoneEvent()
	{
		throw null;
	}

	// RVA 0xBF6014
	private void NewHeroAttriChange(int id)
	{
		throw null;
	}

	// RVA 0xBF5194
	public void RecoverMp(float mp)
	{
		throw null;
	}

	// RVA 0xBF6140
	private void OnActorUnderAttackEvent(DamageSource source)
	{
		throw null;
	}

	// RVA 0xBF7E7C
	private void ManaShield(ref DamageSource source, float manaShieldValue)
	{
		throw null;
	}

	// RVA 0xBF8168
	private void OracleShield(ref DamageSource source, float ShieldValue)
	{
		throw null;
	}

	// RVA 0xBF840C
	private void GnomeManaShield(ref DamageSource source, float shieldValue)
	{
		throw null;
	}

	// RVA 0xBF8648
	private void MagicShield(ref DamageSource source, float shieldValue)
	{
		throw null;
	}

	// RVA 0xBF8884
	private int ForceShield(int dmg, int shieldValue)
	{
		throw null;
	}

	// RVA 0xBF88CC
	private int SoulLink(int damage)
	{
		throw null;
	}

	// RVA 0xBF8DAC
	public int SisterActor(int dmg)
	{
		throw null;
	}

	// RVA 0xBF6190
	public void TakenDamage(DamageSource source)
	{
		throw null;
	}

	// RVA 0xBF9050
	public void CheckDamnedBlood(Actor atker)
	{
		throw null;
	}

	// RVA 0xBF97C4
	public void ActorDead(Actor from)
	{
		throw null;
	}

	// RVA 0xBF9440
	public void linkActor(int dmg, Actor from)
	{
		throw null;
	}

	// RVA 0xBF9E5C
	public virtual void InitData(int id, DataBattle battleData = default)
	{
		throw null;
	}

	// RVA 0xBF58F0
	private void AddRuneAttri(int id)
	{
		throw null;
	}

	// RVA 0xBF5C5C
	private void NewAddRuneAttri(int id)
	{
		throw null;
	}

	// RVA 0xBFA44C
	public void SetRawData(AttriType eType, float v)
	{
		throw null;
	}

	// RVA 0xBF1DCC
	public float GetRawData(AttriType eType)
	{
		throw null;
	}

	// RVA 0xBFA4B4
	public void SetAddtionHarm(eAttackType attackType, float num)
	{
		throw null;
	}

	// RVA 0xBE95F0
	public AttriComponent()
	{
		throw null;
	}
}
