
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
		throw null;
	}

	// RVA 0x1126278
	public bool IsInArea(Vector3 point)
	{
		throw null;
	}
}
