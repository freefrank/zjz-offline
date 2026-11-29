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
			throw null;
		}
		// RVA 0xACAA70
		set
		{
			throw null;
		}
	}

	public Vector3 Down
	{
		// RVA 0xACAA7C
		get
		{
			throw null;
		}
		// RVA 0xACAA84
		set
		{
			throw null;
		}
	}

	public Vector3 Forward
	{
		// RVA 0xACAA9C
		get
		{
			throw null;
		}
		// RVA 0xACAAA4
		set
		{
			throw null;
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
			throw null;
		}
		// RVA 0xACAAC4
		set
		{
			throw null;
		}
	}

	public Vector3 Right
	{
		// RVA 0xACAADC
		get
		{
			throw null;
		}
		// RVA 0xACAB18
		set
		{
			throw null;
		}
	}

	public Vector3 Translation
	{
		// RVA 0xACAB24
		get
		{
			throw null;
		}
		// RVA 0xACAB60
		set
		{
			throw null;
		}
	}

	public Vector3 Up
	{
		// RVA 0xACAB6C
		get
		{
			throw null;
		}
		// RVA 0xACABA8
		set
		{
			throw null;
		}
	}

	// RVA 0xACA9F0
	public Matrix(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44)
	{
		throw null;
	}

	// RVA 0x10FD10C
	public static float[] ToFloatArray(Matrix mat)
	{
		throw null;
	}

	// RVA 0x10FD4EC
	public static Matrix Add(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x10FD5EC
	public static void Add(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FD6F0
	public static Matrix CreateBillboard(Vector3 objectPosition, Vector3 cameraPosition, Vector3 cameraUpVector, Vector3? cameraForwardVector)
	{
		throw null;
	}

	// RVA 0x10FD884
	public static void CreateBillboard(ref Vector3 objectPosition, ref Vector3 cameraPosition, ref Vector3 cameraUpVector, Vector3? cameraForwardVector, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FDB28
	public static Matrix CreateConstrainedBillboard(Vector3 objectPosition, Vector3 cameraPosition, Vector3 rotateAxis, Vector3? cameraForwardVector, Vector3? objectForwardVector)
	{
		throw null;
	}

	// RVA 0x10FE0A8
	public static void CreateConstrainedBillboard(ref Vector3 objectPosition, ref Vector3 cameraPosition, ref Vector3 rotateAxis, Vector3? cameraForwardVector, Vector3? objectForwardVector, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FE578
	public static Matrix CreateFromAxisAngle(Vector3 axis, float angle)
	{
		throw null;
	}

	// RVA 0x10FE6C8
	public static void CreateFromAxisAngle(ref Vector3 axis, float angle, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FE820
	public static Matrix CreateFromQuaternion(Quaternion quaternion)
	{
		throw null;
	}

	// RVA 0x10FE8D4
	public static void CreateFromQuaternion(ref Quaternion quaternion, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FE990
	public static Matrix CreateFromYawPitchRoll(float yaw, float pitch, float roll)
	{
		throw null;
	}

	// RVA 0x10FEA78
	public static void CreateFromYawPitchRoll(float yaw, float pitch, float roll, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FEB44
	public static Matrix CreateLookAt(Vector3 cameraPosition, Vector3 cameraTarget, Vector3 cameraUpVector)
	{
		throw null;
	}

	// RVA 0x10FED74
	public static void CreateLookAt(ref Vector3 cameraPosition, ref Vector3 cameraTarget, ref Vector3 cameraUpVector, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FEF58
	public static Matrix CreateOrthographic(float width, float height, float zNearPlane, float zFarPlane)
	{
		throw null;
	}

	// RVA 0x10FEFA4
	public static void CreateOrthographic(float width, float height, float zNearPlane, float zFarPlane, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FEFF0
	public static Matrix CreateOrthographicOffCenter(float left, float right, float bottom, float top, float zNearPlane, float zFarPlane)
	{
		throw null;
	}

	// RVA 0x10FF08C
	public static void CreateOrthographicOffCenter(float left, float right, float bottom, float top, float zNearPlane, float zFarPlane, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FF128
	public static Matrix CreatePerspective(float width, float height, float nearPlaneDistance, float farPlaneDistance)
	{
		throw null;
	}

	// RVA 0x10FF264
	public static void CreatePerspective(float width, float height, float nearPlaneDistance, float farPlaneDistance, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FF3A0
	public static Matrix CreatePerspectiveFieldOfView(float fieldOfView, float aspectRatio, float nearPlaneDistance, float farPlaneDistance)
	{
		throw null;
	}

	// RVA 0x10FF544
	public static void CreatePerspectiveFieldOfView(float fieldOfView, float aspectRatio, float nearPlaneDistance, float farPlaneDistance, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FF6EC
	public static Matrix CreatePerspectiveOffCenter(float left, float right, float bottom, float top, float nearPlaneDistance, float farPlaneDistance)
	{
		throw null;
	}

	// RVA 0x10FF854
	public static void CreatePerspectiveOffCenter(float left, float right, float bottom, float top, float nearPlaneDistance, float farPlaneDistance, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FF9C0
	public static Matrix CreateRotationX(float radians)
	{
		throw null;
	}

	// RVA 0x10FFAE0
	public static void CreateRotationX(float radians, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FFBC4
	public static Matrix CreateRotationY(float radians)
	{
		throw null;
	}

	// RVA 0x10FFCFC
	public static void CreateRotationY(float radians, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FFDE8
	public static Matrix CreateRotationZ(float radians)
	{
		throw null;
	}

	// RVA 0x10FFEE8
	public static void CreateRotationZ(float radians, out Matrix result)
	{
		throw null;
	}

	// RVA 0x10FFFCC
	public static Matrix CreateScale(float scale)
	{
		throw null;
	}

	// RVA 0x10FFFF8
	public static void CreateScale(float scale, out Matrix result)
	{
		throw null;
	}

	// RVA 0x1100024
	public static Matrix CreateScale(float xScale, float yScale, float zScale)
	{
		throw null;
	}

	// RVA 0x1100050
	public static void CreateScale(float xScale, float yScale, float zScale, out Matrix result)
	{
		throw null;
	}

	// RVA 0x110007C
	public static Matrix CreateScale(Vector3 scales)
	{
		throw null;
	}

	// RVA 0x11000A8
	public static void CreateScale(ref Vector3 scales, out Matrix result)
	{
		throw null;
	}

	// RVA 0x11000E0
	public static Matrix CreateTranslation(float xPosition, float yPosition, float zPosition)
	{
		throw null;
	}

	// RVA 0x110010C
	public static void CreateTranslation(ref Vector3 position, out Matrix result)
	{
		throw null;
	}

	// RVA 0x1100144
	public static Matrix CreateTranslation(Vector3 position)
	{
		throw null;
	}

	// RVA 0x1100170
	public static void CreateTranslation(float xPosition, float yPosition, float zPosition, out Matrix result)
	{
		throw null;
	}

	// RVA 0x110019C
	public static Matrix CreateWorld(Vector3 position, Vector3 forward, Vector3 up)
	{
		throw null;
	}

	// RVA 0x1100254
	public static void CreateWorld(ref Vector3 position, ref Vector3 forward, ref Vector3 up, out Matrix result)
	{
		throw null;
	}

	// RVA 0xACABB4
	public float Determinant()
	{
		throw null;
	}

	// RVA 0x110047C
	public static Matrix Divide(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x110057C
	public static void Divide(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		throw null;
	}

	// RVA 0x1100680
	public static Matrix Divide(Matrix matrix1, float divider)
	{
		throw null;
	}

	// RVA 0x1100730
	public static void Divide(ref Matrix matrix1, float divider, out Matrix result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0x1100B44
	public static Matrix Invert(Matrix matrix)
	{
		throw null;
	}

	// RVA 0x1100BDC
	public static void Invert(ref Matrix matrix, out Matrix result)
	{
		throw null;
	}

	// RVA 0x1100FF8
	public static Matrix Lerp(Matrix matrix1, Matrix matrix2, float amount)
	{
		throw null;
	}

	// RVA 0x1101178
	public static void Lerp(ref Matrix matrix1, ref Matrix matrix2, float amount, out Matrix result)
	{
		throw null;
	}

	// RVA 0x11012FC
	public static Matrix Multiply(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x1101688
	public static void Multiply(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		throw null;
	}

	// RVA 0x11019F4
	public static Matrix Multiply(Matrix matrix1, float factor)
	{
		throw null;
	}

	// RVA 0x1101A38
	public static void Multiply(ref Matrix matrix1, float factor, out Matrix result)
	{
		throw null;
	}

	// RVA 0x1101AFC
	public static Matrix Negate(Matrix matrix)
	{
		throw null;
	}

	// RVA 0x1101B44
	public static void Negate(ref Matrix matrix, out Matrix result)
	{
		throw null;
	}

	// RVA 0x1101C08
	public static Matrix operator +(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x1101CA8
	public static Matrix operator /(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x1101DA8
	public static Matrix operator /(Matrix matrix, float divider)
	{
		throw null;
	}

	// RVA 0x1101E58
	public static bool operator ==(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x1101F64
	public static bool operator !=(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x1102070
	public static Matrix operator *(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x11023FC
	public static Matrix operator *(Matrix matrix, float scaleFactor)
	{
		throw null;
	}

	// RVA 0x11024A4
	public static Matrix operator -(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x11025A4
	public static Matrix operator -(Matrix matrix)
	{
		throw null;
	}

	// RVA 0x11025EC
	public static Matrix Subtract(Matrix matrix1, Matrix matrix2)
	{
		throw null;
	}

	// RVA 0x11026EC
	public static void Subtract(ref Matrix matrix1, ref Matrix matrix2, out Matrix result)
	{
		throw null;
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
		throw null;
	}

	// RVA 0x11032D8
	public static void Transpose(ref Matrix matrix, out Matrix result)
	{
		throw null;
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
