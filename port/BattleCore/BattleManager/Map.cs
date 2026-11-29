using System.Collections.Generic;

namespace BattleManager;

public class Map
{
	private struct SearchNode
	{
		public GridNode gridNode;

		public bool Visited;
	}

	private float _minX;

	private float _maxX;

	private float _minZ;

	private float _maxZ;

	private short _width;

	private short _height;

	private GridNode[,] _grids;

	private float _gridSize;

	private Vector3 _downLeft;

	private Vector3 _upRight;

	private Vector3 _gridPosOffset;

	private List<MapBlock> _blocks;

	private Vector3 _gridHalfSize;

	private Point[] _neighbourOffset;

	private HashSet<Actor> _cachedHashset;

	public GridNode[,] Grids
	{
		// RVA 0x10FB294
		get
		{
			return _grids;
		}
		// RVA 0x10FB29C
		set
		{
			_grids = value;
		}
	}

	public short Width
	{
		// RVA 0x10F42E8
		get
		{
			return _width;
		}
	}

	public short Height
	{
		// RVA 0x10F42F0
		get
		{
			return _height;
		}
	}

	public Vector3 Pos
	{
		// RVA 0x10FB2A4
		get
		{
			return _downLeft;
		}
	}

	public float GridSize
	{
		// RVA 0x10FB2B0
		get
		{
			return _gridSize;
		}
	}

	public List<MapBlock> Blocks
	{
		// RVA 0x10FB2B8
		get
		{
			return _blocks;
		}
	}

	public Vector3 DownLeft
	{
		// RVA 0x10FB2C0
		get
		{
			return _downLeft;
		}
	}

	public Vector3 UpRight
	{
		// RVA 0x10FB2CC
		get
		{
			return _upRight;
		}
	}

	// RVA 0x10FAEA4
	public Map(short width, short height, Vector3 pos, float size = 0.1f)
	{
		_gridSize = 0.1f;
		_blocks = new List<MapBlock>();
		_neighbourOffset = new Point[8];
		_neighbourOffset[0] = new Point(0, -1);
		_neighbourOffset[1] = new Point(1, 0);
		_neighbourOffset[2] = new Point(0, 1);
		_neighbourOffset[3] = new Point(-1, 0);
		_neighbourOffset[4] = new Point(-1, -1);
		_neighbourOffset[5] = new Point(1, -1);
		_neighbourOffset[6] = new Point(1, 1);
		_neighbourOffset[7] = new Point(-1, 1);
		_cachedHashset = new HashSet<Actor>();
		_width = width;
		_height = height;
		_gridSize = size;
		_downLeft = pos;
		Vector3 extent = new Vector3((float)width * size, 0f, (float)height * size);
		_upRight = pos + extent;
		float halfCell = _gridSize * 0.5f;
		Vector3 half = new Vector3(halfCell, 0f, halfCell);
		_gridPosOffset = _downLeft + half;
		_minX = _downLeft.X;
		_minZ = _downLeft.Z;
		_maxX = _upRight.X + -0.01f;
		_maxZ = _upRight.Z + -0.01f;
	}

	// RVA 0x10FB2D8
	public void Init()
	{
		_grids = new GridNode[_width, _height];
		for (short gy = 0; gy < _height; gy++)
		{
			for (short gx = 0; gx < _width; gx++)
			{
				GridNode node = new GridNode();
				node.Cost = 1;
				node.X = gx;
				node.Blocked = false;
				node.Y = gy;
				float cell = _gridSize;
				Vector3 offs = _gridPosOffset;
				Vector3 delta = new Vector3(cell * (float)gx, 0f, cell * (float)gy);
				node.Position = offs + delta;
				_grids[gx, gy] = node;
			}
		}
		float halfSize = _gridSize * 0.5f;
		_gridHalfSize = new Vector3(halfSize, 0f, halfSize);
	}

