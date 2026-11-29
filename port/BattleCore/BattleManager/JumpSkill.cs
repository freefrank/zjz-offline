using System.Collections.Generic;

namespace BattleManager;

public class JumpSkill : SkillBase
{
	// RVA 0x10F9458
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the decompile falls through into Jump (0x10F946C) here
		Jump(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F946C
	private void Jump(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		// PORT-CHECK: Jump ignores its skillData parameter; the pseudo-C reads base._data and base._owner (fields) for BuffId / AddBuff caster
		_003C_003Ec__DisplayClass1_0 c0 = new _003C_003Ec__DisplayClass1_0();
		c0.owner = owner;
		c0.gridPoint = default(Point);
		Actor target = targets[0];
		if (target != null)
		{
			if (target.MyBattleLine == c0.owner.MyBattleLine)
			{
				_003C_003Ec__DisplayClass1_1 c1 = new _003C_003Ec__DisplayClass1_1();
				c1.CS_0024_003C_003E8__locals1 = c0;
				c1.map = c0.owner.GetBattleMap();
				Vector3 p0 = target.Transform.Position;
				Vector3 p1 = target.Transform.Position;
				Vector3 p2 = target.Transform.Position;
				c1.pos = new Vector3(p0.X, p1.Y, p2.Z);
				for (int i = 0; i < _data.BuffId.Length; i++)
				{
					c0.owner.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(_owner, _data.BuffId[i], 0.0f);
				}
				float interval = BuffConfig.Instance.GetData(_data.BuffId[0]).BuffDuration;
				c0.owner.AddTimer(interval, 1, new OnTime(c1._003CJump_003Eb__0));
			}
		}
	}

	// RVA 0x10F989C
	public JumpSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}

	// @@new JumpSkill: // compiler-generated closures of Jump (RVAs 0x10F988C ctor DisplayClass1_0, 0x10F9894 ctor DisplayClass1_1, 0x10F98A4 DisplayClass1_1.<Jump>b__0)
	// compiler-generated closures of Jump (RVAs 0x10F988C ctor DisplayClass1_0, 0x10F9894 ctor DisplayClass1_1, 0x10F98A4 DisplayClass1_1.<Jump>b__0)
	// PORT-CHECK: skeleton has no closure classes; field names/order assumed from the pseudo-C layout (c0: owner, gridPoint, realPos; c1: map, pos, CS$<>8__locals1)
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public Point gridPoint;

		public Vector3 realPos;

		public _003C_003Ec__DisplayClass1_0()
		{
		}
	}

	private sealed class _003C_003Ec__DisplayClass1_1
	{
		public Map map;

		public Vector3 pos;

		public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass1_1()
		{
		}

		public void _003CJump_003Eb__0()
		{
			if (CS_0024_003C_003E8__locals1.owner == null)
			{
				return;
			}
			if (CS_0024_003C_003E8__locals1.owner.Dead)
			{
				return;
			}
			if (!map.GetUnitValidPosition(pos, ref CS_0024_003C_003E8__locals1.gridPoint))
			{
				return;
			}
			CS_0024_003C_003E8__locals1.realPos = map.GetGridPosition(CS_0024_003C_003E8__locals1.gridPoint.X, CS_0024_003C_003E8__locals1.gridPoint.Y);
			CS_0024_003C_003E8__locals1.owner.Transform.Position = CS_0024_003C_003E8__locals1.realPos;
			CS_0024_003C_003E8__locals1.owner.OnActorChgPositionEvent(CS_0024_003C_003E8__locals1.realPos);
			// the pseudo-C inlines MovementComponent.FreshOccupyGrid() here
			CS_0024_003C_003E8__locals1.owner.GetComponent<MovementComponent>(ComponentType.MovementComponent).FreshOccupyGrid();
		}
	}
	// @@end
}
