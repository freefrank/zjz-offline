using System.Runtime.InteropServices;

namespace BattleManager;

public class Timer
{
	private OnTime _task;

	private float _interval;

	private int _totalCount;

	private float _nextTime;

	private int _count;

	private bool _deposed;

	private Actor _owner;

	public bool Deposed
	{
		// RVA 0xDA6BD4
		get
		{
			throw null;
		}
	}

	// RVA 0xDA6AFC
	public Timer(float interval, int totalCount, float timeSinceStart, OnTime task, Actor actor = default)
	{
		throw null;
	}

	// RVA 0xDA6BDC
	public bool CheckTimer(float eclipseTime)
	{
		throw null;
	}

	// RVA 0xDA6C64
	public void DeposeTimer()
	{
		throw null;
	}

	// RVA 0xDA6C70
	private void actorDead(Actor source)
	{
		throw null;
	}
}
