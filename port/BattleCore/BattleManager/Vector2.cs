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
			return zeroVector;
		}
	}

	public static Vector2 One
	{
		// RVA 0xDA9BE4
		get
		{
			return unitVector;
		}
	}

	public static Vector2 UnitX
	{
		// RVA 0xDA9C4C
		get
		{
			return unitXVector;
		}
	}

	public static Vector2 UnitY
	{
		// RVA 0xDA9CB4
		get
		{
			return unitYVector;
		}
	}

	// RVA 0xAB78A8
	public Vector2(float x, float y)
	{
		X = x;
		Y = y;
	}

	// RVA 0xAB78B0
	public Vector2(float value)
	{
		X = value;
		Y = value;
	}

	// RVA 0xDA9D2C
	public static Vector2 Add(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X + value2.X;
		r.Y = value1.Y + value2.Y;
		return r;
	}

	// RVA 0xDA9D38
	public static void Add(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		result.X = value1.X + value2.X;
		result.Y = value1.Y + value2.Y;
	}

	// RVA 0xDA9D5C
	public static Vector2 Barycentric(Vector2 value1, Vector2 value2, Vector2 value3, float amount1, float amount2)
	{
		Vector2 r;
		r.X = MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2);
		r.Y = MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2);
		return r;
	}

	// RVA 0xDA9DD8
	public static void Barycentric(ref Vector2 value1, ref Vector2 value2, ref Vector2 value3, float amount1, float amount2, out Vector2 result)
	{
		float x = MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2);
		float y = MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2);
		result.X = x;
		result.Y = y;
	}

	// RVA 0xDA9E68
	public static Vector2 CatmullRom(Vector2 value1, Vector2 value2, Vector2 value3, Vector2 value4, float amount)
	{
		Vector2 r;
		r.X = MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount);
		r.Y = MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount);
		return r;
	}

	// RVA 0xDA9EE4
	public static void CatmullRom(ref Vector2 value1, ref Vector2 value2, ref Vector2 value3, ref Vector2 value4, float amount, out Vector2 result)
	{
		float x = MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount);
		float y = MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount);
		result.X = x;
		result.Y = y;
	}

	// RVA 0xDA9F74
	public static Vector2 Clamp(Vector2 value1, Vector2 min, Vector2 max)
	{
		Vector2 r;
		r.X = MathHelper.Clamp(value1.X, min.X, max.X);
		r.Y = MathHelper.Clamp(value1.Y, min.Y, max.Y);
		return r;
	}

	// RVA 0xDA9FD0
	public static void Clamp(ref Vector2 value1, ref Vector2 min, ref Vector2 max, out Vector2 result)
	{
		float x = MathHelper.Clamp(value1.X, min.X, max.X);
		float y = MathHelper.Clamp(value1.Y, min.Y, max.Y);
		result.X = x;
		result.Y = y;
	}

	// RVA 0xDAA03C
	public static float Distance(Vector2 value1, Vector2 value2)
	{
		float dy = value1.Y - value2.Y;
		float dx = value1.X - value2.X;
		return MathF.Sqrt(dx * dx + dy * dy);
	}

	// RVA 0xDAA0F0
	public static void Distance(ref Vector2 value1, ref Vector2 value2, out float result)
	{
		float dx = value1.X - value2.X;
		float dy = value1.Y - value2.Y;
		result = MathF.Sqrt(dx * dx + dy * dy);
	}

	// RVA 0xDAA19C
	public static float DistanceSquared(Vector2 value1, Vector2 value2)
	{
		float dy = value1.Y - value2.Y;
		float dx = value1.X - value2.X;
		return dx * dx + dy * dy;
	}

	// RVA 0xDAA1B4
	public static void DistanceSquared(ref Vector2 value1, ref Vector2 value2, out float result)
	{
		float dx = value1.X - value2.X;
		float dy = value1.Y - value2.Y;
		result = dx * dx + dy * dy;
	}

	// RVA 0xDAA1D8
	public static Vector2 Divide(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X / value2.X;
		r.Y = value1.Y / value2.Y;
		return r;
	}

	// RVA 0xDAA1E4
	public static void Divide(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		result.X = value1.X / value2.X;
		result.Y = value1.Y / value2.Y;
	}

	// RVA 0xDAA208
	public static Vector2 Divide(Vector2 value1, float divider)
	{
		Vector2 r;
		r.X = value1.X * (1f / divider);
		r.Y = value1.Y * (1f / divider);
		return r;
	}

	// RVA 0xDAA21C
	public static void Divide(ref Vector2 value1, float divider, out Vector2 result)
	{
		result.X = 1f / divider * value1.X;
		result.Y = 1f / divider * value1.Y;
	}

	// RVA 0xDAA240
	public static float Dot(Vector2 value1, Vector2 value2)
	{
		return value1.X * value2.X + value1.Y * value2.Y;
	}

	// RVA 0xDAA250
	public static void Dot(ref Vector2 value1, ref Vector2 value2, out float result)
	{
		result = value1.X * value2.X + value1.Y * value2.Y;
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
		float d = vector.X * normal.X + vector.Y * normal.Y;
		d = d + d;
		Vector2 r;
		r.X = vector.X - normal.X * d;
		r.Y = vector.Y - normal.Y * d;
		return r;
	}

	// RVA 0xDAA33C
	public static void Reflect(ref Vector2 vector, ref Vector2 normal, out Vector2 result)
	{
		float vx = vector.X;
		float nx = normal.X;
		float d = vx * nx + vector.Y * normal.Y;
		d = d + d;
		result.X = vx - nx * d;
		result.Y = vector.Y - normal.Y * d;
	}

	// RVA 0xAB78E4
	public override int GetHashCode()
	{
		// PORT-CHECK: rt_155a8d8 read as float.GetHashCode() on X and Y; written as the raw bit pattern (referencesource/Mono behaviour) because .NET 10 normalises NaN and -0
		return BitConverter.SingleToInt32Bits(X) + BitConverter.SingleToInt32Bits(Y);
	}

	// RVA 0xDAA3B0
	public static Vector2 Hermite(Vector2 value1, Vector2 tangent1, Vector2 value2, Vector2 tangent2, float amount)
	{
		Vector2 r;
		r.X = MathHelper.Hermite(value1.X, tangent1.X, value2.X, tangent2.X, amount);
		r.Y = MathHelper.Hermite(value1.Y, tangent1.Y, value2.Y, tangent2.Y, amount);
		return r;
	}

	// RVA 0xDAA494
	public static void Hermite(ref Vector2 value1, ref Vector2 tangent1, ref Vector2 value2, ref Vector2 tangent2, float amount, out Vector2 result)
	{
		result.X = MathHelper.Hermite(value1.X, tangent1.X, value2.X, tangent2.X, amount);
		result.Y = MathHelper.Hermite(value1.Y, tangent1.Y, value2.Y, tangent2.Y, amount);
	}

	// RVA 0xAB7920
	public float Length()
	{
		return MathF.Sqrt(X * X + Y * Y);
	}

	// RVA 0xAB7928
	public float LengthSquared()
	{
		return X * X + Y * Y;
	}

	// RVA 0xDAA5CC
	public static Vector2 Lerp(Vector2 value1, Vector2 value2, float amount)
	{
		Vector2 r;
		r.X = MathHelper.Lerp(value1.X, value2.X, amount);
		r.Y = MathHelper.Lerp(value1.Y, value2.Y, amount);
		return r;
	}

	// RVA 0xDAA628
	public static void Lerp(ref Vector2 value1, ref Vector2 value2, float amount, out Vector2 result)
	{
		float x = MathHelper.Lerp(value1.X, value2.X, amount);
		float y = MathHelper.Lerp(value1.Y, value2.Y, amount);
		result.X = x;
		result.Y = y;
	}

	// RVA 0xDAA698
	public static Vector2 Max(Vector2 value1, Vector2 value2)
	{
		// the pseudo-C inlines the comparison (a <= b ? b : a), not MonoMath.Max
		Vector2 r;
		r.X = value1.X <= value2.X ? value2.X : value1.X;
		r.Y = value1.Y <= value2.Y ? value2.Y : value1.Y;
		return r;
	}

	// RVA 0xDAA6AC
	public static void Max(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		result.X = value1.X <= value2.X ? value2.X : value1.X;
		result.Y = value1.Y <= value2.Y ? value2.Y : value1.Y;
	}

	// RVA 0xDAA6E0
	public static Vector2 Min(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value2.X <= value1.X ? value2.X : value1.X;
		r.Y = value2.Y <= value1.Y ? value2.Y : value1.Y;
		return r;
	}

	// RVA 0xDAA6F4
	public static void Min(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		result.X = value2.X <= value1.X ? value2.X : value1.X;
		result.Y = value2.Y <= value1.Y ? value2.Y : value1.Y;
	}

	// RVA 0xDAA728
	public static Vector2 Multiply(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X * value2.X;
		r.Y = value1.Y * value2.Y;
		return r;
	}

	// RVA 0xDAA734
	public static Vector2 Multiply(Vector2 value1, float scaleFactor)
	{
		Vector2 r;
		r.X = value1.X * scaleFactor;
		r.Y = value1.Y * scaleFactor;
		return r;
	}

	// RVA 0xDAA740
	public static void Multiply(ref Vector2 value1, float scaleFactor, out Vector2 result)
	{
		result.X = value1.X * scaleFactor;
		result.Y = value1.Y * scaleFactor;
	}

	// RVA 0xDAA75C
	public static void Multiply(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		result.X = value1.X * value2.X;
		result.Y = value1.Y * value2.Y;
	}

	// RVA 0xDAA780
	public static Vector2 Negate(Vector2 value)
	{
		Vector2 r;
		r.X = -value.X;
		r.Y = -value.Y;
		return r;
	}

	// RVA 0xDAA78C
	public static void Negate(ref Vector2 value, out Vector2 result)
	{
		result.X = -value.X;
		result.Y = -value.Y;
	}

	// RVA 0xAB793C
	public void Normalize()
	{
		float x = X;
		float y = Y;
		float len = MathF.Sqrt(x * x + y * y);
		float y0 = Y;
		X = X * (1f / len);
		Y = 1f / len * y0;
	}

	// RVA 0xDAA84C
	public static Vector2 Normalize(Vector2 value)
	{
		float vx = value.X;
		float vy = value.Y;
		float len = MathF.Sqrt(vx * vx + vy * vy);
		Vector2 r;
		r.X = vx * (1f / len);
		r.Y = vy * (1f / len);
		return r;
	}

	// RVA 0xDAA8E8
	public static void Normalize(ref Vector2 value, out Vector2 result)
	{
		float vx = value.X;
		float vy = value.Y;
		float len = MathF.Sqrt(vx * vx + vy * vy);
		result.X = value.X * (1f / len);
		result.Y = 1f / len * value.Y;
	}

	// RVA 0xDAA9A0
	public static Vector2 SmoothStep(Vector2 value1, Vector2 value2, float amount)
	{
		Vector2 r;
		r.X = MathHelper.SmoothStep(value1.X, value2.X, amount);
		r.Y = MathHelper.SmoothStep(value1.Y, value2.Y, amount);
		return r;
	}

	// RVA 0xDAA9FC
	public static void SmoothStep(ref Vector2 value1, ref Vector2 value2, float amount, out Vector2 result)
	{
		float x = MathHelper.SmoothStep(value1.X, value2.X, amount);
		float y = MathHelper.SmoothStep(value1.Y, value2.Y, amount);
		result.X = x;
		result.Y = y;
	}

	// RVA 0xDAAA6C
	public static Vector2 Subtract(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X - value2.X;
		r.Y = value1.Y - value2.Y;
		return r;
	}

	// RVA 0xDAAA78
	public static void Subtract(ref Vector2 value1, ref Vector2 value2, out Vector2 result)
	{
		result.X = value1.X - value2.X;
		result.Y = value1.Y - value2.Y;
	}

	// RVA 0xDAAA9C
	public static Vector2 Transform(Vector2 position, Matrix matrix)
	{
		Vector2 r;
		// association from FP-ORDER: m4x + ((px*m1x) + (py*m2x))
		r.X = matrix.M41 + (position.X * matrix.M11 + position.Y * matrix.M21);
		r.Y = matrix.M42 + (position.X * matrix.M12 + position.Y * matrix.M22);
		return r;
	}

	// RVA 0xDAAB38
	public static void Transform(ref Vector2 position, ref Matrix matrix, out Vector2 result)
	{
		float px = position.X;
		float py = position.Y;
		float m12 = matrix.M12;
		float m22 = matrix.M22;
		float m42 = matrix.M42;
		result.X = matrix.M41 + (px * matrix.M11 + py * matrix.M21);
		result.Y = m42 + (px * m12 + py * m22);
	}

	// RVA 0xDAAB70
	public static Vector2 Transform(Vector2 position, Quaternion quat)
	{
		Transform(ref position, ref quat, out position);
		return position;
	}

	// RVA 0xDAABF4
	public static void Transform(ref Vector2 position, ref Quaternion quat, out Vector2 result)
	{
		Quaternion v = new Quaternion(position.X, position.Y, 0f, 0f);
		Quaternion inv;
		Quaternion.Inverse(ref quat, out inv);
		Quaternion t;
		Quaternion.Multiply(ref quat, ref v, out t);
		Quaternion.Multiply(ref t, ref inv, out v);
		result.X = v.X;
		result.Y = v.Y;
	}

	// RVA 0xDAACD0
	public static void Transform(Vector2[] sourceArray, ref Matrix matrix, Vector2[] destinationArray)
	{
		for (int i = 0; i < sourceArray.Length; i++)
		{
			float px = sourceArray[i].X;
			float py = sourceArray[i].Y;
			float m11 = matrix.M11;
			float m12 = matrix.M12;
			float m21 = matrix.M21;
			float m22 = matrix.M22;
			float m41 = matrix.M41;
			float m42 = matrix.M42;
			destinationArray[i].X = m41 + (px * m11 + py * m21);
			destinationArray[i].Y = m42 + (px * m12 + py * m22);
		}
	}

	// RVA 0xDAAD64
	public static void Transform(Vector2[] sourceArray, int sourceIndex, ref Matrix matrix, Vector2[] destinationArray, int destinationIndex, int length)
	{
		for (int n = 0; n < length; n++)
		{
			float px = sourceArray[sourceIndex].X;
			float py = sourceArray[sourceIndex].Y;
			float m11 = matrix.M11;
			float m12 = matrix.M12;
			float m21 = matrix.M21;
			float m22 = matrix.M22;
			float m41 = matrix.M41;
			float m42 = matrix.M42;
			destinationArray[destinationIndex].X = m41 + (px * m11 + py * m21);
			destinationArray[destinationIndex].Y = m42 + (px * m12 + py * m22);
			destinationIndex++;
			sourceIndex++;
		}
	}

	// RVA 0xDAAE88
	public static Vector2 TransformNormal(Vector2 normal, Matrix matrix)
	{
		Vector2 r;
		r.X = normal.X * matrix.M11 + normal.Y * matrix.M21;
		r.Y = normal.X * matrix.M12 + normal.Y * matrix.M22;
		return r;
	}

	// RVA 0xDAAF18
	public static void TransformNormal(ref Vector2 normal, ref Matrix matrix, out Vector2 result)
	{
		float nx = normal.X;
		float ny = normal.Y;
		float m12 = matrix.M12;
		float m22 = matrix.M22;
		result.X = nx * matrix.M11 + ny * matrix.M21;
		result.Y = nx * m12 + ny * m22;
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
		Vector2 r;
		r.X = -value.X;
		r.Y = -value.Y;
		return r;
	}

	// RVA 0xDAB0C0
	public static bool operator ==(Vector2 value1, Vector2 value2)
	{
		return value1.X == value2.X && value1.Y == value2.Y;
	}

	// RVA 0xDAB0D8
	public static bool operator !=(Vector2 value1, Vector2 value2)
	{
		return value1.Y != value2.Y || value1.X != value2.X;
	}

	// RVA 0xDAB0F0
	public static Vector2 operator +(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X + value2.X;
		r.Y = value1.Y + value2.Y;
		return r;
	}

	// RVA 0xDAB0FC
	public static Vector2 operator -(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X - value2.X;
		r.Y = value1.Y - value2.Y;
		return r;
	}

	// RVA 0xDAB108
	public static Vector2 operator *(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X * value2.X;
		r.Y = value1.Y * value2.Y;
		return r;
	}

	// RVA 0xDAB114
	public static Vector2 operator *(Vector2 value, float scaleFactor)
	{
		Vector2 r;
		r.X = value.X * scaleFactor;
		r.Y = value.Y * scaleFactor;
		return r;
	}

	// RVA 0xDAB120
	public static Vector2 operator *(float scaleFactor, Vector2 value)
	{
		Vector2 r;
		r.Y = value.Y * scaleFactor;
		r.X = value.X * scaleFactor;
		return r;
	}

	// RVA 0xDAB130
	public static Vector2 operator /(Vector2 value1, Vector2 value2)
	{
		Vector2 r;
		r.X = value1.X / value2.X;
		r.Y = value1.Y / value2.Y;
		return r;
	}

	// RVA 0xDAB13C
	public static Vector2 operator /(Vector2 value1, float divider)
	{
		Vector2 r;
		r.X = value1.X * (1f / divider);
		r.Y = value1.Y * (1f / divider);
		return r;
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
