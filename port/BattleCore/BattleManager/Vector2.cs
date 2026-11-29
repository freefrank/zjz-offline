using System;

namespace BattleManager;

public struct Vector2 : IEquatable<Vector2>
{
	private static Vector2 zeroVector;

	private static Vector2 unitVector;

	private static Vector2 unitXVector;

	private static Vector2 unitYVector;

	public float X;

	public float Y;

	public static Vector2 Zero
	{
		// RVA 0xDA9B7C
		get
		{
			throw null;
		}
	}

	public static Vector2 One
	{
		// RVA 0xDA9BE4
		get
		{
			throw null;
		}
	}

	public static Vector2 UnitX
	{
		// RVA 0xDA9C4C
		get
		{
			throw null;
		}
	}

	public static Vector2 UnitY
	{
		// RVA 0xDA9CB4
		get
		{
			throw null;
		}
	}

	// RVA 0xAB78A8
	public Vector2(float x, float y)
	{
		throw null;
	}

	// RVA 0xAB78B0
	public Vector2(float value)
	{
		throw null;
	}

	// RVA 0xDA9D2C
	public static Vector2 Add(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDA9D38
	public static void Add(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDA9D5C
	public static Vector2 Barycentric(Vector2 value1, Vector2 value2, Vector2 value3, float amount1, float amount2)
	{
		throw null;
	}

	// RVA 0xDA9DD8
	public static void Barycentric(ref Vector2 value1, ref Vector2 value2, ref Vector2 value3, float amount1, float amount2, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDA9E68
	public static Vector2 CatmullRom(Vector2 value1, Vector2 value2, Vector2 value3, Vector2 value4, float amount)
	{
		throw null;
	}

	// RVA 0xDA9EE4
	public static void CatmullRom(ref Vector2 value1, ref Vector2 value2, ref Vector2 value3, ref Vector2 value4, float amount, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDA9F74
	public static Vector2 Clamp(Vector2 value1, Vector2 min, Vector2 max)
	{
		throw null;
	}

	// RVA 0xDA9FD0
	public static void Clamp(ref Vector2 value1, ref Vector2 min, ref Vector2 max, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA03C
	public static float Distance(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAA0F0
	public static void Distance(ref Vector2 value1, ref Vector2 value2, out float result)
	{
		throw null;
	}

	// RVA 0xDAA19C
	public static float DistanceSquared(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAA1B4
	public static void DistanceSquared(ref Vector2 value1, ref Vector2 value2, out float result)
	{
		throw null;
	}

	// RVA 0xDAA1D8
	public static Vector2 Divide(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAA1E4
	public static void Divide(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA208
	public static Vector2 Divide(Vector2 value1, float divider)
	{
		throw null;
	}

	// RVA 0xDAA21C
	public static void Divide(ref Vector2 value1, float divider, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA240
	public static float Dot(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAA250
	public static void Dot(ref Vector2 value1, ref Vector2 value2, out float result)
	{
		throw null;
	}

	// RVA 0xAB78B8
	public override bool Equals(object obj)
	{
		// PORT-CHECK: struct-by-value `this` is garbled in the pseudo-C (it shows only NaN tests on obj's fields); read as: obj is Vector2 && Equals((Vector2)obj)
		if (obj is Vector2 v)
		{
			return X == v.X && Y == v.Y;
		}
		return false;
	}

	// RVA 0xAB78C0
	public bool Equals(Vector2 other)
	{
		return X == other.X && Y == other.Y;
	}

	// RVA 0xDAA318
	public static Vector2 Reflect(Vector2 vector, Vector2 normal)
	{
		throw null;
	}

	// RVA 0xDAA33C
	public static void Reflect(ref Vector2 vector, ref Vector2 normal, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xAB78E4
	public override int GetHashCode()
	{
		throw null;
	}

	// RVA 0xDAA3B0
	public static Vector2 Hermite(Vector2 value1, Vector2 tangent1, Vector2 value2, Vector2 tangent2, float amount)
	{
		throw null;
	}

	// RVA 0xDAA494
	public static void Hermite(ref Vector2 value1, ref Vector2 tangent1, ref Vector2 value2, ref Vector2 tangent2, float amount, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xAB7920
	public float Length()
	{
		throw null;
	}

	// RVA 0xAB7928
	public float LengthSquared()
	{
		throw null;
	}

	// RVA 0xDAA5CC
	public static Vector2 Lerp(Vector2 value1, Vector2 value2, float amount)
	{
		throw null;
	}

	// RVA 0xDAA628
	public static void Lerp(ref Vector2 value1, ref Vector2 value2, float amount, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA698
	public static Vector2 Max(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAA6AC
	public static void Max(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA6E0
	public static Vector2 Min(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAA6F4
	public static void Min(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA728
	public static Vector2 Multiply(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAA734
	public static Vector2 Multiply(Vector2 value1, float scaleFactor)
	{
		throw null;
	}

	// RVA 0xDAA740
	public static void Multiply(ref Vector2 value1, float scaleFactor, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA75C
	public static void Multiply(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA780
	public static Vector2 Negate(Vector2 value)
	{
		throw null;
	}

	// RVA 0xDAA78C
	public static void Negate(ref Vector2 value, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xAB793C
	public void Normalize()
	{
		throw null;
	}

	// RVA 0xDAA84C
	public static Vector2 Normalize(Vector2 value)
	{
		throw null;
	}

	// RVA 0xDAA8E8
	public static void Normalize(ref Vector2 value, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAA9A0
	public static Vector2 SmoothStep(Vector2 value1, Vector2 value2, float amount)
	{
		throw null;
	}

	// RVA 0xDAA9FC
	public static void SmoothStep(ref Vector2 value1, ref Vector2 value2, float amount, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAAA6C
	public static Vector2 Subtract(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAAA78
	public static void Subtract(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAAA9C
	public static Vector2 Transform(Vector2 position, Matrix matrix)
	{
		throw null;
	}

	// RVA 0xDAAB38
	public static void Transform(ref Vector2 position, ref Matrix matrix, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAAB70
	public static Vector2 Transform(Vector2 position, Quaternion quat)
	{
		throw null;
	}

	// RVA 0xDAABF4
	public static void Transform(ref Vector2 position, ref Quaternion quat, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xDAACD0
	public static void Transform(Vector2[] sourceArray, ref Matrix matrix, Vector2[] destinationArray)
	{
		throw null;
	}

	// RVA 0xDAAD64
	public static void Transform(Vector2[] sourceArray, int sourceIndex, ref Matrix matrix, Vector2[] destinationArray, int destinationIndex, int length)
	{
		throw null;
	}

	// RVA 0xDAAE88
	public static Vector2 TransformNormal(Vector2 normal, Matrix matrix)
	{
		throw null;
	}

	// RVA 0xDAAF18
	public static void TransformNormal(ref Vector2 normal, ref Matrix matrix, out Vector2 result)
	{
		throw null;
	}

	// RVA 0xAB7944
	public override string ToString()
	{
		// string.Format(CultureInfo.CurrentCulture, "{{X:{0} Y:{1}}}", X.ToString(culture), Y.ToString(culture))
		return string.Format("{{X:{0} Y:{1}}}", Compat.F2S(X), Compat.F2S(Y));
	}

	// RVA 0xDAB0B4
	public static Vector2 operator -(Vector2 value)
	{
		throw null;
	}

	// RVA 0xDAB0C0
	public static bool operator ==(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAB0D8
	public static bool operator !=(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAB0F0
	public static Vector2 operator +(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAB0FC
	public static Vector2 operator -(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAB108
	public static Vector2 operator *(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAB114
	public static Vector2 operator *(Vector2 value, float scaleFactor)
	{
		throw null;
	}

	// RVA 0xDAB120
	public static Vector2 operator *(float scaleFactor, Vector2 value)
	{
		throw null;
	}

	// RVA 0xDAB130
	public static Vector2 operator /(Vector2 value1, Vector2 value2)
	{
		throw null;
	}

	// RVA 0xDAB13C
	public static Vector2 operator /(Vector2 value1, float divider)
	{
		throw null;
	}

	// @@new Vector2: // RVA 0xDAB150 (.cctor)
	// RVA 0xDAB150 (.cctor)
	static Vector2()
	{
		zeroVector = new Vector2 { X = 0f, Y = 0f };
		unitVector = new Vector2 { X = 1f, Y = 1f };
		unitXVector = new Vector2 { X = 1f, Y = 0f };
		unitYVector = new Vector2 { X = 0f, Y = 1f };
	}
	// @@end
}
