using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class TimerSystem : BaseSystem
{
	private float _timeSinceStart;

	private List<Timer> _timerList;

	public float TimeSinceStart
	{
		// RVA 0xDA6D04
		get
		{
			throw null;
		}
	}

	// RVA 0xDA6D0C
	public Timer AddTimer(float interval, int totalCount, OnTime task, Actor actor = default)
	{
		throw null;
	}

	// RVA 0xDA6DD0
	public override void Init(Battle battle)
	{
		throw null;
	}

	// RVA 0xDA6DF8
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xDA6EB0
	public TimerSystem()
	{
		throw null;
	}

	// RVA 0xDA6F20
	private bool _003CUpdate_003Eb__6_0(Timer timer)
	{
		throw null;
	}
}
