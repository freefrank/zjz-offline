
namespace BattleManager;

public interface IMovement
{
	void SetDestination(Vector3 des);

	void Set(MovementArg arg);

	Vector3 Step(float deltaTime);

	Vector3 GetLocation(float passTime, float deltaTime);

	void CurrentPosition(Vector3 currentPos);
}
