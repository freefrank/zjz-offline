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
			return emptyRectangle;
		}
	}

	public int Left
	{
		// RVA 0xACAD70
		get
		{
			return X;
		}
	}

	public int Right
	{
		// RVA 0xACAD78
		get
		{
			return X + Width;
		}
	}

	public int Top
	{
		// RVA 0xACAD88
		get
		{
			return Y;
		}
	}

	public int Bottom
	{
		// RVA 0xACAD90
		get
		{
			return Y + Height;
		}
	}

	public Point Location
	{
		// RVA 0xACAE74
		get
		{
			return new Point(X, Y);
		}
		// RVA 0xACAEA4
		set
		{
			X = value.X;
			Y = value.Y;
		}
	}

	public Point Center
	{
		// RVA 0xACAEB0
		get
		{
			// (n < 0 ? n + 1 : n) >> 1 is C# n / 2
			return new Point(X + Width / 2, Y + Height / 2);
		}
	}

	public bool IsEmpty
	{
		// RVA 0xACAF24
		get
		{
			return Width == 0 && Height == 0 && X == 0 && Y == 0;
		}
	}

	// RVA 0xACADA0
	public Rectangle(int x, int y, int width, int height)
	{
		X = x;
		Y = y;
		Width = width;
		Height = height;
	}

	// RVA 0x1125828
	public static bool operator ==(Rectangle a, Rectangle b)
	{
		return a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;
	}

	// RVA 0xACADAC
	public bool Contains(int x, int y)
	{
		// the struct-by-value arguments are shifted in the Ghidra text (this = pointer, then x, y in the next registers)
		if (x < X || X + Width < x || y < Y)
		{
			return false;
		}
		return y <= Y + Height;
	}

	// RVA 0xACADF0
	public bool Contains(Vector2 value)
	{
		if ((float)X <= value.X && value.X <= (float)(X + Width) && (float)Y <= value.Y)
		{
			return value.Y <= (float)(Y + Height);
		}
		return false;
	}

	// RVA 0xACADF8
	public bool Contains(Point value)
	{
		if (X <= value.X && value.X <= X + Width)
		{
			if (Y <= value.Y)
			{
				return value.Y <= Y + Height;
			}
		}
		return false;
	}

	// RVA 0xACAE40
	public bool Contains(Rectangle value)
	{
		if (X <= value.X && value.X + value.Width <= X + Width)
		{
			if (Y <= value.Y)
			{
				return value.Y + value.Height <= Y + Height;
			}
		}
		return false;
	}

	// RVA 0x1125998
	public static bool operator !=(Rectangle a, Rectangle b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Width == b.Width)
		{
			return a.Height != b.Height;
		}
		return true;
	}

	// RVA 0xACAE48
	public void Offset(Point offset)
	{
		X = X + offset.X;
		Y = Y + offset.Y;
	}

	// RVA 0xACAE60
	public void Offset(int offsetX, int offsetY)
	{
		X = X + offsetX;
		Y = Y + offsetY;
	}

	// RVA 0xACAF00
	public void Inflate(int horizontalValue, int verticalValue)
	{
		X = X - horizontalValue;
		Y = Y - verticalValue;
		Width = Width + horizontalValue * 2;
		Height = Height + verticalValue * 2;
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
		return Y ^ X ^ Width ^ Height;
	}

	// RVA 0xACAF84
	public bool Intersects(Rectangle r2)
	{
		// inclusive comparisons (not the XNA strict ones), as in the pseudo-C
		if (r2.X <= X + Width && X <= r2.X + r2.Width)
		{
			if (r2.Y <= Y + Height)
			{
				return Y <= r2.Y + r2.Height;
			}
		}
		return false;
	}

	// RVA 0xACAF8C
	public void Intersects(ref Rectangle value, out bool result)
	{
		if (value.X <= X + Width && X <= value.X + value.Width)
		{
			if (value.Y <= Y + Height)
			{
				result = Y <= value.Y + value.Height;
				return;
			}
		}
		result = false;
	}

	// RVA 0x1125FB8
	public static Rectangle Intersect(Rectangle value1, Rectangle value2)
	{
		Rectangle r;
		Intersect(ref value1, ref value2, out r);
		return r;
	}

	// RVA 0x112603C
	public static void Intersect(ref Rectangle value1, ref Rectangle value2, out Rectangle result)
	{
		// PORT-CHECK: the original calls rt_1125f04(value1, value2) (an Intersects copy at another address); read as value1.Intersects(value2)
		int rx = 0;
		int ry = 0;
		int rw = 0;
		int rh = 0;
		if (value1.Intersects(value2))
		{
			int right = Math.Min(value1.Width + value1.X, value2.Width + value2.X);
			rx = Math.Max(value1.X, value2.X);
			ry = Math.Max(value1.Y, value2.Y);
			int bottom = Math.Min(value1.Height + value1.Y, value2.Height + value2.Y);
			rw = right - rx;
			rh = bottom - ry;
		}
		result.X = rx;
		result.Y = ry;
		result.Width = rw;
		result.Height = rh;
	}

	// @@new Rectangle: // RVA 0x1126164 (.cctor): empty in the original (emptyRectangle stays zero)
	// RVA 0x1126164 (.cctor): empty in the original (emptyRectangle stays zero)
	static Rectangle()
	{
	}
	// @@end
}
