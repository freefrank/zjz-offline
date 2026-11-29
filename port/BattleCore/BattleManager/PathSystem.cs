using System;
using System.Collections.Generic;

namespace BattleManager;

public class PathSystem : BaseSystem
{
	private Queue<PathRequest> _pathRequest;

	private Map _map;

	private PathHandler _pathHandler;

	public PathNode[,] PathNodes
	{
		// RVA 0xD59FF4
		get
		{
			return _pathHandler.PathNodes;
		}
	}

	// RVA 0xD5A020
	public override void Init(Battle _battle)
	{
		base.Init(_battle);
		_pathRequest = new Queue<PathRequest>();
		PathHandler handler = new PathHandler();
		_pathHandler = handler;
		// PORT-CHECK: the original inlines PathHandler.Init(width, height) (already translated at 0xD57790); calling it
		int width = _battle.MapWidth;
		int height = _battle.MapHeight;
		handler.Init(width, height);
	}

	// RVA 0xD502C0
	public void FindPathRequest(PathRequest request)
	{
		find(request);
	}

	// RVA 0xD5A218
	public override void Update(float deltaTime)
	{

	}

	// RVA 0xD5A21C
	public Action FindPathDebug(PathRequest request)
	{
		// PORT-CHECK: the pseudo-C inlines PathHandler.FindPathDebug (sets _pathHandler._needReset = true, creates the private closure <>c__DisplayClass26_0 {<>4__this = _pathHandler, currentSearch = 0} and returns an Action on its b__0); the closure class is private to PathHandler, so call the method that does exactly that
		return _pathHandler.FindPathDebug(request);
	}

	// RVA 0xD5A120
	private void find(PathRequest request)
	{
		List<Vector3> waypoints = new List<Vector3>();
		List<Vector3> waypointsRef = waypoints;
		_pathHandler.Reset();
		bool result = _pathHandler.FindPath(request, ref waypointsRef);
		request.PathComplete(result, waypoints);
	}

	// RVA 0xD5A248
	public PathSystem()
	{

	}
}
