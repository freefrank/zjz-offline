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
			throw null;
		}
		// RVA 0x10FB29C
		set
		{
			throw null;
		}
	}

	public short Width
	{
		// RVA 0x10F42E8
		get
		{
			throw null;
		}
	}

	public short Height
	{
		// RVA 0x10F42F0
		get
		{
			throw null;
		}
	}

	public Vector3 Pos
	{
		// RVA 0x10FB2A4
		get
		{
			throw null;
		}
	}

	public float GridSize
	{
		// RVA 0x10FB2B0
		get
		{
			throw null;
		}
	}

	public List<MapBlock> Blocks
	{
		// RVA 0x10FB2B8
		get
		{
			throw null;
		}
	}

	public Vector3 DownLeft
	{
		// RVA 0x10FB2C0
		get
		{
			throw null;
		}
	}

	public Vector3 UpRight
	{
		// RVA 0x10FB2CC
		get
		{
			throw null;
		}
	}

	// RVA 0x10FAEA4
	public Map(short width, short height, Vector3 pos, float size = 0.1f)
	{
		throw null;
	}

	// RVA 0x10FB2D8
	public void Init()
	{
		throw null;
	}

	// RVA 0x10F9B08
	public bool GetUnitValidPosition(Vector3 p, ref Point res)
	{
		throw null;
	}

	// RVA 0x10FB938
	public List<Actor> GetHoldingActors(Point start, Point end)
	{
		throw null;
	}

	// RVA 0x10EDC50
	public Point GetGridByPosition(Vector3 p)
	{
		throw null;
	}

	// RVA 0x10EDD3C
	public Vector3 GetGridPosition(int x, int y)
	{
		throw null;
	}

	// RVA 0x10FB9B0
	public GridNode GetGridNodeWithCheck(int x, int y)
	{
		throw null;
	}

	// RVA 0x10FB584
	public GridNode GetGridNode(int x, int y)
	{
		throw null;
	}

	// RVA 0x10FBA98
	public int GetGridNodeHoldingCount(int x, int y)
	{
		throw null;
	}

	// RVA 0x10FBB34
	public bool IsGridWalkable(int x, int y)
	{
		throw null;
	}

	// RVA 0x10FBC18
	public bool IsGridBlocked(int x, int y)
	{
		throw null;
	}

	// RVA 0x10FBA68
	public bool isPointInMap(int x, int y)
	{
		throw null;
	}

	// RVA 0x10F42A8
	public bool IsPositionInMap(Vector3 p)
	{
		throw null;
	}

	// RVA 0x10FBCE4
	public void SetGridHoldStatus(int x, int y, Actor actor, bool status)
	{
		throw null;
	}

	// RVA 0x10FBF8C
	public void CancelBlock(Rectangle area)
	{
		throw null;
	}

	// RVA 0x10FC1F0
	public AABB SetStructureBlock(Rectangle area)
	{
		throw null;
	}

	// RVA 0x10FC130
	public void SetGridBlockStatus(int x, int y, bool status)
	{
		throw null;
	}

	// RVA 0x10FC4A4
	public List<Actor> GetActors(Vector3 pos1, Vector3 pos2)
	{
		throw null;
	}

	// RVA 0x10FC798
	private GridNode[] getNeighbours(GridNode node)
	{
		throw null;
	}

	// RVA 0x10FB610
	private GridNode breadthFirstSearch(GridNode node)
	{
		throw null;
	}
}
