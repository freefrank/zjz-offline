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
			return _sourcesList;
		}
	}

	// RVA 0x10F2B28
	public override void Init()
	{
		Actor actor = _actor;
		// PORT-CHECK: delegate target methods are elided in the pseudo-C; ActorBecomeFocus -> onActorBecomeFocusEvent and ActorAttriChg -> onActorAttriChgEvent assumed (onActorFocuserChangeEvent is never subscribed here)
		actor.ActorBecomeFocusEvent += new ActorBecomeFocusHandler(onActorBecomeFocusEvent);
		actor = _actor;
		actor.ActorAttriChgEvent += new ActorAttriChgEventHandler(onActorAttriChgEvent);
		_transform = _actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
	}

	// RVA 0x10F2C10
	private void onActorBecomeFocusEvent(Actor source)
	{
		if (_sourcesList.Contains(source))
		{
			return;
		}
		_sourcesList.Add(source);
	}

	// RVA 0x10F2CBC
	private void onActorFocuserChangeEvent(Actor source)
	{
		// the pseudo-C inlines List<Actor>.Remove (IndexOf + RemoveAt)
		List<Actor> list = _sourcesList;
		int idx = list.IndexOf(source);
		if (idx > -1)
		{
			list.RemoveAt(idx);
		}
	}

	// RVA 0x10F2D2C
	public void onFocusStateChangeEvent()
	{
		for (int index = 0; index < _sourcesList.Count; index++)
		{
			Actor actor = _sourcesList[index];
			if (actor != null && !actor.Dead)
			{
				actor.OnActorFocusStateChangeEvent();
			}
		}
		_sourcesList.Clear();
	}

	// RVA 0x10F2E14
	private void onActorAttriChgEvent(AttriType attriType, float resultValue)
	{
		if ((uint)((int)attriType - 0x33) > 2u)
		{
			return;
		}
		int index = 0;
		while (index < _sourcesList.Count)
		{
			Actor a = _sourcesList[index];
			if (a != null && !a.Dead)
			{
				a.OnActorFocusStateChangeEvent();
			}
			index = index + 1;
		}
		_sourcesList.Clear();
	}

	// RVA 0x10F2E28
	public FocusComponent()
	{
		_sourcesList = new List<Actor>();
	}
}
