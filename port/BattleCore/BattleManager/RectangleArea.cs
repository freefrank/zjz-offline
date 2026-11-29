
namespace BattleManager;

public class RectangleArea : IArea
{
	private float _x;

	private float _width;

	private float _y;

	private float _height;

	// RVA 0x1126168
	public RectangleArea(float x, float y, float width, float height)
	{
		_x = x;
		_width = width;
		_y = y;
		_height = height;
	}

	// RVA 0x11261B4
	public Vector3 GetCenter()
	{
		return new Vector3(_x + _width * 0.5f, 0f, _y + _height * 0.5f);
	}

	// RVA 0x1126208
	public Vector3 GetEdge(GroupDef group)
	{
		float x = _x;
		float z;
		if (group == GroupDef.Left)
		{
			z = _y + _height * 0.5f;
		}
		else
		{
			x = x + _width;
			z = _y + _height * 0.5f;
		}
		return new Vector3(x, 0f, z);
	}

	// RVA 0x1126278
	public bool IsInArea(Vector3 point)
	{
		float x = _x;
		if (x < point.X && point.X < x + _width)
		{
			float y = _y;
			if (y < point.Z && point.Z < y + _height)
			{
				return true;
			}
		}
		return false;
	}
}
