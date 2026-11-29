using System.Collections.Generic;

namespace BattleManager;

public class BuffComponent : ActorComponent
{
	private List<BuffBase> _buffList;

	private Dictionary<int, int> _buffCount;

	private Dictionary<int, int> _effectList;

	private DataUnit tmpData;

	public List<BuffBase> BuffList
	{
		// RVA 0xD306D4
		get
		{
			throw null;
		}
	}

	public Dictionary<int, int> BuffCount
	{
		// RVA 0xD39330
		get
		{
			throw null;
		}
	}

	public Dictionary<int, int> EffectList
	{
		// RVA 0xD39338
		get
		{
			throw null;
		}
	}

	// RVA 0xD39340
	public override void Init()
	{
		throw null;
	}

	// RVA 0xD39434
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD39660
	public bool CanAddBuff(int curCount, int maxCount)
	{
		throw null;
	}

	// RVA 0xD316A4
	public void AddBuff(Actor caster, int buffId, float durationTime = 0f)
	{
		throw null;
	}

	// RVA 0xD39858
	public void AddAureoleBuff(Actor caster, int buffId, float range, float durationTime = 0f)
	{
		throw null;
	}

	// RVA 0xD39514
	public void ClearDeadBuff()
	{
		throw null;
	}

	// RVA 0xD39C80
	public BuffComponent()
	{
		throw null;
	}
}
