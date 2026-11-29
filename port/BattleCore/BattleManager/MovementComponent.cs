using System.Collections.Generic;

namespace BattleManager;

public class MovementComponent : ActorComponent
{
	private float _maxSpeed;

	private float _maxSteeringForce;

	private float _mass;

	private float _boundingRaduis;

	private Vector3 _vel;

	private float _speed;

	private Vector3 _destination;

	private float _desSpace;

	private bool _needMove;

	private float _slowingDistance;

	private Vector3 _steeringForce;

	private Vector3 _avoidanceForce;

	private Vector3 _arrivalForce;

	private Vector3 _seperateForce;

	private NeighbourComponent _neighbour;

	private List<Vector3> _historyHeading;

	private int _smoothCapacity;

	private int _nextUpdateSlot;

	private float _tH;

	private Vector3 _predictPosition;

	private CollisionPriority _currentCP;

	private List<Point> _waypointGrids;

	private List<Vector3> _waypoints;

	private Vector3 _boundingOffset;

	private Point _myGridPos;

	private MovingState _currentMovingState;

	private MovingState _lastMovingState;

	private int _currentWaypointIndex;

	private Vector3 _currentWaypoint;

	private bool _moving;

	private Point _targetGridPos;

	private Actor _collisionTarget;

	private bool _pathFinished;

	private Vector3 _deltaMovement;

	private int _stuckedCount;

	private int _maxStuckedCount;

	private Point _occupyStart;

	private Point _occupyEnd;

	private Map _map;

	private AttriComponent _attriComponent;

	private AIComponent _aiComponent;

	private bool _deadHandled;

	private List<int> _excludedActors;

	public Vector3 Velocity
	{
		// RVA 0xD4CFA0
		get
		{
			throw null;
		}
	}

	public float MaxSpeed
	{
		// RVA 0xD4CFAC
		get
		{
			throw null;
		}
	}

	public float Speed
	{
		// RVA 0xD4CFB4
		get
		{
			throw null;
		}
	}

	public float MaxForce
	{
		// RVA 0xD4CFBC
		get
		{
			throw null;
		}
	}

	public Vector3 AvoidanceForce
	{
		// RVA 0xD4CFC4
		get
		{
			throw null;
		}
	}

	public Vector3 ArrivalForce
	{
		// RVA 0xD4CFD0
		get
		{
			throw null;
		}
	}

	public Vector3 SteeringForce
	{
		// RVA 0xD4CFDC
		get
		{
			throw null;
		}
	}

	public CollisionPriority CurrentCP
	{
		// RVA 0xD4CFE8
		get
		{
			throw null;
		}
	}

	public Point MyGridPos
	{
		// RVA 0xD4CFF0
		get
		{
			throw null;
		}
	}

	public Vector3 CurrentWaypoint
	{
		// RVA 0xD4CFF8
		get
		{
			throw null;
		}
	}

	public Vector3 PredictPosition
	{
		// RVA 0xD4D004
		get
		{
			throw null;
		}
	}

	public List<Vector3> Waypoints
	{
		// RVA 0xD4D010
		get
		{
			throw null;
		}
	}

	public MovingState CurrentMovingStatus
	{
		// RVA 0xD4D018
		get
		{
			throw null;
		}
	}

	public Vector3 SeperateForce
	{
		// RVA 0xD4D020
		get
		{
			throw null;
		}
	}

	public bool NeedMove
	{
		// RVA 0xD4D02C
		get
		{
			throw null;
		}
	}

	public List<int> ExcludedActors
	{
		// RVA 0xD4CEEC
		get
		{
			throw null;
		}
	}

	public Actor SenseTarget
	{
		// RVA 0xD4D034
		get
		{
			throw null;
		}
		// RVA 0xD4CEF4
		set
		{
			throw null;
		}
	}

	// RVA 0xD4D03C
	public override void Init()
	{
		throw null;
	}

	// RVA 0xD4D5F4
	public override void Start()
	{
		throw null;
	}

	// RVA 0xD4D66C
	public void StopMove()
	{
		throw null;
	}

	// RVA 0xD4D72C
	public void SetDestination(Vector3 desination, float space)
	{
		throw null;
	}

