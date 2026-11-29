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
			return _vel;
		}
	}

	public float MaxSpeed
	{
		// RVA 0xD4CFAC
		get
		{
			return _maxSpeed;
		}
	}

	public float Speed
	{
		// RVA 0xD4CFB4
		get
		{
			return _speed;
		}
	}

	public float MaxForce
	{
		// RVA 0xD4CFBC
		get
		{
			return _maxSteeringForce;
		}
	}

	public Vector3 AvoidanceForce
	{
		// RVA 0xD4CFC4
		get
		{
			return _avoidanceForce;
		}
	}

	public Vector3 ArrivalForce
	{
		// RVA 0xD4CFD0
		get
		{
			return _arrivalForce;
		}
	}

	public Vector3 SteeringForce
	{
		// RVA 0xD4CFDC
		get
		{
			return _steeringForce;
		}
	}

	public CollisionPriority CurrentCP
	{
		// RVA 0xD4CFE8
		get
		{
			return _currentCP;
		}
	}

	public Point MyGridPos
	{
		// RVA 0xD4CFF0
		get
		{
			return _myGridPos;
		}
	}

	public Vector3 CurrentWaypoint
	{
		// RVA 0xD4CFF8
		get
		{
			return _currentWaypoint;
		}
	}

	public Vector3 PredictPosition
	{
		// RVA 0xD4D004
		get
		{
			return _predictPosition;
		}
	}

	public List<Vector3> Waypoints
	{
		// RVA 0xD4D010
		get
		{
			return _waypoints;
		}
	}

	public MovingState CurrentMovingStatus
	{
		// RVA 0xD4D018
		get
		{
			return _currentMovingState;
		}
	}

	public Vector3 SeperateForce
	{
		// RVA 0xD4D020
		get
		{
			return _seperateForce;
		}
	}

	public bool NeedMove
	{
		// RVA 0xD4D02C
		get
		{
			return _needMove;
		}
	}

	public List<int> ExcludedActors
	{
		// RVA 0xD4CEEC
		get
		{
			return _excludedActors;
		}
	}

	public Actor SenseTarget
	{
		// RVA 0xD4D034
		get
		{
			return _SenseTarget_k__BackingField;
		}
		// RVA 0xD4CEF4
		set
		{
			_SenseTarget_k__BackingField = value;
		}
	}

	// RVA 0xD4D03C
	public override void Init()
	{
		base.Init();
		_boundingRaduis = _transform.Radius;
		_historyHeading = new List<Vector3>(_smoothCapacity);
		for (int i = 0; i < _smoothCapacity; i++)
		{
			_historyHeading.Add(Vector3.Zero);
		}
		changeBattleMap();
		float radiusA = _transform.Radius;
		float radiusB = _transform.Radius;
		_boundingOffset = new Vector3(radiusA + -0.01f, 0f, radiusB + -0.01f);
		_myGridPos = _map.GetGridByPosition(_transform.Position);
		_waypoints = new List<Vector3>();
		_attriComponent = _actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		_aiComponent = _actor.GetComponent<AIComponent>(ComponentType.AIComponent);
		// The delegate constructors lost their (target, method) arguments in the decompile; the handlers are
		// matched by delegate signature and name.
		_actor.Battle.BattleMapChangedEvent += new BattleMapChangedEventHandler(reFindPath);
		_actor.ActorMovementEvent += new ActorMovementEventHander(SetDestination);
		_actor.ActorStopMoveEvent += new ActorStopMoveEventHandler(StopMove);
		_actor.ActorDeadEvent += new ActorDeadEventHandler(actorDead);
		// PORT-CHECK: ActorChangeBattleLineEventHandler() could also be startMove/FreshOccupyGrid; changeBattleMap chosen by name
		_actor.ActorChangeBattleLineEvent += new ActorChangeBattleLineEventHandler(changeBattleMap);
		_actor.ActorAppearEvent += new ActorAppearEventHandler(actorAppear);
		_actor.ActorBeforeBreakoutEvent += new ActorBreakoutEventHandler(actorBreakout);
		// PORT-CHECK: ActorSpecailDeadEventHandler(Actor) has only actorDead(Actor) as a signature match
		_actor.ActorSpecailDeadEvent += new ActorSpecailDeadEventHandler(actorDead);
	}

	// RVA 0xD4D5F4
	public override void Start()
	{
		base.Start();
		_neighbour = _actor.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent);
	}

	// RVA 0xD4D66C
	public void StopMove()
	{
		_needMove = false;
		_pathFinished = true;
		_vel = Vector3.Zero;
		_speed = 0f;
		_currentCP = CollisionPriority.StopMoving;
		Vector3 stopPos = Transform.Position;
		Point stopGrid = _myGridPos;
		_predictPosition = stopPos;
		_currentMovingState = MovingState.Stop;
		_targetGridPos = stopGrid;
	}

	// RVA 0xD4D72C
	public void SetDestination(Vector3 desination, float space)
	{
		_myGridPos = _map.GetGridByPosition(_transform.Position);
		_speed = _attriComponent.Get(AttriType.moveSpeed);
		if (0f < _speed)
		{
			_destination = desination;
			_desSpace = space;
			Point destGrid = _map.GetGridByPosition(desination);
			Point oldTarget = _targetGridPos;
			if (destGrid.X != oldTarget.X || destGrid.Y != oldTarget.Y || _pathFinished != false)
			{
				_targetGridPos = destGrid;
				float desSpace = _desSpace;
				Vector3 startPos = _transform.Position;
				Point startGrid = _myGridPos;
				float radius = _boundingRaduis;
				OnPathComplete complete = new OnPathComplete(getPathResult);
				int actorId = _actor.ActorID;
				Map battleMap = _actor.GetBattleMap();
				PathSystem pathSystem = _actor.Battle.PathSystem;
				// PORT-CHECK: the pseudo-C calls PathSystem.find directly; FindPathRequest (0xD502C0) is its public wrapper
				// (memcpy of the request, then find) and is what the C# source called. PathRequest property setters are
				// auto-properties that no batch has filled in yet.
				PathRequest request = new PathRequest();
				request.StartPoint = startPos;
				request.DesPoint = desination;
				request.StartGrid = startGrid;
				request.TargetGrid = destGrid;
				request.Radius = radius;
				request.PathComplete = complete;
				request.DesSpace = desSpace;
				request.ActorID = actorId;
				request.BattleMap = battleMap;
				pathSystem.FindPathRequest(request);
				return;
			}
		}
	}

	// RVA 0xD4DA9C
	public override void Deposed()
	{
		// PORT-CHECK: the argument of actorDead is garbage in the decompile (unused by actorDead); null passed
		actorDead(null);
		base.Deposed();
		_actor.Battle.BattleMapChangedEvent -= new BattleMapChangedEventHandler(reFindPath);
	}

	// RVA 0xD4DCDC
	public override void Update(float deltaTime)
	{
		if (_needMove != false)
		{
			if (!_actor.Dead)
			{
				setGridOccupiedStatus(_occupyStart, _occupyEnd, false);
				movementState(deltaTime);
				Vector3 pos = _transform.Position;
				Vector3 boundingOffset = _boundingOffset;
				Vector3 minPos = pos - boundingOffset;
				Vector3 maxPos = pos + _boundingOffset;
				Point endGrid = _map.GetGridByPosition(minPos);
				_occupyStart = endGrid;
				endGrid = _map.GetGridByPosition(maxPos);
				_occupyEnd = endGrid;
				Point startGrid = _occupyStart;
				if (0f < _transform.Radius)
				{
					int gy = startGrid.Y;
					while (gy <= endGrid.Y)
					{
						if (startGrid.X <= endGrid.X)
						{
							int gx = startGrid.X;
							do
							{
								_map.SetGridHoldStatus(gx, gy, _actor, true);
								gx = gx + 1;
							}
							while (gx <= endGrid.X);
						}
						gy = gy + 1;
					}
				}
				return;
			}
		}
	}

	// RVA 0xD4E104
	public void FreshOccupyGrid()
	{
		setGridOccupiedStatus(_occupyStart, _occupyEnd, false);
		Vector3 pos = _transform.Position;
		Vector3 minPos = pos - _boundingOffset;
		Vector3 maxPos = pos + _boundingOffset;
		Point startGrid = _map.GetGridByPosition(minPos);
		_occupyStart = startGrid;
		Point endGrid = _map.GetGridByPosition(maxPos);
		_occupyEnd = endGrid;
		if (0.0f < _transform.Radius)
		{
			int y = startGrid.Y;
			while (y <= endGrid.Y)
			{
				for (int x = startGrid.X; x <= endGrid.X; x++)
				{
					_map.SetGridHoldStatus(x, y, _actor, true);
				}
				y = y + 1;
			}
		}
	}

	// RVA 0xD4E130
	private void actorBreakout()
	{
		setGridOccupiedStatus(_occupyStart, _occupyEnd, false);
		Vector3 pos = _transform.Position;
		Vector3 boundingOffset = _boundingOffset;
		Vector3 minPos = pos - boundingOffset;
		Vector3 maxPos = pos + _boundingOffset;
		Point grid = _map.GetGridByPosition(minPos);
		_occupyStart = grid;
		grid = _map.GetGridByPosition(maxPos);
		_occupyEnd = grid;
	}

	// RVA 0xD4D54C
	private void changeBattleMap()
	{
		_map = _actor.GetBattleMap();
		_myGridPos = _map.GetGridByPosition(_transform.Position);
	}

	// RVA 0xD4E294
	private void move(float deltaTime)
	{
		_steeringForce = Vector3.Zero;
		List<Actor> myNeighbours = _neighbour.MyNeighbours;
		Vector3 avoid = avoidanceForce(myNeighbours);
		avoid = avoid * 5f;
		float maxForce = _maxSteeringForce;
		_avoidanceForce = avoid;
		if (accumulate(avoid, maxForce, ref _steeringForce))
		{
			accumulate(_seperateForce, _maxSteeringForce, ref _steeringForce);
			Vector3 arrive = arrival(_destination);
			arrive = arrive * 3f;
			maxForce = _maxSteeringForce;
			_arrivalForce = arrive;
			accumulate(arrive, maxForce, ref _steeringForce);
		}
		Vector3 steering = _steeringForce;
		float mass = _mass;
		Vector3 accel = steering / mass;
		Vector3 oldVel = _vel;
		accel = accel * deltaTime;
		Vector3 newVel = oldVel + accel;
		TransformComponent tr = _transform;
		_vel = newVel;
		Vector3 heading = tr.Heading;
		heading = smoothHeading(heading);
		tr.SmoothHeading = heading;
		_speed = _vel.Length();
		if (_maxSpeed < _speed)
		{
			Vector3 velNorm = Vector3.Normalize(_vel);
			velNorm = velNorm * _maxSpeed;
			float capSpeed = _maxSpeed;
			_vel = velNorm;
			_speed = capSpeed;
		}
		Vector3 curPos = _transform.Position;
		Vector3 stepVel = _vel;
		Vector3 step = stepVel * deltaTime;
		Vector3 newPos = curPos + step;
		Vector3 lookAhead = deltaTime * _vel;
		lookAhead = newPos + lookAhead;
		_transform.Position = newPos;
		_myGridPos = _map.GetGridByPosition(_transform.Position);
		_predictPosition = lookAhead;
		if (0.0001f <= _vel.LengthSquared())
		{
			Vector3 dirVel = _vel;
			Vector3 newHeading = Vector3.Normalize(dirVel);
			_transform.Heading = newHeading;
			_transform.Siding = new Vector3(-newHeading.Z, newHeading.Y, newHeading.X);
		}
	}

	// RVA 0xD4F108
	private void actorAppear()
	{
		Vector3 pos = _transform.Position;
		Vector3 boundingOffset = _boundingOffset;
		Vector3 minPos = pos - boundingOffset;
		Vector3 maxPos = pos + _boundingOffset;
		Point endGrid = _map.GetGridByPosition(minPos);
		_occupyStart = endGrid;
		endGrid = _map.GetGridByPosition(maxPos);
		_occupyEnd = endGrid;
		Point startGrid = _occupyStart;
		if (0f < _transform.Radius)
		{
			int gy = startGrid.Y;
			while (gy <= endGrid.Y)
			{
				if (startGrid.X <= endGrid.X)
				{
					int gx = startGrid.X;
					do
					{
						_map.SetGridHoldStatus(gx, gy, _actor, true);
						gx = gx + 1;
					}
					while (gx <= endGrid.X);
				}
				gy = gy + 1;
			}
		}
	}

	// RVA 0xD4DB60
	private void actorDead(Actor source)
	{
		if (_deadHandled == false)
		{
			Vector3 pos = _transform.Position;
			Vector3 boundingOffset = _boundingOffset;
			Vector3 minPos = pos - boundingOffset;
			Vector3 maxPos = pos + _boundingOffset;
			Point startGrid = _map.GetGridByPosition(minPos);
			_occupyStart = startGrid;
			Point endGrid = _map.GetGridByPosition(maxPos);
			_occupyEnd = endGrid;
			setGridOccupiedStatus(_occupyStart, endGrid, false);
			_deadHandled = true;
		}
	}

	// RVA 0xD4DE30
	private void movementState(float deltaTime)
	{
		int movingStatus = (int)_currentMovingState;
		int stateNow = (int)_lastMovingState;
		if (stateNow != movingStatus)
		{
			_lastMovingState = (MovingState)movingStatus;
			_actor.OnActorMovingStateChangeEvent((MovingState)movingStatus);
			stateNow = (int)_currentMovingState;
		}
		switch (stateNow)
		{
			case 2:
			{
				if (!grabNextWaypoint())
				{
					_currentMovingState = MovingState.ReachedGoal;
					return;
				}
				List<Vector3> wpList = _waypoints;
				int wpIndex = _currentWaypointIndex;
				_currentMovingState = MovingState.MoveToWaypoint;
				_currentCP = CollisionPriority.Moving;
				Vector3 nextWp = wpList[wpIndex];
				setWaypoint(nextWp);
				// the compiler inlined moveToWaypoint here (the block is identical to the body of 0xD4F368)
				moveToWaypoint(deltaTime);
				return;
			}
			case 3:
			{
				_needMove = false;
				_pathFinished = true;
				_vel = Vector3.Zero;
				_speed = 0f;
				_currentCP = CollisionPriority.StopMoving;
				Vector3 goalPos = Transform.Position;
				Point goalGrid = _myGridPos;
				_predictPosition = goalPos;
				_currentMovingState = MovingState.Stop;
				_targetGridPos = goalGrid;
				return;
			}
			case 4:
				moveToWaypoint(deltaTime);
				return;
			case 6:
			{
				StopMove();
				FiniteStateMachine fsm = _aiComponent.FSM;
				WaitMessage waitMessage = new WaitMessage(0.2f);
				fsm.HandlerMessage(waitMessage);
				return;
			}
			default:
				return;
		}
	}

	// RVA 0xD4F964
	private void startMove()
	{
		_pathFinished = false;
		_needMove = true;
	}

	// RVA 0xD4F368
	private void moveToWaypoint(float deltaTime)
	{
		Vector3 toWaypoint = _currentWaypoint - _transform.Position;
		float distance = toWaypoint.Length();
		if (distance <= 0.0001f)
		{
			_transform.Position = _currentWaypoint;
			_moving = false;
		}
		else
		{
			toWaypoint.Normalize();
			_speed = _attriComponent.Get(AttriType.moveSpeed);
			Vector3 velocity = _speed * toWaypoint;
			_vel = velocity;
			Vector3 stepVec = velocity * deltaTime;
			float stepLen = stepVec.Length();
			TransformComponent tr = _transform;
			if (stepLen <= distance || distance <= 0f || stepLen <= 0f)
			{
				Vector3 newPos = tr.Position + stepVec;
				Vector3 lookAhead = deltaTime * _vel;
				lookAhead = newPos + lookAhead;
				Actor blocker = checkFutureCollision(lookAhead);
				_collisionTarget = blocker;
				if (blocker != null)
				{
					MovementComponent blockerMove = blocker.GetComponent<MovementComponent>(ComponentType.MovementComponent);
					AIComponent blockerAi = _collisionTarget.GetComponent<AIComponent>(ComponentType.AIComponent);
					AIComponent waitAi;
					float waitTime;
					if (blockerMove == null || blockerMove._needMove == false || _speed <= blockerMove._speed)
					{
						waitAi = _aiComponent;
						waitTime = 0.2f;
					}
					else
					{
						blockerAi.WaitingForCollision(0.5f);
						waitAi = _aiComponent;
						waitTime = 0.1f;
					}
					waitAi.WaitingForCollision(waitTime);
					return;
				}
				_transform.Position = newPos;
				_myGridPos = _map.GetGridByPosition(_transform.Position);
				_predictPosition = lookAhead;
				if (0.0001f <= _vel.LengthSquared())
				{
					Vector3 velDir = _vel;
					Vector3 heading = Vector3.Normalize(velDir);
					_transform.Heading = heading;
					_transform.Siding = new Vector3(-heading.Z, heading.Y, heading.X);
				}
				Vector3 predictGap = _predictPosition - _currentWaypoint;
				if (0.001f <= predictGap.LengthSquared())
				{
					Vector3 posGap = _transform.Position - _currentWaypoint;
					if (0.001f <= posGap.LengthSquared())
					{
						return;
					}
				}
			}
			else
			{
				tr.Position = _currentWaypoint;
			}
		}
		_currentMovingState = MovingState.IncrementWaypoint;
	}

	// RVA 0xD4FA20
	private bool checkPositionIsBlocked(Vector3 position)
	{
		Point gridPoint = _map.GetGridByPosition(position);
		Map blockMap = _map;
		if (-1 < gridPoint.X && gridPoint.X < (int)blockMap.Width)
		{
			// the 64-bit sign test of the Point in the pseudo-C is the sign of Y
			if (-1 < gridPoint.Y && gridPoint.Y < (int)blockMap.Height)
			{
				return blockMap.Grids[gridPoint.X, gridPoint.Y].Blocked;
			}
		}
		return false;
	}

	// RVA 0xD4F974
	private Actor checkFutureCollision(Vector3 predictPosition)
	{
		Actor myHit = checkCollision(_neighbour.MyNeighbours, predictPosition);
		if (myHit != null)
		{
			return myHit;
		}
		List<Actor> enemies = _neighbour.EnemyNeighbours;
		foreach (Actor candidate in enemies)
		{
			if (candidate.ActorID == _actor.ActorID)
			{
				continue;
			}
			MovementComponent candidateMove = candidate.GetComponent<MovementComponent>(ComponentType.MovementComponent);
			float candidateRadius = candidate.Transform.Radius;
			float myRadius = _boundingRaduis;
			Vector3 candidatePredict = candidateMove._predictPosition;
			Vector3 gap = candidatePredict - predictPosition;
			float gapSq = gap.LengthSquared();
			float radiusSum = candidateRadius + myRadius;
			// PORT-CHECK: radiusSum * radiusSum + -0.02f may be a fused multiply-add on the phone (no FP-ORDER block given)
			if (radiusSum * radiusSum + -0.02f <= gapSq)
			{
				continue;
			}
			return candidate;
		}
		return null;
	}

	// RVA 0xD4FAB0
	private Actor checkCollision(List<Actor> neighbours, Vector3 predictPosition)
	{
		foreach (Actor candidate in neighbours)
		{
			if (candidate.ActorID == _actor.ActorID)
			{
				continue;
			}
			MovementComponent candidateMove = candidate.GetComponent<MovementComponent>(ComponentType.MovementComponent);
			float candidateRadius = candidate.Transform.Radius;
			float myRadius = _boundingRaduis;
			Vector3 candidatePredict = candidateMove._predictPosition;
			Vector3 gap = candidatePredict - predictPosition;
			float gapSq = gap.LengthSquared();
			float radiusSum = candidateRadius + myRadius;
			// PORT-CHECK: radiusSum * radiusSum + -0.02f may be a fused multiply-add on the phone (no FP-ORDER block given)
			if (radiusSum * radiusSum + -0.02f <= gapSq)
			{
				continue;
			}
			return candidate;
		}
		return null;
	}

	// RVA 0xD4FDE0
	private Actor checkCollision(Vector3 position)
	{
		List<Actor> near = _neighbour.MyNeighbours;
		foreach (Actor candidate in near)
		{
			if (candidate.ActorID == _actor.ActorID)
			{
				continue;
			}
			// result unused in the original, the call is kept
			candidate.GetComponent<MovementComponent>(ComponentType.MovementComponent);
			float candidateRadius = candidate.Transform.Radius;
			float myRadius = _boundingRaduis;
			Vector3 candidatePos = candidate.Transform.Position;
			Vector3 gap = candidatePos - position;
			float gapSq = gap.LengthSquared();
			float radiusSum = candidateRadius + myRadius;
			if (radiusSum * radiusSum <= gapSq)
			{
				continue;
			}
			return candidate;
		}
		return null;
	}

	// RVA 0xD4F2F8
	private void changeStatus(MovingState status)
	{
		_currentMovingState = status;
	}

	// RVA 0xD500C8
	private void reFindPath(AABB aabb, Rectangle area)
	{
		if (_needMove != false && _pathFinished == false)
		{
			// the MoveNext-false exit (goto dispose) and get_Current were dropped from the cleaned pseudo-C
			foreach (Vector3 waypoint in _waypoints)
			{
				Point waypointGrid = _map.GetGridByPosition(waypoint);
				if (area.Contains(waypointGrid))
				{
					findPath(_destination, _targetGridPos, _desSpace);
					break;
				}
			}
		}
	}

	// RVA 0xD4D8FC
	private void findPath(Vector3 des, Point targetGrid, float desSpace)
	{
		Vector3 fpStart = _transform.Position;
		Point fpStartGrid = _myGridPos;
		float fpRadius = _boundingRaduis;
		OnPathComplete fpComplete = new OnPathComplete(getPathResult);
		int fpActorId = _actor.ActorID;
		Map fpMap = _actor.GetBattleMap();
		PathSystem fpPathSystem = _actor.Battle.PathSystem;
		// PORT-CHECK: see SetDestination (PathSystem.find vs FindPathRequest)
		PathRequest fpRequest = new PathRequest();
		fpRequest.StartPoint = fpStart;
		fpRequest.DesPoint = des;
		fpRequest.StartGrid = fpStartGrid;
		fpRequest.TargetGrid = targetGrid;
		fpRequest.Radius = fpRadius;
		fpRequest.PathComplete = fpComplete;
		fpRequest.DesSpace = desSpace;
		fpRequest.ActorID = fpActorId;
		fpRequest.BattleMap = fpMap;
		fpPathSystem.FindPathRequest(fpRequest);
	}

	// RVA 0xD502FC
	private void getPathResult(bool result, List<Vector3> waypoints)
	{
		if (waypoints.Count < 2)
		{
			_stuckedCount = MathHelper.Min(_stuckedCount, _maxStuckedCount);
			// result unused in the original, the call is kept
			_actor.GetComponent<AIComponent>(ComponentType.AIComponent);
			if (SenseTarget != null)
			{
				_excludedActors.Add(SenseTarget.ActorID);
			}
			_aiComponent.WaitingForCollision((float)_stuckedCount * 0.2f);
			_stuckedCount = _stuckedCount + 1;
		}
		else
		{
			_stuckedCount = 0;
			_excludedActors.Clear();
			_pathFinished = false;
			_waypoints.Clear();
			_waypoints.Add(_transform.Position);
			// the loop exit (i >= Count) was dropped from the cleaned pseudo-C; restored from the raw decompile
			for (int i = 0; i < waypoints.Count; i++)
			{
				_waypoints.Add(waypoints[i]);
			}
			_currentWaypointIndex = 0;
			_pathFinished = false;
			_needMove = true;
			_currentMovingState = MovingState.IncrementWaypoint;
		}
	}

	// RVA 0xD4F10C
	private bool grabNextWaypoint()
	{
		int fromIndex = _currentWaypointIndex;
		int wpCount = _waypoints.Count;
		int nextIndex = fromIndex + 1;
		if (fromIndex + 1 < wpCount)
		{
			int reached;
			bool connected;
			// the "if (Count <= index) break;" test was dropped from the cleaned pseudo-C; restored from the raw decompile
			do
			{
				reached = nextIndex;
				nextIndex = reached + 1;
				if (_waypoints.Count <= nextIndex)
				{
					break;
				}
				Vector3 segA = _waypoints[fromIndex];
				Vector3 segB = _waypoints[nextIndex];
				List<Actor> segActors = _map.GetActors(segA, segB);
				Vector3 checkA = _waypoints[fromIndex];
				Vector3 checkB = _waypoints[nextIndex];
				connected = checkConnectivity(checkA, checkB, segActors);
			}
			while (connected);
			_currentWaypointIndex = reached;
			return true;
		}
		return false;
	}

	// RVA 0xD4DF9C
	private void occupyGrid()
	{
		Vector3 pos = _transform.Position;
		Vector3 boundingOffset = _boundingOffset;
		Vector3 minPos = pos - boundingOffset;
		Vector3 maxPos = pos + _boundingOffset;
		Point endGrid = _map.GetGridByPosition(minPos);
		_occupyStart = endGrid;
		endGrid = _map.GetGridByPosition(maxPos);
		_occupyEnd = endGrid;
		Point startGrid = _occupyStart;
		if (0f < _transform.Radius)
		{
			int gy = startGrid.Y;
			while (gy <= endGrid.Y)
			{
				if (startGrid.X <= endGrid.X)
				{
					int gx = startGrid.X;
					do
					{
						_map.SetGridHoldStatus(gx, gy, _actor, true);
						gx = gx + 1;
					}
					while (gx <= endGrid.X);
				}
				gy = gy + 1;
			}
		}
	}

	// RVA 0xD4DD5C
	private void setGridOccupiedStatus(Point start, Point end, bool status)
	{
		if (0f < _transform.Radius)
		{
			int gy = start.Y;
			while (gy <= end.Y)
			{
				if (start.X <= end.X)
				{
					int gx = start.X;
					do
					{
						_map.SetGridHoldStatus(gx, gy, _actor, status);
						gx = gx + 1;
					}
					while (gx <= end.X);
				}
				gy = gy + 1;
			}
		}
	}

	// RVA 0xD4F300
	private void setWaypoint(Vector3 waypoint)
	{
		_moving = true;
		_currentWaypoint = waypoint;
		// the compiler inlined Actor.OnActorWaypointEvent (invoke of the ActorWaypointEvent delegate list)
		_actor.OnActorWaypointEvent(waypoint);
	}

	// RVA 0xD50A74
	private bool getValidPathStartPos(Vector3 position, int mask, ref Point waypoint)
	{
		Point[] offsets = new Point[4];
		offsets[0] = new Point(0, -1);
		offsets[1] = new Point(1, 0);
		offsets[2] = new Point(0, 1);
		offsets[3] = new Point(-1, 0);
		Point startGridPos = _map.GetGridByPosition(position);
		bool found = false;
		float bestDistSq = 3.4028235E+38f;
		for (int i = 0; i < offsets.Length; i++)
		{
			if (((1 << (i & 0x1f)) & mask) == 0)
			{
				int gx = offsets[i].X + startGridPos.X;
				int gy = offsets[i].Y + startGridPos.Y;
				if (_map.IsGridWalkable(gx, gy))
				{
					Vector3 gridPos = _map.GetGridPosition(gx, gy);
					Vector3 gap = gridPos - _currentWaypoint;
					float distSq = gap.LengthSquared();
					if (distSq < bestDistSq)
					{
						waypoint.X = gx;
						waypoint.Y = gy;
						found = true;
						bestDistSq = distSq;
					}
				}
			}
		}
		return found;
	}

	// RVA 0xD5058C
	private bool checkConnectivity(Vector3 startPos, Vector3 endPos, List<Actor> neighbours)
	{
		Vector3 segment = endPos - startPos;
		float divider = segment.Length();
		Vector3 dir = segment / divider;
		float negDirZ = -dir.Z;
		Vector3 perp = new Vector3(negDirZ, 0f, dir.X);
		float radius1 = _transform.Radius;
		Vector3 offset1 = perp * radius1;
		Vector3 originA = startPos + offset1;
		if (intersectWithBlocks(originA, dir, divider))
		{
			return false;
		}
		float radius2 = _transform.Radius;
		Vector3 offset2 = perp * radius2;
		Vector3 originB = startPos - offset2;
		if (intersectWithBlocks(originB, dir, divider))
		{
			return false;
		}
		Vector3 negStart = -startPos;
		float startAlong = Vector3.Dot(negStart, dir);
		negStart = -startPos;
		float startSide = Vector3.Dot(negStart, perp);
		foreach (Actor candidate in neighbours)
		{
			if (_actor == candidate)
			{
				continue;
			}
			TransformComponent candidateTransform = candidate.Transform;
			MovementComponent candidateMove = candidate.GetComponent<MovementComponent>(ComponentType.MovementComponent);
			Vector3 candidatePos = candidateTransform.Position;
			Vector3 candidatePos2 = candidateTransform.Position;
			// Vector2 (X, Z) of the candidate position
			float px = candidatePos.X;
			float py = candidatePos2.Z;
			// FP-ORDER: (startAlong + ((dir.X * px) + (dir.Z * py)))
			float along = startAlong + (dir.X * px + dir.Z * py);
			if (along <= 0f || divider + _boundingRaduis <= along)
			{
				continue;
			}
			// FP-ORDER: (startSide + ((px * negDirZ) + (dir.X * py)))
			float side = MathHelper.Abs(startSide + (px * negDirZ + dir.X * py));
			if (_boundingRaduis + candidateMove._boundingRaduis <= side)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	// RVA 0xD50D68
	private bool intersectWithBlocks(Vector3 origin, Vector3 dir, float mag)
	{
		List<MapBlock> blocks = _map.Blocks;
		Ray ray = new Ray(origin, dir);
		int blockIndex = 0;
		do
		{
			if (blocks.Count <= blockIndex)
			{
				return false;
			}
			MapBlock block = blocks[blockIndex];
			bool hit = block.aabb.InsectRay(ray, mag);
			blockIndex = blockIndex + 1;
			if (hit)
			{
				return true;
			}
		}
		while (true);
	}

	// RVA 0xD50F00
	private bool intersectWithAABB(Vector3 orignal, Vector3 inverDir, AABB aabb, float t)
	{
		int[] sign = new int[2];
		sign[0] = (inverDir.X < 0f) ? 1 : 0;
		sign[1] = (inverDir.Z < 0f) ? 1 : 0;
		Vector3[] bounds = aabb.Bounds;
		float lowX = bounds[sign[0]].X;
		float highX = bounds[1 - sign[0]].X;
		float lowZ = bounds[sign[1]].Z;
		float tmaxX = inverDir.X * (highX - orignal.X);
		float tminZ = inverDir.Z * (lowZ - orignal.Z);
		if (tminZ <= tmaxX)
		{
			float tminX = inverDir.X * (lowX - orignal.X);
			float tmaxZ = inverDir.Z * (bounds[1 - sign[1]].Z - orignal.Z);
			if (tminX <= tmaxZ)
			{
				if (tminZ <= tminX)
				{
					tminZ = tminX;
				}
				if (tmaxX <= tmaxZ)
				{
					tmaxZ = tmaxX;
				}
				return 0f < tminZ && tmaxZ < t;
			}
		}
		return false;
	}

	// RVA 0xD511A0
	private bool checkConnectivityByBlock(Point start, Point end)
	{
		int startX = start.X;
		int startY = start.Y;
		// the grid positions are computed and dropped in the original
		_map.GetGridPosition(startX, startY);
		int endX = end.X;
		int endY = end.Y;
		_map.GetGridPosition(endX, endY);
		int absDx = MathHelper.Abs(endX - startX);
		int absDy = MathHelper.Abs(endY - startY);
		int err = absDx - absDy;
		if (err == 0)
		{
			if (0 < absDx)
			{
				int k = 1;
				do
				{
					if (_map.IsGridBlocked(startX + k, startY + k))
					{
						return false;
					}
					if (_map.IsGridBlocked(startX + k + -1, startY + k))
					{
						return false;
					}
					if (_map.IsGridBlocked(startX + k, startY + k + -1))
					{
						return false;
					}
					k = k + 1;
				}
				while (k <= absDx);
			}
		}
		else
		{
			int steps = absDx + absDy + 1;
			int stepX = -1;
			if (startX < endX)
			{
				stepX = 1;
			}
			int stepY = -1;
			if (startY < endY)
			{
				stepY = 1;
			}
			if (steps < 1)
			{
				return true;
			}
			int curX = startX;
			int curY = startY;
			do
			{
				if (_map.IsGridBlocked(curX, curY))
				{
					return false;
				}
				steps = steps + -1;
				int moveY = stepY;
				int errDelta = absDx << 1;
				if (0 < err)
				{
					moveY = 0;
					errDelta = absDy * -2;
				}
				int moveX = 0;
				if (0 < err)
				{
					moveX = stepX;
				}
				err = errDelta + err;
				curY = curY + moveY;
				curX = curX + moveX;
			}
			while (0 < steps);
		}
		return true;
	}

	// RVA 0xD4EF14
	private Vector3 smoothHeading(Vector3 currentHeading)
	{
		int slot = _nextUpdateSlot;
		List<Vector3> history = _historyHeading;
		_nextUpdateSlot = slot + 1;
		history[slot] = currentHeading;
		if (_smoothCapacity <= _nextUpdateSlot)
		{
			_nextUpdateSlot = 0;
		}
		// the loop exit (i >= Count) was dropped from the cleaned pseudo-C; restored from the raw decompile
		Vector3 acc = Vector3.Zero;
		for (int i = 0; i < _historyHeading.Count; i++)
		{
			Vector3 item = _historyHeading[i];
			acc = acc + item;
		}
		float invCount = 1f / (float)_historyHeading.Count;
		Vector3 smoothed;
		smoothed.X = acc.X * invCount;
		smoothed.Y = acc.Y * invCount;
		smoothed.Z = acc.Z * invCount;
		return smoothed;
	}

	// RVA 0xD51388
	protected Vector3 seek(Vector3 targetPos)
	{
		Vector3 toTarget = targetPos - _transform.Position;
		Vector3 desired = Vector3.Normalize(toTarget);
		desired = desired * _maxSpeed;
		Vector3 steer;
		steer.X = desired.X - _vel.X;
		steer.Y = desired.Y - _vel.Y;
		steer.Z = desired.Z - _vel.Z;
		return steer;
	}

	// RVA 0xD4ED64
	protected Vector3 arrival(Vector3 targetPos)
	{
		Vector3 toTarget = targetPos - _transform.Position;
		Vector3 dir = Vector3.Normalize(toTarget);
		// rt_da8b08 = Vector3.Length (sqrt((x*x + y*y) + z*z)) of the un-normalised vector
		float dist = toTarget.Length();
		float slowing = _slowingDistance;
		float speed = _maxSpeed;
		if (dist <= slowing)
		{
			speed = (dist * speed) / slowing;
		}
		Vector3 desiredVel = dir * speed;
		return desiredVel - _vel;
	}

	// RVA 0xD51474
	private Vector3 seperate(List<Actor> neighbours)
	{
		Vector3 force = Vector3.Zero;
		foreach (Actor other in neighbours)
		{
			if (_actor != other)
			{
				Vector3 otherPos = other.Transform.Position;
				Vector3 myPos = _transform.Position;
				Vector3 away = myPos - otherPos;
				Vector3 awayDir = Vector3.Normalize(away);
				float awayLen = away.Length();
				float divisor = MathHelper.Max(0.01f, awayLen);
				Vector3 scaled = awayDir / divisor;
				force = force + scaled;
			}
		}
		return force;
	}

	// RVA 0xD4E7D8
	private Vector3 avoidanceForce(List<Actor> neighbours)
	{
		// the loop exit (index >= neighbours.Count) was dropped from the cleaned pseudo-C; restored from the raw decompile
		Vector3 sum = Vector3.Zero;
		for (int index = 0; index < neighbours.Count; index++)
		{
			Actor other = neighbours[index];
			MovementComponent otherMove = other.GetComponent<MovementComponent>(ComponentType.MovementComponent);
			float ttc = timeToCollision(otherMove, this);
			if (0f <= ttc && ttc <= _tH)
			{
				Vector3 myPos = _transform.Position;
				Vector3 myVel = _vel;
				Vector3 myMove = myVel * ttc;
				Vector3 futureMine = myPos + myMove;
				Vector3 otherPos = otherMove.Transform.Position;
				Vector3 rel = futureMine - otherPos;
				Vector3 otherMoveVec = otherMove._vel * ttc;
				rel = rel - otherMoveVec;
				if (rel.LengthSquared() <= 0f)
				{
					int myId = _actor.ActorID;
					int otherId = other.ActorID;
					if (otherId < myId)
					{
						rel = Vector3.Forward;
					}
					else
					{
						rel = -Vector3.Forward;
					}
				}
				rel.Normalize();
				Vector3 perp = new Vector3(-rel.Z, rel.Y, rel.X);
				float weight = (_tH - ttc) / (ttc + 0.001f);
				Vector3 scaledRel = rel * weight;
				Vector3 scaledPerp = perp * weight;
				Vector3 force = scaledRel + scaledPerp;
				sum = sum + force;
			}
		}
		return sum;
	}

	// RVA 0xD5176C
	private float timeToCollision(MovementComponent av, MovementComponent bv)
	{
		float radiusA = av.Transform.Radius;
		float radiusB = bv.Transform.Radius;
		Vector3 posB = bv.Transform.Position;
		Vector3 posA = av.Transform.Position;
		Vector3 relPos = posB - posA;
		float c = Vector3.Dot(relPos, relPos);
		c = c - (radiusA + radiusB) * (radiusA + radiusB);
		float result = 0f;
		if (0f <= c)
		{
			Vector3 velA = av._vel;
			Vector3 velB = bv._vel;
			Vector3 relVel = velA - velB;
			float a = Vector3.Dot(relVel, relVel);
			float b = Vector3.Dot(relPos, relVel);
			result = float.PositiveInfinity;
			// PORT-CHECK: b * b - c * a may be a fused multiply-subtract on the phone (no FP-ORDER block given)
			c = b * b - c * a;
			if (0f < c)
			{
				c = MathHelper.Sqrt(c);
				float t = (b - c) / a;
				if (0f <= t)
				{
					return t;
				}
			}
		}
		return result;
	}

	// RVA 0xD51A20
	private Vector3 avoidanceForceWithBox(List<Actor> neighbours)
	{
		float detectLen = _speed / _maxSpeed;
		Vector3 zero0 = Vector3.Zero;
		detectLen = detectLen + detectLen + 2.0f;
		TransformComponent myTrans = _actor.Transform;
		float bestDist = float.PositiveInfinity;
		MovementComponent closest = null;
		float localZ = zero0.Z;
		float localX = zero0.X;
		foreach (Actor other in neighbours)
		{
			if (_actor != other)
			{
				TransformComponent otherTrans = other.Transform;
				MovementComponent otherMove = other.GetComponent<MovementComponent>(ComponentType.MovementComponent);
				Vector3 diff = otherTrans.Position - myTrans.Position;
				float distSq = diff.LengthSquared();
				if (distSq <= detectLen * detectLen)
				{
					Vector3 local = Matrix2D.Transformation.PointToLocalSpace(otherTrans.Position, myTrans.Heading, myTrans.Siding, myTrans.Position);
					float lz = local.Z;
					float lx = local.X;
					if (0.0f < lx)
					{
						float expanded = otherMove.Transform.Radius + _boundingRaduis;
						if (MathHelper.Abs(lz) < expanded)
						{
							float sq = MathHelper.Sqrt(expanded * expanded - lz * lz);
							float ip = lx + sq;
							if (0.0f <= lx - sq)
							{
								ip = lx - sq;
							}
							if (ip < bestDist)
							{
								closest = otherMove;
								bestDist = ip;
								localZ = lz;
								localX = lx;
							}
						}
					}
				}
			}
		}
		if (closest == null)
		{
			return Vector3.Zero;
		}
		Vector3 force = Vector3.Zero;
		float r1 = closest.Transform.Radius;
		float r2 = closest.Transform.Radius;
		Vector3 heading = myTrans.Heading;
		Vector3 siding = myTrans.Siding;
		force.X = (r2 - localX) * 0.2f;
		force.Z = (((detectLen - localX) / detectLen) + 1.0f) * (r1 - localZ);
		return Matrix2D.Transformation.DirToWorldSpace(force, heading, siding);
	}

	// RVA 0xD4EC20
	private bool accumulate(Vector3 ToAdd, float maxMag, ref Vector3 current)
	{
		float remaining = maxMag - current.Length();
		if (remaining <= 0f)
		{
			return false;
		}
		float addLen = ToAdd.Length();
		Vector3 currentCopy = current;
		Vector3 toAddFinal = ToAdd;
		if (remaining <= addLen)
		{
			Vector3 addNorm = Vector3.Normalize(ToAdd);
			toAddFinal = addNorm * remaining;
		}
		current = currentCopy + toAddFinal;
		return true;
	}

	// RVA 0xD51FC0
	public MovementComponent()
	{
		_slowingDistance = 2.0f;
		_smoothCapacity = 10;
		_tH = 0.5f;
		_maxStuckedCount = 5;
		_mass = 1.0f;
		_boundingRaduis = 0.12f;
		_maxSpeed = 2.0f;
		_maxSteeringForce = 50.0f;
		_excludedActors = new List<int>();
	}

	// @@new MovementComponent: // backing field of the auto-property SenseTarget (the skeleton declares only the property)
	// backing field of the auto-property SenseTarget (the skeleton declares only the property)
	private Actor _SenseTarget_k__BackingField;
	// @@end
}
