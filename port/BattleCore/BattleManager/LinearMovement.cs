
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
		_arg = arg;
		// rt_d4cf70 / rt_d4cf84 / rt_d4cf94 (disassembled): unboxed MovementArg getters Dest (+0x00), Speed (+0x10), InitPos (+0x18)
		_targetPos = arg.Dest;
		_speed = arg.Speed;
		Vector3 v1 = _arg.Dest;
		Vector3 v2 = _arg.InitPos;
		float dist = Vector3.Distance(v1, v2);
		_duration = dist / _speed;
		Vector3 init = _arg.InitPos;
		_currentPos = init;
		_initPos = init;
	}

	// RVA 0x10FA1D8
	public void CurrentPosition(Vector3 currentPos)
	{
		_currentPos.X = currentPos.X;
		_currentPos.Y = currentPos.Y;
		_currentPos.Z = currentPos.Z;
	}

	// RVA 0x10FA1E4
	public Vector3 Step(float deltaTime)
	{
		Vector3 pos = Vector3.MoveTowards(_currentPos, _targetPos, _speed * deltaTime);
		_currentPos.X = pos.X;
		_currentPos.Y = pos.Y;
		_currentPos.Z = pos.Z;
		return pos;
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
		Vector3 pos = Vector3.MoveTowards(_initPos, _targetPos, _speed * passTime);
		_currentPos.X = pos.X;
		_currentPos.Y = pos.Y;
		_currentPos.Z = pos.Z;
		return pos;
	}

	// RVA 0x10FA370
	public LinearMovement()
	{

	}
}
