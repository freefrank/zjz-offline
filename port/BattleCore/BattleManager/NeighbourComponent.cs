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
			throw null;
		}
	}

	public List<Actor> EnemyNeighbours
	{
		// RVA 0xD4FD64
		get
		{
			throw null;
		}
	}

	public List<Actor> Targets
	{
		// RVA 0xD52634
		get
		{
			throw null;
		}
	}

	public List<Actor> Allies
	{
		// RVA 0xD5263C
		get
		{
			throw null;
		}
	}

	// RVA 0xD52644
	public override void Init()
	{
		throw null;
	}

	// RVA 0xD527C4
	private void actorChangeBattleLine()
	{
		throw null;
	}

	// RVA 0xD523F8
	private void getNeighbour(List<Actor> neighbours, List<Actor> candidates, float rangeSqr)
	{
		throw null;
	}

	// RVA 0xD52880
	public NeighbourComponent()
	{
		throw null;
	}
}
