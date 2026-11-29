using System.Collections.Generic;

namespace BattleManager;

public class SummonHellFireSkill : SkillBase
{
	// RVA 0x1134AF8
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		DYLog.Log("召唤地狱火");
		SummonHellFire(_owner, _skillTargetList);
	}

	// RVA 0x1134B60
	private void SummonHellFire(Actor owner, List<Actor> targets)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.owner = owner;
		closure.__4__this = this;
		closure.pos = closure.owner.Transform.Position + closure.owner.Transform.Heading * _data.SummonPosition[0];
		closure.owner.OnActorCreateEffectEvent(closure.owner.ActorID, (int)_data.SpecialValue, closure.pos, -1.0f);
		OnTime task = new OnTime(closure._003CSummonHellFire_003Eb__0);
		// PORT-CHECK: the pseudo-C inlines TimerSystem.AddTimer (new Timer(1.0f, 1, _timeSinceStart, task, owner) + _timerList.Add); Battle taken from the owner (vtable[6].methodPtr misread of Actor._battle)
		closure.owner.Battle.TimerSystem.AddTimer(1.0f, 1, task, closure.owner);
	}

	// RVA 0x1130E78
	public SummonHellFireSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}

	// @@new SummonHellFireSkill: // compiler-generated closure of SummonHellFire (RVAs 0x1134E90 ctor, 0x1134E98 b__0)
	// compiler-generated closure of SummonHellFire (RVAs 0x1134E90 ctor, 0x1134E98 b__0)
	// PORT-CHECK: skeleton has no closure class; fields named from the b__0 body (owner, pos, __4__this)
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public Vector3 pos;

		public SummonHellFireSkill __4__this;

		// RVA 0x1134E90 (.ctor)
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x1134E98
		public void _003CSummonHellFire_003Eb__0()
		{
			Battle battle = owner.Battle;
			Vector3 p = pos;
			Player player = owner.Player;
			int summonID = __4__this._data.SummonID[0];
			int key = owner.MyBattleLine;
			float radius = DataBaseConfig<UnitConfig>.Instance.GetData(summonID).CollisionRadius / 100.0f;
			Map map = battle.GetBattleMaps()[key];
			Point grid = default(Point);
			if (radius <= 0.0f)
			{
				grid = map.GetGridByPosition(p);
			}
			else
			{
				if (!map.GetUnitValidPosition(p, ref grid))
				{
					return;
				}
			}
			Vector3 gridPos = map.GetGridPosition(grid.X, grid.Y);
			int actorID = battle.HF_NextActorIdRaw();
			DataBattle battleData = player.Battle.BattleData;
			Actor actor = ActorFactory.BuildActor((ActorType)0, gridPos, summonID, actorID, null, battleData);
			actor.SetBattleLine(key);
			actor.Player = player;
			actor.Transform.Position = gridPos;
			actor.Transform.SetRadius(radius);
			actor.Init();
			SkillComponent skillComp = actor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
			if (skillComp != null)
			{
				skillComp.RealPos = pos;
			}
			battle.HF_RegisterActor(key, player, actor);
			actor.CreateActorType = (CreateActorType)0;
			actor.OnActorAppear();
			int[] ids = new int[actor.Player.PassiveSkillID.Count];
			int n = 0;
			foreach (KeyValuePair<int, int> kv in actor.Player.PassiveSkillID)
			{
				ids[n] = kv.Key;
				n++;
			}
			// PORT-CHECK: loop exit test lost by the decompiler; the PassiveSkillID.Count call at the loop head suggests i < Count
			for (int i = 0; i < actor.Player.PassiveSkillID.Count; i++)
			{
				actor.GetComponent<SkillComponent>(ComponentType.SkillComponent).AddPassiveSkills(ids[i]);
			}
		}
	}
	// @@end
}
