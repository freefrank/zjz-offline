using System;

namespace BattleManager;

public struct Matrix : IEquatable<Matrix>
{
	public float M11;

	public float M12;

	public float M13;

	public float M14;

	public float M21;

	public float M22;

	public float M23;

	public float M24;

	public float M31;

	public float M32;

	public float M33;

	public float M34;

	public float M41;

	public float M42;

	public float M43;

	public float M44;

	private static Matrix identity;

	public Vector3 Backward
	{
		// RVA 0xACAA34
		get
		{
			return new Vector3 { X = M31, Y = M32, Z = M33 };
		}
		// RVA 0xACAA70
		set
		{
			M31 = value.X;
			M32 = value.Y;
			M33 = value.Z;
		}
	}

	public Vector3 Down
	{
		// RVA 0xACAA7C
		get
		{
			return new Vector3 { X = -M21, Y = -M22, Z = -M23 };
		}
		// RVA 0xACAA84
		set
		{
			M21 = -value.X;
			M22 = -value.Y;
			M23 = -value.Z;
		}
	}

	public Vector3 Forward
	{
		// RVA 0xACAA9C
		get
		{
			return new Vector3 { X = -M31, Y = -M32, Z = -M33 };
		}
		// RVA 0xACAAA4
		set
		{
			M31 = -value.X;
			M32 = -value.Y;
			M33 = -value.Z;
		}
	}

	public static Matrix Identity
	{
		// RVA 0x10FD084
		get
		{
			return identity;
		}
	}

	public Vector3 Left
	{
		// RVA 0xACAABC
		get
		{
			return new Vector3 { X = -M11, Y = -M12, Z = -M13 };
		}
		// RVA 0xACAAC4
		set
		{
			M11 = -value.X;
			M12 = -value.Y;
			M13 = -value.Z;
		}
	}

	public Vector3 Right
	{
		// RVA 0xACAADC
		get
		{
			return new Vector3 { X = M11, Y = M12, Z = M13 };
		}
		// RVA 0xACAB18
		set
		{
			M11 = value.X;
			M12 = value.Y;
			M13 = value.Z;
		}
	}

	public Vector3 Translation
	{
		// RVA 0xACAB24
		get
		{
			return new Vector3 { X = M41, Y = M42, Z = M43 };
		}
		// RVA 0xACAB60
		set
		{
			M41 = value.X;
			M42 = value.Y;
			M43 = value.Z;
		}
	}

	public Vector3 Up
	{
		// RVA 0xACAB6C
		get
		{
			return new Vector3 { X = M21, Y = M22, Z = M23 };
		}
		// RVA 0xACABA8
		set
		{
			M21 = value.X;
			M22 = value.Y;
			M23 = value.Z;
		}
	}

	// RVA 0xACA9F0
	public Matrix(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44)
	{
		// Ghidra shows 'this' shifted by one row; the C# ctor assigns field i from parameter i.
		M11 = m11;
		M12 = m12;
		M13 = m13;
		M14 = m14;
		M21 = m21;
		M22 = m22;
		M23 = m23;
		M24 = m24;
		M31 = m31;
		M32 = m32;
		M33 = m33;
		M34 = m34;
		M41 = m41;
		M42 = m42;
		M43 = m43;
		M44 = m44;
	}

	// RVA 0x10FD10C
	public static float[] ToFloatArray(Matrix mat)
	{
		float[] r = new float[16];
		r[0] = mat.M11;
		r[1] = mat.M12;
		r[2] = mat.M13;
		r[3] = mat.M14;
		r[4] = mat.M21;
		r[5] = mat.M22;
		r[6] = mat.M23;
		r[7] = mat.M24;
		r[8] = mat.M31;
		r[9] = mat.M32;
		r[10] = mat.M33;
		r[11] = mat.M34;
		r[12] = mat.M41;
		r[13] = mat.M42;
		r[14] = mat.M43;
		r[15] = mat.M44;
		return r;
	}

	// RVA 0x10FD4EC
	public static Matrix Add(Matrix matrix1, Matrix matrix2)
	{
		matrix1.M11 = matrix1.M11 + matrix2.M11;
		matrix1.M12 = matrix1.M12 + matrix2.M12;
		matrix1.M13 = matrix1.M13 + matrix2.M13;
		matrix1.M14 = matrix1.M14 + matrix2.M14;
		matrix1.M21 = matrix1.M21 + matrix2.M21;
		matrix1.M22 = matrix1.M22 + matrix2.M22;
		matrix1.M23 = matrix1.M23 + matrix2.M23;
		matrix1.M24 = matrix1.M24 + matrix2.M24;
		matrix1.M31 = matrix1.M31 + matrix2.M31;
		matrix1.M32 = matrix1.M32 + matrix2.M32;
		matrix1.M33 = matrix1.M33 + matrix2.M33;
		matrix1.M34 = matrix1.M34 + matrix2.M34;
		matrix1.M41 = matrix1.M41 + matrix2.M41;
		matrix1.M42 = matrix1.M42 + matrix2.M42;
		matrix1.M43 = matrix1.M43 + matrix2.M43;
		matrix1.M44 = matrix1.M44 + matrix2.M44;
		return matrix1;
	}

	// RVA 0x10FD5EC
	public static void Add(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		result.M11 = matrix1.M11 + matrix2.M11;
		result.M12 = matrix1.M12 + matrix2.M12;
		result.M13 = matrix1.M13 + matrix2.M13;
		result.M14 = matrix1.M14 + matrix2.M14;
		result.M21 = matrix1.M21 + matrix2.M21;
		result.M22 = matrix1.M22 + matrix2.M22;
		result.M23 = matrix1.M23 + matrix2.M23;
		result.M24 = matrix1.M24 + matrix2.M24;
		result.M31 = matrix1.M31 + matrix2.M31;
		result.M32 = matrix1.M32 + matrix2.M32;
		result.M33 = matrix1.M33 + matrix2.M33;
		result.M34 = matrix1.M34 + matrix2.M34;
		result.M41 = matrix1.M41 + matrix2.M41;
		result.M42 = matrix1.M42 + matrix2.M42;
		result.M43 = matrix1.M43 + matrix2.M43;
		result.M44 = matrix1.M44 + matrix2.M44;
	}

	// RVA 0x10FD6F0
	public static Matrix CreateBillboard(Vector3 objectPosition, Vector3 cameraPosition, Vector3 cameraUpVector, Vector3? cameraForwardVector)
	{
		Matrix id = Identity;
		Vector3 v = cameraPosition - objectPosition;
		v.Normalize();
		float nx = -v.X;
		float ny = -v.Y;
		float nz = -v.Z;
		Vector3 cr = Vector3.Cross(v, cameraUpVector);
		Matrix r;
		r.M14 = id.M14;
		r.M21 = cameraUpVector.X;
		r.M22 = cameraUpVector.Y;
		r.M23 = cameraUpVector.Z;
		r.M24 = id.M24;
		r.M31 = nx;
		r.M32 = ny;
		r.M33 = nz;
		r.M34 = id.M34;
		r.M41 = objectPosition.X;
		r.M42 = objectPosition.Y;
		r.M43 = objectPosition.Z;
		r.M11 = -cr.X;
		r.M12 = -cr.Y;
		r.M13 = -cr.Z;
		r.M44 = id.M44;
		return r;
	}

	// RVA 0x10FD884
	public static void CreateBillboard(ref Vector3 objectPosition, ref Vector3 cameraPosition, ref Vector3 cameraUpVector, Vector3? cameraForwardVector, out Matrix result)
	{
		Vector3 vector2 = default;
		Vector3 vector3 = default;
		Vector3 vector;
		vector.X = objectPosition.X - cameraPosition.X;
		vector.Y = objectPosition.Y - cameraPosition.Y;
		vector.Z = objectPosition.Z - cameraPosition.Z;
		float num = vector.LengthSquared();
		if (0.0001f <= num)
		{
			Vector3.Multiply(ref vector, 1f / MathF.Sqrt(num), out vector);
		}
		else if (!cameraForwardVector.HasValue)
		{
			vector = Vector3.Forward;
		}
		else
		{
			vector = -cameraForwardVector.Value;
		}
		Vector3.Cross(ref cameraUpVector, ref vector, out vector2);
		vector2.Normalize();
		Vector3.Cross(ref vector, ref vector2, out vector3);
		result.M11 = vector2.X;
		result.M12 = vector2.Y;
		result.M13 = vector2.Z;
		result.M14 = 0f;
		result.M21 = vector3.X;
		result.M22 = vector3.Y;
		result.M23 = vector3.Z;
		result.M24 = 0f;
		result.M31 = vector.X;
		result.M32 = vector.Y;
		result.M33 = vector.Z;
		result.M34 = 0f;
		result.M41 = objectPosition.X;
		result.M42 = objectPosition.Y;
		result.M43 = objectPosition.Z;
		result.M44 = 1f;
	}

	// RVA 0x10FDB28
	public static Matrix CreateConstrainedBillboard(Vector3 objectPosition, Vector3 cameraPosition, Vector3 rotateAxis, Vector3? cameraForwardVector, Vector3? objectForwardVector)
	{
		// A = rotateAxis copy, C = view vector, E = copy of axis (row 2), D = row 1, B = row 3
		Vector3 A;
		A.X = rotateAxis.X;
		A.Y = rotateAxis.Y;
		A.Z = rotateAxis.Z;
		Vector3 C;
		C.X = objectPosition.X - cameraPosition.X;
		C.Y = objectPosition.Y - cameraPosition.Y;
		C.Z = objectPosition.Z - cameraPosition.Z;
		Vector3 B = default;
		Vector3 D = default;
		Vector3 E = default;
		float n;
		float lenSq = C.LengthSquared();
		if (0.0001f <= lenSq)
		{
			Vector3.Multiply(ref C, 1f / MathF.Sqrt(lenSq), out C);
		}
		else if (!cameraForwardVector.HasValue)
		{
			C = Vector3.Forward;
		}
		else
		{
			C = -cameraForwardVector.Value;
		}
		E.X = A.X;
		E.Y = A.Y;
		E.Z = A.Z;
		Vector3.Dot(ref A, ref C, out n);
		if (MathF.Abs(n) <= 0.9982547f)
		{
			Vector3.Cross(ref A, ref C, out D);
			D.Normalize();
			Vector3.Cross(ref D, ref E, out B);
			B.Normalize();
		}
		else
		{
			bool useForward;
			if (!objectForwardVector.HasValue)
			{
				useForward = true;
			}
			else
			{
				B = objectForwardVector.Value;
				Vector3.Dot(ref A, ref B, out n);
				useForward = 0.9982547f < MathF.Abs(n);
			}
			if (useForward)
			{
				Vector3 f1 = Vector3.Forward;
				Vector3 f2 = Vector3.Forward;
				Vector3 f3 = Vector3.Forward;
				// PORT-CHECK: dot written left-associated (a*b + c*d) + e*f; no FP-ORDER block was emitted
				n = A.X * f1.X + A.Y * f2.Y + A.Z * f3.Z;
				if (MathF.Abs(n) <= 0.9982547f)
				{
					B = Vector3.Forward;
				}
				else
				{
					B = Vector3.Right;
				}
			}
			Vector3.Cross(ref A, ref B, out D);
			D.Normalize();
			Vector3.Cross(ref D, ref A, out B);
			B.Normalize();
		}
		Matrix r;
		r.M11 = D.X;
		r.M12 = D.Y;
		r.M41 = objectPosition.X;
		r.M42 = objectPosition.Y;
		r.M43 = objectPosition.Z;
		r.M13 = D.Z;
		r.M14 = 0f;
		r.M21 = E.X;
		r.M22 = E.Y;
		r.M23 = E.Z;
		r.M24 = 0f;
		r.M31 = B.X;
		r.M32 = B.Y;
		r.M33 = B.Z;
		r.M34 = 0f;
		r.M44 = 1f;
		return r;
	}

