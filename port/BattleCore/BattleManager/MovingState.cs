
namespace BattleManager;

public enum MovingState
{
	Stop,
	WaitingForPath,
	IncrementWaypoint,
	ReachedGoal,
	MoveToWaypoint,
	HardCollision,
	FutureCollision,
	CollisionResolved,
	ResolvingCollision
}
