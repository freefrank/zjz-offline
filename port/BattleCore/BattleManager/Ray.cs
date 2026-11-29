
namespace BattleManager;

public struct Ray
{
	private Vector3 _origin;

	private Vector3 _dir;

	private Vector3 _inverDir;

	private int[] _sign;

	public Vector3 Origin
	{
		// RVA 0xACAD3C
		get
		{
			return _origin;
		}
	}

	public Vector3 Dir
	{
		// RVA 0xACAD48
		get
		{
			return _dir;
		}
	}

	public Vector3 InverDir
	{
		// RVA 0xACAD54
		get
		{
			return _inverDir;
		}
	}

	public int[] Sign
	{
		// RVA 0xACAD60
		get
		{
			return _sign;
		}
	}

	// RVA 0xACAD68
	public Ray(Vector3 origin, Vector3 dir)
	{
		_origin = origin;
		_dir = dir;
		_inverDir = new Vector3(1.0f / dir.X, 1.0f / dir.Y, 1.0f / dir.Z);
		_sign = new int[3];
		_sign[0] = (_inverDir.X < 0.0f) ? 1 : 0;
		_sign[1] = (_inverDir.Y < 0.0f) ? 1 : 0;
		_sign[2] = (_inverDir.Z < 0.0f) ? 1 : 0;
	}
}
