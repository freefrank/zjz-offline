
namespace BattleManager;

public class BuffStun : BuffBase
{
	// RVA 0xD3B160
	public override void OnApply()
	{
		DYLog.Log("被施加晕眩buff");
		stun();
		_hasStun = true;
	}

	// RVA 0xD3B1C4
	public override void OnBuffVanish()
	{
		base.OnBuffVanish();
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add((AttriType)0xa0, -1.0f);
		float stunNum = _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0xa0);
		if (0.0f < stunNum)
		{
			return;
		}
		// the original inlines AttriComponent.Set((AttriType)0x3c, 0f): read old value, store 0, re-read, fire OnActorAttriChgEventHandler(0x3c, new) if changed
		// PORT-CHECK: attribute index 0x3c (AttriType.stun) inferred from the OnActorAttriChgEventHandler argument of the inlined Set
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x3c, 0f);
	}

	// RVA 0xD3A378
	public BuffStun()
	{
		throw null;
	}
}
