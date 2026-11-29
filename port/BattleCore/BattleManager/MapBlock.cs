
namespace BattleManager;

public class MapBlock
{
	public AABB aabb;

	public Rectangle area;

	// RVA 0x10FC464
	public MapBlock(AABB aabb, Rectangle area)
	{
		this.aabb = aabb;
		this.area = area;
	}
}
