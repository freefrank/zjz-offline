using System.Collections.Generic;

namespace BattleManager;

public class FocusComponent : ActorComponent
{
	private List<Actor> _sourcesList;

	public Actor AckSource;

	public List<Actor> SourcesList
	{
		// RVA 0x10F2B20
		get
		{
			throw null;
		}
	}

	// RVA 0x10F2B28
	public override void Init()
	{
		throw null;
	}

	// RVA 0x10F2C10
	private void onActorBecomeFocusEvent(Actor source)
	{
		throw null;
	}

	// RVA 0x10F2CBC
	private void onActorFocuserChangeEvent(Actor source)
	{
		throw null;
	}

	// RVA 0x10F2D2C
	public void onFocusStateChangeEvent()
	{
		throw null;
	}

	// RVA 0x10F2E14
	private void onActorAttriChgEvent(AttriType attriType, float resultValue)
	{
		throw null;
	}

	// RVA 0x10F2E28
	public FocusComponent()
	{
		throw null;
	}
}
