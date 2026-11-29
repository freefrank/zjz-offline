
namespace BattleManager;

public class BuffParasite : BuffBase
{
	private ActorDeadEventHandler summonSkill;

	// RVA 0xD3AA70
	public override void OnApply()
	{
		DYLog.Log("寄生buff");
		// the result of caster.Player.PlayerBattleLine was dropped by the original
		summonSkill = new ActorDeadEventHandler(_003COnApply_003Eb__1_0);
		_owner.ActorDeadEvent += summonSkill;
	}

	// RVA 0xD3AB4C
	public override void OnBuffVanish()
	{
		if (_isDead)
		{
			return;
		}
		_isDead = true;
		DYLog.Log("寄生buff结束");
		_owner.ActorDeadEvent -= summonSkill;
	}

	// RVA 0xD3A398
	public BuffParasite()
	{
		throw null;
	}

	// RVA 0xD3ABDC
	private void _003COnApply_003Eb__1_0(Actor o)
	{
		if (o == null)
		{
			return;
		}
		Vector3 p = _owner.Transform.Position;
		// PORT-CHECK: the original inlines Battle.AddActor(ActorType.Creature, p, o.Player, _config.SummonID, o.MyBattleLine, CreateActorType.Normal) on o.Battle (protected members are not reachable from here); same operations in the same order
		o.Battle.AddActor(ActorType.Creature, p, o.Player, _config.SummonID, o.MyBattleLine, CreateActorType.Normal);
	}
}
