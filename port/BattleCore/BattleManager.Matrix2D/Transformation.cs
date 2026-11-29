
namespace BattleManager.Matrix2D;

public static class Transformation
{
	// RVA 0xD4B3B0
	public static Vector3 PointToWorldSpace(Vector3 point, Vector3 heading, Vector3 side, Vector3 agentPosition)
	{
		// rt_da9d1c = Vector2(x, y) constructor, rt_da5bb8 = Vector3(x, y, z) constructor (both verified by disassembly)
		float fVar2 = heading.X;
		Vector2 local = new Vector2(point.X, point.Z);
		// FP-ORDER from the pseudo-C
		return new Vector3(agentPosition.X + ((fVar2 * local.X) - (heading.Z * local.Y)), 0f, agentPosition.Z + ((heading.Z * local.X) + (fVar2 * local.Y)));
	}

	// RVA 0xD4B440
	public static Vector3 PointToLocalSpace(Vector3 point, Vector3 heading, Vector3 siding, Vector3 agentPosition)
	{
		Vector3 neg1 = -agentPosition;
		float fVar2 = Vector3.Dot(neg1, heading);
		Vector3 neg2 = -agentPosition;
		float fVar3 = Vector3.Dot(neg2, siding);
		Vector2 local = new Vector2(point.X, point.Z);
		// FP-ORDER from the pseudo-C
		return new Vector3(fVar2 + ((heading.X * local.X) + (heading.Z * local.Y)), 0f, fVar3 + ((heading.X * local.Y) - (heading.Z * local.X)));
	}

	// RVA 0xD4B59C
	public static Vector3 DirToWorldSpace(Vector3 dir, Vector3 heading, Vector3 siding)
	{
		float fVar2 = heading.X;
		Vector2 local = new Vector2(dir.X, dir.Z);
		return new Vector3(fVar2 * local.X - heading.Z * local.Y, 0f, heading.Z * local.X + fVar2 * local.Y);
	}
}
