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
			return identity;
		}
	}

	internal Vector3 Xyz
	{
		// RVA 0xACACF4
		get
		{
			return new Vector3(X, Y, Z);
		}
		// RVA 0xACAD30
		set
		{
			X = value.X;
			Y = value.Y;
			Z = value.Z;
		}
	}

	// RVA 0xACAC1C
	public Quaternion(float x, float y, float z, float w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	// RVA 0xACAC28
	public Quaternion(Vector3 vectorPart, float scalarPart)
	{
		// PORT-CHECK: the pseudo-C of this ctor is garbled (this/args shifted); read as the XNA ctor (vector part, scalar part)
		X = vectorPart.X;
		Y = vectorPart.Y;
		Z = vectorPart.Z;
		W = scalarPart;
	}

	// RVA 0x1121AD0
	public static Quaternion Add(Quaternion quaternion1, Quaternion quaternion2)
	{
		Quaternion r;
		r.X = quaternion1.X + quaternion2.X;
		r.Y = quaternion1.Y + quaternion2.Y;
		r.Z = quaternion1.Z + quaternion2.Z;
		r.W = quaternion1.W + quaternion2.W;
		return r;
	}

	// RVA 0x1121AE4
	public static void Add(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		result.X = quaternion1.X + quaternion2.X;
		result.Y = quaternion1.Y + quaternion2.Y;
		result.Z = quaternion1.Z + quaternion2.Z;
		result.W = quaternion1.W + quaternion2.W;
	}

	// RVA 0x1121B28
	public static Quaternion Concatenate(Quaternion value1, Quaternion value2)
	{
		float x1 = value1.X, y1 = value1.Y, z1 = value1.Z, w1 = value1.W;
		float x2 = value2.X, y2 = value2.Y, z2 = value2.Z, w2 = value2.W;
		Quaternion r;
		r.X = ((w1 * x2) + (x1 * w2)) + ((z1 * y2) - (y1 * z2));
		r.Y = ((w1 * y2) + (y1 * w2)) + ((x1 * z2) - (z1 * x2));
		r.Z = ((w1 * z2) + (z1 * w2)) + ((y1 * x2) - (x1 * y2));
		r.W = (w1 * w2) - ((z1 * z2) + ((x1 * x2) + (y1 * y2)));
		return r;
	}

	// RVA 0x1121B9C
	public static void Concatenate(ref Quaternion value1, ref Quaternion value2, out Quaternion result)
	{
		float x2 = value2.X;
		float y2 = value2.Y;
		float x1 = value1.X;
		float y1 = value1.Y;
		float z1 = value1.Z;
		float w1 = value1.W;
		float z2 = value2.Z;
		float w2 = value2.W;
		result.X = ((y2 * z1) - (z2 * y1)) + ((w2 * x1) + (x2 * w1));
		result.Y = ((z2 * x1) - (x2 * z1)) + ((w2 * y1) + (y2 * w1));
		result.Z = ((x2 * y1) - (y2 * x1)) + ((w2 * z1) + (z2 * w1));
		result.W = (w2 * w1) - (((x2 * x1) + (y2 * y1)) + (z2 * z1));
	}

	// RVA 0xACAC34
	public void Conjugate()
	{
		X = -X;
		Y = -Y;
		Z = -Z;
	}

	// RVA 0x1121C48
	public static Quaternion Conjugate(Quaternion value)
	{
		Quaternion r;
		r.W = value.W;
		r.X = -value.X;
		r.Y = -value.Y;
		r.Z = -value.Z;
		return r;
	}

	// RVA 0x1121C58
	public static void Conjugate(ref Quaternion value, out Quaternion result)
	{
		result.X = -value.X;
		result.Y = -value.Y;
		result.Z = -value.Z;
		result.W = value.W;
	}

	// RVA 0x1121C88
	public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
	{
		float s = (float)Math.Sin(angle * 0.5f);
		Quaternion r;
		r.W = (float)Math.Cos(angle * 0.5f);
		r.X = axis.X * s;
		r.Y = axis.Y * s;
		r.Z = axis.Z * s;
		return r;
	}

	// RVA 0x1121D3C
	public static void CreateFromAxisAngle(ref Vector3 axis, float angle, out Quaternion result)
	{
		float s = (float)Math.Sin(angle * 0.5f);
		float c = (float)Math.Cos(angle * 0.5f);
		result.X = axis.X * s;
		result.Y = axis.Y * s;
		result.Z = axis.Z * s;
		result.W = c;
	}

	// RVA 0x1121DFC
	public static Quaternion CreateFromRotationMatrix(Matrix matrix)
	{
		// same operations as the ref overload (0x112204C)
		Quaternion r;
		CreateFromRotationMatrix(ref matrix, out r);
		return r;
	}

	// RVA 0x112204C
	public static void CreateFromRotationMatrix(ref Matrix matrix, out Quaternion result)
	{
		float m11 = matrix.M11;
		float m22 = matrix.M22;
		float m33 = matrix.M33;
		float tr = m11 + m22 + m33;
		if (0f < tr)
		{
			tr = tr + 1f;
			float sq = MathF.Sqrt(tr);
			result.W = sq * 0.5f;
			float inv = 0.5f / sq;
			result.X = inv * (matrix.M23 - matrix.M32);
			result.Y = inv * (matrix.M31 - matrix.M13);
			result.Z = inv * (matrix.M12 - matrix.M21);
		}
		else
		{
			float w;
			if (m11 < m22 || m11 < m33)
			{
				if (m22 <= m33)
				{
					float t = ((m33 + 1f) - m11) - m22;
					float sq = MathF.Sqrt(t);
					float inv = 0.5f / sq;
					result.X = inv * (matrix.M31 + matrix.M13);
					result.Y = inv * (matrix.M32 + matrix.M23);
					result.Z = sq * 0.5f;
					w = inv * (matrix.M12 - matrix.M21);
				}
				else
				{
					float t = ((m22 + 1f) - m11) - m33;
					float sq = MathF.Sqrt(t);
					float inv = 0.5f / sq;
					result.X = inv * (matrix.M21 + matrix.M12);
					result.Y = sq * 0.5f;
					result.Z = inv * (matrix.M32 + matrix.M23);
					w = inv * (matrix.M31 - matrix.M13);
				}
			}
			else
			{
				float t = ((m11 + 1f) - m22) - m33;
				float sq = MathF.Sqrt(t);
				result.X = sq * 0.5f;
				float inv = 0.5f / sq;
				result.Y = inv * (matrix.M12 + matrix.M21);
				result.Z = inv * (matrix.M13 + matrix.M31);
				w = inv * (matrix.M23 - matrix.M32);
			}
			result.W = w;
		}
	}

	// RVA 0x11222F8
	public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
	{
		Quaternion r;
		CreateFromYawPitchRoll(yaw, pitch, roll, out r);
		return r;
	}

	// RVA 0x112241C
	public static void CreateFromYawPitchRoll(float yaw, float pitch, float roll, out Quaternion result)
	{
		float sinRoll = (float)Math.Sin(roll * 0.5f);
		float cosRoll = (float)Math.Cos(roll * 0.5f);
		float sinPitch = (float)Math.Sin(pitch * 0.5f);
		float cosPitch = (float)Math.Cos(pitch * 0.5f);
		float sinYaw = (float)Math.Sin(yaw * 0.5f);
		float cosYaw = (float)Math.Cos(yaw * 0.5f);
		float a = cosPitch * sinYaw;
		float b = sinPitch * sinYaw;
		float c = sinPitch * cosYaw;
		float d = cosPitch * cosYaw;
		result.X = a * sinRoll + c * cosRoll;
		result.Y = a * cosRoll - c * sinRoll;
		result.Z = d * sinRoll - b * cosRoll;
		result.W = b * sinRoll + d * cosRoll;
	}

	// RVA 0x112254C
	public static Quaternion Divide(Quaternion quaternion1, Quaternion quaternion2)
	{
		float x1 = quaternion1.X, y1 = quaternion1.Y, z1 = quaternion1.Z, w1 = quaternion1.W;
		float x2 = quaternion2.X, y2 = quaternion2.Y, z2 = quaternion2.Z, w2 = quaternion2.W;
		float inv = 1f / ((w2 * w2) + ((z2 * z2) + ((x2 * x2) + (y2 * y2))));
		float nx = x2 * inv;
		float ny = y2 * inv;
		float nz = z2 * inv;
		float nw = w2 * inv;
		Quaternion r;
		r.X = ((x1 * nw) - (w1 * nx)) + ((z1 * ny) - (y1 * nz));
		r.Y = ((y1 * nw) - (w1 * ny)) + ((x1 * nz) - (z1 * nx));
		r.Z = ((z1 * nw) - (w1 * nz)) + ((y1 * nx) - (x1 * ny));
		r.W = (w1 * nw) - (((x1 * -(x2 * inv)) - (y1 * ny)) - (z1 * nz));
		return r;
	}

	// RVA 0x11225F8
	public static void Divide(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		float x2 = quaternion2.X;
		float y2 = quaternion2.Y;
		float z2 = quaternion2.Z;
		float w2 = quaternion2.W;
		float x1 = quaternion1.X;
		float y1 = quaternion1.Y;
		float z1 = quaternion1.Z;
		float w1 = quaternion1.W;
		// PORT-CHECK: the FP-ORDER block lists no grouping for this sum, so it is read left-associative as in the C text (the by-value overload lists it right-nested)
		float inv = 1f / (x2 * x2 + y2 * y2 + z2 * z2 + w2 * w2);
		float nx = x2 * inv;
		float ny = y2 * inv;
		float nz = z2 * inv;
		float nw = w2 * inv;
		result.X = ((x1 * nw) - (w1 * nx)) + ((z1 * ny) - (y1 * nz));
		result.Y = ((y1 * nw) - (w1 * ny)) + ((x1 * nz) - (z1 * nx));
		result.Z = ((z1 * nw) - (w1 * nz)) + ((y1 * nx) - (x1 * ny));
		result.W = (w1 * nw) - (((x1 * -(x2 * inv)) - (y1 * ny)) - (z1 * nz));
	}

	// RVA 0x11226BC
	public static float Dot(Quaternion quaternion1, Quaternion quaternion2)
	{
		return (quaternion1.W * quaternion2.W) + ((quaternion1.Z * quaternion2.Z) + ((quaternion1.X * quaternion2.X) + (quaternion1.Y * quaternion2.Y)));
	}

	// RVA 0x11226DC
	public static void Dot(ref Quaternion quaternion1, ref Quaternion quaternion2, out float result)
	{
		result = quaternion1.X * quaternion2.X + quaternion1.Y * quaternion2.Y + quaternion1.Z * quaternion2.Z + quaternion1.W * quaternion2.W;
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
		// float.GetHashCode of the original runtime is the raw bit pattern (.NET 10 normalises NaN/-0, so use the bits directly)
		return BitConverter.SingleToInt32Bits(Y) + BitConverter.SingleToInt32Bits(X) + BitConverter.SingleToInt32Bits(Z) + BitConverter.SingleToInt32Bits(W);
	}

	// RVA 0x112286C
	public static Quaternion Inverse(Quaternion quaternion)
	{
		float x = quaternion.X, y = quaternion.Y, z = quaternion.Z, w = quaternion.W;
		float inv = 1f / ((w * w) + ((z * z) + ((x * x) + (y * y))));
		Quaternion r;
		r.X = -(x * inv);
		r.Y = -(y * inv);
		r.Z = -(z * inv);
		r.W = w * inv;
		return r;
	}

	// RVA 0x11228A4
	public static void Inverse(ref Quaternion quaternion, out Quaternion result)
	{
		float x = quaternion.X;
		float y = quaternion.Y;
		float z = quaternion.Z;
		float w = quaternion.W;
		float inv = 1f / (x * x + y * y + z * z + w * w);
		result.X = -(x * inv);
		result.Y = -(quaternion.Y * inv);
		result.Z = -(inv * quaternion.Z);
		result.W = inv * quaternion.W;
	}

	// RVA 0xACACA0
	public float Length()
	{
		return MathF.Sqrt(X * X + Y * Y + Z * Z + W * W);
	}

	// RVA 0xACACA8
	public float LengthSquared()
	{
		return X * X + Y * Y + Z * Z + W * W;
	}

	// RVA 0x11229E0
	public static Quaternion Lerp(Quaternion quaternion1, Quaternion quaternion2, float amount)
	{
		float x1 = quaternion1.X, y1 = quaternion1.Y, z1 = quaternion1.Z, w1 = quaternion1.W;
		float x2 = quaternion2.X, y2 = quaternion2.Y, z2 = quaternion2.Z, w2 = quaternion2.W;
		float ia = 1f - amount;
		float ax = x1 * ia;
		float bx = x2 * amount;
		float rx, ry, rz, rw;
		if (0f <= (w1 * w2) + ((z1 * z2) + ((x1 * x2) + (y1 * y2))))
		{
			rx = bx + ax;
			ry = y2 * amount + y1 * ia;
			rz = z2 * amount + z1 * ia;
			rw = w2 * amount + w1 * ia;
		}
		else
		{
			rx = ax - bx;
			ry = y1 * ia - y2 * amount;
			rz = z1 * ia - z2 * amount;
			rw = w1 * ia - w2 * amount;
		}
		float len2 = rx * rx + ry * ry + rz * rz + rw * rw;
		float inv = 1f / MathF.Sqrt(len2);
		Quaternion r;
		r.X = rx * inv;
		r.Y = ry * inv;
		r.Z = rz * inv;
		r.W = rw * inv;
		return r;
	}

	// RVA 0x1122B60
	public static void Lerp(ref Quaternion quaternion1, ref Quaternion quaternion2, float amount, out Quaternion result)
	{
		float x1 = quaternion1.X;
		float y1 = quaternion1.Y;
		float z1 = quaternion1.Z;
		float w1 = quaternion1.W;
		float x2 = quaternion2.X;
		float y2 = quaternion2.Y;
		float z2 = quaternion2.Z;
		float w2 = quaternion2.W;
		float ia = 1f - amount;
		float rx, ry, rz, rw;
		if (0f <= x1 * x2 + y1 * y2 + z1 * z2 + w1 * w2)
		{
			rx = ia * x1 + amount * x2;
			result.X = rx;
			ry = ia * quaternion1.Y + quaternion2.Y * amount;
			result.Y = ry;
			rz = ia * quaternion1.Z + quaternion2.Z * amount;
			result.Z = rz;
			rw = ia * quaternion1.W + quaternion2.W * amount;
		}
		else
		{
			rx = ia * x1 - amount * x2;
			result.X = rx;
			ry = ia * quaternion1.Y - quaternion2.Y * amount;
			result.Y = ry;
			rz = ia * quaternion1.Z - quaternion2.Z * amount;
			result.Z = rz;
			rw = ia * quaternion1.W - quaternion2.W * amount;
		}
		result.W = rw;
		float len2 = rx * rx + ry * ry + rz * rz + rw * rw;
		float inv = 1f / MathF.Sqrt(len2);
		result.X = result.X * inv;
		result.Y = inv * result.Y;
		result.Z = inv * result.Z;
		result.W = inv * result.W;
	}

	// RVA 0x1122D08
	public static Quaternion Slerp(Quaternion quaternion1, Quaternion quaternion2, float amount)
	{
		float x1 = quaternion1.X, y1 = quaternion1.Y, z1 = quaternion1.Z, w1 = quaternion1.W;
		float x2 = quaternion2.X, y2 = quaternion2.Y, z2 = quaternion2.Z, w2 = quaternion2.W;
		float dot = (w1 * w2) + ((z1 * z2) + ((x1 * x2) + (y1 * y2)));
		float absDot = -dot;
		if (0f <= dot)
		{
			absDot = dot;
		}
		float c1, c2;
		// PORT-CHECK: 0.999999 read as a float constant (XNA source: 0.999999f)
		if (absDot <= 0.999999f)
		{
			float ang = (float)Math.Acos((double)absDot);
			double sinAng = Math.Sin((double)ang);
			double sinA = Math.Sin((double)((1f - amount) * ang));
			float sinB;
			if (0f <= dot)
			{
				sinB = (float)Math.Sin((double)(ang * amount));
			}
			else
			{
				sinB = -(float)Math.Sin((double)(ang * amount));
			}
			c1 = (float)sinA * (float)(1.0 / sinAng);
			c2 = sinB * (float)(1.0 / sinAng);
		}
		else
		{
			c1 = 1f - amount;
			c2 = -amount;
			if (0f <= dot)
			{
				c2 = amount;
			}
		}
		Quaternion r;
		r.X = x1 * c1 + x2 * c2;
		r.Y = y1 * c1 + y2 * c2;
		r.Z = z1 * c1 + z2 * c2;
		r.W = w1 * c1 + w2 * c2;
		return r;
	}

	// RVA 0x1122EE8
	public static void Slerp(ref Quaternion quaternion1, ref Quaternion quaternion2, float amount, out Quaternion result)
	{
		float x1 = quaternion1.X;
		float x2 = quaternion2.X;
		float dot = x1 * x2 + quaternion1.Y * quaternion2.Y + quaternion1.Z * quaternion2.Z + quaternion1.W * quaternion2.W;
		float absDot = -dot;
		if (0f <= dot)
		{
			absDot = dot;
		}
		float c1, c2;
		// PORT-CHECK: 0.999999 read as a float constant (XNA source: 0.999999f)
		if (absDot <= 0.999999f)
		{
			float ang = (float)Math.Acos((double)absDot);
			double sinAng = Math.Sin((double)ang);
			double sinA = Math.Sin((double)((1f - amount) * ang));
			float sinB;
			if (0f <= dot)
			{
				sinB = (float)Math.Sin((double)(ang * amount));
			}
			else
			{
				sinB = -(float)Math.Sin((double)(ang * amount));
			}
			x1 = quaternion1.X;
			x2 = quaternion2.X;
			c1 = (float)sinA * (float)(1.0 / sinAng);
			c2 = sinB * (float)(1.0 / sinAng);
		}
		else
		{
			c1 = 1f - amount;
			c2 = -amount;
			if (0f <= dot)
			{
				c2 = amount;
			}
		}
		result.X = c1 * x1 + c2 * x2;
		result.Y = c1 * quaternion1.Y + c2 * quaternion2.Y;
		result.Z = c1 * quaternion1.Z + c2 * quaternion2.Z;
		result.W = c1 * quaternion1.W + c2 * quaternion2.W;
	}

	// RVA 0x11230B8
	public static Quaternion Subtract(Quaternion quaternion1, Quaternion quaternion2)
	{
		Quaternion r;
		r.X = quaternion1.X - quaternion2.X;
		r.Y = quaternion1.Y - quaternion2.Y;
		r.Z = quaternion1.Z - quaternion2.Z;
		r.W = quaternion1.W - quaternion2.W;
		return r;
	}

	// RVA 0x11230CC
	public static void Subtract(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		result.X = quaternion1.X - quaternion2.X;
		result.Y = quaternion1.Y - quaternion2.Y;
		result.Z = quaternion1.Z - quaternion2.Z;
		result.W = quaternion1.W - quaternion2.W;
	}

	// RVA 0x1123110
	public static Quaternion Multiply(Quaternion quaternion1, Quaternion quaternion2)
	{
		float x1 = quaternion1.X, y1 = quaternion1.Y, z1 = quaternion1.Z, w1 = quaternion1.W;
		float x2 = quaternion2.X, y2 = quaternion2.Y, z2 = quaternion2.Z, w2 = quaternion2.W;
		Quaternion r;
		r.X = ((x1 * w2) + (w1 * x2)) + ((y1 * z2) - (z1 * y2));
		r.Y = ((y1 * w2) + (w1 * y2)) + ((z1 * x2) - (x1 * z2));
		r.Z = ((z1 * w2) + (w1 * z2)) + ((x1 * y2) - (y1 * x2));
		r.W = (w1 * w2) - ((z1 * z2) + ((x1 * x2) + (y1 * y2)));
		return r;
	}

	// RVA 0x1123184
	public static Quaternion Multiply(Quaternion quaternion1, float scaleFactor)
	{
		Quaternion r;
		r.X = quaternion1.X * scaleFactor;
		r.Y = quaternion1.Y * scaleFactor;
		r.Z = quaternion1.Z * scaleFactor;
		r.W = quaternion1.W * scaleFactor;
		return r;
	}

	// RVA 0x1123198
	public static void Multiply(ref Quaternion quaternion1, float scaleFactor, out Quaternion result)
	{
		result.X = quaternion1.X * scaleFactor;
		result.Y = quaternion1.Y * scaleFactor;
		result.Z = quaternion1.Z * scaleFactor;
		result.W = quaternion1.W * scaleFactor;
	}

	// RVA 0x11231CC
	public static void Multiply(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
	{
		float x1 = quaternion1.X;
		float y1 = quaternion1.Y;
		float x2 = quaternion2.X;
		float y2 = quaternion2.Y;
		float z2 = quaternion2.Z;
		float w2 = quaternion2.W;
		float z1 = quaternion1.Z;
		float w1 = quaternion1.W;
		result.X = ((y1 * z2) - (z1 * y2)) + ((w1 * x2) + (x1 * w2));
		result.Y = ((z1 * x2) - (x1 * z2)) + ((w1 * y2) + (y1 * w2));
		result.Z = ((x1 * y2) - (y1 * x2)) + ((w1 * z2) + (z1 * w2));
		result.W = (w1 * w2) - (((x1 * x2) + (y1 * y2)) + (z1 * z2));
	}

	// RVA 0x1123258
	public static Quaternion Negate(Quaternion quaternion)
	{
		Quaternion r;
		r.X = -quaternion.X;
		r.Y = -quaternion.Y;
		r.Z = -quaternion.Z;
		r.W = -quaternion.W;
		return r;
	}

	// RVA 0x112326C
	public static void Negate(ref Quaternion quaternion, out Quaternion result)
	{
		result.X = -quaternion.X;
		result.Y = -quaternion.Y;
		result.Z = -quaternion.Z;
		result.W = -quaternion.W;
	}

	// RVA 0xACACD0
	public void Normalize()
	{
		float len2 = X * X + Y * Y + Z * Z + W * W;
		float inv = 1f / MathF.Sqrt(len2);
		X = X * inv;
		Y = inv * Y;
		Z = inv * Z;
		W = inv * W;
	}

	// RVA 0x1123368
	public static Quaternion Normalize(Quaternion quaternion)
	{
		float x = quaternion.X, y = quaternion.Y, z = quaternion.Z, w = quaternion.W;
		float len2 = (w * w) + ((z * z) + ((x * x) + (y * y)));
		float inv = 1f / MathF.Sqrt(len2);
		Quaternion r;
		r.X = x * inv;
		r.Y = y * inv;
		r.Z = z * inv;
		r.W = w * inv;
		return r;
	}

	// RVA 0x1123434
	public static void Normalize(ref Quaternion quaternion, out Quaternion result)
	{
		float x = quaternion.X;
		float y = quaternion.Y;
		float z = quaternion.Z;
		float w = quaternion.W;
		float len2 = x * x + y * y + z * z + w * w;
		float inv = 1f / MathF.Sqrt(len2);
		result.X = quaternion.X * inv;
		result.Y = inv * quaternion.Y;
		result.Z = inv * quaternion.Z;
		result.W = inv * quaternion.W;
	}

	// RVA 0x1123518
	public static Quaternion operator +(Quaternion quaternion1, Quaternion quaternion2)
	{
		Quaternion r;
		r.X = quaternion1.X + quaternion2.X;
		r.Y = quaternion1.Y + quaternion2.Y;
		r.Z = quaternion1.Z + quaternion2.Z;
		r.W = quaternion1.W + quaternion2.W;
		return r;
	}

	// RVA 0x112352C
	public static Quaternion operator /(Quaternion quaternion1, Quaternion quaternion2)
	{
		float x1 = quaternion1.X, y1 = quaternion1.Y, z1 = quaternion1.Z, w1 = quaternion1.W;
		float x2 = quaternion2.X, y2 = quaternion2.Y, z2 = quaternion2.Z, w2 = quaternion2.W;
		float inv = 1f / ((w2 * w2) + ((z2 * z2) + ((x2 * x2) + (y2 * y2))));
		float nx = x2 * inv;
		float ny = y2 * inv;
		float nz = z2 * inv;
		float nw = w2 * inv;
		Quaternion r;
		r.X = ((x1 * nw) - (w1 * nx)) + ((z1 * ny) - (y1 * nz));
		r.Y = ((y1 * nw) - (w1 * ny)) + ((x1 * nz) - (z1 * nx));
		r.Z = ((z1 * nw) - (w1 * nz)) + ((y1 * nx) - (x1 * ny));
		r.W = (w1 * nw) - (((x1 * -(x2 * inv)) - (y1 * ny)) - (z1 * nz));
		return r;
	}

	// RVA 0x11235D8
	public static bool operator ==(Quaternion quaternion1, Quaternion quaternion2)
	{
		if (quaternion1.X == quaternion2.X && quaternion1.Y == quaternion2.Y)
		{
			return quaternion1.Z == quaternion2.Z && quaternion1.W == quaternion2.W;
		}
		return false;
	}

	// RVA 0x1123608
	public static bool operator !=(Quaternion quaternion1, Quaternion quaternion2)
	{
		if (quaternion1.X == quaternion2.X && quaternion1.Y == quaternion2.Y)
		{
			return quaternion1.W != quaternion2.W || quaternion1.Z != quaternion2.Z;
		}
		return true;
	}

	// RVA 0x1123638
	public static Quaternion operator *(Quaternion quaternion1, Quaternion quaternion2)
	{
		float x1 = quaternion1.X, y1 = quaternion1.Y, z1 = quaternion1.Z, w1 = quaternion1.W;
		float x2 = quaternion2.X, y2 = quaternion2.Y, z2 = quaternion2.Z, w2 = quaternion2.W;
		Quaternion r;
		r.X = ((x1 * w2) + (w1 * x2)) + ((y1 * z2) - (z1 * y2));
		r.Y = ((y1 * w2) + (w1 * y2)) + ((z1 * x2) - (x1 * z2));
		r.Z = ((z1 * w2) + (w1 * z2)) + ((x1 * y2) - (y1 * x2));
		r.W = (w1 * w2) - ((z1 * z2) + ((x1 * x2) + (y1 * y2)));
		return r;
	}

	// RVA 0x11236AC
	public static Quaternion operator *(Quaternion quaternion1, float scaleFactor)
	{
		Quaternion r;
		r.X = quaternion1.X * scaleFactor;
		r.Y = quaternion1.Y * scaleFactor;
		r.Z = quaternion1.Z * scaleFactor;
		r.W = quaternion1.W * scaleFactor;
		return r;
	}

	// RVA 0x11236C0
	public static Quaternion operator -(Quaternion quaternion1, Quaternion quaternion2)
	{
		Quaternion r;
		r.X = quaternion1.X - quaternion2.X;
		r.Y = quaternion1.Y - quaternion2.Y;
		r.Z = quaternion1.Z - quaternion2.Z;
		r.W = quaternion1.W - quaternion2.W;
		return r;
	}

	// RVA 0x11236D4
	public static Quaternion operator -(Quaternion quaternion)
	{
		Quaternion r;
		r.X = -quaternion.X;
		r.Y = -quaternion.Y;
		r.Z = -quaternion.Z;
		r.W = -quaternion.W;
		return r;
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
		// PORT-CHECK: original = Matrix.Identity then a ToMatrix call taking this by pointer (rt_1123808); both ToMatrix bodies compute the same thing, so the static overload is used
		Matrix matrix = Matrix.Identity;
		ToMatrix(this, out matrix);
		return matrix;
	}

	// RVA 0xACACEC
	internal void ToMatrix(out Matrix matrix)
	{
		// PORT-CHECK: the decompile shows M41..M43 = M31..M33 and M44 = 0 (not the XNA identity tail); written literally as the stores appear
		float x = X, y = Y, z = Z, w = W;
		float f10 = x * y - w * z;
		float f2 = x * y + w * z;
		float f4 = x * z + w * y;
		float f1 = x * z - w * y;
		float f9 = y * z - w * x;
		float f5 = y * z + w * x;
		float f3 = x * x + z * z;
		float f8 = x * x + y * y;
		f1 = (f1 + f1);
		f5 = (f5 + f5);
		f8 = (1f - (f8 + f8));
		matrix.M14 = 0f;
		matrix.M24 = 0f;
		matrix.M34 = 0f;
		matrix.M12 = (f10 + f10);
		matrix.M13 = (f4 + f4);
		matrix.M22 = (1f - (f3 + f3));
		matrix.M23 = (f9 + f9);
		matrix.M31 = f1;
		matrix.M32 = f5;
		matrix.M41 = f1;
		matrix.M42 = f5;
		matrix.M11 = (y * y + z * z) * -2f + 1f;
		matrix.M21 = (f2 + f2);
		matrix.M33 = f8;
		matrix.M43 = f8;
		matrix.M44 = 0f;
	}

	// RVA 0x11238A0
	internal static void ToMatrix(Quaternion quaternion, out Matrix matrix)
	{
		// PORT-CHECK: the decompile shows M41..M43 = M31..M33 and M44 = 0 (not the XNA identity tail); written literally as the stores appear
		float w = quaternion.W, z = quaternion.Z, y = quaternion.Y, x = quaternion.X;
		float f10 = x * y - w * z;
		float f5 = x * y + w * z;
		float f8 = x * z + w * y;
		float f3 = x * z - w * y;
		float f9 = y * z - w * x;
		float f1 = y * z + w * x;
		float f7 = x * x + z * z;
		float f6 = x * x + y * y;
		f3 = (f3 + f3);
		f1 = (f1 + f1);
		f6 = (1f - (f6 + f6));
		matrix.M14 = 0f;
		matrix.M24 = 0f;
		matrix.M34 = 0f;
		matrix.M12 = (f10 + f10);
		matrix.M13 = (f8 + f8);
		matrix.M22 = (1f - (f7 + f7));
		matrix.M23 = (f9 + f9);
		matrix.M31 = f3;
		matrix.M32 = f1;
		matrix.M41 = f3;
		matrix.M42 = f1;
		matrix.M11 = (y * y + z * z) * -2f + 1f;
		matrix.M21 = (f5 + f5);
		matrix.M33 = f6;
		matrix.M43 = f6;
		matrix.M44 = 0f;
	}

	// @@new Quaternion: // RVA 0x112399C (.cctor)
	// RVA 0x112399C (.cctor)
	static Quaternion()
	{
		identity = new Quaternion { X = 0f, Y = 0f, Z = 0f, W = 1f };
	}
	// @@end
}
