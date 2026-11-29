using System.Collections.Generic;

namespace BattleManager;

public class PullAirSkill : SkillBase
{
	// RVA 0xD62A78
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines PullAir(_owner, _skillTargetList)
		PullAir(_owner, _skillTargetList);
	}

	// RVA 0xD62A8C
	private void PullAir(Actor owner, List<Actor> targets)
	{
		DYLog.Log("拉我作甚！！！");
		Point paPoint = default(Point);
		paPoint.X = 0;
		paPoint.Y = 0;
		Actor paTarget = targets[0];
		if (paTarget.MyBattleLine == owner.MyBattleLine)
		{
			Map paMap = owner.GetBattleMap();
			Vector3 paPos = owner.Transform.Position;
			Vector3 paHeading = owner.Transform.Heading;
			paHeading = paHeading * 0.5f;
			paPos = paPos + paHeading;
			if (paMap.GetUnitValidPosition(paPos, ref paPoint))
			{
				int paX = paPoint.X;
				int paY = paPoint.Y;
				Vector3 paGrid = paMap.GetGridPosition(paX, paY);
				paTarget.Transform.Position = paGrid;
				paTarget.OnActorChgPositionEvent(paGrid);
			}
			AttackComponent paAttack = paTarget.GetComponent<AttackComponent>((ComponentType)4);
			paAttack.SetTarget(null);
			AIComponent paAI = paTarget.GetComponent<AIComponent>((ComponentType)3);
			paAI.FSM.SetActiveState(typeof(IdleState));
			if (_data.EffectTarget != 0)
			{
				int paActorID = paTarget.ActorID;
				int paEffect = _data.EffectTarget;
				Vector3 paEffPos = paTarget.Transform.Position;
				paTarget.OnActorCreateEffectEvent(paActorID, paEffect, paEffPos, 0f);
			}
		}
	}

	// RVA 0xD62EC8
	public PullAirSkill()
	{
		// the original ctor inlines the SkillBase ctor (FriendList = new List<Actor>(); _skillTargetList = new List<Actor>(0x20); _spacialValue = -1), which the implicit base() call performs
	}
}