	// RVA 0x10F9B08
	public bool GetUnitValidPosition(Vector3 p, ref Point res)
	{
		float cx = MonoMath.Min(_upRight.X, MonoMath.Max(_downLeft.X, p.X));
		float cz = MonoMath.Min(_upRight.Z, MonoMath.Max(_downLeft.Z, p.Z));
		Vector3 clampedPos = new Vector3(cx, p.Y, cz);
		Point gridPt = GetGridByPosition(clampedPos);
		GridNode start = GetGridNode(gridPt.X, gridPt.Y);
		GridNode found = breadthFirstSearch(start);
		if (found != null)
		{
			res = new Point((int)found.X, (int)found.Y);
		}
		return found != null;
	}

	// RVA 0x10FB938
	public List<Actor> GetHoldingActors(Point start, Point end)
	{
		return new List<Actor>();
	}

	// RVA 0x10EDC50
	public Point GetGridByPosition(Vector3 p)
	{
		float fx = MonoMath.Max(_minX, MonoMath.Min(_maxX, p.X));
		float fz = MonoMath.Max(_minZ, MonoMath.Min(_maxZ, p.Z));
		Vector3 clamped = new Vector3(fx, p.Y, fz);
		Vector3 local = clamped - _downLeft;
		Point result;
		result.Y = (int)(local.Z / _gridSize);
		result.X = (int)(local.X / _gridSize);
		return result;
	}

	// RVA 0x10EDD3C
	public Vector3 GetGridPosition(int x, int y)
	{
		return _grids[x, y].Position;
	}

	// RVA 0x10FB9B0
	public GridNode GetGridNodeWithCheck(int x, int y)
	{
		GridNode found = null;
		if (x > -1 && x < _width && y > -1 && y < _height)
		{
			found = _grids[x, y];
		}
		return found;
	}

	// RVA 0x10FB584
	public GridNode GetGridNode(int x, int y)
	{
		return _grids[x, y];
	}

	// RVA 0x10FBA98
	public int GetGridNodeHoldingCount(int x, int y)
	{
		return _grids[x, y].HoldingActors.Count;
	}

	// RVA 0x10FBB34
	public bool IsGridWalkable(int x, int y)
	{
		bool walkable = false;
		if (x > -1 && x < _width && y > -1 && y < _height)
		{
			GridNode gn = _grids[x, y];
			if (!gn.Blocked)
			{
				walkable = gn.HoldingCount < 1;
			}
			else
			{
				walkable = false;
			}
		}
		return walkable;
	}

	// RVA 0x10FBC18
	public bool IsGridBlocked(int x, int y)
	{
		bool blocked = false;
		if (-1 < x && x < _width && -1 < y && y < _height)
		{
			GridNode node = _grids[x, y];
			blocked = node.Blocked;
		}
		return blocked;
	}

	// RVA 0x10FBA68
	public bool isPointInMap(int x, int y)
	{
		if (x < 0 || _width <= x || _height <= y)
		{
			return false;
		}
		return y >= 0;
	}

	// RVA 0x10F42A8
	public bool IsPositionInMap(Vector3 p)
	{
		if (_downLeft.X <= p.X && _downLeft.Z <= p.Z && p.X <= _upRight.X && p.Z <= _upRight.Z)
		{
			return true;
		}
		return false;
	}

	// RVA 0x10FBCE4
	public void SetGridHoldStatus(int x, int y, Actor actor, bool status)
	{
		if (x > -1 && x < _width && y > -1 && y < _height)
		{
			if (0.0f < actor.Transform.Radius)
			{
				List<Actor> holding = _grids[x, y].HoldingActors;
				if (status)
				{
					foreach (Actor a in holding)
					{
						if (a == actor)
						{
							return;
						}
					}
					holding.Add(actor);
					return;
				}
				int index = holding.Count;
				while (true)
				{
					index--;
					if (index < 0)
					{
						return;
					}
					if (holding[index] == actor)
					{
						break;
					}
				}
				holding.RemoveAt(index);
			}
		}
	}

	// RVA 0x10FBF8C
	public void CancelBlock(Rectangle area)
	{
		int xEnd = area.X + area.Width;
		for (int cx = area.X; cx < xEnd; cx++)
		{
			for (int cy = area.Y; cy < area.Y + area.Height; cy++)
			{
				SetGridBlockStatus(cx, cy, false);
			}
		}
		for (int bi = _blocks.Count - 1; bi >= 0; bi--)
		{
			if (_blocks[bi].area == area)
			{
				_blocks.RemoveAt(bi);
				return;
			}
		}
	}

