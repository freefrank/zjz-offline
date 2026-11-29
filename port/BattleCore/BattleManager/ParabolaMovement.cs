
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
		_arg.InitPos = arg.InitPos;
		_arg.Speed = arg.Speed;
		_arg.Height = arg.Height;
		_arg.Dest = arg.Dest;
		_passTime = 0f;
		_speed = arg.Speed;
		_missiHeight = arg.Height;
		_factor = MathF.Sqrt(arg.Height);
		_currentPos = arg.InitPos;
		_Dir = Vector3.Normalize(arg.Dest - arg.InitPos);
		float dist = Vector3.Distance(arg.Dest, arg.InitPos);
		float h = _arg.Height;
		// FP-ORDER: ((dist * 0.5) * (dist * 0.5)) + (h * h)
		float sq = dist * 0.5f * (dist * 0.5f) + h * h;
		float root = MathF.Sqrt(sq);
		_distance = dist;
		_allTime = (root + root) / _speed;
	}

	// RVA 0xD56F18
	public Vector3 GetLocation(float passTime, float deltaTime)
	{
		return _ParabolaPoint(passTime / _allTime);
	}

	// RVA 0xD57328
	public Vector3 Step(float deltaTime)
	{
		float t = _passTime / _allTime;
		Vector3 result = _ParabolaPoint(t);
		_passTime = _passTime + deltaTime;
		return result;
	}

	// RVA 0xD57768
	public void CurrentPosition(Vector3 currentPos)
	{
		_currentPos = currentPos;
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

	// @@new ParabolaMovement: // shared body of GetLocation (0xD56F18) and Step (0xD57328): both compute the same point from t = passTime / _allTime
	// shared body of GetLocation (0xD56F18) and Step (0xD57328): both compute the same point from t = passTime / _allTime
	private Vector3 _ParabolaPoint(float t)
	{
		float heightDiff = MathF.Abs(_arg.InitPos.Y - _arg.Dest.Y);
		if (0.001f <= heightDiff)
		{
			Vector3 dir = _arg.Dest - _arg.InitPos;
			Vector3 flat = new Vector3(_arg.InitPos.X, _arg.Dest.Y, _arg.InitPos.Z);
			Vector3 side = _arg.Dest - flat;
			Vector3 normal = Vector3.Cross(dir, side);
			normal = Vector3.Cross(normal, dir);
			if (_arg.InitPos.Y < _arg.Dest.Y)
			{
				normal = -normal;
			}
			float u = t + t + -1.0f;
			Vector3 start = _arg.InitPos;
			Vector3 along = dir * t;
			Vector3 pos = start + along;
			Vector3 unit = Vector3.Normalize(normal);
			Vector3 lift = ((1.0f - u * u) * _missiHeight) * unit;
			pos = pos + lift;
			// the original also computes (pos - Dest).LengthSquared() here and drops the result
			if (t < 1.0f)
			{
				return pos;
			}
		}
		else
		{
			Vector3 pos = _arg.InitPos + t * (_arg.Dest - _arg.InitPos);
			double s = Math.Sin((double)t * 3.141592653589793);
			if (t < 1.0f)
			{
				Vector3 r;
				r.X = pos.X;
				r.Y = pos.Y + heightDiff * (float)s;
				r.Z = pos.Z;
				return r;
			}
		}
		return _arg.Dest;
	}
	// @@end
}
