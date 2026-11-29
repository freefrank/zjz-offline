using System;

namespace BattleManager;

public struct Quaternion : IEquatable<Quaternion>
{
	public float X;

	public float Y;

	public float Z;

	public float W;

	private static Quaternion identity;

	public static Quaternion Identity
	{
		// RVA 0x1121A64
		get
		{
			throw null;
		}
	}

	internal Vector3 Xyz
	{
		// RVA 0xACACF4
		get
		{
			throw null;
		}
		// RVA 0xACAD30
		set
		{
			throw null;
		}
	}

	// RVA 0xACAC1C
	public Quaternion(float x, float y, float z, float w)
	{
		throw null;
	}

	// RVA 0xACAC28
	public Quaternion(Vector3 vectorPart, float scalarPart)
	{
		throw null;
	}

	// RVA 0x1121AD0
	public static Quaternion Add(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x1121AE4
	public static void Add(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x1121B28
	public static Quaternion Concatenate(Quaternion value1, Quaternion value2)
	{
		throw null;
	}

	// RVA 0x1121B9C
	public static void Concatenate(ref Quaternion value1, ref Quaternion value2, out Quaternion result)
	{
		throw null;
	}

	// RVA 0xACAC34
	public void Conjugate()
	{
		throw null;
	}

	// RVA 0x1121C48
	public static Quaternion Conjugate(Quaternion value)
	{
		throw null;
	}

	// RVA 0x1121C58
	public static void Conjugate(ref Quaternion value, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x1121C88
	public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
	{
		throw null;
	}

	// RVA 0x1121D3C
	public static void CreateFromAxisAngle(ref Vector3 axis, float angle, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x1121DFC
	public static Quaternion CreateFromRotationMatrix(Matrix matrix)
	{
		throw null;
	}

	// RVA 0x112204C
	public static void CreateFromRotationMatrix(ref Matrix matrix, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x11222F8
	public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
	{
		throw null;
	}

	// RVA 0x112241C
	public static void CreateFromYawPitchRoll(float yaw, float pitch, float roll, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x112254C
	public static Quaternion Divide(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x11225F8
	public static void Divide(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x11226BC
	public static float Dot(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x11226DC
	public static void Dot(ref Quaternion quaternion1, ref Quaternion quaternion2, out float result)
	{
		throw null;
	}

	// RVA 0xACAC54
	public override bool Equals(object obj)
	{
		if (obj is Quaternion q)
		{
			return X == q.X && Y == q.Y && Z == q.Z && W == q.W;
		}
		return false;
	}

	// RVA 0xACAC5C
	public bool Equals(Quaternion other)
	{
		return X == other.X && Y == other.Y && Z == other.Z && W == other.W;
	}

	// RVA 0xACAC98
	public override int GetHashCode()
	{
		throw null;
	}

	// RVA 0x112286C
	public static Quaternion Inverse(Quaternion quaternion)
	{
		throw null;
	}

	// RVA 0x11228A4
	public static void Inverse(ref Quaternion quaternion, out Quaternion result)
	{
		throw null;
	}

	// RVA 0xACACA0
	public float Length()
	{
		throw null;
	}

	// RVA 0xACACA8
	public float LengthSquared()
	{
		throw null;
	}

	// RVA 0x11229E0
	public static Quaternion Lerp(Quaternion quaternion1, Quaternion quaternion2, float amount)
	{
		throw null;
	}

	// RVA 0x1122B60
	public static void Lerp(ref Quaternion quaternion1, ref Quaternion quaternion2, float amount, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x1122D08
	public static Quaternion Slerp(Quaternion quaternion1, Quaternion quaternion2, float amount)
	{
		throw null;
	}

	// RVA 0x1122EE8
	public static void Slerp(ref Quaternion quaternion1, ref Quaternion quaternion2, float amount, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x11230B8
	public static Quaternion Subtract(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x11230CC
	public static void Subtract(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x1123110
	public static Quaternion Multiply(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x1123184
	public static Quaternion Multiply(Quaternion quaternion1, float scaleFactor)
	{
		throw null;
	}

	// RVA 0x1123198
	public static void Multiply(ref Quaternion quaternion1, float scaleFactor, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x11231CC
	public static void Multiply(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x1123258
	public static Quaternion Negate(Quaternion quaternion)
	{
		throw null;
	}

	// RVA 0x112326C
	public static void Negate(ref Quaternion quaternion, out Quaternion result)
	{
		throw null;
	}

	// RVA 0xACACD0
	public void Normalize()
	{
		throw null;
	}

	// RVA 0x1123368
	public static Quaternion Normalize(Quaternion quaternion)
	{
		throw null;
	}

	// RVA 0x1123434
	public static void Normalize(ref Quaternion quaternion, out Quaternion result)
	{
		throw null;
	}

	// RVA 0x1123518
	public static Quaternion operator +(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x112352C
	public static Quaternion operator /(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x11235D8
	public static bool operator ==(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x1123608
	public static bool operator !=(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x1123638
	public static Quaternion operator *(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x11236AC
	public static Quaternion operator *(Quaternion quaternion1, float scaleFactor)
	{
		throw null;
	}

	// RVA 0x11236C0
	public static Quaternion operator -(Quaternion quaternion1, Quaternion quaternion2)
	{
		throw null;
	}

	// RVA 0x11236D4
	public static Quaternion operator -(Quaternion quaternion)
	{
		throw null;
	}

	// RVA 0xACACD8
	public override string ToString()
	{
		// PORT-CHECK: the pseudo-C for ToString is garbled (it runs on into the neighbouring ToMatrix code); debug output only, written as the XNA-style "{X:.. Y:.. Z:.. W:..}"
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

	// RVA 0xACACE4
	internal Matrix ToMatrix()
	{
		throw null;
	}

	// RVA 0xACACEC
	internal void ToMatrix(out Matrix matrix)
	{
		throw null;
	}

	// RVA 0x11238A0
	internal static void ToMatrix(Quaternion quaternion, out Matrix matrix)
	{
		throw null;
	}

	// @@new Quaternion: // RVA 0x112399C (.cctor)
	// RVA 0x112399C (.cctor)
	static Quaternion()
	{
		identity = new Quaternion { X = 0f, Y = 0f, Z = 0f, W = 1f };
	}
	// @@end
}
