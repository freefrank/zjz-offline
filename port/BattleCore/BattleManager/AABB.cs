
namespace BattleManager;

public class AABB
{
	private Vector3[] _bounds;

	public Vector3[] Bounds
	{
		// RVA 0x238A76C
		get
		{
			return _bounds;
		}
	}

	// RVA 0x238ACD8
	public bool InsectRay(Ray ray, float t)
	{
		// arm64: fcmp/b.gt exits and fcsel gt/mi selects; NaN (inf * 0 for axis-parallel rays) passes the exits and picks the
		// second operand of each select, so the comparisons are written in the same direction as the machine code.
		Vector3 inverDir = ray.InverDir;
		int[] sign = ray.Sign;
		Vector3 origin = ray.Origin;
		float lowX = _bounds[sign[0]].X;
		float highX = _bounds[1 - sign[0]].X;
		float lowZ = _bounds[sign[2]].Z;
		float tmaxX = inverDir.X * (highX - origin.X);
		float tminZ = inverDir.Z * (lowZ - origin.Z);
		if (tminZ > tmaxX)
		{
			return false;
		}
		float tminX = inverDir.X * (lowX - origin.X);
		float tmaxZ = inverDir.Z * (_bounds[1 - sign[2]].Z - origin.Z);
		if (tminX > tmaxZ)
		{
			return false;
		}
		float tmin = tminZ > tminX ? tminZ : tminX;
		float tmax = tmaxZ < tmaxX ? tmaxZ : tmaxX;
		return tmin > 0f && tmax < t;
	}

	// RVA 0x238AF08
	public AABB()
	{
		_bounds = new Vector3[2];
	}
}
