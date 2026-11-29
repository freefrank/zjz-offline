using System;

namespace BattleManager;

public struct Rectangle : IEquatable<Rectangle>
{
	private static Rectangle emptyRectangle;

	public int X;

	public int Y;

	public int Width;

	public int Height;

	public static Rectangle Empty
	{
		// RVA 0x1125784
		get
		{
			throw null;
		}
	}

	public int Left
	{
		// RVA 0xACAD70
		get
		{
			throw null;
		}
	}

	public int Right
	{
		// RVA 0xACAD78
		get
		{
			throw null;
		}
	}

	public int Top
	{
		// RVA 0xACAD88
		get
		{
			throw null;
		}
	}

	public int Bottom
	{
		// RVA 0xACAD90
		get
		{
			throw null;
		}
	}

	public Point Location
	{
		// RVA 0xACAE74
		get
		{
			throw null;
		}
		// RVA 0xACAEA4
		set
		{
			throw null;
		}
	}

	public Point Center
	{
		// RVA 0xACAEB0
		get
		{
			throw null;
		}
	}

	public bool IsEmpty
	{
		// RVA 0xACAF24
		get
		{
			throw null;
		}
	}

	// RVA 0xACADA0
	public Rectangle(int x, int y, int width, int height)
	{
		throw null;
	}

	// RVA 0x1125828
	public static bool operator ==(Rectangle a, Rectangle b)
	{
		return a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;
	}

	// RVA 0xACADAC
	public bool Contains(int x, int y)
	{
		throw null;
	}

	// RVA 0xACADF0
	public bool Contains(Vector2 value)
	{
		throw null;
	}

	// RVA 0xACADF8
	public bool Contains(Point value)
	{
		throw null;
	}

	// RVA 0xACAE40
	public bool Contains(Rectangle value)
	{
		throw null;
	}

	// RVA 0x1125998
	public static bool operator !=(Rectangle a, Rectangle b)
	{
		throw null;
	}

	// RVA 0xACAE48
	public void Offset(Point offset)
	{
		throw null;
	}

	// RVA 0xACAE60
	public void Offset(int offsetX, int offsetY)
	{
		throw null;
	}

	// RVA 0xACAF00
	public void Inflate(int horizontalValue, int verticalValue)
	{
		throw null;
	}

	// RVA 0xACAF54
	public bool Equals(Rectangle other)
	{
		return X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;
	}

	// RVA 0xACAF5C
	public override bool Equals(object obj)
	{
		// PORT-CHECK: the struct-by-value `this` is garbled in the pseudo-C; read as: obj is Rectangle && Equals((Rectangle)obj)
		if (obj is Rectangle r)
		{
			return X == r.X && Y == r.Y && Width == r.Width && Height == r.Height;
		}
		return false;
	}

	// RVA 0xACAF64
	public override string ToString()
	{
		return string.Format("{{X:{0} Y:{1} Width:{2} Height:{3}}}", X, Y, Width, Height);
	}

	// RVA 0xACAF6C
	public override int GetHashCode()
	{
		throw null;
	}

	// RVA 0xACAF84
	public bool Intersects(Rectangle r2)
	{
		throw null;
	}

	// RVA 0xACAF8C
	public void Intersects(ref Rectangle value, out bool result)
	{
		throw null;
	}

	// RVA 0x1125FB8
	public static Rectangle Intersect(Rectangle value1, Rectangle value2)
	{
		throw null;
	}

	// RVA 0x112603C
	public static void Intersect(ref Rectangle value1, ref Rectangle value2, out Rectangle result)
	{
		throw null;
	}

	// @@new Rectangle: // RVA 0x1126164 (.cctor): empty in the original (emptyRectangle stays zero)
	// RVA 0x1126164 (.cctor): empty in the original (emptyRectangle stays zero)
	static Rectangle()
	{
	}
	// @@end
}
