using System;

namespace BattleManager;

public struct Point : IEquatable<Point>
{
	private static Point zeroPoint;

	public int X;

	public int Y;

	public static Point Zero
	{
		// RVA 0xD619B0
		get
		{
			return zeroPoint;
		}
	}

	// RVA 0xAB6D4C
	public Point(int x, int y)
	{
		X = x;
		Y = y;
	}

	// RVA 0xD4D8DC
	public static bool operator ==(Point a, Point b)
	{
		return a.X == b.X && a.Y == b.Y;
	}

	// RVA 0xD61A40
	public static bool operator !=(Point a, Point b)
	{
		return a.X != b.X || a.Y != b.Y;
	}

	// RVA 0xAB6D54
	public bool Equals(Point other)
	{
		return X == other.X && Y == other.Y;
	}

	// RVA 0xAB6D7C
	public override bool Equals(object obj)
	{
		if (obj is Point p)
		{
			return X == p.X && Y == p.Y;
		}
		return false;
	}

	// RVA 0xAB6D84
	public override int GetHashCode()
	{
		return X ^ Y;
	}

	// RVA 0xAB6D90
	public override string ToString()
	{
		return string.Format("{{X:{0} Y:{1}}}", (object)X, (object)Y);
	}
}
