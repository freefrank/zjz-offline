
namespace BattleManager;

public class ParabolaMovement : IMovement
{
	private float _speed;

	private MovementArg _arg;

	private float _passTime;

	private float _factor;

	private Vector3 _currentPos;

	private Vector3 _Dir;

	private float _distance;

	private float _missiHeight;

	private float _allTime;

	// RVA 0xD56D88
	public void Set(MovementArg arg)
	{
		throw null;
	}

	// RVA 0xD56F18
	public Vector3 GetLocation(float passTime, float deltaTime)
	{
		throw null;
	}

	// RVA 0xD57328
	public Vector3 Step(float deltaTime)
	{
		throw null;
	}

	// RVA 0xD57768
	public void CurrentPosition(Vector3 currentPos)
	{
		throw null;
	}

	// RVA 0xD57774
	public void SetDestination(Vector3 des)
	{
		// the original copies X, Y, Z into the backing field of MovementArg.Dest one by one
		_arg.Dest = des;
	}

	// RVA 0xD57780
	public ParabolaMovement()
	{

	}
}
