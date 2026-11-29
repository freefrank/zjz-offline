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
		return (value2 - value1) * amount1 + value1 + (value3 - value1) * amount2;
	}

	// RVA 0x10FC938
	public static float CatmullRom(float value1, float value2, float value3, float value4, float amount)
	{
		// FP-ORDER from the pseudo-C
		return (((((value2 + value2) + ((value3 - value1) * amount)) + (((((value1 + value1) + (value2 * -5.0f)) + (value3 * 4.0f)) - value4) * (amount * amount))) + (((((value2 * 3.0f) - value1) - (value3 * 3.0f)) + value4) * (amount * (amount * amount)))) * 0.5f);
	}

	// RVA 0x10FB99C
	public static float Clamp(float value, float min, float max)
	{
		float max2 = max;
		if (value <= max2)
		{
			max2 = value;
		}
		float min2 = min;
		if (min2 <= max2)
		{
			min2 = max2;
		}
		return min2;
	}

	// RVA 0x10FC9C4
	public static float Distance(float value1, float value2)
	{
		return MathF.Abs(value1 - value2);
	}

	// RVA 0x10FCA38
	public static float Hermite(float value1, float tangent1, float value2, float tangent2, float amount)
	{
		if (amount != 0.0f)
		{
			if (amount == 1.0f)
			{
				value1 = value2;
			}
			else
			{
				// FP-ORDER from the pseudo-C
				value1 = (((tangent1 * amount) + ((((((value1 + value1) - (value2 + value2)) + tangent2) + tangent1) * ((amount * amount) * amount)) + ((amount * amount) * ((((value2 * 3.0f) - (value1 * 3.0f)) - (tangent1 + tangent1)) - tangent2)))) + value1);
			}
		}
		return value1;
	}

	// RVA 0x10FCAC0
	public static float Lerp(float value1, float value2, float amount)
	{
		return (value2 - value1) * amount + value1;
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
		T tmp = value1;
		value1 = value2;
		value2 = tmp;
	}

	// RVA 0x10FCCB0
	public static float SmoothStep(float value1, float value2, float amount)
	{
		if (1.0f < amount)
		{
			amount = 1.0f;
		}
		if (amount != 0.0f)
		{
			if (amount == 1.0f)
			{
				value1 = value2;
			}
			else
			{
				// FP-ORDER from the pseudo-C
				value1 = (((amount * 0.0f) + ((((((value1 + value1) - (value2 + value2)) + 0.0f) + 0.0f) * ((amount * amount) * amount)) + ((amount * amount) * ((((value2 * 3.0f) - (value1 * 3.0f)) - 0.0f) - 0.0f)))) + value1);
			}
		}
		return value1;
	}

	// RVA 0x10FCCD4
	public static float ToDegrees(float radians)
	{
		return radians * 57.29578f;
	}

	// RVA 0x10FCCEC
	public static float ToRadians(float degrees)
	{
		return degrees * 0.017453292f;
	}

	// RVA 0x10FCD04
	public static float WrapAngle(float angle)
	{
		// PORT-CHECK: Math.IEEERemainder here is .NET's; the original ran Mono's/IL2CPP's implementation (results should match: remainder is exact)
		double dVar3 = Math.IEEERemainder((double)angle, 6.2831854820251465);
		float fVar1 = (float)dVar3;
		float fVar2;
		if (fVar1 <= -3.1415927f)
		{
			fVar2 = fVar1 + 6.2831855f;
		}
		else
		{
			fVar2 = fVar1 + -6.2831855f;
			if (fVar1 <= 3.1415927f)
			{
				fVar2 = fVar1;
			}
		}
		return fVar2;
	}

	// RVA 0x10FCDC0
	public static bool IsPowerOfTwo(int value)
	{
		if (value < 1)
		{
			return false;
		}
		return (((uint)value - 1U) & (uint)value) == 0U;
	}

	// RVA 0x10FCDDC
	public static float Sqrt(float num)
	{
		return MathF.Sqrt(num);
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
