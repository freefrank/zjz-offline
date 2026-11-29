using System;

namespace BattleManager;

public static class MathHelper
{
	public const float E = (float)Math.E;

	public const float Infinity = float.PositiveInfinity;

	public const float Log10E = 0.4342945f;

	public const float Log2E = 1.442695f;

	public const float Pi = (float)Math.PI;

	public const float PiOver2 = (float)Math.PI / 2f;

	public const float PiOver4 = (float)Math.PI / 4f;

	public const float TwoPi = (float)Math.PI * 2f;

	// RVA 0x10FC91C
	public static float Barycentric(float value1, float value2, float value3, float amount1, float amount2)
	{
		throw null;
	}

	// RVA 0x10FC938
	public static float CatmullRom(float value1, float value2, float value3, float value4, float amount)
	{
		throw null;
	}

	// RVA 0x10FB99C
	public static float Clamp(float value, float min, float max)
	{
		throw null;
	}

	// RVA 0x10FC9C4
	public static float Distance(float value1, float value2)
	{
		throw null;
	}

	// RVA 0x10FCA38
	public static float Hermite(float value1, float tangent1, float value2, float tangent2, float amount)
	{
		throw null;
	}

	// RVA 0x10FCAC0
	public static float Lerp(float value1, float value2, float amount)
	{
		throw null;
	}

	// RVA 0x10FCAD0
	public static float Max(float value1, float value2)
	{
		return MonoMath.Max(value1, value2);
	}

	// RVA 0x10FCB48
	public static int Max(int value1, int value2)
	{
		return value2 <= value1 ? value1 : value2;
	}

	// RVA 0x10FCBC0
	public static float Min(float value1, float value2)
	{
		return MonoMath.Min(value1, value2);
	}

	// RVA 0x10FCC38
	public static int Min(int value1, int value2)
	{
		return value1 <= value2 ? value1 : value2;
	}

	public static void Swap<T>(ref T value1, ref T value2)
	{
		throw null;
	}

	// RVA 0x10FCCB0
	public static float SmoothStep(float value1, float value2, float amount)
	{
		throw null;
	}

	// RVA 0x10FCCD4
	public static float ToDegrees(float radians)
	{
		throw null;
	}

	// RVA 0x10FCCEC
	public static float ToRadians(float degrees)
	{
		throw null;
	}

	// RVA 0x10FCD04
	public static float WrapAngle(float angle)
	{
		throw null;
	}

	// RVA 0x10FCDC0
	public static bool IsPowerOfTwo(int value)
	{
		throw null;
	}

	// RVA 0x10FCDDC
	public static float Sqrt(float num)
	{
		throw null;
	}

	// RVA 0x10FCE64
	public static float Abs(float f)
	{
		return MathF.Abs(f);
	}

	// RVA 0x10FCED0
	public static int Abs(int i)
	{
		return i < 0 ? -i : i;
	}
}
