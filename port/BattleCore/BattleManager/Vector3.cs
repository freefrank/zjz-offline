using System;
using MsgDef;

namespace BattleManager;

public struct Vector3 : IEquatable<Vector3>
{
	private static Vector3 zero;

	private static Vector3 one;

	private static Vector3 unitX;

	private static Vector3 unitY;

	private static Vector3 unitZ;

	private static Vector3 up;

	private static Vector3 down;

	private static Vector3 right;

	private static Vector3 left;

	private static Vector3 forward;

	private static Vector3 backward;

	public float X;

	public float Y;

	public float Z;

	public static Vector3 Zero
	{
		// RVA 0xDAB1C8
		get
		{
			return zero;
		}
	}

	public static Vector3 One
	{
		// RVA 0xDAB234
		get
		{
			return one;
		}
	}

	public static Vector3 UnitX
	{
		// RVA 0xDAB2A0
		get
		{
			return unitX;
		}
	}

	public static Vector3 UnitY
	{
		// RVA 0xDAB30C
		get
		{
			return unitY;
		}
	}

	public static Vector3 UnitZ
	{
		// RVA 0xDAB378
		get
		{
			return unitZ;
		}
	}

	public static Vector3 Up
	{
		// RVA 0xDA7DC0
		get
		{
			return up;
		}
	}

	public static Vector3 Down
	{
		// RVA 0xDAB3E4
		get
		{
			return down;
		}
	}

	public static Vector3 Right
	{
		// RVA 0xDAB450
		get
		{
			return right;
		}
	}

	public static Vector3 Left
	{
		// RVA 0xDAB4BC
		get
		{
			return left;
		}
	}

	public static Vector3 Forward
	{
		// RVA 0xDAB528
		get
		{
			return forward;
		}
	}

	public static Vector3 Backward
	{
		// RVA 0xDAB594
		get
		{
			return backward;
		}
	}