	// RVA 0xD4DA9C
	public override void Deposed()
	{
		throw null;
	}

	// RVA 0xD4DCDC
	public override void Update(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD4E104
	public void FreshOccupyGrid()
	{
		throw null;
	}

	// RVA 0xD4E130
	private void actorBreakout()
	{
		throw null;
	}

	// RVA 0xD4D54C
	private void changeBattleMap()
	{
		throw null;
	}

	// RVA 0xD4E294
	private void move(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD4F108
	private void actorAppear()
	{
		throw null;
	}

	// RVA 0xD4DB60
	private void actorDead(Actor source)
	{
		throw null;
	}

	// RVA 0xD4DE30
	private void movementState(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD4F964
	private void startMove()
	{
		throw null;
	}

	// RVA 0xD4F368
	private void moveToWaypoint(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD4FA20
	private bool checkPositionIsBlocked(Vector3 position)
	{
		throw null;
	}

	// RVA 0xD4F974
	private Actor checkFutureCollision(Vector3 predictPosition)
	{
		throw null;
	}

	// RVA 0xD4FAB0
	private Actor checkCollision(List<Actor> neighbours, Vector3 predictPosition)
	{
		throw null;
	}

	// RVA 0xD4FDE0
	private Actor checkCollision(Vector3 position)
	{
		throw null;
	}

	// RVA 0xD4F2F8
	private void changeStatus(MovingState status)
	{
		throw null;
	}

	// RVA 0xD500C8
	private void reFindPath(AABB aabb, Rectangle area)
	{
		throw null;
	}

	// RVA 0xD4D8FC
	private void findPath(Vector3 des, Point targetGrid, float desSpace)
	{
		throw null;
	}

	// RVA 0xD502FC
	private void getPathResult(bool result, List<Vector3> waypoints)
	{
		throw null;
	}

	// RVA 0xD4F10C
	private bool grabNextWaypoint()
	{
		throw null;
	}

	// RVA 0xD4DF9C
	private void occupyGrid()
	{
		throw null;
	}

	// RVA 0xD4DD5C
	private void setGridOccupiedStatus(Point start, Point end, bool status)
	{
		throw null;
	}

	// RVA 0xD4F300
	private void setWaypoint(Vector3 waypoint)
	{
		throw null;
	}

	// RVA 0xD50A74
	private bool getValidPathStartPos(Vector3 position, int mask, ref Point waypoint)
	{
		throw null;
	}

	// RVA 0xD5058C
	private bool checkConnectivity(Vector3 startPos, Vector3 endPos, List<Actor> neighbours)
	{
		throw null;
	}

	// RVA 0xD50D68
	private bool intersectWithBlocks(Vector3 origin, Vector3 dir, float mag)
	{
		throw null;
	}

	// RVA 0xD50F00
	private bool intersectWithAABB(Vector3 orignal, Vector3 inverDir, AABB aabb, float t)
	{
		throw null;
	}

	// RVA 0xD511A0
	private bool checkConnectivityByBlock(Point start, Point end)
	{
		throw null;
	}

	// RVA 0xD4EF14
	private Vector3 smoothHeading(Vector3 currentHeading)
	{
		throw null;
	}

	// RVA 0xD51388
	protected Vector3 seek(Vector3 targetPos)
	{
		throw null;
	}

	// RVA 0xD4ED64
	protected Vector3 arrival(Vector3 targetPos)
	{
		throw null;
	}

	// RVA 0xD51474
	private Vector3 seperate(List<Actor> neighbours)
	{
		throw null;
	}

	// RVA 0xD4E7D8
	private Vector3 avoidanceForce(List<Actor> neighbours)
	{
		throw null;
	}

	// RVA 0xD5176C
	private float timeToCollision(MovementComponent av, MovementComponent bv)
	{
		throw null;
	}

	// RVA 0xD51A20
	private Vector3 avoidanceForceWithBox(List<Actor> neighbours)
	{
		throw null;
	}

	// RVA 0xD4EC20
	private bool accumulate(Vector3 ToAdd, float maxMag, ref Vector3 current)
	{
		throw null;
	}

	// RVA 0xD51FC0
	public MovementComponent()
	{
		throw null;
	}
}
