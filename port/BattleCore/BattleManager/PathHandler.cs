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
			return _pathNodes;
		}
	}

	// RVA 0xD57790
	public void Init(int width, int height)
	{
		_gridSize = Battle.mapGridSize;
		_diaGridSize = _gridSize * 1.4142f;
		Point[] offsets = new Point[8];
		offsets[0] = new Point(0, -1);
		offsets[1] = new Point(1, 0);
		offsets[2] = new Point(0, 1);
		offsets[3] = new Point(-1, 0);
		offsets[4] = new Point(-1, -1);
		offsets[5] = new Point(1, -1);
		offsets[6] = new Point(1, 1);
		offsets[7] = new Point(-1, 1);
		_neighbourOffset = offsets;
		int[][] block = new int[4][];
		block[0] = new int[] { 4, 5 };
		block[1] = new int[] { 5, 6 };
		block[2] = new int[] { 6, 7 };
		block[3] = new int[] { 7, 4 };
		_blockNeighbour = block;
		Vector3[] lines = new Vector3[8];
		lines[0] = new Vector3(0f, 0f, -1f);
		lines[1] = new Vector3(1f, 0f, 0f);
		lines[2] = new Vector3(0f, 0f, 1f);
		lines[3] = new Vector3(-1f, 0f, 0f);
		lines[4] = new Vector3(-0.7071f, 0f, -0.7071f);
		lines[5] = new Vector3(0.7071f, 0f, -0.7071f);
		lines[6] = new Vector3(0.7071f, 0f, 0.7071f);
		lines[7] = new Vector3(-0.7071f, 0f, 0.7071f);
		_neighbourLines = lines;
		// static array data read from global-metadata.dat (field 98EFAFB6..., 32 bytes) = 10,10,10,10,14,14,14,14
		_neighbourCost = new uint[] { 10u, 10u, 10u, 10u, 14u, 14u, 14u, 14u };
		_width = width;
		_height = height;
		_pathNodes = new PathNode[width, height];
		for (int y = 0; y < _height; y++)
		{
			for (int x = 0; x < _width; x++)
			{
				PathNode node = new PathNode();
				node.X = x;
				node.Y = y;
				node.IsOnGrid = true;
				_pathNodes[x, y] = node;
			}
		}
		_opened = new FastPriorityQueue<PathNode>(0x400);
		_closed = new List<PathNode>(100);
		_needReset = false;
		_maxSearch = (_height * _width) / 4;
	}

	// RVA 0xD580BC
	public Action FindPathDebug(PathRequest request)
	{
		// PORT-CHECK: only `_needReset = true`, closure creation (<>4__this = this, currentSearch = 0) and the Action are visible in the pseudo-C; the request argument is not used here
		_needReset = true;
		_003C_003Ec__DisplayClass26_0 closure = new _003C_003Ec__DisplayClass26_0();
		closure.__4__this = this;
		closure.currentSearch = 0;
		return new Action(closure._003CFindPathDebug_003Eb__0);
	}

	// RVA 0xD58188
	public bool FindPath(PathRequest request, ref List<Vector3> waypoints)
	{
		_needReset = true;
		int x = request.StartGrid.X;
		int y = request.StartGrid.Y;
		_searchMap = request.BattleMap;
		_pathRequest = request;
		_targetPoint = request.TargetGrid;
		_targetPos = request.DesPoint;
		_disSquared = request.DesSpace * request.DesSpace;
		PathNode pathNode = new PathNode();
		Vector3 item = request.StartPoint;
		pathNode.X = x;
		pathNode.Y = y;
		pathNode.IsOnGrid = false;
		pathNode.Position = item;
		getPathNode(x, y).Closed = true;
		_lowestHNode = pathNode;
		pathNode.H = calculateHValue(pathNode);
		addToOpen(pathNode);
		int iter = -1;
		PathNode end;
		bool result;
		while (true)
		{
			if (_opened.Count < 1) { end = _lowestHNode; result = false; break; }
			iter = iter + 1;
			if (_maxSearch <= iter) { end = _lowestHNode; result = false; break; }
			PathNode found = step();
			if (found != null) { end = found; result = true; break; }
		}
		for (PathNode p = end; p != null; p = p.parent)
		{
			waypoints.Add(_searchMap.GetGridPosition(p.X, p.Y));
			if (p == pathNode)
			{
				if (end.X != x && end.Y != y)
				{
					waypoints.Add(item);
				}
				waypoints.Reverse();
				return result;
			}
		}
		// PORT-CHECK: the pseudo-C ends in an endless loop when the parent chain never reaches the start node (cannot happen: every node's parent chain ends at pathNode); returning result instead.
		return result;
	}

	// RVA 0xD588F8
	public void Reset()
	{
		if (_needReset)
		{
			_opened.Clear();
			_closed.Clear();
			for (int y = 0; y < _height; y++)
			{
				for (int x = 0; x < _width; x++)
				{
					PathNode node = _pathNodes[x, y];
					node.parent = null;
					node.Opened = false;
					node.Closed = false;
					node.H = 0u;
					node.G = 0u;
				}
			}
		}
	}

	// RVA 0xD58660
	private PathNode step()
	{
		PathNode node = _opened.Dequeue();
		if (_pathRequest.DesSpace <= 0f)
		{
			if (node.X == _targetPoint.X && node.Y == _targetPoint.Y)
			{
				return node;
			}
		}
		else
		{
			Vector3 value1 = _targetPos;
			Vector3 diff = value1 - _searchMap.GetGridPosition(node.X, node.Y);
			if (diff.LengthSquared() <= _disSquared)
			{
				return node;
			}
		}
		addToClose(node);
		node.Closed = true;
		Array.Clear(_neighbours, 0, _neighbours.Length);
		getPathNodeNeighbour(node, ref _neighbours);
		// PORT-CHECK: loop bound was lost by the decompiler; assumed _neighbours.Length (8)
		for (int i = 0; i < _neighbours.Length; i++)
		{
			PathNode n = _neighbours[i];
			if (n != null && n.Closed == false)
			{
				if (n.Opened == false)
				{
					n.G = 0xFFFFFFFFu;
					n.parent = null;
				}
				updateVertex(node, n, i);
			}
		}
		return null;
	}

	// RVA 0xD58C2C
	private void updateVertex(PathNode s, PathNode n, int index)
	{
		uint oldG = n.G;
		computeCost(s, n, index);
		if (oldG <= n.G)
		{
			return;
		}
		uint hValue = calculateHValue(n);
		n.H = hValue;
		if (hValue < _lowestHNode.H)
		{
			_lowestHNode = n;
		}
		if (n.Opened)
		{
			uint g2 = n.G;
			uint h2 = n.H;
			// PORT-CHECK: priority argument of UpdatePriority is not visible in the pseudo-C (float register); assumed (float)(h + g), the value set just before
			float prio = (float)unchecked(h2 + g2);
			n.Priority = prio;
			_opened.UpdatePriority(n, prio);
			return;
		}
		uint g3 = n.G;
		uint h3 = n.H;
		_opened.Enqueue(n, (float)unchecked(h3 + g3));
		n.Opened = true;
	}

	// RVA 0xD58DC4
	private void computeCost(PathNode s, PathNode n, int index)
	{
		uint cost = calculateCost(index);
		uint sG = s.G;
		if (unchecked(sG + cost) < n.G)
		{
			n.parent = s;
			n.G = unchecked(s.G + cost);
		}
	}

	// RVA 0xD58E48
	private uint calculateCost(int index)
	{
		return _neighbourCost[index];
	}

	// RVA 0xD585C8
	private void addToOpen(PathNode node)
	{
		uint nodeG = node.G;
		uint nodeH = node.H;
		_opened.Enqueue(node, (float)unchecked(nodeH + nodeG));
		node.Opened = true;
	}

	// RVA 0xD58AC0
	private void addToClose(PathNode node)
	{
		_closed.Add(node);
		node.Closed = true;
	}

	// RVA 0xD58B48
	private void getPathNodeNeighbour(PathNode checkNode, ref PathNode[] neighbours)
	{
		int flag = 0;
		List<Actor> neighbourActors = new List<Actor>();
		checkNeighbour(checkNode, 0, 7, neighbourActors, ref flag);
		checkWithNeighbour(neighbourActors, checkNode, 0, 7, flag, ref neighbours);
	}

	// RVA 0xD58E9C
	private void checkNeighbour(PathNode checkNode, int start, int end, List<Actor> neighbourActors, ref int flag)
	{
		int cx = checkNode.X;
		int cy = checkNode.Y;
		HashSet<Actor> seen = new HashSet<Actor>();
		List<Actor> holding = _searchMap.GetGridNodeWithCheck(cx, cy).HoldingActors;
		for (int i = 0; i < holding.Count; i++)
		{
			Actor a = holding[i];
			if (a.ActorID != _pathRequest.ActorID)
			{
				neighbourActors.Add(a);
				seen.Add(a);
			}
		}
		if (start <= end)
		{
			do
			{
				int bit = 1 << (start & 0x1f);
				if ((flag & bit) == 0)
				{
					int ox = _neighbourOffset[start].X;
					int oy = _neighbourOffset[start].Y;
					GridNode gn = _searchMap.GetGridNodeWithCheck(cx + ox, cy + oy);
					if (gn != null)
					{
						if (gn.Blocked)
						{
							flag = flag | bit;
							if (start < _blockNeighbour.Length)
							{
								int[] arr = _blockNeighbour[start];
								// PORT-CHECK: loop bound lost by the decompiler; assumed arr.Length
								for (int j = 0; j < arr.Length; j++)
								{
									flag = 1 << (arr[j] & 0x1f) | flag;
								}
							}
						}
						else
						{
							List<Actor> hold2 = gn.HoldingActors;
							for (int k = 0; k < hold2.Count; k++)
							{
								Actor a2 = hold2[k];
								if (a2.ActorID != _pathRequest.ActorID)
								{
									if (seen.Add(a2))
									{
										neighbourActors.Add(a2);
									}
								}
							}
						}
					}
				}
				start = start + 1;
			} while (start <= end);
		}
	}

	// RVA 0xD5930C
	private void checkWithNeighbour(List<Actor> neighbourActors, PathNode checkNode, int start, int end, int flag, ref PathNode[] neighbours)
	{
		if (checkNode.IsOnGrid)
		{
			int cx = checkNode.X;
			int cy = checkNode.Y;
			Vector3 origin = _searchMap.GetGridPosition(cx, cy);
			float radius = _pathRequest.Radius;
			for (int i = 0; i < neighbourActors.Count; i++)
			{
				Actor a = neighbourActors[i];
				Vector3 apos = a.Transform.Position;
				float arad = a.Transform.Radius;
				Vector3 rel = apos - origin;
				checkNodeOnGridInternal(rel, radius + arad, ref flag);
			}
			for (; start <= end; start = start + 1)
			{
				if ((flag & (1 << (start & 0x1f))) == 0)
				{
					int nx = cx + _neighbourOffset[start].X;
					int ny = cy + _neighbourOffset[start].Y;
					if (_searchMap.GetGridNodeWithCheck(nx, ny) != null)
					{
						neighbours[start] = getPathNode(nx, ny);
					}
				}
			}
			return;
		}
		{
			int cx = checkNode.X;
			int cy = checkNode.Y;
			_searchMap.GetGridPosition(cx, cy);
			if (start <= end)
			{
				float radius = _pathRequest.Radius;
				do
				{
					if ((1 << (start & 0x1f) & flag) == 0)
					{
						int nx = cx + _neighbourOffset[start].X;
						int ny = cy + _neighbourOffset[start].Y;
						if (_searchMap.GetGridNodeWithCheck(nx, ny) != null)
						{
							Vector3 dir = Vector3.Zero;
							Vector3 nodePos = checkNode.Position;
							dir = _searchMap.GetGridPosition(nx, ny) - nodePos;
							float dist = dir.Length();
							dir.Normalize();
							bool blocked = false;
							// PORT-CHECK: loop bound lost by the decompiler; assumed index < neighbourActors.Count
							for (int index = 0; index < neighbourActors.Count; index++)
							{
								Actor a = neighbourActors[index];
								Vector3 rel = a.Transform.Position - nodePos;
								float arad = a.Transform.Radius;
								float sum = radius + (dist + arad);
								if (rel.LengthSquared() < sum * sum)
								{
									float dot = Vector3.Dot(dir, rel);
									Vector3 perp = rel - dot * dir;
									float perpLen = perp.Length();
									if ((0f < dot && dot < sum) && perpLen < radius + arad)
									{
										blocked = true;
										break;
									}
								}
							}
							if (!blocked)
							{
								neighbours[start] = getPathNode(nx, ny);
							}
						}
					}
					start = start + 1;
				} while (start <= end);
			}
		}
	}

	// RVA 0xD59740
	private void checkNodeNotOnGrid(List<Actor> neighbourActors, PathNode checkNode, int start, int end, int flag, ref PathNode[] neighbours)
	{
		int cx = checkNode.X;
		int cy = checkNode.Y;
		_searchMap.GetGridPosition(cx, cy);
		if (start <= end)
		{
			float radius = _pathRequest.Radius;
			do
			{
				if ((1 << (start & 0x1f) & flag) == 0)
				{
					int nx = cx + _neighbourOffset[start].X;
					int ny = cy + _neighbourOffset[start].Y;
					if (_searchMap.GetGridNodeWithCheck(nx, ny) != null)
					{
						Vector3 dir = Vector3.Zero;
						Vector3 nodePos = checkNode.Position;
						dir = _searchMap.GetGridPosition(nx, ny) - nodePos;
						float dist = dir.Length();
						dir.Normalize();
						bool blocked = false;
						// PORT-CHECK: loop bound lost by the decompiler; assumed index < neighbourActors.Count
						for (int index = 0; index < neighbourActors.Count; index++)
						{
							Actor a = neighbourActors[index];
							Vector3 rel = a.Transform.Position - nodePos;
							float arad = a.Transform.Radius;
							float sum = radius + (dist + arad);
							if (rel.LengthSquared() < sum * sum)
							{
								float dot = Vector3.Dot(dir, rel);
								Vector3 perp = rel - dot * dir;
								float perpLen = perp.Length();
								if ((0f < dot && dot < sum) && perpLen < radius + arad)
								{
									blocked = true;
									break;
								}
							}
						}
						if (!blocked)
						{
							neighbours[start] = getPathNode(nx, ny);
						}
					}
				}
				start = start + 1;
			} while (start <= end);
		}
	}

	// RVA 0xD593CC
	private void checkNodeOnGrid(List<Actor> neighbourActors, PathNode checkNode, int start, int end, int flag, ref PathNode[] neighbours)
	{
		int cx = checkNode.X;
		int cy = checkNode.Y;
		Vector3 origin = _searchMap.GetGridPosition(cx, cy);
		float radius = _pathRequest.Radius;
		for (int i = 0; i < neighbourActors.Count; i++)
		{
			Actor a = neighbourActors[i];
			Vector3 apos = a.Transform.Position;
			float arad = a.Transform.Radius;
			Vector3 rel = apos - origin;
			checkNodeOnGridInternal(rel, radius + arad, ref flag);
		}
		for (; start <= end; start = start + 1)
		{
			if ((flag & (1 << (start & 0x1f))) == 0)
			{
				int nx = cx + _neighbourOffset[start].X;
				int ny = cy + _neighbourOffset[start].Y;
				if (_searchMap.GetGridNodeWithCheck(nx, ny) != null)
				{
					neighbours[start] = getPathNode(nx, ny);
				}
			}
		}
	}

	// RVA 0xD59C64
	private void checkNodeOnGridInternal(Vector3 coord, float radiusCombine, ref int flag)
	{
		float cz = coord.Z;
		float cxx = coord.X;
		float lim = _gridSize + radiusCombine;
		if ((0f < cxx && cxx < lim) && MathHelper.Abs(cz) < radiusCombine)
		{
			flag = flag | 2;
		}
		if ((0f < cz && cz < lim) && MathHelper.Abs(cxx) < radiusCombine)
		{
			flag = flag | 4;
		}
		if ((cz < 0f && -lim < cz) && MathHelper.Abs(cxx) < radiusCombine)
		{
			flag = flag | 1;
		}
		if ((cxx < 0f && -lim < cxx) && MathHelper.Abs(cz) < radiusCombine)
		{
			flag = flag | 8;
		}
		float dlim = _diaGridSize + radiusCombine;
		float da = cxx * 0.7071f + cz * 0.7071f;
		float db = cz * 0.7071f - cxx * 0.7071f;
		if ((0f < da && da < dlim) && MathHelper.Abs(db) < radiusCombine)
		{
			flag = flag | 0x40;
		}
		if ((0f < db && db < dlim) && MathHelper.Abs(da) < radiusCombine)
		{
			flag = flag | 0x80;
		}
		if ((db < 0f && -dlim < db) && MathHelper.Abs(da) < radiusCombine)
		{
			flag = flag | 0x20;
		}
		if ((da < 0f && -dlim < da) && MathHelper.Abs(db) < radiusCombine)
		{
			flag = flag | 0x10;
		}
	}

	// RVA 0xD584B0
	private PathNode getPathNode(int x, int y)
	{
		return _pathNodes[x, y];
	}

	// RVA 0xD58548
	private uint calculateHValue(PathNode pathNode)
	{
		int ax = MathHelper.Abs(pathNode.X - _targetPoint.X);
		int ay = MathHelper.Abs(pathNode.Y - _targetPoint.Y);
		return unchecked((uint)((ay + ax) * 10));
	}

	// RVA 0xD59E50
	public PathHandler()
	{
		_neighbours = new PathNode[8];
	}

	// @@new PathHandler: // RVA 0xD59EB0 (closure of FindPathDebug; the skeleton has no slot for the compiler-generated class, FindPathDebug itself is not in batch b24)
	// RVA 0xD59EB0 (closure of FindPathDebug; the skeleton has no slot for the compiler-generated class, FindPathDebug itself is not in batch b24)
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public PathHandler __4__this;

		public int currentSearch;

		public void _003CFindPathDebug_003Eb__0()
		{
			if (__4__this._opened.Count > 0)
			{
				PathNode node = __4__this.step();
				if (__4__this._maxSearch <= currentSearch)
				{
					node = __4__this._lowestHNode;
				}
				if (node != null)
				{
					__4__this._opened.Clear();
				}
				currentSearch = currentSearch + 1;
			}
		}
	}
	// @@end
}