	// RVA 0xAB794C
	public Vector3(float x, float y, float z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	// RVA 0xAB7958
	public Vector3(MsgDef.Vector3 vector3)
	{
		X = vector3.vX;
		Y = vector3.vY;
		Z = vector3.vZ;
	}

	// RVA 0xAB7960
	public MsgDef.Vector3 ToMsgVector()
	{
		var m = new MsgDef.Vector3();
		m.vX = X;
		m.vY = Y;
		m.vZ = Z;
		return m;
	}

	// RVA 0xAB7968
	public Vector3(float value)
	{
		X = value;
		Y = value;
		Z = value;
	}

	// RVA 0xAB7974
	public Vector3(Vector2 value, float z)
	{
		X = value.X;
		Y = value.Y;
		Z = z;
	}

	// RVA 0xDAB790
	public static Vector3 Add(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X + value2.X;
		r.Y = value1.Y + value2.Y;
		r.Z = value1.Z + value2.Z;
		return r;
	}

	// RVA 0xDAB7A0
	public static void Add(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		result.X = value1.X + value2.X;
		result.Y = value1.Y + value2.Y;
		result.Z = value1.Z + value2.Z;
	}

	// RVA 0xDAB7D4
	public static Vector3 Barycentric(Vector3 value1, Vector3 value2, Vector3 value3, float amount1, float amount2)
	{
		// PORT-CHECK: the pseudo-C shows garbled stack arguments for amount1/amount2 (HFA struct args spill); read as (amount1, amount2) like the ref overload
		Vector3 r;
		r.X = MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2);
		r.Y = MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2);
		r.Z = MathHelper.Barycentric(value1.Z, value2.Z, value3.Z, amount1, amount2);
		return r;
	}

	// RVA 0xDAB88C
	public static void Barycentric(ref Vector3 value1, ref Vector3 value2, ref Vector3 value3, float amount1, float amount2, out Vector3 result)
	{
		float x = MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2);
		float y = MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2);
		float z = MathHelper.Barycentric(value1.Z, value2.Z, value3.Z, amount1, amount2);
		result.X = x;
		result.Y = y;
		result.Z = z;
	}

	// RVA 0xDAB944
	public static Vector3 CatmullRom(Vector3 value1, Vector3 value2, Vector3 value3, Vector3 value4, float amount)
	{
		Vector3 r;
		r.X = MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount);
		r.Y = MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount);
		r.Z = MathHelper.CatmullRom(value1.Z, value2.Z, value3.Z, value4.Z, amount);
		return r;
	}

	// RVA 0xDAB9F8
	public static void CatmullRom(ref Vector3 value1, ref Vector3 value2, ref Vector3 value3, ref Vector3 value4, float amount, out Vector3 result)
	{
		float x = MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount);
		float y = MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount);
		float z = MathHelper.CatmullRom(value1.Z, value2.Z, value3.Z, value4.Z, amount);
		result.X = x;
		result.Y = y;
		result.Z = z;
	}

	// RVA 0xDABAB8
	public static Vector3 Clamp(Vector3 value1, Vector3 min, Vector3 max)
	{
		Vector3 r;
		r.X = MathHelper.Clamp(value1.X, min.X, max.X);
		r.Y = MathHelper.Clamp(value1.Y, min.Y, max.Y);
		r.Z = MathHelper.Clamp(value1.Z, min.Z, max.Z);
		return r;
	}

	// RVA 0xDABB48
	public static void Clamp(ref Vector3 value1, ref Vector3 min, ref Vector3 max, out Vector3 result)
	{
		float x = MathHelper.Clamp(value1.X, min.X, max.X);
		float y = MathHelper.Clamp(value1.Y, min.Y, max.Y);
		float z = MathHelper.Clamp(value1.Z, min.Z, max.Z);
		result.X = x;
		result.Y = y;
		result.Z = z;
	}

	// RVA 0xDABBD4
	public static Vector3 Cross(Vector3 vector1, Vector3 vector2)
	{
		Vector3 r;
		r.X = vector1.Y * vector2.Z - vector1.Z * vector2.Y;
		r.Y = -(vector1.X * vector2.Z - vector1.Z * vector2.X);
		r.Z = vector1.X * vector2.Y - vector1.Y * vector2.X;
		return r;
	}

	// RVA 0xDABC88
	public static void Cross(ref Vector3 vector1, ref Vector3 vector2, out Vector3 result)
	{
		float y1 = vector1.Y;
		float z1 = vector1.Z;
		float y2 = vector2.Y;
		float z2 = vector2.Z;
		float x1 = vector1.X;
		float x2 = vector2.X;
		result.X = y1 * z2 - y2 * z1;
		result.Y = -(z2 * x1 - z1 * x2);
		result.Z = y2 * x1 - y1 * x2;
	}

	// RVA 0xDABCCC
	public static float Distance(Vector3 vector1, Vector3 vector2)
	{
		float dx = vector1.X - vector2.X;
		float dy = vector1.Y - vector2.Y;
		float dz = vector1.Z - vector2.Z;
		return MathF.Sqrt(dz * dz + (dx * dx + dy * dy));
	}

	// RVA 0xDABDF8
	public static void Distance(ref Vector3 value1, ref Vector3 value2, out float result)
	{
		float dx = value1.X - value2.X;
		float dy = value1.Y - value2.Y;
		float dz = value1.Z - value2.Z;
		result = MathF.Sqrt(dx * dx + dy * dy + dz * dz);
	}

	// RVA 0xDABEDC
	public static float DistanceSquared(Vector3 value1, Vector3 value2)
	{
		float dx = value1.X - value2.X;
		float dy = value1.Y - value2.Y;
		float dz = value1.Z - value2.Z;
		// association from FP-ORDER: dz*dz + (dx*dx + dy*dy)
		return dz * dz + (dx * dx + dy * dy);
	}

	// RVA 0xDABDC0
	public static void DistanceSquared(ref Vector3 value1, ref Vector3 value2, out float result)
	{
		float dx = value1.X - value2.X;
		float dy = value1.Y - value2.Y;
		float dz = value1.Z - value2.Z;
		result = dx * dx + dy * dy + dz * dz;
	}

	// RVA 0xDABF88
	public static Vector3 Divide(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X / value2.X;
		r.Y = value1.Y / value2.Y;
		r.Z = value1.Z / value2.Z;
		return r;
	}

	// RVA 0xDABF98
	public static Vector3 Divide(Vector3 value1, float value2)
	{
		float inv = 1f / value2;
		Vector3 r;
		r.X = value1.X * inv;
		r.Y = value1.Y * inv;
		r.Z = value1.Z * inv;
		return r;
	}

	// RVA 0xDABFB0
	public static void Divide(ref Vector3 value1, float divisor, out Vector3 result)
	{
		float inv = 1f / divisor;
		result.X = inv * value1.X;
		result.Y = inv * value1.Y;
		result.Z = inv * value1.Z;
	}

	// RVA 0xDABFE0
	public static void Divide(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		result.X = value1.X / value2.X;
		result.Y = value1.Y / value2.Y;
		result.Z = value1.Z / value2.Z;
	}

	// RVA 0xDA8210
	public static float Dot(Vector3 vector1, Vector3 vector2)
	{
		// association from FP-ORDER: z*z + (x*x + y*y)
		return vector1.Z * vector2.Z + (vector1.X * vector2.X + vector1.Y * vector2.Y);
	}

	// RVA 0xDAC014
	public static void Dot(ref Vector3 vector1, ref Vector3 vector2, out float result)
	{
		result = vector1.X * vector2.X + vector1.Y * vector2.Y + vector1.Z * vector2.Z;
	}

	// RVA 0xAB7980
	public override bool Equals(object obj)
	{
		if (obj is Vector3 v)
		{
			return X == v.X && Z == v.Z && Y == v.Y;
		}
		return false;
	}

	// RVA 0xAB7988
	public bool Equals(Vector3 other)
	{
		return X == other.X && Y == other.Y && Z == other.Z;
	}

	// RVA 0xAB7990
	public override int GetHashCode()
	{
		return (int)(X + Y + Z);
	}

	// RVA 0xDAC200
	public static Vector3 Hermite(Vector3 value1, Vector3 tangent1, Vector3 value2, Vector3 tangent2, float amount)
	{
		Hermite(ref value1, ref tangent1, ref value2, ref tangent2, amount, out Vector3 r);
		return r;
	}

	// RVA 0xDAC2CC
	public static void Hermite(ref Vector3 value1, ref Vector3 tangent1, ref Vector3 value2, ref Vector3 tangent2, float amount, out Vector3 result)
	{
		result.X = MathHelper.Hermite(value1.X, tangent1.X, value2.X, tangent2.X, amount);
		result.Y = MathHelper.Hermite(value1.Y, tangent1.Y, value2.Y, tangent2.Y, amount);
		result.Z = MathHelper.Hermite(value1.Z, tangent1.Z, value2.Z, tangent2.Z, amount);
	}

	// RVA 0xAB79A8
	public float Length()
	{
		// Length = sqrt of the squared distance to the static zero vector (RVA 0xDA8B08 helper)
		float dx = X - zero.X;
		float dy = Y - zero.Y;
		float dz = Z - zero.Z;
		return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
	}

	// RVA 0xAB79B0
	public float LengthSquared()
	{
		float dx = X - zero.X;
		float dy = Y - zero.Y;
		float dz = Z - zero.Z;
		return dx * dx + dy * dy + dz * dz;
	}

	// RVA 0xDAC378
	public static Vector3 Lerp(Vector3 value1, Vector3 value2, float amount)
	{
		Vector3 r;
		r.X = MathHelper.Lerp(value1.X, value2.X, amount);
		r.Y = MathHelper.Lerp(value1.Y, value2.Y, amount);
		r.Z = MathHelper.Lerp(value1.Z, value2.Z, amount);
		return r;
	}

	// RVA 0xDAC400
	public static void Lerp(ref Vector3 value1, ref Vector3 value2, float amount, out Vector3 result)
	{
		float x = MathHelper.Lerp(value1.X, value2.X, amount);
		float y = MathHelper.Lerp(value1.Y, value2.Y, amount);
		float z = MathHelper.Lerp(value1.Z, value2.Z, amount);
		result.X = x;
		result.Y = y;
		result.Z = z;
	}

	// RVA 0xDAC498
	public static Vector3 Max(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = MathHelper.Max(value1.X, value2.X);
		r.Y = MathHelper.Max(value1.Y, value2.Y);
		r.Z = MathHelper.Max(value1.Z, value2.Z);
		return r;
	}

	// RVA 0xDAC510
	public static void Max(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		float x = MathHelper.Max(value1.X, value2.X);
		float y = MathHelper.Max(value1.Y, value2.Y);
		float z = MathHelper.Max(value1.Z, value2.Z);
		result.X = x;
		result.Y = y;
		result.Z = z;
	}

	// RVA 0xDAC58C
	public static Vector3 Min(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = MathHelper.Min(value1.X, value2.X);
		r.Y = MathHelper.Min(value1.Y, value2.Y);
		r.Z = MathHelper.Min(value1.Z, value2.Z);
		return r;
	}

	// RVA 0xDAC604
	public static void Min(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		float x = MathHelper.Min(value1.X, value2.X);
		float y = MathHelper.Min(value1.Y, value2.Y);
		float z = MathHelper.Min(value1.Z, value2.Z);
		result.X = x;
		result.Y = y;
		result.Z = z;
	}

	// RVA 0xDAC680
	public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta)
	{
		float tz = target.Z;
		float ty = target.Y;
		float tx = target.X;
		float dx = tx - current.X;
		float dy = ty - current.Y;
		float dz = tz - current.Z;
		Vector3 diff;
		diff.X = dx;
		diff.Y = dy;
		diff.Z = dz;
		// PORT-CHECK: rt_da8b08(&diff) read as Vector3.Length() (same helper as other batches)
		float len = diff.Length();
		if (maxDistanceDelta < len && len != 0f)
		{
			float inv = 1f / len;
			tx = current.X + inv * dx * maxDistanceDelta;
			ty = current.Y + inv * dy * maxDistanceDelta;
			tz = current.Z + inv * dz * maxDistanceDelta;
		}
		Vector3 r;
		r.X = tx;
		r.Y = ty;
		r.Z = tz;
		return r;
	}

	// RVA 0xDAC7E4
	public static Vector3 Multiply(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X * value2.X;
		r.Y = value1.Y * value2.Y;
		r.Z = value1.Z * value2.Z;
		return r;
	}

	// RVA 0xDAC7F4
	public static Vector3 Multiply(Vector3 value1, float scaleFactor)
	{
		Vector3 r;
		r.X = value1.X * scaleFactor;
		r.Y = value1.Y * scaleFactor;
		r.Z = value1.Z * scaleFactor;
		return r;
	}

	// RVA 0xDAC804
	public static void Multiply(ref Vector3 value1, float scaleFactor, out Vector3 result)
	{
		result.X = value1.X * scaleFactor;
		result.Y = value1.Y * scaleFactor;
		result.Z = value1.Z * scaleFactor;
	}

	// RVA 0xDAC82C
	public static void Multiply(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		result.X = value1.X * value2.X;
		result.Y = value1.Y * value2.Y;
		result.Z = value1.Z * value2.Z;
	}

	// RVA 0xDAC860
	public static Vector3 Negate(Vector3 value)
	{
		Vector3 r;
		r.X = -value.X;
		r.Y = -value.Y;
		r.Z = -value.Z;
		return r;
	}

	// RVA 0xDAC870
	public static void Negate(ref Vector3 value, out Vector3 result)
	{
		float y = value.Y;
		float z = value.Z;
		result.X = -value.X;
		result.Y = -y;
		result.Z = -z;
	}

	// RVA 0xAB79B8
	public void Normalize()
	{
		this = Normalize(this);
	}

	// RVA 0xDA84A0
	public static Vector3 Normalize(Vector3 vector)
	{
		Normalize(ref vector, out vector);
		return vector;
	}

	// RVA 0xDAC920
	public static void Normalize(ref Vector3 value, out Vector3 result)
	{
		Distance(ref value, ref zero, out float len);
		float inv = 1f / len;
		result.X = inv * value.X;
		result.Y = value.Y * inv;
		result.Z = inv * value.Z;
	}

	// RVA 0xDAC9D4
	public static Vector3 Reflect(Vector3 vector, Vector3 normal)
	{
		float nz = normal.Z;
		float ny = normal.Y;
		// association from FP-ORDER: vz*nz + (vx*nx + vy*ny)
		float d = vector.Z * nz + (vector.X * normal.X + vector.Y * ny);
		Vector3 r;
		r.X = vector.X + normal.X * -2f * d;
		r.Y = vector.Y - (ny + ny) * d;
		r.Z = vector.Z - (nz + nz) * d;
		return r;
	}

	// RVA 0xDACA14
	public static void Reflect(ref Vector3 vector, ref Vector3 normal, out Vector3 result)
	{
		float vx = vector.X;
		float nx = normal.X;
		float d = vx * nx + vector.Y * normal.Y + vector.Z * normal.Z;
		result.X = vx + nx * -2f * d;
		float ny = normal.Y;
		result.Y = vector.Y - d * (ny + ny);
		float nz = normal.Z;
		result.Z = vector.Z - d * (nz + nz);
	}

	// RVA 0xDACA80
	public static Vector3 SmoothStep(Vector3 value1, Vector3 value2, float amount)
	{
		Vector3 r;
		r.X = MathHelper.SmoothStep(value1.X, value2.X, amount);
		r.Y = MathHelper.SmoothStep(value1.Y, value2.Y, amount);
		r.Z = MathHelper.SmoothStep(value1.Z, value2.Z, amount);
		return r;
	}

	// RVA 0xDACB08
	public static void SmoothStep(ref Vector3 value1, ref Vector3 value2, float amount, out Vector3 result)
	{
		float x = MathHelper.SmoothStep(value1.X, value2.X, amount);
		float y = MathHelper.SmoothStep(value1.Y, value2.Y, amount);
		float z = MathHelper.SmoothStep(value1.Z, value2.Z, amount);
		result.X = x;
		result.Y = y;
		result.Z = z;
	}

	// RVA 0xDACBA0
	public static Vector3 Subtract(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X - value2.X;
		r.Y = value1.Y - value2.Y;
		r.Z = value1.Z - value2.Z;
		return r;
	}

	// RVA 0xDACBB0
	public static void Subtract(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		result.X = value1.X - value2.X;
		result.Y = value1.Y - value2.Y;
		result.Z = value1.Z - value2.Z;
	}

	// RVA 0xAB79C0
	public override string ToString()
	{
		var sb = new System.Text.StringBuilder(32);
		sb.Append("{X:");
		sb.Append(Compat.F2S(X));
		sb.Append(" Y:");
		sb.Append(Compat.F2S(Y));
		sb.Append(" Z:");
		sb.Append(Compat.F2S(Z));
		sb.Append("}");
		return sb.ToString();
	}

	// RVA 0xDACD98
	public static Vector3 Transform(Vector3 position, Matrix matrix)
	{
		Transform(ref position, ref matrix, out position);
		return position;
	}

	// RVA 0xDACE20
	public static void Transform(ref Vector3 position, ref Matrix matrix, out Vector3 result)
	{
		float px = position.X;
		float py = position.Y;
		float pz = position.Z;
		float m11 = matrix.M11;
		float m12 = matrix.M12;
		float m13 = matrix.M13;
		float m21 = matrix.M21;
		float m22 = matrix.M22;
		float m23 = matrix.M23;
		float m31 = matrix.M31;
		float m32 = matrix.M32;
		float m33 = matrix.M33;
		float m41 = matrix.M41;
		float m42 = matrix.M42;
		float m43 = matrix.M43;
		// association from FP-ORDER: m4x + (((px*m1x) + (py*m2x)) + (pz*m3x))
		result.X = m41 + (px * m11 + py * m21 + pz * m31);
		result.Y = m42 + (px * m12 + py * m22 + pz * m32);
		result.Z = m43 + (px * m13 + py * m23 + pz * m33);
	}

	// RVA 0xDACE9C
	public static void Transform(Vector3[] sourceArray, ref Matrix matrix, Vector3[] destinationArray)
	{
		// PORT-CHECK: the loop exit is truncated in the decompile; assumed i < sourceArray.Length (XNA Vector3.Transform(Vector3[], ref Matrix, Vector3[]))
		for (int i = 0; i < sourceArray.Length; i++)
		{
			float m11 = matrix.M11;
			float m12 = matrix.M12;
			float m21 = matrix.M21;
			float m22 = matrix.M22;
			float m13 = matrix.M13;
			float m23 = matrix.M23;
			float px = sourceArray[i].X;
			float py = sourceArray[i].Y;
			float m31 = matrix.M31;
			float m32 = matrix.M32;
			float m33 = matrix.M33;
			float pz = sourceArray[i].Z;
			float m41 = matrix.M41;
			float m42 = matrix.M42;
			float m43 = matrix.M43;
			destinationArray[i].X = m41 + (px * m11 + py * m21 + pz * m31);
			destinationArray[i].Y = m42 + (px * m12 + py * m22 + pz * m32);
			destinationArray[i].Z = m43 + (px * m13 + py * m23 + pz * m33);
		}
	}

	// RVA 0xDACFD4
	public static Vector3 Transform(Vector3 vec, Quaternion quat)
	{
		Transform(ref vec, ref quat, out Vector3 r);
		return r;
	}

	// RVA 0xDAD068
	public static void Transform(ref Vector3 vec, ref Quaternion quat, out Vector3 result)
	{
		// PORT-CHECK: rt_1123750(&m, quat, 0) read as Matrix.CreateFromQuaternion(ref quat, out m) (its result is a 4x4 matrix whose M11..M43 are read below)
		Matrix m;
		Matrix.CreateFromQuaternion(ref quat, out m);
		float vx = vec.X;
		float vy = vec.Y;
		float vz = vec.Z;
		// association from FP-ORDER: m4x + (((m1x*vx) + (m2x*vy)) + (m3x*vz))
		result.X = m.M41 + (m.M11 * vx + m.M21 * vy + m.M31 * vz);
		result.Y = m.M42 + (m.M12 * vx + m.M22 * vy + m.M32 * vz);
		result.Z = m.M43 + (m.M13 * vx + m.M23 * vy + m.M33 * vz);
	}

	// RVA 0xDAD198
	public static Vector3 TransformNormal(Vector3 normal, Matrix matrix)
	{
		float nx = normal.X;
		float ny = normal.Y;
		float nz = normal.Z;
		Vector3 r;
		r.X = nx * matrix.M11 + ny * matrix.M21 + nz * matrix.M31;
		r.Y = nx * matrix.M12 + ny * matrix.M22 + nz * matrix.M32;
		r.Z = nx * matrix.M13 + ny * matrix.M23 + nz * matrix.M33;
		return r;
	}

	// RVA 0xDAD268
	public static void TransformNormal(ref Vector3 normal, ref Matrix matrix, out Vector3 result)
	{
		float nx = normal.X;
		float ny = normal.Y;
		float m12 = matrix.M12;
		float m22 = matrix.M22;
		float m13 = matrix.M13;
		float m23 = matrix.M23;
		float nz = normal.Z;
		float m32 = matrix.M32;
		float m33 = matrix.M33;
		result.X = nx * matrix.M11 + ny * matrix.M21 + nz * matrix.M31;
		result.Y = nx * m12 + ny * m22 + nz * m32;
		result.Z = nx * m13 + ny * m23 + nz * m33;
	}

	// RVA 0xDAC110
	public static bool operator ==(Vector3 value1, Vector3 value2)
	{
		if (value1.X == value2.X)
		{
			return value1.Y == value2.Y && value1.Z == value2.Z;
		}
		return false;
	}

	// RVA 0xDAD2D0
	public static bool operator !=(Vector3 value1, Vector3 value2)
	{
		return value1.X != value2.X || (value1.Z != value2.Z || value1.Y != value2.Y);
	}

	// RVA 0xDA5BC4
	public static Vector3 operator +(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X + value2.X;
		r.Y = value1.Y + value2.Y;
		r.Z = value1.Z + value2.Z;
		return r;
	}

	// RVA 0xDA8200
	public static Vector3 operator -(Vector3 value)
	{
		Vector3 r;
		r.X = -value.X;
		r.Y = -value.Y;
		r.Z = -value.Z;
		return r;
	}

	// RVA 0xDA6814
	public static Vector3 operator -(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X - value2.X;
		r.Y = value1.Y - value2.Y;
		r.Z = value1.Z - value2.Z;
		return r;
	}

	// RVA 0xDAD380
	public static Vector3 operator *(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X * value2.X;
		r.Y = value1.Y * value2.Y;
		r.Z = value1.Z * value2.Z;
		return r;
	}

	// RVA 0xDAC7D4
	public static Vector3 operator *(Vector3 value, float scaleFactor)
	{
		Vector3 r;
		r.X = value.X * scaleFactor;
		r.Y = value.Y * scaleFactor;
		r.Z = value.Z * scaleFactor;
		return r;
	}

	// RVA 0xDA7E2C
	public static Vector3 operator *(float scaleFactor, Vector3 value)
	{
		Vector3 r;
		r.X = value.X * scaleFactor;
		r.Y = value.Y * scaleFactor;
		r.Z = value.Z * scaleFactor;
		return r;
	}

	// RVA 0xDAD390
	public static Vector3 operator /(Vector3 value1, Vector3 value2)
	{
		Vector3 r;
		r.X = value1.X / value2.X;
		r.Y = value1.Y / value2.Y;
		r.Z = value1.Z / value2.Z;
		return r;
	}

	// RVA 0xDAC7BC
	public static Vector3 operator /(Vector3 value, float divider)
	{
		float inv = 1f / divider;
		Vector3 r;
		r.X = value.X * inv;
		r.Y = value.Y * inv;
		r.Z = value.Z * inv;
		return r;
	}

	// @@new Vector3: // RVA 0xDAD3A0 (.cctor)
	// RVA 0xDAD3A0 (.cctor)
	static Vector3()
	{
		zero = new Vector3 { X = 0f, Y = 0f, Z = 0f };
		one = new Vector3 { X = 1f, Y = 1f, Z = 1f };
		unitX = new Vector3 { X = 1f, Y = 0f, Z = 0f };
		unitY = new Vector3 { X = 0f, Y = 1f, Z = 0f };
		unitZ = new Vector3 { X = 0f, Y = 0f, Z = 1f };
		up = new Vector3 { X = 0f, Y = 1f, Z = 0f };
		down = new Vector3 { X = 0f, Y = -1f, Z = 0f };
		right = new Vector3 { X = 1f, Y = 0f, Z = 0f };
		left = new Vector3 { X = -1f, Y = 0f, Z = 0f };
		forward = new Vector3 { X = 0f, Y = 0f, Z = -1f };
		backward = new Vector3 { X = 0f, Y = 0f, Z = 1f };
	}
	// @@end
}