	// RVA 0x10FE0A8
	public static void CreateConstrainedBillboard(ref Vector3 objectPosition, ref Vector3 cameraPosition, ref Vector3 rotateAxis, Vector3? cameraForwardVector, Vector3? objectForwardVector, out Matrix result)
	{
		Vector3 vector = default;
		Vector3 rowA = default;
		Vector3 rowB = default;
		Vector3 rowC = default;
		float n;
		vector.X = objectPosition.X - cameraPosition.X;
		vector.Y = objectPosition.Y - cameraPosition.Y;
		vector.Z = objectPosition.Z - cameraPosition.Z;
		float lenSq = vector.LengthSquared();
		if (0.0001f <= lenSq)
		{
			Vector3.Multiply(ref vector, 1f / MathF.Sqrt(lenSq), out vector);
		}
		else if (!cameraForwardVector.HasValue)
		{
			vector = Vector3.Forward;
		}
		else
		{
			vector = -cameraForwardVector.Value;
		}
		// rowB = copy of rotateAxis (row 2 of the result)
		rowB.X = rotateAxis.X;
		rowB.Y = rotateAxis.Y;
		rowB.Z = rotateAxis.Z;
		Vector3.Dot(ref rotateAxis, ref vector, out n);
		if (MathF.Abs(n) <= 0.9982547f)
		{
			Vector3.Cross(ref rotateAxis, ref vector, out rowA);
			rowA.Normalize();
			Vector3.Cross(ref rowA, ref rowB, out rowC);
			rowC.Normalize();
		}
		else
		{
			bool useForward;
			if (!objectForwardVector.HasValue)
			{
				useForward = true;
			}
			else
			{
				rowC = objectForwardVector.Value;
				Vector3.Dot(ref rotateAxis, ref rowC, out n);
				useForward = 0.9982547f < MathF.Abs(n);
			}
			if (useForward)
			{
				Vector3 f1 = Vector3.Forward;
				Vector3 f2 = Vector3.Forward;
				Vector3 f3 = Vector3.Forward;
				// PORT-CHECK: dot written left-associated (a*b + c*d) + e*f; no FP-ORDER block was emitted
				n = rotateAxis.X * f1.X + rotateAxis.Y * f2.Y + rotateAxis.Z * f3.Z;
				if (MathF.Abs(n) <= 0.9982547f)
				{
					rowC = Vector3.Forward;
				}
				else
				{
					rowC = Vector3.Right;
				}
			}
			Vector3.Cross(ref rotateAxis, ref rowC, out rowA);
			rowA.Normalize();
			Vector3.Cross(ref rowA, ref rotateAxis, out rowC);
			rowC.Normalize();
		}
		result.M11 = rowA.X;
		result.M12 = rowA.Y;
		result.M13 = rowA.Z;
		result.M14 = 0f;
		result.M21 = rowB.X;
		result.M22 = rowB.Y;
		result.M23 = rowB.Z;
		result.M24 = 0f;
		result.M31 = rowC.X;
		result.M32 = rowC.Y;
		result.M33 = rowC.Z;
		result.M34 = 0f;
		result.M41 = objectPosition.X;
		result.M42 = objectPosition.Y;
		result.M43 = objectPosition.Z;
		result.M44 = 1f;
	}

	// RVA 0x10FE578
	public static Matrix CreateFromAxisAngle(Vector3 axis, float angle)
	{
		float x = axis.X;
		float y = axis.Y;
		float z = axis.Z;
		float sin = (float)Math.Sin((double)angle);
		float cos = (float)Math.Cos((double)angle);
		float xy = x * y - x * y * cos;
		float xz = x * z - x * z * cos;
		float yz = y * z - y * z * cos;
		Matrix r;
		r.M14 = 0f;
		r.M24 = 0f;
		r.M42 = 0f;
		r.M43 = 0f;
		r.M34 = 0f;
		r.M41 = 0f;
		r.M11 = x * x + (1f - x * x) * cos;
		r.M12 = (z * sin) + xy;
		r.M13 = xz - (y * sin);
		r.M21 = xy - (z * sin);
		r.M22 = y * y + (1f - y * y) * cos;
		r.M23 = (x * sin) + yz;
		r.M31 = (y * sin) + xz;
		r.M32 = yz - (x * sin);
		r.M33 = z * z + (1f - z * z) * cos;
		r.M44 = 1f;
		return r;
	}

	// RVA 0x10FE6C8
	public static void CreateFromAxisAngle(ref Vector3 axis, float angle, out Matrix result)
	{
		float x = axis.X;
		float y = axis.Y;
		float z = axis.Z;
		float sin = (float)Math.Sin((double)angle);
		float cos = (float)Math.Cos((double)angle);
		float xy = x * y - x * y * cos;
		float xz = x * z - x * z * cos;
		float yz = y * z - y * z * cos;
		result.M14 = 0f;
		result.M24 = 0f;
		result.M42 = 0f;
		result.M43 = 0f;
		result.M34 = 0f;
		result.M41 = 0f;
		result.M11 = x * x + (1f - x * x) * cos;
		result.M12 = (z * sin) + xy;
		result.M13 = xz - (y * sin);
		result.M21 = xy - (z * sin);
		result.M22 = y * y + (1f - y * y) * cos;
		result.M23 = (x * sin) + yz;
		result.M31 = (y * sin) + xz;
		result.M32 = yz - (x * sin);
		result.M33 = z * z + (1f - z * z) * cos;
		result.M44 = 1f;
	}

	// RVA 0x10FE820
	public static Matrix CreateFromQuaternion(Quaternion quaternion)
	{
		float w = quaternion.W;
		float z = quaternion.Z;
		float y = quaternion.Y;
		float x = quaternion.X;
		float f10 = x * y + z * w;
		float f6 = x * y - z * w;
		float f7 = z * x - y * w;
		float f5 = z * z + x * x;
		float f8 = z * x + y * w;
		float f9 = y * z + x * w;
		float f1 = y * z - x * w;
		float f3 = y * y + x * x;
		Matrix r;
		r.M14 = 0f;
		r.M24 = 0f;
		r.M42 = 0f;
		r.M43 = 0f;
		r.M34 = 0f;
		r.M41 = 0f;
		r.M12 = (f10 + f10);
		r.M13 = (f7 + f7);
		r.M22 = (1f - (f5 + f5));
		r.M23 = (f9 + f9);
		r.M31 = (f8 + f8);
		r.M32 = (f1 + f1);
		r.M11 = (y * y + z * z) * -2f + 1f;
		r.M21 = (f6 + f6);
		r.M33 = (1f - (f3 + f3));
		r.M44 = 1f;
		return r;
	}

	// RVA 0x10FE8D4
	public static void CreateFromQuaternion(ref Quaternion quaternion, out Matrix result)
	{
		float x = quaternion.X;
		float y = quaternion.Y;
		float z = quaternion.Z;
		float w = quaternion.W;
		float f6 = x * y + z * w;
		float f8 = x * y - z * w;
		float f9 = x * z - y * w;
		float f3 = x * z + y * w;
		float f10 = y * z + x * w;
		float f5 = y * z - x * w;
		float f7 = x * x + z * z;
		float f1 = x * x + y * y;
		result.M12 = (f6 + f6);
		result.M13 = (f9 + f9);
		result.M31 = (f3 + f3);
		result.M32 = (f5 + f5);
		result.M14 = 0f;
		result.M24 = 0f;
		result.M42 = 0f;
		result.M43 = 0f;
		result.M34 = 0f;
		result.M41 = 0f;
		result.M22 = (1f - (f7 + f7));
		result.M23 = (f10 + f10);
		result.M11 = (y * y + z * z) * -2f + 1f;
		result.M21 = (f8 + f8);
		result.M33 = (1f - (f1 + f1));
		result.M44 = 1f;
	}

