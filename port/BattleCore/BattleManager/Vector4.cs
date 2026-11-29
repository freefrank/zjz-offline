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
			throw null;
		}
	}

	public static Vector4 One
	{
		// RVA 0xDAD4F0
		get
		{
			throw null;
		}
	}

	public static Vector4 UnitX
	{
		// RVA 0xDAD55C
		get
		{
			throw null;
		}
	}

	public static Vector4 UnitY
	{
		// RVA 0xDAD5C8
		get
		{
			throw null;
		}
	}

	public static Vector4 UnitZ
	{
		// RVA 0xDAD634
		get
		{
			throw null;
		}
	}

	public static Vector4 UnitW
	{
		// RVA 0xDAD6A0
		get
		{
			throw null;
		}
	}

	// RVA 0xAB79C8
	public Vector4(float x, float y, float z, float w)
	{
		throw null;
	}

	// RVA 0xAB79D4
	public Vector4(Vector2 value, float z, float w)
	{
		throw null;
	}

	// RVA 0xAB79E0
	public Vector4(Vector3 value, float w)
	{
		throw null;
	}

	// RVA 0xAB79EC
	public Vector4(float value)
	{
		throw null;
	}

	// RVA 0xDAD73C
	public static Vector4 Add(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAD750
	public static void Add(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAD794
	public static Vector4 Barycentric(Vector4 value1, Vector4 value2, Vector4 value3, float amount1, float amount2)
	{
		throw null;
	}

	// RVA 0xDAD878
	public static void Barycentric(ref Vector4 value1, ref Vector4 value2, ref Vector4 value3, float amount1, float amount2, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAD95C
	public static Vector4 CatmullRom(Vector4 value1, Vector4 value2, Vector4 value3, Vector4 value4, float amount)
	{
		throw null;
	}

	// RVA 0xDADA3C
	public static void CatmullRom(ref Vector4 value1, ref Vector4 value2, ref Vector4 value3, ref Vector4 value4, float amount, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDADB20
	public static Vector4 Clamp(Vector4 value1, Vector4 min, Vector4 max)
	{
		throw null;
	}

	// RVA 0xDADBD4
	public static void Clamp(ref Vector4 value1, ref Vector4 min, ref Vector4 max, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDADC84
	public static float Distance(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDADE5C
	public static void Distance(ref Vector4 value1, ref Vector4 value2, out float result)
	{
		throw null;
	}

	// RVA 0xDADD94
	public static float DistanceSquared(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDADF5C
	public static void DistanceSquared(ref Vector4 value1, ref Vector4 value2, out float result)
	{
		throw null;
	}

	// RVA 0xDADFA0
	public static Vector4 Divide(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDADFB4
	public static Vector4 Divide(Vector4 value1, float divider)
	{
		throw null;
	}

	// RVA 0xDADFD0
	public static void Divide(ref Vector4 value1, float divider, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAE00C
	public static void Divide(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAE050
	public static float Dot(Vector4 vector1, Vector4 vector2)
	{
		throw null;
	}

	// RVA 0xDAE070
	public static void Dot(ref Vector4 vector1, ref Vector4 vector2, out float result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0xDAE210
	public static Vector4 Hermite(Vector4 value1, Vector4 tangent1, Vector4 value2, Vector4 tangent2, float amount)
	{
		throw null;
	}

	// RVA 0xDAE2D8
	public static void Hermite(ref Vector4 value1, ref Vector4 tangent1, ref Vector4 value2, ref Vector4 tangent2, float amount, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xAB7A58
	public float Length()
	{
		throw null;
	}

	// RVA 0xAB7A60
	public float LengthSquared()
	{
		throw null;
	}

	// RVA 0xDAE534
	public static Vector4 Lerp(Vector4 value1, Vector4 value2, float amount)
	{
		throw null;
	}

	// RVA 0xDAE5E8
	public static void Lerp(ref Vector4 value1, ref Vector4 value2, float amount, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAE69C
	public static Vector4 Max(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAE73C
	public static void Max(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAE7D8
	public static Vector4 Min(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAE878
	public static void Min(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAE914
	public static Vector4 Multiply(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAE928
	public static Vector4 Multiply(Vector4 value1, float scaleFactor)
	{
		throw null;
	}

	// RVA 0xDAE93C
	public static void Multiply(ref Vector4 value1, float scaleFactor, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAE970
	public static void Multiply(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAE9B4
	public static Vector4 Negate(Vector4 value)
	{
		throw null;
	}

	// RVA 0xDAE9C8
	public static void Negate(ref Vector4 value, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xAB7A68
	public void Normalize()
	{
		throw null;
	}

	// RVA 0xDAEB78
	public static Vector4 Normalize(Vector4 vector)
	{
		throw null;
	}

	// RVA 0xDAEA54
	public static void Normalize(ref Vector4 vector, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAEBF8
	public static Vector4 SmoothStep(Vector4 value1, Vector4 value2, float amount)
	{
		throw null;
	}

	// RVA 0xDAECAC
	public static void SmoothStep(ref Vector4 value1, ref Vector4 value2, float amount, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAED60
	public static Vector4 Subtract(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAED74
	public static void Subtract(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAEDB8
	public static Vector4 Transform(Vector2 position, Matrix matrix)
	{
		throw null;
	}

	// RVA 0xDAEEA8
	public static Vector4 Transform(Vector3 position, Matrix matrix)
	{
		throw null;
	}

	// RVA 0xDAEFC8
	public static Vector4 Transform(Vector4 vector, Matrix matrix)
	{
		throw null;
	}

	// RVA 0xDAEE40
	public static void Transform(ref Vector2 position, ref Matrix matrix, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAEF34
	public static void Transform(ref Vector3 position, ref Matrix matrix, out Vector4 result)
	{
		throw null;
	}

	// RVA 0xDAF050
	public static void Transform(ref Vector4 vector, ref Matrix matrix, out Vector4 result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0xDAE188
	public static bool operator ==(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAF310
	public static bool operator !=(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAF3D8
	public static Vector4 operator +(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAF3EC
	public static Vector4 operator -(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAF400
	public static Vector4 operator *(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAF414
	public static Vector4 operator *(Vector4 value1, float scaleFactor)
	{
		throw null;
	}

	// RVA 0xDAF428
	public static Vector4 operator *(float scaleFactor, Vector4 value1)
	{
		throw null;
	}

	// RVA 0xDAF444
	public static Vector4 operator /(Vector4 value1, Vector4 value2)
	{
		throw null;
	}

	// RVA 0xDAF458
	public static Vector4 operator /(Vector4 value1, float divider)
	{
		throw null;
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
