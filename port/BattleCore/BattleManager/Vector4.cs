using System;

namespace BattleManager;

public struct Vector4 : IEquatable<Vector4>
{
	private static Vector4 zeroVector;

	private static Vector4 unitVector;

	private static Vector4 unitXVector;

	private static Vector4 unitYVector;

	private static Vector4 unitZVector;

	private static Vector4 unitWVector;

	public float X;

	public float Y;

	public float Z;

	public float W;

	public static Vector4 Zero
	{
		// RVA 0xDAD484
		get
		{
			return zeroVector;
		}
	}

	public static Vector4 One
	{
		// RVA 0xDAD4F0
		get
		{
			return unitVector;
		}
	}

	public static Vector4 UnitX
	{
		// RVA 0xDAD55C
		get
		{
			return unitXVector;
		}
	}

	public static Vector4 UnitY
	{
		// RVA 0xDAD5C8
		get
		{
			return unitYVector;
		}
	}

	public static Vector4 UnitZ
	{
		// RVA 0xDAD634
		get
		{
			return unitZVector;
		}
	}

	public static Vector4 UnitW
	{
		// RVA 0xDAD6A0
		get
		{
			return unitWVector;
		}
	}

	// RVA 0xAB79C8
	public Vector4(float x, float y, float z, float w)
	{
		// PORT-CHECK: Ghidra shows the constructor garbled (this/params mixed up); written as the plain field assignment
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	// RVA 0xAB79D4
	public Vector4(Vector2 value, float z, float w)
	{
		// PORT-CHECK: Ghidra shows the constructor garbled (this/params mixed up); written as the plain field assignment
		X = value.X;
		Y = value.Y;
		Z = z;
		W = w;
	}

	// RVA 0xAB79E0
	public Vector4(Vector3 value, float w)
	{
		// PORT-CHECK: Ghidra shows the constructor garbled (this/params mixed up); written as the plain field assignment
		X = value.X;
		Y = value.Y;
		Z = value.Z;
		W = w;
	}

	// RVA 0xAB79EC
	public Vector4(float value)
	{
		// PORT-CHECK: Ghidra shows the constructor garbled (this/params mixed up); written as the plain field assignment
		X = value;
		Y = value;
		Z = value;
		W = value;
	}

	// RVA 0xDAD73C
	public static Vector4 Add(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W + value2.W;
		r.X = value1.X + value2.X;
		r.Y = value1.Y + value2.Y;
		r.Z = value1.Z + value2.Z;
		return r;
	}

	// RVA 0xDAD750
	public static void Add(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		result.W = value1.W + value2.W;
		result.X = value1.X + value2.X;
		result.Y = value1.Y + value2.Y;
		result.Z = value1.Z + value2.Z;
	}

	// RVA 0xDAD794
	public static Vector4 Barycentric(Vector4 value1, Vector4 value2, Vector4 value3, float amount1, float amount2)
	{
		Vector4 r;
		r.X = MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2);
		r.Y = MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2);
		r.Z = MathHelper.Barycentric(value1.Z, value2.Z, value3.Z, amount1, amount2);
		r.W = MathHelper.Barycentric(value1.W, value2.W, value3.W, amount1, amount2);
		return r;
	}

	// RVA 0xDAD878
	public static void Barycentric(ref Vector4 value1, ref Vector4 value2, ref Vector4 value3, float amount1, float amount2, out Vector4 result)
	{
		float x = MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2);
		float y = MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2);
		float z = MathHelper.Barycentric(value1.Z, value2.Z, value3.Z, amount1, amount2);
		float w = MathHelper.Barycentric(value1.W, value2.W, value3.W, amount1, amount2);
		result.X = x;
		result.Y = y;
		result.Z = z;
		result.W = w;
	}

	// RVA 0xDAD95C
	public static Vector4 CatmullRom(Vector4 value1, Vector4 value2, Vector4 value3, Vector4 value4, float amount)
	{
		Vector4 r;
		r.X = MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount);
		r.Y = MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount);
		r.Z = MathHelper.CatmullRom(value1.Z, value2.Z, value3.Z, value4.Z, amount);
		r.W = MathHelper.CatmullRom(value1.W, value2.W, value3.W, value4.W, amount);
		return r;
	}

	// RVA 0xDADA3C
	public static void CatmullRom(ref Vector4 value1, ref Vector4 value2, ref Vector4 value3, ref Vector4 value4, float amount, out Vector4 result)
	{
		float x = MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount);
		float y = MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount);
		float z = MathHelper.CatmullRom(value1.Z, value2.Z, value3.Z, value4.Z, amount);
		float w = MathHelper.CatmullRom(value1.W, value2.W, value3.W, value4.W, amount);
		result.X = x;
		result.Y = y;
		result.Z = z;
		result.W = w;
	}

	// RVA 0xDADB20
	public static Vector4 Clamp(Vector4 value1, Vector4 min, Vector4 max)
	{
		Vector4 r;
		r.X = MathHelper.Clamp(value1.X, min.X, max.X);
		r.Y = MathHelper.Clamp(value1.Y, min.Y, max.Y);
		r.Z = MathHelper.Clamp(value1.Z, min.Z, max.Z);
		r.W = MathHelper.Clamp(value1.W, min.W, max.W);
		return r;
	}

	// RVA 0xDADBD4
	public static void Clamp(ref Vector4 value1, ref Vector4 min, ref Vector4 max, out Vector4 result)
	{
		float x = MathHelper.Clamp(value1.X, min.X, max.X);
		float y = MathHelper.Clamp(value1.Y, min.Y, max.Y);
		float z = MathHelper.Clamp(value1.Z, min.Z, max.Z);
		float w = MathHelper.Clamp(value1.W, min.W, max.W);
		result.X = x;
		result.Y = y;
		result.Z = z;
		result.W = w;
	}

	// RVA 0xDADC84
	public static float Distance(Vector4 value1, Vector4 value2)
	{
		return MathF.Sqrt(DistanceSquared(value1, value2));
	}

	// RVA 0xDADE5C
	public static void Distance(ref Vector4 value1, ref Vector4 value2, out float result)
	{
		Vector4 a = value1;
		Vector4 b = value2;
		result = MathF.Sqrt(DistanceSquared(a, b));
	}

	// RVA 0xDADD94
	public static float DistanceSquared(Vector4 value1, Vector4 value2)
	{
		float dw = value1.W - value2.W;
		float dx = value1.X - value2.X;
		float dy = value1.Y - value2.Y;
		float dz = value1.Z - value2.Z;
		// association from FP-ORDER: z*z + (y*y + (w*w + x*x))
		return dz * dz + (dy * dy + (dw * dw + dx * dx));
	}

	// RVA 0xDADF5C
	public static void DistanceSquared(ref Vector4 value1, ref Vector4 value2, out float result)
	{
		float dw = value1.W - value2.W;
		float dx = value1.X - value2.X;
		float dy = value1.Y - value2.Y;
		float dz = value1.Z - value2.Z;
		result = dw * dw + dx * dx + dy * dy + dz * dz;
	}

	// RVA 0xDADFA0
	public static Vector4 Divide(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W / value2.W;
		r.X = value1.X / value2.X;
		r.Y = value1.Y / value2.Y;
		r.Z = value1.Z / value2.Z;
		return r;
	}

	// RVA 0xDADFB4
	public static Vector4 Divide(Vector4 value1, float divider)
	{
		float inv = 1f / divider;
		Vector4 r;
		r.W = value1.W * inv;
		r.X = value1.X * inv;
		r.Y = value1.Y * inv;
		r.Z = value1.Z * inv;
		return r;
	}

	// RVA 0xDADFD0
	public static void Divide(ref Vector4 value1, float divider, out Vector4 result)
	{
		float inv = 1f / divider;
		result.W = inv * value1.W;
		result.X = inv * value1.X;
		result.Y = inv * value1.Y;
		result.Z = inv * value1.Z;
	}

	// RVA 0xDAE00C
	public static void Divide(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		result.W = value1.W / value2.W;
		result.X = value1.X / value2.X;
		result.Y = value1.Y / value2.Y;
		result.Z = value1.Z / value2.Z;
	}

	// RVA 0xDAE050
	public static float Dot(Vector4 vector1, Vector4 vector2)
	{
		// association from FP-ORDER: w*w + (z*z + (x*x + y*y))
		return vector1.W * vector2.W + (vector1.Z * vector2.Z + (vector1.X * vector2.X + vector1.Y * vector2.Y));
	}

	// RVA 0xDAE070
	public static void Dot(ref Vector4 vector1, ref Vector4 vector2, out float result)
	{
		result = vector1.X * vector2.X + vector1.Y * vector2.Y + vector1.Z * vector2.Z + vector1.W * vector2.W;
	}

	// RVA 0xAB79F8
	public override bool Equals(object obj)
	{
		if (obj is Vector4 v)
		{
			return X == v.X && W == v.W && Y == v.Y && Z == v.Z;
		}
		return false;
	}

	// RVA 0xAB7A00
	public bool Equals(Vector4 other)
	{
		return W == other.W && X == other.X && Y == other.Y && Z == other.Z;
	}

	// RVA 0xAB7A3C
	public override int GetHashCode()
	{
		// association from FP-ORDER: Y + ((W + X) + Y)
		return (int)(Y + ((W + X) + Y));
	}

	// RVA 0xDAE210
	public static Vector4 Hermite(Vector4 value1, Vector4 tangent1, Vector4 value2, Vector4 tangent2, float amount)
	{
		Vector4 r;
		Hermite(ref value1, ref tangent1, ref value2, ref tangent2, amount, out r);
		return r;
	}

	// RVA 0xDAE2D8
	public static void Hermite(ref Vector4 value1, ref Vector4 tangent1, ref Vector4 value2, ref Vector4 tangent2, float amount, out Vector4 result)
	{
		float w = MathHelper.Hermite(value1.W, tangent1.W, value2.W, tangent2.W, amount);
		result.W = w;
		float x = MathHelper.Hermite(value1.X, tangent1.X, value2.X, tangent2.X, amount);
		result.X = x;
		float y = MathHelper.Hermite(value1.Y, tangent1.Y, value2.Y, tangent2.Y, amount);
		result.Y = y;
		float z = MathHelper.Hermite(value1.Z, tangent1.Z, value2.Z, tangent2.Z, amount);
		result.Z = z;
	}

	// RVA 0xAB7A58
	public float Length()
	{
		// the original subtracts the static zeroVector component-wise
		float dw = W - zeroVector.W;
		float dx = X - zeroVector.X;
		float dy = Y - zeroVector.Y;
		float dz = Z - zeroVector.Z;
		return MathF.Sqrt(dw * dw + dx * dx + dy * dy + dz * dz);
	}

	// RVA 0xAB7A60
	public float LengthSquared()
	{
		float dw = W - zeroVector.W;
		float dx = X - zeroVector.X;
		float dy = Y - zeroVector.Y;
		float dz = Z - zeroVector.Z;
		return dw * dw + dx * dx + dy * dy + dz * dz;
	}

	// RVA 0xDAE534
	public static Vector4 Lerp(Vector4 value1, Vector4 value2, float amount)
	{
		Vector4 r;
		r.X = MathHelper.Lerp(value1.X, value2.X, amount);
		r.Y = MathHelper.Lerp(value1.Y, value2.Y, amount);
		r.Z = MathHelper.Lerp(value1.Z, value2.Z, amount);
		r.W = MathHelper.Lerp(value1.W, value2.W, amount);
		return r;
	}

	// RVA 0xDAE5E8
	public static void Lerp(ref Vector4 value1, ref Vector4 value2, float amount, out Vector4 result)
	{
		float x = MathHelper.Lerp(value1.X, value2.X, amount);
		float y = MathHelper.Lerp(value1.Y, value2.Y, amount);
		float z = MathHelper.Lerp(value1.Z, value2.Z, amount);
		float w = MathHelper.Lerp(value1.W, value2.W, amount);
		result.X = x;
		result.Y = y;
		result.Z = z;
		result.W = w;
	}

	// RVA 0xDAE69C
	public static Vector4 Max(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.X = MathHelper.Max(value1.X, value2.X);
		r.Y = MathHelper.Max(value1.Y, value2.Y);
		r.Z = MathHelper.Max(value1.Z, value2.Z);
		r.W = MathHelper.Max(value1.W, value2.W);
		return r;
	}

	// RVA 0xDAE73C
	public static void Max(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		float x = MathHelper.Max(value1.X, value2.X);
		float y = MathHelper.Max(value1.Y, value2.Y);
		float z = MathHelper.Max(value1.Z, value2.Z);
		float w = MathHelper.Max(value1.W, value2.W);
		result.X = x;
		result.Y = y;
		result.Z = z;
		result.W = w;
	}

	// RVA 0xDAE7D8
	public static Vector4 Min(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.X = MathHelper.Min(value1.X, value2.X);
		r.Y = MathHelper.Min(value1.Y, value2.Y);
		r.Z = MathHelper.Min(value1.Z, value2.Z);
		r.W = MathHelper.Min(value1.W, value2.W);
		return r;
	}

	// RVA 0xDAE878
	public static void Min(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		float x = MathHelper.Min(value1.X, value2.X);
		float y = MathHelper.Min(value1.Y, value2.Y);
		float z = MathHelper.Min(value1.Z, value2.Z);
		float w = MathHelper.Min(value1.W, value2.W);
		result.X = x;
		result.Y = y;
		result.Z = z;
		result.W = w;
	}

	// RVA 0xDAE914
	public static Vector4 Multiply(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W * value2.W;
		r.X = value1.X * value2.X;
		r.Y = value1.Y * value2.Y;
		r.Z = value1.Z * value2.Z;
		return r;
	}

	// RVA 0xDAE928
	public static Vector4 Multiply(Vector4 value1, float scaleFactor)
	{
		Vector4 r;
		r.W = value1.W * scaleFactor;
		r.X = value1.X * scaleFactor;
		r.Y = value1.Y * scaleFactor;
		r.Z = value1.Z * scaleFactor;
		return r;
	}

	// RVA 0xDAE93C
	public static void Multiply(ref Vector4 value1, float scaleFactor, out Vector4 result)
	{
		result.W = value1.W * scaleFactor;
		result.X = value1.X * scaleFactor;
		result.Y = value1.Y * scaleFactor;
		result.Z = value1.Z * scaleFactor;
	}

	// RVA 0xDAE970
	public static void Multiply(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		result.W = value1.W * value2.W;
		result.X = value1.X * value2.X;
		result.Y = value1.Y * value2.Y;
		result.Z = value1.Z * value2.Z;
	}

	// RVA 0xDAE9B4
	public static Vector4 Negate(Vector4 value)
	{
		Vector4 r;
		r.X = -value.X;
		r.Y = -value.Y;
		r.Z = -value.Z;
		r.W = -value.W;
		return r;
	}

	// RVA 0xDAE9C8
	public static void Negate(ref Vector4 value, out Vector4 result)
	{
		float y = value.Y;
		float z = value.Z;
		float w = value.W;
		result.X = -value.X;
		result.Y = -y;
		result.Z = -z;
		result.W = -w;
	}

	// RVA 0xAB7A68
	public void Normalize()
	{
		float dw = W - zeroVector.W;
		float dx = X - zeroVector.X;
		float dy = Y - zeroVector.Y;
		float dz = Z - zeroVector.Z;
		float lenSq = dw * dw + dx * dx + dy * dy + dz * dz;
		float inv = 1f / MathF.Sqrt(lenSq);
		W = W * inv;
		X = inv * X;
		Y = inv * Y;
		Z = inv * Z;
	}

	// RVA 0xDAEB78
	public static Vector4 Normalize(Vector4 vector)
	{
		Vector4 v = vector;
		Normalize(ref v, out v);
		return v;
	}

	// RVA 0xDAEA54
	public static void Normalize(ref Vector4 vector, out Vector4 result)
	{
		float dw = vector.W - zeroVector.W;
		float dx = vector.X - zeroVector.X;
		float dy = vector.Y - zeroVector.Y;
		float dz = vector.Z - zeroVector.Z;
		float lenSq = dw * dw + dx * dx + dy * dy + dz * dz;
		float inv = 1f / MathF.Sqrt(lenSq);
		result.W = vector.W * inv;
		result.X = inv * vector.X;
		result.Y = inv * vector.Y;
		result.Z = inv * vector.Z;
	}

	// RVA 0xDAEBF8
	public static Vector4 SmoothStep(Vector4 value1, Vector4 value2, float amount)
	{
		Vector4 r;
		r.X = MathHelper.SmoothStep(value1.X, value2.X, amount);
		r.Y = MathHelper.SmoothStep(value1.Y, value2.Y, amount);
		r.Z = MathHelper.SmoothStep(value1.Z, value2.Z, amount);
		r.W = MathHelper.SmoothStep(value1.W, value2.W, amount);
		return r;
	}

	// RVA 0xDAECAC
	public static void SmoothStep(ref Vector4 value1, ref Vector4 value2, float amount, out Vector4 result)
	{
		float x = MathHelper.SmoothStep(value1.X, value2.X, amount);
		float y = MathHelper.SmoothStep(value1.Y, value2.Y, amount);
		float z = MathHelper.SmoothStep(value1.Z, value2.Z, amount);
		float w = MathHelper.SmoothStep(value1.W, value2.W, amount);
		result.X = x;
		result.Y = y;
		result.Z = z;
		result.W = w;
	}

	// RVA 0xDAED60
	public static Vector4 Subtract(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W - value2.W;
		r.X = value1.X - value2.X;
		r.Y = value1.Y - value2.Y;
		r.Z = value1.Z - value2.Z;
		return r;
	}

	// RVA 0xDAED74
	public static void Subtract(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		result.W = value1.W - value2.W;
		result.X = value1.X - value2.X;
		result.Y = value1.Y - value2.Y;
		result.Z = value1.Z - value2.Z;
	}

	// RVA 0xDAEDB8
	public static Vector4 Transform(Vector2 position, Matrix matrix)
	{
		Vector2 p = position;
		Matrix m = matrix;
		Vector4 r = default(Vector4);
		Transform(ref p, ref m, out r);
		return r;
	}

	// RVA 0xDAEEA8
	public static Vector4 Transform(Vector3 position, Matrix matrix)
	{
		Vector3 p = position;
		Matrix m = matrix;
		Vector4 r = default(Vector4);
		Transform(ref p, ref m, out r);
		return r;
	}

	// RVA 0xDAEFC8
	public static Vector4 Transform(Vector4 vector, Matrix matrix)
	{
		Vector4 v = vector;
		Matrix m = matrix;
		Transform(ref v, ref m, out v);
		return v;
	}

	// RVA 0xDAEE40
	public static void Transform(ref Vector2 position, ref Matrix matrix, out Vector4 result)
	{
		float px = position.X;
		float py = position.Y;
		// association from FP-ORDER: M4x + ((px * M1x) + (py * M2x))
		result.X = matrix.M41 + (px * matrix.M11 + py * matrix.M21);
		result.Y = matrix.M42 + (px * matrix.M12 + py * matrix.M22);
		result.Z = matrix.M43 + (px * matrix.M13 + py * matrix.M23);
		result.W = matrix.M44 + (px * matrix.M14 + py * matrix.M24);
	}

	// RVA 0xDAEF34
	public static void Transform(ref Vector3 position, ref Matrix matrix, out Vector4 result)
	{
		float px = position.X;
		float py = position.Y;
		float pz = position.Z;
		// association from FP-ORDER: M4x + (((px * M1x) + (py * M2x)) + (pz * M3x))
		result.X = matrix.M41 + ((px * matrix.M11 + py * matrix.M21) + pz * matrix.M31);
		result.Y = matrix.M42 + ((px * matrix.M12 + py * matrix.M22) + pz * matrix.M32);
		result.Z = matrix.M43 + ((px * matrix.M13 + py * matrix.M23) + pz * matrix.M33);
		result.W = matrix.M44 + ((px * matrix.M14 + py * matrix.M24) + pz * matrix.M34);
	}

	// RVA 0xDAF050
	public static void Transform(ref Vector4 vector, ref Matrix matrix, out Vector4 result)
	{
		float vx = vector.X;
		float vy = vector.Y;
		float vz = vector.Z;
		float vw = vector.W;
		// no FP-ORDER block: left-to-right as in the pseudo-C
		float rx = vx * matrix.M11 + vy * matrix.M21 + vz * matrix.M31 + vw * matrix.M41;
		float ry = vx * matrix.M12 + vy * matrix.M22 + vz * matrix.M32 + vw * matrix.M42;
		float rz = vx * matrix.M13 + vy * matrix.M23 + vz * matrix.M33 + vw * matrix.M43;
		float rw = vx * matrix.M14 + vy * matrix.M24 + vz * matrix.M34 + vw * matrix.M44;
		result.X = rx;
		result.Y = ry;
		result.Z = rz;
		result.W = rw;
	}

	// RVA 0xAB7A70
	public override string ToString()
	{
		var sb = new System.Text.StringBuilder(32);
		sb.Append("{X:");
		sb.Append(Compat.F2S(X));
		sb.Append(" Y:");
		sb.Append(Compat.F2S(Y));
		sb.Append(" Z:");
		sb.Append(Compat.F2S(Z));
		sb.Append(" W:");
		sb.Append(Compat.F2S(W));
		sb.Append("}");
		return sb.ToString();
	}

	// RVA 0xDAF2FC
	public static Vector4 operator -(Vector4 value)
	{
		Vector4 r;
		r.X = -value.X;
		r.Y = -value.Y;
		r.Z = -value.Z;
		r.W = -value.W;
		return r;
	}

	// RVA 0xDAE188
	public static bool operator ==(Vector4 value1, Vector4 value2)
	{
		if (value1.W == value2.W && value1.X == value2.X)
		{
			return value1.Y == value2.Y && value1.Z == value2.Z;
		}
		return false;
	}

	// RVA 0xDAF310
	public static bool operator !=(Vector4 value1, Vector4 value2)
	{
		if (value1.W == value2.W && value1.X == value2.X)
		{
			return value1.Z != value2.Z || value1.Y != value2.Y;
		}
		return true;
	}

	// RVA 0xDAF3D8
	public static Vector4 operator +(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W + value2.W;
		r.X = value1.X + value2.X;
		r.Y = value1.Y + value2.Y;
		r.Z = value1.Z + value2.Z;
		return r;
	}

	// RVA 0xDAF3EC
	public static Vector4 operator -(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W - value2.W;
		r.X = value1.X - value2.X;
		r.Y = value1.Y - value2.Y;
		r.Z = value1.Z - value2.Z;
		return r;
	}

	// RVA 0xDAF400
	public static Vector4 operator *(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W * value2.W;
		r.X = value1.X * value2.X;
		r.Y = value1.Y * value2.Y;
		r.Z = value1.Z * value2.Z;
		return r;
	}

	// RVA 0xDAF414
	public static Vector4 operator *(Vector4 value1, float scaleFactor)
	{
		Vector4 r;
		r.W = value1.W * scaleFactor;
		r.X = value1.X * scaleFactor;
		r.Y = value1.Y * scaleFactor;
		r.Z = value1.Z * scaleFactor;
		return r;
	}

	// RVA 0xDAF428
	public static Vector4 operator *(float scaleFactor, Vector4 value1)
	{
		Vector4 r;
		r.Y = value1.Y * scaleFactor;
		r.Z = value1.Z * scaleFactor;
		r.X = value1.X * scaleFactor;
		r.W = value1.W * scaleFactor;
		return r;
	}

	// RVA 0xDAF444
	public static Vector4 operator /(Vector4 value1, Vector4 value2)
	{
		Vector4 r;
		r.W = value1.W / value2.W;
		r.X = value1.X / value2.X;
		r.Y = value1.Y / value2.Y;
		r.Z = value1.Z / value2.Z;
		return r;
	}

	// RVA 0xDAF458
	public static Vector4 operator /(Vector4 value1, float divider)
	{
		float inv = 1f / divider;
		Vector4 r;
		r.W = value1.W * inv;
		r.X = value1.X * inv;
		r.Y = value1.Y * inv;
		r.Z = value1.Z * inv;
		return r;
	}

	// @@new Vector4: // RVA 0xDAF474 (.cctor)
	// RVA 0xDAF474 (.cctor)
	static Vector4()
	{
		zeroVector = new Vector4 { X = 0f, Y = 0f, Z = 0f, W = 0f };
		unitVector = new Vector4 { X = 1f, Y = 1f, Z = 1f, W = 1f };
		unitXVector = new Vector4 { X = 1f, Y = 0f, Z = 0f, W = 0f };
		unitYVector = new Vector4 { X = 0f, Y = 1f, Z = 0f, W = 0f };
		unitZVector = new Vector4 { X = 0f, Y = 0f, Z = 1f, W = 0f };
		unitWVector = new Vector4 { X = 0f, Y = 0f, Z = 0f, W = 1f };
	}
	// @@end
}
