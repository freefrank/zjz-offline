
namespace BattleManager;

public class BuffSaman : BuffAureole
{
	// RVA 0xD3AE58
	public override void Update(float deltaTime)
	{
		if (!CheckActive())
		{
			OnBuffVanish();
		}
		float hpRate = _ownerAttriComponent.Get((AttriType)0x65);
		if ((int)hpRate == 100)
		{
			OnBuffVanish();
		}
	}

	// RVA 0xD3A390
	public BuffSaman()
	{
		throw null;
	}
}
