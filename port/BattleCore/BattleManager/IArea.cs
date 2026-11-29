
namespace BattleManager;

public interface IArea
{
	Vector3 GetCenter();

	Vector3 GetEdge(GroupDef group);

	bool IsInArea(Vector3 point);
}
