using System.Collections.Generic;

namespace BattleManager;

public class NeighbourComponent : ActorComponent
{
	private List<Actor> _myNeighbours;

	private List<Actor> _enemyNeighbours;

	private List<Actor> _targets;

	private List<Actor> _allies;

	public List<Actor> MyNeighbours
	{
		// RVA 0xD4E758
		get
		{
			_myNeighbours.Clear();
			getNeighbour(_myNeighbours, _allies, 100.0f);
			return _myNeighbours;
		}
	}

	public List<Actor> EnemyNeighbours
	{
		// RVA 0xD4FD64
		get
		{
			_enemyNeighbours.Clear();
			getNeighbour(_enemyNeighbours, _targets, 100.0f);
			return _enemyNeighbours;
		}
	}

	public List<Actor> Targets
	{
		// RVA 0xD52634
		get
		{
			return _targets;
		}
	}

	public List<Actor> Allies
	{
		// RVA 0xD5263C
		get
		{
			return _allies;
		}
	}

	// RVA 0xD52644
	public override void Init()
	{
		base.Init();
		_targets = _actor.GetBattleLineActors(_actor.Player.EnemyGroup);
		_allies = _actor.GetBattleLineActors(_actor.Player.MyGroup);
		_actor.ActorChangeBattleLineEvent += new ActorChangeBattleLineEventHandler(actorChangeBattleLine);
		// PORT-CHECK: handler method of the second delegate is not visible in the pseudo-C; actorChangeBattleLine is the only candidate
		_actor.ActorChangeOwnerEvent += new ActorChangeOwnerEventHandler(actorChangeBattleLine);
	}

	// RVA 0xD527C4
	private void actorChangeBattleLine()
	{
		_targets = _actor.GetBattleLineActors(_actor.Player.EnemyGroup);
		_allies = _actor.GetBattleLineActors(_actor.Player.MyGroup);
	}

	// RVA 0xD523F8
	private void getNeighbour(List<Actor> neighbours, List<Actor> candidates, float rangeSqr)
	{
		// PORT-CHECK: loop exit was dropped by the decompiler; read as for (index = 0; index < candidates.Count; index++)
		for (int index = 0; index < candidates.Count; index++)
		{
			Actor candidate = candidates[index];
			if (_actor != candidate)
			{
				if (!candidate.Dead)
				{
					if (candidate.ActorType != ActorType.OpenFOW)
					{
						Vector3 pos = candidate.Transform.Position;
						Vector3 myPos = _actor.Transform.Position;
						Vector3 diff = pos - myPos;
						// PORT-CHECK: rt_da6824(&diff, 0) read as Vector3.Length() (compared against rangeSqr, as in the pseudo-C)
						float dist = diff.Length();
						if (dist <= rangeSqr)
						{
							neighbours.Add(candidate);
						}
					}
				}
			}
		}
	}

	// RVA 0xD52880
	public NeighbourComponent()
	{
		_myNeighbours = new List<Actor>();
		_enemyNeighbours = new List<Actor>();
		_targets = new List<Actor>();
		_allies = new List<Actor>();
	}
}