	// RVA 0x10FE990
	public static Matrix CreateFromYawPitchRoll(float yaw, float pitch, float roll)
	{
		Quaternion q = default;
		Matrix m = default;
		Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll, out q);
		CreateFromQuaternion(ref q, out m);
		return m;
	}

	// RVA 0x10FEA78
	public static void CreateFromYawPitchRoll(float yaw, float pitch, float roll, out Matrix result)
	{
		Quaternion q = default;
		Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll, out q);
		CreateFromQuaternion(ref q, out result);
	}

	// RVA 0x10FEB44
	public static Matrix CreateLookAt(Vector3 cameraPosition, Vector3 cameraTarget, Vector3 cameraUpVector)
	{
		Vector3 v3 = Vector3.Normalize(cameraPosition - cameraTarget);
		Vector3 v1 = Vector3.Normalize(Vector3.Cross(cameraUpVector, v3));
		Vector3 v2 = Vector3.Cross(v3, v1);
		float d1 = Vector3.Dot(v1, cameraPosition);
		float d2 = Vector3.Dot(v2, cameraPosition);
		float d3 = Vector3.Dot(v3, cameraPosition);
		Matrix r;
		r.M13 = v3.X;
		r.M11 = v1.X;
		r.M12 = v2.X;
		r.M14 = 0f;
		r.M23 = v3.Y;
		r.M24 = 0f;
		r.M21 = v1.Y;
		r.M22 = v2.Y;
		r.M34 = 0f;
		r.M44 = 1f;
		r.M31 = v1.Z;
		r.M32 = v2.Z;
		r.M33 = v3.Z;
		r.M41 = -d1;
		r.M42 = -d2;
		r.M43 = -d3;
		return r;
	}

	// RVA 0x10FED74
	public static void CreateLookAt(ref Vector3 cameraPosition, ref Vector3 cameraTarget, ref Vector3 cameraUpVector, out Matrix result)
	{
		Vector3 v3 = Vector3.Normalize(cameraPosition - cameraTarget);
		Vector3 v1 = Vector3.Normalize(Vector3.Cross(cameraUpVector, v3));
		Vector3 v2 = Vector3.Cross(v3, v1);
		result.M11 = v1.X;
		result.M12 = v2.X;
		result.M13 = v3.X;
		result.M14 = 0f;
		result.M21 = v1.Y;
		result.M22 = v2.Y;
		result.M23 = v3.Y;
		result.M24 = 0f;
		result.M31 = v1.Z;
		result.M32 = v2.Z;
		result.M34 = 0f;
		result.M33 = v3.Z;
		result.M41 = -Vector3.Dot(v1, cameraPosition);
		result.M42 = -Vector3.Dot(v2, cameraPosition);
		result.M43 = -Vector3.Dot(v3, cameraPosition);
		result.M44 = 1f;
	}

	// RVA 0x10FEF58
	public static Matrix CreateOrthographic(float width, float height, float zNearPlane, float zFarPlane)
	{
		Matrix r;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M34 = 0f;
		r.M41 = 0f;
		r.M42 = 0f;
		r.M11 = 2f / width;
		r.M22 = 2f / height;
		r.M33 = 1f / (zNearPlane - zFarPlane);
		r.M43 = zNearPlane / (zNearPlane - zFarPlane);
		r.M44 = 1f;
		return r;
	}

	// RVA 0x10FEFA4
	public static void CreateOrthographic(float width, float height, float zNearPlane, float zFarPlane, out Matrix result)
	{
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M34 = 0f;
		result.M41 = 0f;
		result.M42 = 0f;
		result.M11 = 2f / width;
		result.M22 = 2f / height;
		result.M33 = 1f / (zNearPlane - zFarPlane);
		result.M43 = zNearPlane / (zNearPlane - zFarPlane);
		result.M44 = 1f;
	}

	// RVA 0x10FEFF0
	public static Matrix CreateOrthographicOffCenter(float left, float right, float bottom, float top, float zNearPlane, float zFarPlane)
	{
		Matrix r;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M34 = 0f;
		r.M11 = 2f / (right - left);
		r.M22 = 2f / (top - bottom);
		r.M33 = 1f / (zNearPlane - zFarPlane);
		r.M41 = (left + right) / (left - right);
		r.M42 = (bottom + top) / (bottom - top);
		r.M43 = zNearPlane / (zNearPlane - zFarPlane);
		r.M44 = 1f;
		return r;
	}

	// RVA 0x10FF08C
	public static void CreateOrthographicOffCenter(float left, float right, float bottom, float top, float zNearPlane, float zFarPlane, out Matrix result)
	{
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M34 = 0f;
		result.M11 = 2f / (right - left);
		result.M22 = 2f / (top - bottom);
		result.M33 = 1f / (zNearPlane - zFarPlane);
		result.M41 = (left + right) / (left - right);
		result.M42 = (bottom + top) / (bottom - top);
		result.M43 = zNearPlane / (zNearPlane - zFarPlane);
		result.M44 = 1f;
	}

	// RVA 0x10FF128
	public static Matrix CreatePerspective(float width, float height, float nearPlaneDistance, float farPlaneDistance)
	{
		if (nearPlaneDistance <= 0f)
		{
			throw new ArgumentException("nearPlaneDistance <= 0");
		}
		if (farPlaneDistance <= 0f)
		{
			throw new ArgumentException("farPlaneDistance <= 0");
		}
		if (!(nearPlaneDistance < farPlaneDistance))
		{
			throw new ArgumentException("nearPlaneDistance >= farPlaneDistance");
		}
		Matrix r;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M42 = 0f;
		r.M34 = -1f;
		r.M41 = 0f;
		r.M11 = (nearPlaneDistance + nearPlaneDistance) / width;
		r.M22 = (nearPlaneDistance + nearPlaneDistance) / height;
		r.M33 = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
		r.M43 = (nearPlaneDistance * farPlaneDistance) / (nearPlaneDistance - farPlaneDistance);
		r.M44 = 0f;
		return r;
	}

	// RVA 0x10FF264
	public static void CreatePerspective(float width, float height, float nearPlaneDistance, float farPlaneDistance, out Matrix result)
	{
		if (nearPlaneDistance <= 0f)
		{
			throw new ArgumentException("nearPlaneDistance <= 0");
		}
		if (farPlaneDistance <= 0f)
		{
			throw new ArgumentException("farPlaneDistance <= 0");
		}
		if (!(nearPlaneDistance < farPlaneDistance))
		{
			throw new ArgumentException("nearPlaneDistance >= farPlaneDistance");
		}
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M44 = 0f;
		result.M42 = 0f;
		result.M34 = -1f;
		result.M41 = 0f;
		result.M11 = (nearPlaneDistance + nearPlaneDistance) / width;
		result.M22 = (nearPlaneDistance + nearPlaneDistance) / height;
		result.M33 = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
		result.M43 = (nearPlaneDistance * farPlaneDistance) / (nearPlaneDistance - farPlaneDistance);
	}

	// RVA 0x10FF3A0
	public static Matrix CreatePerspectiveFieldOfView(float fieldOfView, float aspectRatio, float nearPlaneDistance, float farPlaneDistance)
	{
		if (fieldOfView <= 0f || 3.141593f <= fieldOfView)
		{
			throw new ArgumentException("fieldOfView <= 0 O >= PI");
		}
		if (nearPlaneDistance <= 0f)
		{
			throw new ArgumentException("nearPlaneDistance <= 0");
		}
		if (farPlaneDistance <= 0f)
		{
			throw new ArgumentException("farPlaneDistance <= 0");
		}
		if (!(nearPlaneDistance < farPlaneDistance))
		{
			throw new ArgumentException("nearPlaneDistance >= farPlaneDistance");
		}
		float tan = (float)Math.Tan((double)(fieldOfView * 0.5f));
		Matrix r;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M42 = 0f;
		r.M34 = -1f;
		r.M41 = 0f;
		r.M22 = 1f / tan;
		r.M33 = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
		r.M43 = (nearPlaneDistance * farPlaneDistance) / (nearPlaneDistance - farPlaneDistance);
		r.M11 = (1f / tan) / aspectRatio;
		r.M44 = 0f;
		return r;
	}

	// RVA 0x10FF544
	public static void CreatePerspectiveFieldOfView(float fieldOfView, float aspectRatio, float nearPlaneDistance, float farPlaneDistance, out Matrix result)
	{
		if (fieldOfView <= 0f || 3.141593f <= fieldOfView)
		{
			throw new ArgumentException("fieldOfView <= 0 or >= PI");
		}
		if (nearPlaneDistance <= 0f)
		{
			throw new ArgumentException("nearPlaneDistance <= 0");
		}
		if (farPlaneDistance <= 0f)
		{
			throw new ArgumentException("farPlaneDistance <= 0");
		}
		if (!(nearPlaneDistance < farPlaneDistance))
		{
			throw new ArgumentException("nearPlaneDistance >= farPlaneDistance");
		}
		float tan = (float)Math.Tan((double)(fieldOfView * 0.5f));
		result.M13 = 0f;
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M44 = 0f;
		result.M42 = 0f;
		result.M34 = -1f;
		result.M41 = 0f;
		result.M22 = 1f / tan;
		result.M33 = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
		result.M11 = (1f / tan) / aspectRatio;
		result.M43 = (nearPlaneDistance * farPlaneDistance) / (nearPlaneDistance - farPlaneDistance);
	}

	// RVA 0x10FF6EC
	public static Matrix CreatePerspectiveOffCenter(float left, float right, float bottom, float top, float nearPlaneDistance, float farPlaneDistance)
	{
		if (nearPlaneDistance <= 0f)
		{
			throw new ArgumentException("nearPlaneDistance <= 0");
		}
		if (farPlaneDistance <= 0f)
		{
			throw new ArgumentException("farPlaneDistance <= 0");
		}
		if (!(nearPlaneDistance < farPlaneDistance))
		{
			throw new ArgumentException("nearPlaneDistance >= farPlaneDistance");
		}
		Matrix r;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M42 = 0f;
		r.M34 = -1f;
		r.M41 = 0f;
		r.M11 = (nearPlaneDistance + nearPlaneDistance) / (right - left);
		r.M22 = (nearPlaneDistance + nearPlaneDistance) / (top - bottom);
		r.M31 = (left + right) / (right - left);
		r.M32 = (bottom + top) / (top - bottom);
		r.M33 = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
		r.M43 = (nearPlaneDistance * farPlaneDistance) / (nearPlaneDistance - farPlaneDistance);
		r.M44 = 0f;
		return r;
	}

	// RVA 0x10FF854
	public static void CreatePerspectiveOffCenter(float left, float right, float bottom, float top, float nearPlaneDistance, float farPlaneDistance, out Matrix result)
	{
		if (nearPlaneDistance <= 0f)
		{
			throw new ArgumentException("nearPlaneDistance <= 0");
		}
		if (farPlaneDistance <= 0f)
		{
			throw new ArgumentException("farPlaneDistance <= 0");
		}
		if (!(nearPlaneDistance < farPlaneDistance))
		{
			throw new ArgumentException("nearPlaneDistance >= farPlaneDistance");
		}
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M44 = 0f;
		result.M34 = -1f;
		result.M41 = 0f;
		result.M11 = (nearPlaneDistance + nearPlaneDistance) / (right - left);
		result.M22 = (nearPlaneDistance + nearPlaneDistance) / (top - bottom);
		result.M31 = (left + right) / (right - left);
		result.M32 = (bottom + top) / (top - bottom);
		result.M33 = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
		result.M43 = (nearPlaneDistance * farPlaneDistance) / (nearPlaneDistance - farPlaneDistance);
		result.M42 = 0f;
	}

	// RVA 0x10FF9C0
	public static Matrix CreateRotationX(float radians)
	{
		Matrix r = Identity;
		float cos = (float)Math.Cos((double)radians);
		float sin = (float)Math.Sin((double)radians);
		r.M22 = cos;
		r.M23 = sin;
		r.M32 = -sin;
		r.M33 = cos;
		return r;
	}

	// RVA 0x10FFAE0
	public static void CreateRotationX(float radians, out Matrix result)
	{
		result = identity;
		double c = Math.Cos((double)radians);
		double s = Math.Sin((double)radians);
		result.M22 = (float)c;
		result.M23 = (float)s;
		result.M32 = -(float)s;
		result.M33 = (float)c;
	}

	// RVA 0x10FFBC4
	public static Matrix CreateRotationY(float radians)
	{
		Matrix r = identity;
		double c = Math.Cos((double)radians);
		double s = Math.Sin((double)radians);
		r.M31 = (float)s;
		r.M11 = (float)c;
		r.M33 = (float)c;
		r.M13 = -(float)s;
		return r;
	}

	// RVA 0x10FFCFC
	public static void CreateRotationY(float radians, out Matrix result)
	{
		result = identity;
		double c = Math.Cos((double)radians);
		double s = Math.Sin((double)radians);
		result.M31 = (float)s;
		result.M11 = (float)c;
		result.M33 = (float)c;
		result.M13 = -(float)s;
	}

	// RVA 0x10FFDE8
	public static Matrix CreateRotationZ(float radians)
	{
		Matrix r = identity;
		double c = Math.Cos((double)radians);
		double s = Math.Sin((double)radians);
		r.M11 = (float)c;
		r.M12 = (float)s;
		r.M21 = -(float)s;
		r.M22 = (float)c;
		return r;
	}

	// RVA 0x10FFEE8
	public static void CreateRotationZ(float radians, out Matrix result)
	{
		result = identity;
		double c = Math.Cos((double)radians);
		double s = Math.Sin((double)radians);
		result.M11 = (float)c;
		result.M12 = (float)s;
		result.M21 = -(float)s;
		result.M22 = (float)c;
	}

	// RVA 0x10FFFCC
	public static Matrix CreateScale(float scale)
	{
		Matrix r;
		r.M11 = scale;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M22 = scale;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M33 = scale;
		r.M34 = 0f;
		r.M41 = 0f;
		r.M42 = 0f;
		r.M43 = 0f;
		r.M44 = 1f;
		return r;
	}

	// RVA 0x10FFFF8
	public static void CreateScale(float scale, out Matrix result)
	{
		result.M11 = scale;
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M22 = scale;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M33 = scale;
		result.M34 = 0f;
		result.M41 = 0f;
		result.M42 = 0f;
		result.M43 = 0f;
		result.M44 = 1f;
	}

	// RVA 0x1100024
	public static Matrix CreateScale(float xScale, float yScale, float zScale)
	{
		Matrix r;
		r.M11 = xScale;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M22 = yScale;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M33 = zScale;
		r.M34 = 0f;
		r.M41 = 0f;
		r.M42 = 0f;
		r.M43 = 0f;
		r.M44 = 1f;
		return r;
	}

	// RVA 0x1100050
	public static void CreateScale(float xScale, float yScale, float zScale, out Matrix result)
	{
		result.M11 = xScale;
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M22 = yScale;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M33 = zScale;
		result.M34 = 0f;
		result.M41 = 0f;
		result.M42 = 0f;
		result.M43 = 0f;
		result.M44 = 1f;
	}

	// RVA 0x110007C
	public static Matrix CreateScale(Vector3 scales)
	{
		Matrix r;
		r.M11 = scales.X;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M22 = scales.Y;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M33 = scales.Z;
		r.M34 = 0f;
		r.M41 = 0f;
		r.M42 = 0f;
		r.M43 = 0f;
		r.M44 = 1f;
		return r;
	}

	// RVA 0x11000A8
	public static void CreateScale(ref Vector3 scales, out Matrix result)
	{
		result.M11 = scales.X;
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M22 = scales.Y;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M33 = scales.Z;
		result.M34 = 0f;
		result.M41 = 0f;
		result.M42 = 0f;
		result.M43 = 0f;
		result.M44 = 1f;
	}

	// RVA 0x11000E0
	public static Matrix CreateTranslation(float xPosition, float yPosition, float zPosition)
	{
		Matrix r;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M41 = xPosition;
		r.M42 = yPosition;
		r.M43 = zPosition;
		r.M11 = 1f;
		r.M22 = 1f;
		r.M33 = 1f;
		r.M34 = 0f;
		r.M44 = 1f;
		return r;
	}

	// RVA 0x110010C
	public static void CreateTranslation(ref Vector3 position, out Matrix result)
	{
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M41 = position.X;
		result.M42 = position.Y;
		result.M43 = position.Z;
		result.M11 = 1f;
		result.M22 = 1f;
		result.M33 = 1f;
		result.M34 = 0f;
		result.M44 = 1f;
	}

	// RVA 0x1100144
	public static Matrix CreateTranslation(Vector3 position)
	{
		Matrix r;
		r.M14 = 0f;
		r.M21 = 0f;
		r.M12 = 0f;
		r.M13 = 0f;
		r.M23 = 0f;
		r.M24 = 0f;
		r.M31 = 0f;
		r.M32 = 0f;
		r.M41 = position.X;
		r.M42 = position.Y;
		r.M43 = position.Z;
		r.M11 = 1f;
		r.M22 = 1f;
		r.M33 = 1f;
		r.M34 = 0f;
		r.M44 = 1f;
		return r;
	}

	// RVA 0x1100170
	public static void CreateTranslation(float xPosition, float yPosition, float zPosition, out Matrix result)
	{
		result.M14 = 0f;
		result.M21 = 0f;
		result.M12 = 0f;
		result.M13 = 0f;
		result.M23 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M32 = 0f;
		result.M41 = xPosition;
		result.M42 = yPosition;
		result.M43 = zPosition;
		result.M11 = 1f;
		result.M22 = 1f;
		result.M33 = 1f;
		result.M34 = 0f;
		result.M44 = 1f;
	}

	// RVA 0x110019C
	public static Matrix CreateWorld(Vector3 position, Vector3 forward, Vector3 up)
	{
		Matrix r;
		CreateWorld(ref position, ref forward, ref up, out r);
		return r;
	}

	// RVA 0x1100254
	public static void CreateWorld(ref Vector3 position, ref Vector3 forward, ref Vector3 up, out Matrix result)
	{
		Vector3 v70 = default(Vector3);
		Vector3 v60 = default(Vector3);
		Vector3 v50 = default(Vector3);
		Vector3.Normalize(ref forward, out v70);
		Vector3.Cross(ref forward, ref up, out v50);
		Vector3.Cross(ref v50, ref forward, out v60);
		v50.Normalize();
		v60.Normalize();
		result.M44 = 0f;
		result.M42 = 0f;
		result.M43 = 0f;
		result.M34 = 0f;
		result.M41 = 0f;
		result.M32 = 0f;
		result.M33 = 0f;
		result.M24 = 0f;
		result.M31 = 0f;
		result.M22 = 0f;
		result.M23 = 0f;
		result.M14 = 0f;
		result.M21 = 0f;
		result.M11 = v50.X;
		result.M12 = v50.Y;
		result.M13 = v50.Z;
		result.M21 = v60.X;
		result.M22 = v60.Y;
		result.M23 = v60.Z;
		result.M31 = -v70.X;
		result.M32 = -v70.Y;
		result.M33 = -v70.Z;
		float py = position.Y;
		float pz = position.Z;
		result.M41 = position.X;
		result.M42 = py;
		result.M43 = pz;
		result.M44 = 1f;
	}

	// RVA 0xACABB4
	public float Determinant()
	{
		// FP-ORDER grouping applied
		float fVar3 = M41;
		float fVar4 = M42;
		float fVar5 = M13;
		float fVar6 = M14;
		float fVar7 = M43;
		float fVar8 = M44;
		float fVar9 = M11;
		float fVar11 = M12;
		float fVar1 = M31;
		float fVar2 = M32;
		float fVar10 = M33;
		float fVar12 = M34;
		float fVar13 = fVar7 * fVar6 - fVar8 * fVar5;
		float fVar14 = fVar4 * fVar6 - fVar8 * fVar11;
		fVar6 = fVar3 * fVar6 - fVar8 * fVar9;
		fVar8 = fVar4 * fVar5 - fVar7 * fVar11;
		fVar5 = fVar3 * fVar5 - fVar7 * fVar9;
		fVar3 = fVar3 * fVar11 - fVar4 * fVar9;
		return ((M23 * ((fVar12 * fVar3) + ((fVar1 * fVar14) - (fVar2 * fVar6)))) + ((M21 * ((fVar12 * fVar8) + ((fVar2 * fVar13) - (fVar10 * fVar14)))) - (M22 * ((fVar12 * fVar5) + ((fVar1 * fVar13) - (fVar10 * fVar6)))))) - (M24 * ((fVar10 * fVar3) + ((fVar1 * fVar8) - (fVar2 * fVar5))));
	}

	// RVA 0x110047C
	public static Matrix Divide(Matrix matrix1, Matrix matrix2)
	{
		matrix1.M11 = matrix1.M11 / matrix2.M11;
		matrix1.M12 = matrix1.M12 / matrix2.M12;
		matrix1.M13 = matrix1.M13 / matrix2.M13;
		matrix1.M14 = matrix1.M14 / matrix2.M14;
		matrix1.M21 = matrix1.M21 / matrix2.M21;
		matrix1.M22 = matrix1.M22 / matrix2.M22;
		matrix1.M23 = matrix1.M23 / matrix2.M23;
		matrix1.M24 = matrix1.M24 / matrix2.M24;
		matrix1.M31 = matrix1.M31 / matrix2.M31;
		matrix1.M32 = matrix1.M32 / matrix2.M32;
		matrix1.M33 = matrix1.M33 / matrix2.M33;
		matrix1.M34 = matrix1.M34 / matrix2.M34;
		matrix1.M41 = matrix1.M41 / matrix2.M41;
		matrix1.M42 = matrix1.M42 / matrix2.M42;
		matrix1.M43 = matrix1.M43 / matrix2.M43;
		matrix1.M44 = matrix1.M44 / matrix2.M44;
		return matrix1;
	}

	// RVA 0x110057C
	public static void Divide(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		result.M11 = matrix1.M11 / matrix2.M11;
		result.M12 = matrix1.M12 / matrix2.M12;
		result.M13 = matrix1.M13 / matrix2.M13;
		result.M14 = matrix1.M14 / matrix2.M14;
		result.M21 = matrix1.M21 / matrix2.M21;
		result.M22 = matrix1.M22 / matrix2.M22;
		result.M23 = matrix1.M23 / matrix2.M23;
		result.M24 = matrix1.M24 / matrix2.M24;
		result.M31 = matrix1.M31 / matrix2.M31;
		result.M32 = matrix1.M32 / matrix2.M32;
		result.M33 = matrix1.M33 / matrix2.M33;
		result.M34 = matrix1.M34 / matrix2.M34;
		result.M41 = matrix1.M41 / matrix2.M41;
		result.M42 = matrix1.M42 / matrix2.M42;
		result.M43 = matrix1.M43 / matrix2.M43;
		result.M44 = matrix1.M44 / matrix2.M44;
	}

	// RVA 0x1100680
	public static Matrix Divide(Matrix matrix1, float divider)
	{
		float fVar7 = 1f / divider;
		matrix1.M11 = fVar7 * matrix1.M11;
		matrix1.M12 = fVar7 * matrix1.M12;
		matrix1.M13 = fVar7 * matrix1.M13;
		matrix1.M14 = fVar7 * matrix1.M14;
		matrix1.M21 = fVar7 * matrix1.M21;
		matrix1.M22 = fVar7 * matrix1.M22;
		matrix1.M23 = fVar7 * matrix1.M23;
		matrix1.M24 = fVar7 * matrix1.M24;
		matrix1.M31 = fVar7 * matrix1.M31;
		matrix1.M32 = fVar7 * matrix1.M32;
		matrix1.M33 = fVar7 * matrix1.M33;
		matrix1.M34 = fVar7 * matrix1.M34;
		matrix1.M41 = fVar7 * matrix1.M41;
		matrix1.M42 = fVar7 * matrix1.M42;
		matrix1.M43 = fVar7 * matrix1.M43;
		matrix1.M44 = fVar7 * matrix1.M44;
		return matrix1;
	}

	// RVA 0x1100730
	public static void Divide(ref Matrix matrix1, float divider, out Matrix result)
	{
		float fVar1 = 1f / divider;
		result.M11 = fVar1 * matrix1.M11;
		result.M12 = fVar1 * matrix1.M12;
		result.M13 = fVar1 * matrix1.M13;
		result.M14 = fVar1 * matrix1.M14;
		result.M21 = fVar1 * matrix1.M21;
		result.M22 = fVar1 * matrix1.M22;
		result.M23 = fVar1 * matrix1.M23;
		result.M24 = fVar1 * matrix1.M24;
		result.M31 = fVar1 * matrix1.M31;
		result.M32 = fVar1 * matrix1.M32;
		result.M33 = fVar1 * matrix1.M33;
		result.M34 = fVar1 * matrix1.M34;
		result.M41 = fVar1 * matrix1.M41;
		result.M42 = fVar1 * matrix1.M42;
		result.M43 = fVar1 * matrix1.M43;
		result.M44 = fVar1 * matrix1.M44;
	}

	// RVA 0xACABBC
	public bool Equals(Matrix other)
	{
		return M11 == other.M11 && M12 == other.M12 && M13 == other.M13 && M14 == other.M14
			&& M21 == other.M21 && M22 == other.M22 && M23 == other.M23 && M24 == other.M24
			&& M31 == other.M31 && M32 == other.M32 && M33 == other.M33 && M34 == other.M34
			&& M41 == other.M41 && M42 == other.M42 && M43 == other.M43 && M44 == other.M44;
	}

	// RVA 0xACAC04
	public override bool Equals(object obj)
	{
		if (obj is Matrix)
		{
			return Equals((Matrix)obj);
		}
		return false;
	}

	// RVA 0xACAC0C
	public override int GetHashCode()
	{
		// PORT-CHECK: rt_155a8d8 taken as Single.GetHashCode (Mono/IL2CPP: raw float bits); int sum wraps, order irrelevant
		unchecked
		{
			return BitConverter.SingleToInt32Bits(M11) + BitConverter.SingleToInt32Bits(M12) + BitConverter.SingleToInt32Bits(M13) + BitConverter.SingleToInt32Bits(M14)
				+ BitConverter.SingleToInt32Bits(M21) + BitConverter.SingleToInt32Bits(M22) + BitConverter.SingleToInt32Bits(M23) + BitConverter.SingleToInt32Bits(M24)
				+ BitConverter.SingleToInt32Bits(M31) + BitConverter.SingleToInt32Bits(M32) + BitConverter.SingleToInt32Bits(M33) + BitConverter.SingleToInt32Bits(M34)
				+ BitConverter.SingleToInt32Bits(M41) + BitConverter.SingleToInt32Bits(M42) + BitConverter.SingleToInt32Bits(M43) + BitConverter.SingleToInt32Bits(M44);
		}
	}

	// RVA 0x1100B44
	public static Matrix Invert(Matrix matrix)
	{
		Invert(ref matrix, out matrix);
		return matrix;
	}

	// RVA 0x1100BDC
	public static void Invert(ref Matrix matrix, out Matrix result)
	{
		// FP-ORDER grouping applied
		float fVar19 = matrix.M13;
		float fVar14 = matrix.M14;
		float fVar17 = matrix.M11;
		float fVar18 = matrix.M12;
		float fVar20 = matrix.M31;
		float fVar22 = matrix.M32;
		float fVar21 = matrix.M33;
		float fVar23 = matrix.M34;
		float fVar25 = matrix.M43;
		float fVar26 = matrix.M44;
		float fVar28 = matrix.M41;
		float fVar27 = matrix.M42;
		float fVar24 = matrix.M21;
		float fVar15 = matrix.M22;
		float fVar16 = matrix.M23;
		float fVar29 = matrix.M24;
		float fVar8 = fVar21 * fVar26 - fVar23 * fVar25;
		float fVar7 = fVar22 * fVar26 - fVar23 * fVar27;
		float fVar12 = fVar22 * fVar25 - fVar21 * fVar27;
		float fVar1 = fVar20 * fVar26 - fVar23 * fVar28;
		float fVar13 = fVar20 * fVar25 - fVar21 * fVar28;
		float fVar11 = fVar20 * fVar27 - fVar22 * fVar28;
		float fVar4 = fVar16 * fVar26 - fVar29 * fVar25;
		float fVar6 = fVar15 * fVar26 - fVar29 * fVar27;
		float fVar2 = fVar15 * fVar25 - fVar16 * fVar27;
		float fVar5 = fVar24 * fVar26 - fVar29 * fVar28;
		float fVar3 = fVar24 * fVar25 - fVar16 * fVar28;
		fVar28 = fVar24 * fVar27 - fVar15 * fVar28;
		fVar25 = fVar24 * fVar22 - fVar15 * fVar20;
		fVar27 = fVar16 * fVar23 - fVar29 * fVar21;
		fVar26 = fVar15 * fVar23 - fVar29 * fVar22;
		fVar22 = fVar15 * fVar21 - fVar16 * fVar22;
		fVar23 = fVar24 * fVar23 - fVar29 * fVar20;
		fVar20 = fVar24 * fVar21 - fVar16 * fVar20;
		fVar21 = (fVar16 * fVar11) + ((fVar24 * fVar12) - (fVar15 * fVar13));
		float fVar10 = (fVar29 * fVar12) + ((fVar15 * fVar8) - (fVar16 * fVar7));
		float fVar9 = (fVar29 * fVar13) + ((fVar24 * fVar8) - (fVar16 * fVar1));
		fVar15 = (fVar29 * fVar11) + ((fVar24 * fVar7) - (fVar15 * fVar1));
		fVar16 = 1f / (((fVar19 * fVar15) + ((fVar17 * fVar10) - (fVar18 * fVar9))) - (fVar14 * fVar21));
		result.M11 = fVar10 * fVar16;
		result.M12 = -(((fVar14 * fVar12) + ((fVar18 * fVar8) - (fVar19 * fVar7))) * fVar16);
		result.M21 = -fVar9 * fVar16;
		result.M22 = ((fVar14 * fVar13) + ((fVar17 * fVar8) - (fVar19 * fVar1))) * fVar16;
		result.M31 = fVar15 * fVar16;
		result.M32 = -(((fVar14 * fVar11) + ((fVar17 * fVar7) - (fVar18 * fVar1))) * fVar16);
		result.M41 = -fVar21 * fVar16;
		result.M42 = ((fVar19 * fVar11) + ((fVar17 * fVar12) - (fVar18 * fVar13))) * fVar16;
		result.M13 = ((fVar14 * fVar2) + ((fVar18 * fVar4) - (fVar19 * fVar6))) * fVar16;
		result.M14 = -(((fVar14 * fVar22) + ((fVar18 * fVar27) - (fVar19 * fVar26))) * fVar16);
		result.M23 = -(((fVar14 * fVar3) + ((fVar17 * fVar4) - (fVar19 * fVar5))) * fVar16);
		result.M24 = ((fVar14 * fVar20) + ((fVar17 * fVar27) - (fVar19 * fVar23))) * fVar16;
		result.M33 = ((fVar14 * fVar28) + ((fVar17 * fVar6) - (fVar18 * fVar5))) * fVar16;
		result.M34 = -(((fVar14 * fVar25) + ((fVar17 * fVar26) - (fVar18 * fVar23))) * fVar16);
		result.M43 = -(((fVar19 * fVar28) + ((fVar17 * fVar2) - (fVar18 * fVar3))) * fVar16);
		result.M44 = ((fVar19 * fVar25) + ((fVar17 * fVar22) - (fVar18 * fVar20))) * fVar16;
	}

	// RVA 0x1100FF8
	public static Matrix Lerp(Matrix matrix1, Matrix matrix2, float amount)
	{
		matrix1.M11 = matrix1.M11 + (matrix2.M11 - matrix1.M11) * amount;
		matrix1.M12 = matrix1.M12 + (matrix2.M12 - matrix1.M12) * amount;
		matrix1.M13 = matrix1.M13 + (matrix2.M13 - matrix1.M13) * amount;
		matrix1.M14 = matrix1.M14 + (matrix2.M14 - matrix1.M14) * amount;
		matrix1.M21 = matrix1.M21 + (matrix2.M21 - matrix1.M21) * amount;
		matrix1.M22 = matrix1.M22 + (matrix2.M22 - matrix1.M22) * amount;
		matrix1.M23 = matrix1.M23 + (matrix2.M23 - matrix1.M23) * amount;
		matrix1.M24 = matrix1.M24 + (matrix2.M24 - matrix1.M24) * amount;
		matrix1.M31 = matrix1.M31 + (matrix2.M31 - matrix1.M31) * amount;
		matrix1.M32 = matrix1.M32 + (matrix2.M32 - matrix1.M32) * amount;
		matrix1.M33 = matrix1.M33 + (matrix2.M33 - matrix1.M33) * amount;
		matrix1.M34 = matrix1.M34 + (matrix2.M34 - matrix1.M34) * amount;
		matrix1.M41 = matrix1.M41 + (matrix2.M41 - matrix1.M41) * amount;
		matrix1.M42 = matrix1.M42 + (matrix2.M42 - matrix1.M42) * amount;
		matrix1.M43 = matrix1.M43 + (matrix2.M43 - matrix1.M43) * amount;
		matrix1.M44 = matrix1.M44 + (matrix2.M44 - matrix1.M44) * amount;
		return matrix1;
	}

	// RVA 0x1101178
	public static void Lerp(ref Matrix matrix1, ref Matrix matrix2, float amount, out Matrix result)
	{
		result.M11 = matrix1.M11 + (matrix2.M11 - matrix1.M11) * amount;
		result.M12 = matrix1.M12 + (matrix2.M12 - matrix1.M12) * amount;
		result.M13 = matrix1.M13 + (matrix2.M13 - matrix1.M13) * amount;
		result.M14 = matrix1.M14 + (matrix2.M14 - matrix1.M14) * amount;
		result.M21 = matrix1.M21 + (matrix2.M21 - matrix1.M21) * amount;
		result.M22 = matrix1.M22 + (matrix2.M22 - matrix1.M22) * amount;
		result.M23 = matrix1.M23 + (matrix2.M23 - matrix1.M23) * amount;
		result.M24 = matrix1.M24 + (matrix2.M24 - matrix1.M24) * amount;
		result.M31 = matrix1.M31 + (matrix2.M31 - matrix1.M31) * amount;
		result.M32 = matrix1.M32 + (matrix2.M32 - matrix1.M32) * amount;
		result.M33 = matrix1.M33 + (matrix2.M33 - matrix1.M33) * amount;
		result.M34 = matrix1.M34 + (matrix2.M34 - matrix1.M34) * amount;
		result.M41 = matrix1.M41 + (matrix2.M41 - matrix1.M41) * amount;
		result.M42 = matrix1.M42 + (matrix2.M42 - matrix1.M42) * amount;
		result.M43 = matrix1.M43 + (matrix2.M43 - matrix1.M43) * amount;
		result.M44 = matrix1.M44 + (matrix2.M44 - matrix1.M44) * amount;
	}

	// RVA 0x11012FC
	public static Matrix Multiply(Matrix matrix1, Matrix matrix2)
	{
		float fVar11 = matrix1.M11;
		float fVar13 = matrix1.M12;
		float fVar8 = matrix2.M11;
		float fVar15 = matrix2.M12;
		float fVar1 = matrix2.M21;
		float fVar5 = matrix2.M22;
		float fVar18 = matrix2.M13;
		float fVar24 = matrix2.M14;
		float fVar20 = matrix2.M23;
		float fVar22 = matrix2.M24;
		float fVar26 = matrix1.M21;
		float fVar27 = matrix1.M22;
		float fVar28 = matrix1.M31;
		float fVar29 = matrix1.M32;
		float fVar30 = matrix1.M41;
		float fVar31 = matrix1.M42;
		float fVar32 = matrix1.M13;
		float fVar25 = matrix1.M14;
		float fVar12 = matrix2.M31;
		float fVar14 = matrix2.M32;
		float fVar9 = matrix2.M33;
		float fVar16 = matrix2.M34;
		float fVar2 = matrix1.M23;
		float fVar23 = matrix1.M24;
		float fVar6 = matrix1.M33;
		float fVar21 = matrix1.M34;
		float fVar3 = matrix1.M43;
		float fVar19 = matrix1.M44;
		float fVar17 = matrix2.M41;
		float fVar4 = matrix2.M42;
		float fVar7 = matrix2.M43;
		float fVar10 = matrix2.M44;
		Matrix r;
		r.M43 = fVar30 * fVar18 + fVar31 * fVar20 + fVar3 * fVar9 + fVar19 * fVar7;
		r.M44 = fVar30 * fVar24 + fVar31 * fVar22 + fVar3 * fVar16 + fVar19 * fVar10;
		r.M11 = fVar11 * fVar8 + fVar13 * fVar1 + fVar32 * fVar12 + fVar25 * fVar17;
		r.M12 = fVar11 * fVar15 + fVar13 * fVar5 + fVar32 * fVar14 + fVar25 * fVar4;
		r.M41 = fVar30 * fVar8 + fVar31 * fVar1 + fVar3 * fVar12 + fVar19 * fVar17;
		r.M42 = fVar30 * fVar15 + fVar31 * fVar5 + fVar3 * fVar14 + fVar19 * fVar4;
		r.M13 = fVar11 * fVar18 + fVar13 * fVar20 + fVar32 * fVar9 + fVar25 * fVar7;
		r.M14 = fVar11 * fVar24 + fVar13 * fVar22 + fVar32 * fVar16 + fVar25 * fVar10;
		r.M21 = fVar26 * fVar8 + fVar27 * fVar1 + fVar2 * fVar12 + fVar23 * fVar17;
		r.M22 = fVar26 * fVar15 + fVar27 * fVar5 + fVar2 * fVar14 + fVar23 * fVar4;
		r.M23 = fVar26 * fVar18 + fVar27 * fVar20 + fVar2 * fVar9 + fVar23 * fVar7;
		r.M24 = fVar26 * fVar24 + fVar27 * fVar22 + fVar2 * fVar16 + fVar23 * fVar10;
		r.M31 = fVar28 * fVar8 + fVar29 * fVar1 + fVar6 * fVar12 + fVar21 * fVar17;
		r.M32 = fVar28 * fVar15 + fVar29 * fVar5 + fVar6 * fVar14 + fVar21 * fVar4;
		r.M33 = fVar28 * fVar18 + fVar29 * fVar20 + fVar6 * fVar9 + fVar21 * fVar7;
		r.M34 = fVar28 * fVar24 + fVar29 * fVar22 + fVar6 * fVar16 + fVar21 * fVar10;
		return r;
	}

	// RVA 0x1101688
	public static void Multiply(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		float fVar11 = matrix1.M11;
		float fVar13 = matrix1.M12;
		float fVar8 = matrix2.M11;
		float fVar15 = matrix2.M12;
		float fVar1 = matrix2.M21;
		float fVar5 = matrix2.M22;
		float fVar18 = matrix2.M13;
		float fVar24 = matrix2.M14;
		float fVar20 = matrix2.M23;
		float fVar22 = matrix2.M24;
		float fVar26 = matrix1.M21;
		float fVar27 = matrix1.M22;
		float fVar28 = matrix1.M31;
		float fVar29 = matrix1.M32;
		float fVar30 = matrix1.M41;
		float fVar31 = matrix1.M42;
		float fVar32 = matrix1.M13;
		float fVar25 = matrix1.M14;
		float fVar12 = matrix2.M31;
		float fVar14 = matrix2.M32;
		float fVar9 = matrix2.M33;
		float fVar16 = matrix2.M34;
		float fVar2 = matrix1.M23;
		float fVar23 = matrix1.M24;
		float fVar6 = matrix1.M33;
		float fVar21 = matrix1.M34;
		float fVar3 = matrix1.M43;
		float fVar19 = matrix1.M44;
		float fVar17 = matrix2.M41;
		float fVar4 = matrix2.M42;
		float fVar7 = matrix2.M43;
		float fVar10 = matrix2.M44;
		result.M11 = fVar11 * fVar8 + fVar13 * fVar1 + fVar32 * fVar12 + fVar25 * fVar17;
		result.M12 = fVar11 * fVar15 + fVar13 * fVar5 + fVar32 * fVar14 + fVar25 * fVar4;
		result.M13 = fVar11 * fVar18 + fVar13 * fVar20 + fVar32 * fVar9 + fVar25 * fVar7;
		result.M14 = fVar11 * fVar24 + fVar13 * fVar22 + fVar32 * fVar16 + fVar25 * fVar10;
		result.M21 = fVar8 * fVar26 + fVar1 * fVar27 + fVar12 * fVar2 + fVar17 * fVar23;
		result.M22 = fVar15 * fVar26 + fVar5 * fVar27 + fVar14 * fVar2 + fVar4 * fVar23;
		result.M23 = fVar18 * fVar26 + fVar20 * fVar27 + fVar9 * fVar2 + fVar7 * fVar23;
		result.M24 = fVar24 * fVar26 + fVar22 * fVar27 + fVar16 * fVar2 + fVar10 * fVar23;
		result.M31 = fVar8 * fVar28 + fVar1 * fVar29 + fVar12 * fVar6 + fVar17 * fVar21;
		result.M32 = fVar15 * fVar28 + fVar5 * fVar29 + fVar14 * fVar6 + fVar4 * fVar21;
		result.M33 = fVar18 * fVar28 + fVar20 * fVar29 + fVar9 * fVar6 + fVar7 * fVar21;
		result.M34 = fVar24 * fVar28 + fVar22 * fVar29 + fVar16 * fVar6 + fVar10 * fVar21;
		result.M41 = fVar8 * fVar30 + fVar1 * fVar31 + fVar12 * fVar3 + fVar17 * fVar19;
		result.M42 = fVar15 * fVar30 + fVar5 * fVar31 + fVar14 * fVar3 + fVar4 * fVar19;
		result.M43 = fVar18 * fVar30 + fVar20 * fVar31 + fVar9 * fVar3 + fVar7 * fVar19;
		result.M44 = fVar24 * fVar30 + fVar22 * fVar31 + fVar16 * fVar3 + fVar10 * fVar19;
	}

	// RVA 0x11019F4
	public static Matrix Multiply(Matrix matrix1, float factor)
	{
		matrix1.M11 = matrix1.M11 * factor;
		matrix1.M12 = matrix1.M12 * factor;
		matrix1.M13 = matrix1.M13 * factor;
		matrix1.M14 = matrix1.M14 * factor;
		matrix1.M21 = matrix1.M21 * factor;
		matrix1.M22 = matrix1.M22 * factor;
		matrix1.M23 = matrix1.M23 * factor;
		matrix1.M24 = matrix1.M24 * factor;
		matrix1.M31 = matrix1.M31 * factor;
		matrix1.M32 = matrix1.M32 * factor;
		matrix1.M33 = matrix1.M33 * factor;
		matrix1.M34 = matrix1.M34 * factor;
		matrix1.M41 = matrix1.M41 * factor;
		matrix1.M42 = matrix1.M42 * factor;
		matrix1.M43 = matrix1.M43 * factor;
		matrix1.M44 = matrix1.M44 * factor;
		return matrix1;
	}

	// RVA 0x1101A38
	public static void Multiply(ref Matrix matrix1, float factor, out Matrix result)
	{
		result.M11 = matrix1.M11 * factor;
		result.M12 = matrix1.M12 * factor;
		result.M13 = matrix1.M13 * factor;
		result.M14 = matrix1.M14 * factor;
		result.M21 = matrix1.M21 * factor;
		result.M22 = matrix1.M22 * factor;
		result.M23 = matrix1.M23 * factor;
		result.M24 = matrix1.M24 * factor;
		result.M31 = matrix1.M31 * factor;
		result.M32 = matrix1.M32 * factor;
		result.M33 = matrix1.M33 * factor;
		result.M34 = matrix1.M34 * factor;
		result.M41 = matrix1.M41 * factor;
		result.M42 = matrix1.M42 * factor;
		result.M43 = matrix1.M43 * factor;
		result.M44 = matrix1.M44 * factor;
	}

	// RVA 0x1101AFC
	public static Matrix Negate(Matrix matrix)
	{
		matrix.M11 = -matrix.M11;
		matrix.M12 = -matrix.M12;
		matrix.M13 = -matrix.M13;
		matrix.M14 = -matrix.M14;
		matrix.M21 = -matrix.M21;
		matrix.M22 = -matrix.M22;
		matrix.M23 = -matrix.M23;
		matrix.M24 = -matrix.M24;
		matrix.M31 = -matrix.M31;
		matrix.M32 = -matrix.M32;
		matrix.M33 = -matrix.M33;
		matrix.M34 = -matrix.M34;
		matrix.M41 = -matrix.M41;
		matrix.M42 = -matrix.M42;
		matrix.M43 = -matrix.M43;
		matrix.M44 = -matrix.M44;
		return matrix;
	}

	// RVA 0x1101B44
	public static void Negate(ref Matrix matrix, out Matrix result)
	{
		result.M11 = -matrix.M11;
		result.M12 = -matrix.M12;
		result.M13 = -matrix.M13;
		result.M14 = -matrix.M14;
		result.M21 = -matrix.M21;
		result.M22 = -matrix.M22;
		result.M23 = -matrix.M23;
		result.M24 = -matrix.M24;
		result.M31 = -matrix.M31;
		result.M32 = -matrix.M32;
		result.M33 = -matrix.M33;
		result.M34 = -matrix.M34;
		result.M41 = -matrix.M41;
		result.M42 = -matrix.M42;
		result.M43 = -matrix.M43;
		result.M44 = -matrix.M44;
	}

	// RVA 0x1101C08
	public static Matrix operator +(Matrix matrix1, Matrix matrix2)
	{
		Add(ref matrix1, ref matrix2, out matrix1);
		return matrix1;
	}

	// RVA 0x1101CA8
	public static Matrix operator /(Matrix matrix1, Matrix matrix2)
	{
		matrix1.M11 = matrix1.M11 / matrix2.M11;
		matrix1.M12 = matrix1.M12 / matrix2.M12;
		matrix1.M13 = matrix1.M13 / matrix2.M13;
		matrix1.M14 = matrix1.M14 / matrix2.M14;
		matrix1.M21 = matrix1.M21 / matrix2.M21;
		matrix1.M22 = matrix1.M22 / matrix2.M22;
		matrix1.M23 = matrix1.M23 / matrix2.M23;
		matrix1.M24 = matrix1.M24 / matrix2.M24;
		matrix1.M31 = matrix1.M31 / matrix2.M31;
		matrix1.M32 = matrix1.M32 / matrix2.M32;
		matrix1.M33 = matrix1.M33 / matrix2.M33;
		matrix1.M34 = matrix1.M34 / matrix2.M34;
		matrix1.M41 = matrix1.M41 / matrix2.M41;
		matrix1.M42 = matrix1.M42 / matrix2.M42;
		matrix1.M43 = matrix1.M43 / matrix2.M43;
		matrix1.M44 = matrix1.M44 / matrix2.M44;
		return matrix1;
	}

	// RVA 0x1101DA8
	public static Matrix operator /(Matrix matrix, float divider)
	{
		float fVar7 = 1f / divider;
		matrix.M11 = fVar7 * matrix.M11;
		matrix.M12 = fVar7 * matrix.M12;
		matrix.M13 = fVar7 * matrix.M13;
		matrix.M14 = fVar7 * matrix.M14;
		matrix.M21 = fVar7 * matrix.M21;
		matrix.M22 = fVar7 * matrix.M22;
		matrix.M23 = fVar7 * matrix.M23;
		matrix.M24 = fVar7 * matrix.M24;
		matrix.M31 = fVar7 * matrix.M31;
		matrix.M32 = fVar7 * matrix.M32;
		matrix.M33 = fVar7 * matrix.M33;
		matrix.M34 = fVar7 * matrix.M34;
		matrix.M41 = fVar7 * matrix.M41;
		matrix.M42 = fVar7 * matrix.M42;
		matrix.M43 = fVar7 * matrix.M43;
		matrix.M44 = fVar7 * matrix.M44;
		return matrix;
	}

	// RVA 0x1101E58
	public static bool operator ==(Matrix matrix1, Matrix matrix2)
	{
		return matrix1.M11 == matrix2.M11 && matrix1.M12 == matrix2.M12 && matrix1.M13 == matrix2.M13 && matrix1.M14 == matrix2.M14 && matrix1.M21 == matrix2.M21 && matrix1.M22 == matrix2.M22 && matrix1.M23 == matrix2.M23 && matrix1.M24 == matrix2.M24 && matrix1.M31 == matrix2.M31 && matrix1.M32 == matrix2.M32 && matrix1.M33 == matrix2.M33 && matrix1.M34 == matrix2.M34 && matrix1.M41 == matrix2.M41 && matrix1.M42 == matrix2.M42 && matrix1.M43 == matrix2.M43 && matrix1.M44 == matrix2.M44;
	}

	// RVA 0x1101F64
	public static bool operator !=(Matrix matrix1, Matrix matrix2)
	{
		return !(matrix1.M11 == matrix2.M11 && matrix1.M12 == matrix2.M12 && matrix1.M13 == matrix2.M13 && matrix1.M14 == matrix2.M14 && matrix1.M21 == matrix2.M21 && matrix1.M22 == matrix2.M22 && matrix1.M23 == matrix2.M23 && matrix1.M24 == matrix2.M24 && matrix1.M31 == matrix2.M31 && matrix1.M32 == matrix2.M32 && matrix1.M33 == matrix2.M33 && matrix1.M34 == matrix2.M34 && matrix1.M41 == matrix2.M41 && matrix1.M42 == matrix2.M42 && matrix1.M43 == matrix2.M43 && matrix1.M44 == matrix2.M44);
	}

	// RVA 0x1102070
	public static Matrix operator *(Matrix matrix1, Matrix matrix2)
	{
		float fVar11 = matrix1.M11;
		float fVar13 = matrix1.M12;
		float fVar8 = matrix2.M11;
		float fVar15 = matrix2.M12;
		float fVar1 = matrix2.M21;
		float fVar5 = matrix2.M22;
		float fVar18 = matrix2.M13;
		float fVar24 = matrix2.M14;
		float fVar20 = matrix2.M23;
		float fVar22 = matrix2.M24;
		float fVar26 = matrix1.M21;
		float fVar27 = matrix1.M22;
		float fVar28 = matrix1.M31;
		float fVar29 = matrix1.M32;
		float fVar30 = matrix1.M41;
		float fVar31 = matrix1.M42;
		float fVar32 = matrix1.M13;
		float fVar25 = matrix1.M14;
		float fVar12 = matrix2.M31;
		float fVar14 = matrix2.M32;
		float fVar9 = matrix2.M33;
		float fVar16 = matrix2.M34;
		float fVar2 = matrix1.M23;
		float fVar23 = matrix1.M24;
		float fVar6 = matrix1.M33;
		float fVar21 = matrix1.M34;
		float fVar3 = matrix1.M43;
		float fVar19 = matrix1.M44;
		float fVar17 = matrix2.M41;
		float fVar4 = matrix2.M42;
		float fVar7 = matrix2.M43;
		float fVar10 = matrix2.M44;
		Matrix r;
		r.M43 = fVar30 * fVar18 + fVar31 * fVar20 + fVar3 * fVar9 + fVar19 * fVar7;
		r.M44 = fVar30 * fVar24 + fVar31 * fVar22 + fVar3 * fVar16 + fVar19 * fVar10;
		r.M11 = fVar11 * fVar8 + fVar13 * fVar1 + fVar32 * fVar12 + fVar25 * fVar17;
		r.M12 = fVar11 * fVar15 + fVar13 * fVar5 + fVar32 * fVar14 + fVar25 * fVar4;
		r.M41 = fVar30 * fVar8 + fVar31 * fVar1 + fVar3 * fVar12 + fVar19 * fVar17;
		r.M42 = fVar30 * fVar15 + fVar31 * fVar5 + fVar3 * fVar14 + fVar19 * fVar4;
		r.M13 = fVar11 * fVar18 + fVar13 * fVar20 + fVar32 * fVar9 + fVar25 * fVar7;
		r.M14 = fVar11 * fVar24 + fVar13 * fVar22 + fVar32 * fVar16 + fVar25 * fVar10;
		r.M21 = fVar26 * fVar8 + fVar27 * fVar1 + fVar2 * fVar12 + fVar23 * fVar17;
		r.M22 = fVar26 * fVar15 + fVar27 * fVar5 + fVar2 * fVar14 + fVar23 * fVar4;
		r.M23 = fVar26 * fVar18 + fVar27 * fVar20 + fVar2 * fVar9 + fVar23 * fVar7;
		r.M24 = fVar26 * fVar24 + fVar27 * fVar22 + fVar2 * fVar16 + fVar23 * fVar10;
		r.M31 = fVar28 * fVar8 + fVar29 * fVar1 + fVar6 * fVar12 + fVar21 * fVar17;
		r.M32 = fVar28 * fVar15 + fVar29 * fVar5 + fVar6 * fVar14 + fVar21 * fVar4;
		r.M33 = fVar28 * fVar18 + fVar29 * fVar20 + fVar6 * fVar9 + fVar21 * fVar7;
		r.M34 = fVar28 * fVar24 + fVar29 * fVar22 + fVar6 * fVar16 + fVar21 * fVar10;
		return r;
	}

	// RVA 0x11023FC
	public static Matrix operator *(Matrix matrix, float scaleFactor)
	{
		matrix.M11 = matrix.M11 * scaleFactor;
		matrix.M12 = matrix.M12 * scaleFactor;
		matrix.M13 = matrix.M13 * scaleFactor;
		matrix.M14 = matrix.M14 * scaleFactor;
		matrix.M21 = matrix.M21 * scaleFactor;
		matrix.M22 = matrix.M22 * scaleFactor;
		matrix.M23 = matrix.M23 * scaleFactor;
		matrix.M24 = matrix.M24 * scaleFactor;
		matrix.M31 = matrix.M31 * scaleFactor;
		matrix.M32 = matrix.M32 * scaleFactor;
		matrix.M33 = matrix.M33 * scaleFactor;
		matrix.M34 = matrix.M34 * scaleFactor;
		matrix.M41 = matrix.M41 * scaleFactor;
		matrix.M42 = matrix.M42 * scaleFactor;
		matrix.M43 = matrix.M43 * scaleFactor;
		matrix.M44 = matrix.M44 * scaleFactor;
		return matrix;
	}

	// RVA 0x11024A4
	public static Matrix operator -(Matrix matrix1, Matrix matrix2)
	{
		matrix1.M11 = matrix1.M11 - matrix2.M11;
		matrix1.M12 = matrix1.M12 - matrix2.M12;
		matrix1.M13 = matrix1.M13 - matrix2.M13;
		matrix1.M14 = matrix1.M14 - matrix2.M14;
		matrix1.M21 = matrix1.M21 - matrix2.M21;
		matrix1.M22 = matrix1.M22 - matrix2.M22;
		matrix1.M23 = matrix1.M23 - matrix2.M23;
		matrix1.M24 = matrix1.M24 - matrix2.M24;
		matrix1.M31 = matrix1.M31 - matrix2.M31;
		matrix1.M32 = matrix1.M32 - matrix2.M32;
		matrix1.M33 = matrix1.M33 - matrix2.M33;
		matrix1.M34 = matrix1.M34 - matrix2.M34;
		matrix1.M41 = matrix1.M41 - matrix2.M41;
		matrix1.M42 = matrix1.M42 - matrix2.M42;
		matrix1.M43 = matrix1.M43 - matrix2.M43;
		matrix1.M44 = matrix1.M44 - matrix2.M44;
		return matrix1;
	}

	// RVA 0x11025A4
	public static Matrix operator -(Matrix matrix)
	{
		matrix.M11 = -matrix.M11;
		matrix.M12 = -matrix.M12;
		matrix.M13 = -matrix.M13;
		matrix.M14 = -matrix.M14;
		matrix.M21 = -matrix.M21;
		matrix.M22 = -matrix.M22;
		matrix.M23 = -matrix.M23;
		matrix.M24 = -matrix.M24;
		matrix.M31 = -matrix.M31;
		matrix.M32 = -matrix.M32;
		matrix.M33 = -matrix.M33;
		matrix.M34 = -matrix.M34;
		matrix.M41 = -matrix.M41;
		matrix.M42 = -matrix.M42;
		matrix.M43 = -matrix.M43;
		matrix.M44 = -matrix.M44;
		return matrix;
	}

	// RVA 0x11025EC
	public static Matrix Subtract(Matrix matrix1, Matrix matrix2)
	{
		matrix1.M11 = matrix1.M11 - matrix2.M11;
		matrix1.M12 = matrix1.M12 - matrix2.M12;
		matrix1.M13 = matrix1.M13 - matrix2.M13;
		matrix1.M14 = matrix1.M14 - matrix2.M14;
		matrix1.M21 = matrix1.M21 - matrix2.M21;
		matrix1.M22 = matrix1.M22 - matrix2.M22;
		matrix1.M23 = matrix1.M23 - matrix2.M23;
		matrix1.M24 = matrix1.M24 - matrix2.M24;
		matrix1.M31 = matrix1.M31 - matrix2.M31;
		matrix1.M32 = matrix1.M32 - matrix2.M32;
		matrix1.M33 = matrix1.M33 - matrix2.M33;
		matrix1.M34 = matrix1.M34 - matrix2.M34;
		matrix1.M41 = matrix1.M41 - matrix2.M41;
		matrix1.M42 = matrix1.M42 - matrix2.M42;
		matrix1.M43 = matrix1.M43 - matrix2.M43;
		matrix1.M44 = matrix1.M44 - matrix2.M44;
		return matrix1;
	}

	// RVA 0x11026EC
	public static void Subtract(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		result.M11 = matrix1.M11 - matrix2.M11;
		result.M12 = matrix1.M12 - matrix2.M12;
		result.M13 = matrix1.M13 - matrix2.M13;
		result.M14 = matrix1.M14 - matrix2.M14;
		result.M21 = matrix1.M21 - matrix2.M21;
		result.M22 = matrix1.M22 - matrix2.M22;
		result.M23 = matrix1.M23 - matrix2.M23;
		result.M24 = matrix1.M24 - matrix2.M24;
		result.M31 = matrix1.M31 - matrix2.M31;
		result.M32 = matrix1.M32 - matrix2.M32;
		result.M33 = matrix1.M33 - matrix2.M33;
		result.M34 = matrix1.M34 - matrix2.M34;
		result.M41 = matrix1.M41 - matrix2.M41;
		result.M42 = matrix1.M42 - matrix2.M42;
		result.M43 = matrix1.M43 - matrix2.M43;
		result.M44 = matrix1.M44 - matrix2.M44;
	}

	// RVA 0xACAC14
	public override string ToString()
	{
		// PORT-CHECK: String.Format of boxed floats written with Compat.F2S (float.ToString of the original runtime)
		return "{" + string.Format("M11:{0} M12:{1} M13:{2} M14:{3}", Compat.F2S(M11), Compat.F2S(M12), Compat.F2S(M13), Compat.F2S(M14))
			+ "} {" + string.Format("M21:{0} M22:{1} M23:{2} M24:{3}", Compat.F2S(M21), Compat.F2S(M22), Compat.F2S(M23), Compat.F2S(M24))
			+ "} {" + string.Format("M31:{0} M32:{1} M33:{2} M34:{3}", Compat.F2S(M31), Compat.F2S(M32), Compat.F2S(M33), Compat.F2S(M34))
			+ "} {" + string.Format("M41:{0} M42:{1} M43:{2} M44:{3}", Compat.F2S(M41), Compat.F2S(M42), Compat.F2S(M43), Compat.F2S(M44))
			+ "}";
	}

	// RVA 0x110322C
	public static Matrix Transpose(Matrix matrix)
	{
		Matrix r;
		r.M11 = matrix.M11;
		r.M12 = matrix.M21;
		r.M13 = matrix.M31;
		r.M14 = matrix.M41;
		r.M21 = matrix.M12;
		r.M22 = matrix.M22;
		r.M23 = matrix.M32;
		r.M24 = matrix.M42;
		r.M31 = matrix.M13;
		r.M32 = matrix.M23;
		r.M33 = matrix.M33;
		r.M34 = matrix.M43;
		r.M41 = matrix.M14;
		r.M42 = matrix.M24;
		r.M43 = matrix.M34;
		r.M44 = matrix.M44;
		return r;
	}

	// RVA 0x11032D8
	public static void Transpose(ref Matrix matrix, out Matrix result)
	{
		result.M11 = matrix.M11;
		result.M12 = matrix.M21;
		result.M13 = matrix.M31;
		result.M14 = matrix.M41;
		result.M21 = matrix.M12;
		result.M22 = matrix.M22;
		result.M23 = matrix.M32;
		result.M24 = matrix.M42;
		result.M31 = matrix.M13;
		result.M32 = matrix.M23;
		result.M33 = matrix.M33;
		result.M34 = matrix.M43;
		result.M41 = matrix.M14;
		result.M42 = matrix.M24;
		result.M43 = matrix.M34;
		result.M44 = matrix.M44;
	}

	// RVA 0x110335C
	private static void findDeterminants(ref Matrix matrix, out float major, out float minor1, out float minor2, out float minor3, out float minor4, out float minor5, out float minor6, out float minor7, out float minor8, out float minor9, out float minor10, out float minor11, out float minor12)
	{
		// FP-ORDER: major = ((m7 * m1) + (((m9 * m2) + ((m8 * m13) + ((m3 * m21) - (m4 * m5)))) - (m6 * m10)))
		float a21 = matrix.M21;
		float a22 = matrix.M22;
		float a11 = matrix.M11;
		float a12 = matrix.M12;
		float a23 = matrix.M23;
		float a24 = matrix.M24;
		float a13 = matrix.M13;
		float a14 = matrix.M14;
		float a41 = matrix.M41;
		float a42 = matrix.M42;
		float a31 = matrix.M31;
		float a32 = matrix.M32;
		float a43 = matrix.M43;
		float a44 = matrix.M44;
		float a33 = matrix.M33;
		float a34 = matrix.M34;
		float f3 = a11 * a22 - a12 * a21;
		float f4 = a11 * a23 - a21 * a13;
		float f6 = a12 * a24 - a22 * a14;
		float f7 = a13 * a24 - a23 * a14;
		float f1 = a31 * a42 - a32 * a41;
		float f2 = a31 * a44 - a41 * a34;
		float f5 = a32 * a44 - a42 * a34;
		float f21 = a33 * a44 - a43 * a34;
		float f8 = a11 * a24 - a21 * a14;
		float f13 = a32 * a43 - a42 * a33;
		float f9 = a12 * a23 - a22 * a13;
		float f10 = a31 * a43 - a41 * a33;
		major = (f7 * f1) + (((f9 * f2) + ((f8 * f13) + ((f3 * f21) - (f4 * f5)))) - (f6 * f10));
		minor1 = f3;
		minor2 = f4;
		minor3 = f8;
		minor4 = f9;
		minor5 = f6;
		minor6 = f7;
		minor7 = f1;
		minor8 = f10;
		minor9 = f2;
		minor10 = f13;
		minor11 = f5;
		minor12 = f21;
	}

	// @@new Matrix: // .cctor (RVA 0x11034F8)
	// .cctor (RVA 0x11034F8)
	static Matrix()
	{
		identity.M11 = 1f;
		identity.M14 = 0f;
		identity.M21 = 0f;
		identity.M12 = 0f;
		identity.M13 = 0f;
		identity.M22 = 1f;
		identity.M23 = 0f;
		identity.M24 = 0f;
		identity.M31 = 0f;
		identity.M32 = 0f;
		identity.M33 = 1f;
		identity.M34 = 0f;
		identity.M41 = 0f;
		identity.M42 = 0f;
		identity.M43 = 0f;
		identity.M44 = 1f;
	}
	// @@end
}
