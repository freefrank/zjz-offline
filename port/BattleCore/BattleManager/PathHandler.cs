using System;
using System.Collections.Generic;
using Priority_Queue;

namespace BattleManager;

public class PathHandler
{
	private const int MAX_USERS_IN_QUEUE = 1024;

	private FastPriorityQueue<PathNode> _opened;

	private List<PathNode> _closed;

	private PathNode[,] _pathNodes;

	private PathNode _defaultNode;

	private int _width;

	private int _height;

	private uint[] _neighbourCost;

	private Point[] _neighbourOffset;

	private int[][] _blockNeighbour;

	private bool _needReset;

	private PathNode[] _neighbours;

	private int _maxSearch;

	private PathNode _lowestHNode;

	private PathRequest _pathRequest;

	private Point _targetPoint;

	private Vector3 _targetPos;

	private float _disSquared;

	private Vector3[] _neighbourLines;

	private float[] _neighbourLength;

	private Map _searchMap;

	private float _gridSize;

	private float _diaGridSize;

	public PathNode[,] PathNodes
	{
		// RVA 0xD57788
		get
		{
			throw null;
		}
	}

	// RVA 0xD57790
	public void Init(int width, int height)
	{
		throw null;
	}

	// RVA 0xD580BC
	public Action FindPathDebug(PathRequest request)
	{
		throw null;
	}

	// RVA 0xD58188
	public bool FindPath(PathRequest request, ref List<Vector3> waypoints)
	{
		throw null;
	}

	// RVA 0xD588F8
	public void Reset()
	{
		throw null;
	}

	// RVA 0xD58660
	private PathNode step()
	{
		throw null;
	}

	// RVA 0xD58C2C
	private void updateVertex(PathNode s, PathNode n, int index)
	{
		throw null;
	}

	// RVA 0xD58DC4
	private void computeCost(PathNode s, PathNode n, int index)
	{
		throw null;
	}

	// RVA 0xD58E48
	private uint calculateCost(int index)
	{
		throw null;
	}

	// RVA 0xD585C8
	private void addToOpen(PathNode node)
	{
		throw null;
	}

	// RVA 0xD58AC0
	private void addToClose(PathNode node)
	{
		throw null;
	}

	// RVA 0xD58B48
	private void getPathNodeNeighbour(PathNode checkNode, ref PathNode[] neighbours)
	{
		throw null;
	}

	// RVA 0xD58E9C
	private void checkNeighbour(PathNode checkNode, int start, int end, List<Actor> neighbourActors, ref int flag)
	{
		throw null;
	}

	// RVA 0xD5930C
	private void checkWithNeighbour(List<Actor> neighbourActors, PathNode checkNode, int start, int end, int flag, ref PathNode[] neighbours)
	{
		throw null;
	}

	// RVA 0xD59740
	private void checkNodeNotOnGrid(List<Actor> neighbourActors, PathNode checkNode, int start, int end, int flag, ref PathNode[] neighbours)
	{
		throw null;
	}

	// RVA 0xD593CC
	private void checkNodeOnGrid(List<Actor> neighbourActors, PathNode checkNode, int start, int end, int flag, ref PathNode[] neighbours)
	{
		throw null;
	}

	// RVA 0xD59C64
	private void checkNodeOnGridInternal(Vector3 coord, float radiusCombine, ref int flag)
	{
		throw null;
	}

	// RVA 0xD584B0
	private PathNode getPathNode(int x, int y)
	{
		throw null;
	}

	// RVA 0xD58548
	private uint calculateHValue(PathNode pathNode)
	{
		throw null;
	}

	// RVA 0xD59E50
	public PathHandler()
	{
		throw null;
	}
}
