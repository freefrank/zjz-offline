
namespace BattleManager;

public class DataComponent : ActorComponent
{
	private DataUnit _unitData;

	// RVA 0x10EEC94
	public override void Init()
	{
		_transform = _actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
	}

	// RVA 0x10EEC9C
	public DataUnit GetData()
	{
		return _unitData;
	}

	// RVA 0x10EECA4
	public void SetData(int id)
	{
		int actorType = (int)_actor.ActorType;
		if (actorType == 5 || actorType == 0)
		{
			_unitData = UnitConfig.Instance.GetData(id);
		}
	}

	// RVA 0x10EED48
	public DataComponent()
	{

	}
}
