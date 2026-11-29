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
			throw null;
		}
	}

	public static Vector3 UnitX
	{
		// RVA 0xDAB2A0
		get
		{
			throw null;
		}
	}

	public static Vector3 UnitY
	{
		// RVA 0xDAB30C
		get
		{
			throw null;
		}
	}

	public static Vector3 UnitZ
	{
		// RVA 0xDAB378
		get
		{
			throw null;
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
			throw null;
		}
	}

	public static Vector3 Right
	{
		// RVA 0xDAB450
		get
		{
			throw null;
		}
	}

	public static Vector3 Left
	{
		// RVA 0xDAB4BC
		get
		{
			throw null;
		}
	}

	public static Vector3 Forward
	{
		// RVA 0xDAB528
		get
		{
			throw null;
		}
	}

	public static Vector3 Backward
	{
		// RVA 0xDAB594
		get
		{
			throw null;
		}
	}

	// RVA 0xAB794C
	public Vector3(float x, float y, float z)
	{
		throw null;
	}

	// RVA 0xAB7958
	public Vector3(MsgDef.Vector3 vector3)
	{
		throw null;
	}

	// RVA 0xAB7960
	public MsgDef.Vector3 ToMsgVector()
	{
		throw null;
	}

	// RVA 0xAB7968
	public Vector3(float value)
	{
		throw null;
	}

	// RVA 0xAB7974
	public Vector3(Vector2 value, float z)
	{
		throw null;
	}

	// RVA 0xDAB790
	public static Vector3 Add(Vector3 value1, Vector3 value2)
	{
		throw null;
	}

	// RVA 0xDAB7A0
	public static void Add(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAB7D4
	public static Vector3 Barycentric(Vector3 value1, Vector3 value2, Vector3 value3, float amount1, float amount2)
	{
		throw null;
	}

	// RVA 0xDAB88C
	public static void Barycentric(ref Vector3 value1, ref Vector3 value2, ref Vector3 value3, float amount1, float amount2, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAB944
	public static Vector3 CatmullRom(Vector3 value1, Vector3 value2, Vector3 value3, Vector3 value4, float amount)
	{
		throw null;
	}

	// RVA 0xDAB9F8
	public static void CatmullRom(ref Vector3 value1, ref Vector3 value2, ref Vector3 value3, ref Vector3 value4, float amount, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDABAB8
	public static Vector3 Clamp(Vector3 value1, Vector3 min, Vector3 max)
	{
		throw null;
	}

	// RVA 0xDABB48
	public static void Clamp(ref Vector3 value1, ref Vector3 min, ref Vector3 max, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDABBD4
	public static Vector3 Cross(Vector3 vector1, Vector3 vector2)
	{
		throw null;
	}

	// RVA 0xDABC88
	public static void Cross(ref Vector3 vector1, ref Vector3 vector2, out Vector3 result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0xDABDC0
	public static void DistanceSquared(ref Vector3 value1, ref Vector3 value2, out float result)
	{
		throw null;
	}

	// RVA 0xDABF88
	public static Vector3 Divide(Vector3 value1, Vector3 value2)
	{
		throw null;
	}

	// RVA 0xDABF98
	public static Vector3 Divide(Vector3 value1, float value2)
	{
		throw null;
	}

	// RVA 0xDABFB0
	public static void Divide(ref Vector3 value1, float divisor, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDABFE0
	public static void Divide(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0xDAC200
	public static Vector3 Hermite(Vector3 value1, Vector3 tangent1, Vector3 value2, Vector3 tangent2, float amount)
	{
		throw null;
	}

	// RVA 0xDAC2CC
	public static void Hermite(ref Vector3 value1, ref Vector3 tangent1, ref Vector3 value2, ref Vector3 tangent2, float amount, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xAB79A8
	public float Length()
	{
		throw null;
	}

	// RVA 0xAB79B0
	public float LengthSquared()
	{
		throw null;
	}

	// RVA 0xDAC378
	public static Vector3 Lerp(Vector3 value1, Vector3 value2, float amount)
	{
		throw null;
	}

	// RVA 0xDAC400
	public static void Lerp(ref Vector3 value1, ref Vector3 value2, float amount, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAC498
	public static Vector3 Max(Vector3 value1, Vector3 value2)
	{
		throw null;
	}

	// RVA 0xDAC510
	public static void Max(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAC58C
	public static Vector3 Min(Vector3 value1, Vector3 value2)
	{
		throw null;
	}

	// RVA 0xDAC604
	public static void Min(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAC680
	public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta)
	{
		throw null;
	}

	// RVA 0xDAC7E4
	public static Vector3 Multiply(Vector3 value1, Vector3 value2)
	{
		throw null;
	}

	// RVA 0xDAC7F4
	public static Vector3 Multiply(Vector3 value1, float scaleFactor)
	{
		throw null;
	}

	// RVA 0xDAC804
	public static void Multiply(ref Vector3 value1, float scaleFactor, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAC82C
	public static void Multiply(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAC860
	public static Vector3 Negate(Vector3 value)
	{
		throw null;
	}

	// RVA 0xDAC870
	public static void Negate(ref Vector3 value, out Vector3 result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0xDACA14
	public static void Reflect(ref Vector3 vector, ref Vector3 normal, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDACA80
	public static Vector3 SmoothStep(Vector3 value1, Vector3 value2, float amount)
	{
		throw null;
	}

	// RVA 0xDACB08
	public static void SmoothStep(ref Vector3 value1, ref Vector3 value2, float amount, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDACBA0
	public static Vector3 Subtract(Vector3 value1, Vector3 value2)
	{
		throw null;
	}

	// RVA 0xDACBB0
	public static void Subtract(ref Vector3 value1, ref Vector3 value2, out Vector3 result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0xDACE20
	public static void Transform(ref Vector3 position, ref Matrix matrix, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDACE9C
	public static void Transform(Vector3[] sourceArray, ref Matrix matrix, Vector3[] destinationArray)
	{
		throw null;
	}

	// RVA 0xDACFD4
	public static Vector3 Transform(Vector3 vec, Quaternion quat)
	{
		throw null;
	}

	// RVA 0xDAD068
	public static void Transform(ref Vector3 vec, ref Quaternion quat, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAD198
	public static Vector3 TransformNormal(Vector3 normal, Matrix matrix)
	{
		throw null;
	}

	// RVA 0xDAD268
	public static void TransformNormal(ref Vector3 normal, ref Matrix matrix, out Vector3 result)
	{
		throw null;
	}

	// RVA 0xDAC110
	public static bool operator ==(Vector3 value1, Vector3 value2)
	{
		throw null;
	}

	// RVA 0xDAD2D0
	public static bool operator !=(Vector3 value1, Vector3 value2)
	{
		throw null;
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
