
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
		// PORT-CHECK: the decompile lost which Vector3 return (s2) feeds the Z terms; read as the standard slab test with InverDir * (bound - Origin) for both X and Z
		Vector3 inverDir = ray.InverDir;
		Vector3 origin = ray.Origin;
		int[] sign = ray.Sign;
		float tminX = inverDir.X * (_bounds[sign[0]].X - origin.X);
		float tmaxX = inverDir.X * (_bounds[1 - sign[0]].X - origin.X);
		float tminZ = inverDir.Z * (_bounds[sign[2]].Z - origin.Z);
		float tmaxZ = inverDir.Z * (_bounds[1 - sign[2]].Z - origin.Z);
		if (tminZ <= tmaxX)
		{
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
				return 0.0f < tminZ && tmaxZ < t;
			}
		}
		return false;
	}

	// RVA 0x238AF08
	public AABB()
	{
		_bounds = new Vector3[2];
	}
}
