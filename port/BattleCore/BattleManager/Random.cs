using System;

namespace BattleManager;

public class Random
{
	private System.Random random;

	// RVA 0x11239F4
	public void Init(int seed)
	{
		random = new System.Random(seed);
	}

	// RVA 0x1123A64
	public float Range(float start, float end)
	{
		return (end - start) * (float)random.NextDouble() + start;
	}

	// RVA 0x1123ABC
	public int Range(int start, int end)
	{
		return random.Next(start, end);
	}

	// RVA 0x1123B08
	public Random()
	{

	}
}
