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
			return _timeSinceStart;
		}
	}

	// RVA 0xDA6D0C
	public Timer AddTimer(float interval, int totalCount, OnTime task, Actor actor = default)
	{
		Timer timer = new Timer(interval, totalCount, _timeSinceStart, task, actor);
		_timerList.Add(timer);
		return timer;
	}

	// RVA 0xDA6DD0
	public override void Init(Battle battle)
	{
		base.Init(battle);
		_timeSinceStart = 0f;
	}

	// RVA 0xDA6DF8
	public override void Update(float deltaTime)
	{
		_timeSinceStart = _timeSinceStart + deltaTime;
		// PORT-CHECK: the decompile inlines List<Timer>.RemoveAll(new Predicate<Timer>(<Update>b__6_0)); same visiting order as .NET's RemoveAll (predicate may add timers while it runs)
		_timerList.RemoveAll(new System.Predicate<Timer>(_003CUpdate_003Eb__6_0));
	}

	// RVA 0xDA6EB0
	public TimerSystem()
	{
		_timerList = new List<Timer>();
	}

	// RVA 0xDA6F20
	private bool _003CUpdate_003Eb__6_0(Timer timer)
	{
		// Deposed check, then Timer.CheckTimer(_timeSinceStart) (inlined in the pseudo-C: nextTime <= t, invoke task, ++count, reschedule or finish)
		if (timer.Deposed)
		{
			return true;
		}
		return timer.CheckTimer(_timeSinceStart);
	}
}
