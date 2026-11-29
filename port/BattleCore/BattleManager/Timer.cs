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
			return _deposed;
		}
	}

	// RVA 0xDA6AFC
	public Timer(float interval, int totalCount, float timeSinceStart, OnTime task, Actor actor = default)
	{
		_interval = interval;
		_totalCount = totalCount;
		_task = task;
		_count = 0;
		_nextTime = interval + timeSinceStart;
		_deposed = false;
		if (actor != null)
		{
			// PORT-CHECK: delegate construction args dropped by the decompile; read as new ActorDeadEventHandler(this.actorDead)
			actor.ActorDeadEvent += new ActorDeadEventHandler(actorDead);
			_owner = actor;
		}
	}

	// RVA 0xDA6BDC
	public bool CheckTimer(float eclipseTime)
	{
		bool result;
		if (_nextTime <= eclipseTime)
		{
			_task();
			int count = _count + 1;
			_count = count;
			if (count < _totalCount)
			{
				result = false;
				_nextTime = _interval + eclipseTime;
			}
			else
			{
				result = true;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	// RVA 0xDA6C64
	public void DeposeTimer()
	{
		_deposed = true;
	}

	// RVA 0xDA6C70
	private void actorDead(Actor source)
	{
		if (_owner != null)
		{
			// PORT-CHECK: delegate construction args dropped by the decompile; read as new ActorDeadEventHandler(this.actorDead)
			_owner.ActorDeadEvent -= new ActorDeadEventHandler(actorDead);
		}
		_deposed = true;
	}

	// @@new Timer: // helper for WaitingState.OnMessage, which writes the private _deposed field of the timer directly (the skeleton has only a getter)
	// helper for WaitingState.OnMessage, which writes the private _deposed field of the timer directly (the skeleton has only a getter)
	internal void SetDeposedFlag()
	{
		_deposed = true;
	}
	// @@end
}