	// RVA 0x10FC1F0
	public AABB SetStructureBlock(Rectangle area)
	{
		int xEnd = area.X + area.Width;
		int y0 = area.Y;
		int h = area.Height;
		for (int cx = area.X; cx < xEnd; cx++)
		{
			for (int cy = y0; cy < h + y0; cy++)
			{
				SetGridBlockStatus(cx, cy, true);
			}
		}
		AABB box = new AABB();
		Vector3 lo = GetGridPosition(area.X, y0) - _gridHalfSize;
		box.Bounds[0] = lo;
		Vector3 hi = GetGridPosition(xEnd - 1, y0 + h - 1) + _gridHalfSize;
		box.Bounds[1] = hi;
		_blocks.Add(new MapBlock(box, area));
		return box;
	}

	// RVA 0x10FC130
	public void SetGridBlockStatus(int x, int y, bool status)
	{
		_grids[x, y].Blocked = status;
	}

	// RVA 0x10FC4A4
	public List<Actor> GetActors(Vector3 pos1, Vector3 pos2)
	{
		List<Actor> result = new List<Actor>();
		_cachedHashset.Clear();
		Point g1 = GetGridByPosition(pos1);
		Point g2 = GetGridByPosition(pos2);
		int lowX = g1.X;
		int highX = g2.X;
		if (!(g1.X <= g2.X))
		{
			lowX = g2.X;
			highX = g1.X;
		}
		int lowY = g1.Y;
		int highY = g2.Y;
		if (!(g1.Y <= g2.Y))
		{
			lowY = g2.Y;
			highY = g1.Y;
		}
		int xs = lowX - (0 < lowX ? 1 : 0);
		if (highX < _width - 1)
		{
			highX = highX + 1;
		}
		if (highY < _height - 1)
		{
			highY = highY + 1;
		}
		for (int gx = xs; gx <= highX; gx++)
		{
			int ys = lowY - (0 < lowY ? 1 : 0);
			for (int gy = ys; gy <= highY; gy++)
			{
				GridNode gn = _grids[gx, gy];
				// PORT-CHECK: inner loop bound lost in pseudo-C (Count is fetched each iteration, then get_Item(i)); read as i < holdingActors.Count
				for (int i = 0; i < gn.HoldingActors.Count; i++)
				{
					Actor item = gn.HoldingActors[i];
					if (_cachedHashset.Add(item))
					{
						result.Add(item);
					}
				}
			}
		}
		return result;
	}

	// RVA 0x10FC798
	private GridNode[] getNeighbours(GridNode node)
	{
		GridNode[] result = new GridNode[_neighbourOffset.Length];
		// PORT-CHECK: loop bound lost in pseudo-C; read as i < _neighbourOffset.Length
		for (int i = 0; i < _neighbourOffset.Length; i++)
		{
			Point off = _neighbourOffset[i];
			GridNode nb = GetGridNodeWithCheck(off.X + (int)node.X, (int)node.Y + off.Y);
			result[i] = nb;
		}
		return result;
	}

	// RVA 0x10FB610
	private GridNode breadthFirstSearch(GridNode node)
	{
		Queue<GridNode> queue = new Queue<GridNode>();
		if (!IsGridWalkable((int)node.X, (int)node.Y))
		{
			bool[,] visited = new bool[_width, _height];
			queue.Enqueue(node);
			visited[node.X, node.Y] = true;
			// PORT-CHECK: loop condition lost in pseudo-C (Ghidra shows while(true) with Count/Dequeue); read as while (queue.Count > 0)
			while (queue.Count > 0)
			{
				GridNode current = queue.Dequeue();
				GridNode[] neighbours = getNeighbours(current);
				for (int i = 0; i < neighbours.Length; i++)
				{
					GridNode item = neighbours[i];
					if (item != null)
					{
						if (!visited[item.X, item.Y])
						{
							if (IsGridWalkable((int)item.X, (int)item.Y))
							{
								return item;
							}
							queue.Enqueue(item);
							visited[item.X, item.Y] = true;
						}
					}
				}
			}
			node = null;
		}
		return node;
	}
}
