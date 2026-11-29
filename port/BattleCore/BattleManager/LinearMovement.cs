
namespace BattleManager;

public class LinearMovement : IMovement
{
	private float _duration;

	private float _speed;

	private MovementArg _arg;

	private Vector3 _currentPos;

	private Vector3 _targetPos;

	private Vector3 _initPos;

	// RVA 0x10FA0A0
	public void Set(MovementArg arg)
	{
		throw null;
	}

	// RVA 0x10FA1D8
	public void CurrentPosition(Vector3 currentPos)
	{
		throw null;
	}

	// RVA 0x10FA1E4
	public Vector3 Step(float deltaTime)
	{
		throw null;
	}

	// RVA 0x10FA2A4
	public void SetDestination(Vector3 des)
	{
		_targetPos.X = des.X;
		_targetPos.Y = des.Y;
		_targetPos.Z = des.Z;
	}

	// RVA 0x10FA2B0
	public Vector3 GetLocation(float passTime, float deltaTime)
	{
		throw null;
	}

	// RVA 0x10FA370
	public LinearMovement()
	{

	}
}
