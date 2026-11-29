
namespace BattleManager;

public class BuffChangeAtkType : BuffNoraml
{
	// RVA 0xD392BC
	public override void Update(float deltaTime)
	{
		if (_isDead == false)
		{
			if (_ownerAttriComponent.Get((AttriType)0x5c) == 0.0f)
			{
				OnBuffVanish();
			}
		}
	}

	// RVA 0xD39320
	public BuffChangeAtkType()
	{
		throw null;
	}
}
