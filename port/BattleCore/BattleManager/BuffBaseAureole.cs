
namespace BattleManager;

public class BuffBaseAureole : BuffAureole
{
	// RVA 0xD39138
	public override void Update(float deltaTime)
	{
		IArea baseArea = _owner.Player.BaseArea;
		Vector3 position = _owner.Transform.Position;
		if (!baseArea.IsInArea(position))
		{
			OnBuffVanish();
		}
	}

	// RVA 0xD392B4
	public BuffBaseAureole()
	{
		throw null;
	}
}
