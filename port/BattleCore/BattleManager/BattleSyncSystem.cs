using MsgDef;

namespace BattleManager;

public class BattleSyncSystem : BaseSystem
{
	private SyncFrameEvent _frameEvents;

	// RVA 0xD2DD0C
	public override void Init(Battle battle)
	{
		_battle = battle;
		// PORT-CHECK: delegate constructor args were dropped by the decompile; read as new BattleTickEventHandler(this.Update) combined into battle.BattleTickEvent (same as BaseSystem.Init)
		battle.BattleTickEvent += new BattleTickEventHandler(Update);
	}

	// RVA 0xD2DD14
	public void PushBattleEvent(SyncEvent syncEvent)
	{
		_frameEvents.events.Add(syncEvent);
	}

	// RVA 0xD2DD9C
	public SyncFrameEvent GetBattleEvents()
	{
		return _frameEvents;
	}

	// RVA 0xD2DDA4
	public void ClearBattleEvent()
	{
		_frameEvents.events.Clear();
	}

	// RVA 0xD2DE1C
	public SyncBattleState GetCurrentBattleState(int playerID)
	{
		Battle battle = _battle;
		SyncBattleState state = new SyncBattleState();
		Player localPlayer = battle.GetPlayer(playerID);
		state.group = localPlayer.ID;
		state.fight_id = _battle.FightID;
		System.Collections.Generic.List<BattleLine> lines = _battle.BattleLines;
		for (int li = 0; li < lines.Count; li++)
		{
			int line = (int)lines[li];
			for (int g = 1; g <= 2; g++)
			{
				System.Collections.Generic.List<Actor> lineActors = battle.GetBattleLineActors(line, (GroupDef)g);
				System.Collections.Generic.List<SyncActorState> syncActors = state.syncActors;
				foreach (Actor actor in lineActors)
				{
					if (actor.Dead)
					{
						continue;
					}
					MovementComponent move = actor.GetComponent<MovementComponent>(ComponentType.MovementComponent);
					AttriComponent attri = actor.GetComponent<AttriComponent>(ComponentType.AttriComponent);
					BuffComponent buff = actor.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					SyncActorState s = new SyncActorState();
					s.actorState = (int)actor.CurrentState;
					if (move == null)
					{
						s.moveState = 0;
					}
					else
					{
						s.moveState = (int)move.CurrentMovingStatus;
						s.waypoint = move.CurrentWaypoint.ToMsgVector();
					}
					s.position = actor.Transform.Position.ToMsgVector();
					s.heading = actor.Transform.Heading.ToMsgVector();
					s.hp = (int)attri.Get((AttriType)1);
					s.maxHP = (int)attri.Get((AttriType)2);
					s.speed = attri.Get((AttriType)0x11);
					s.hide = attri.Get((AttriType)0x35);
					float atkSpeedRate = attri.Get((AttriType)0x6d);
					if (atkSpeedRate <= -90.0f)
					{
						atkSpeedRate = -90.0f;
					}
					s.atkSpeedRate = atkSpeedRate;
					s.defNum = attri.Get((AttriType)0x12);
					s.atkRate = attri.Get((AttriType)0x6b);
					s.maxAtk = attri.Get((AttriType)8);
					s.defNumRate = attri.Get((AttriType)0x76);
					s.actorID = actor.ActorID;
					s.typeID = actor.DataID;
					s.group = (int)actor.Player.MyGroup | ((int)actor.CreateActorType << 3);
					s.battleLine = actor.MyBattleLine;
					if (buff != null)
					{
						foreach (BuffBase b in buff.BuffList)
						{
							s.buffList.Add(b.ID);
						}
					}
					syncActors.Add(s);
				}
			}
		}
		foreach (Actor actor in battle.GetMagicActors())
		{
			if (actor.Dead)
			{
				continue;
			}
			SyncActorState s = new SyncActorState();
			s.actorState = (int)actor.CurrentState;
			s.position = actor.Transform.Position.ToMsgVector();
			s.heading = actor.Transform.Heading.ToMsgVector();
			s.waypoint = new MsgDef.Vector3();
			s.actorID = actor.ActorID;
			s.typeID = actor.DataID;
			s.group = (int)actor.Player.MyGroup;
			s.battleLine = actor.MyBattleLine;
			state.syncActors.Add(s);
		}
		System.Collections.Generic.List<SyncBuilding> syncBuildings = state.syncBuildings;
		// PORT-CHECK: the decompile lost the current-player variable of the Left/Right player loops; read as foreach (Player p in LeftPlayers/RightPlayers) over p.Buildings then p.ReinBuildings
		foreach (Player p in _battle.LeftPlayers)
		{
			foreach (System.Collections.Generic.KeyValuePair<int, Actor> kv in p.Buildings)
			{
				Actor a = kv.Value;
				int pid = a.Player.ID;
				int pid2 = a.Player.ID;
				SyncBuilding sb = new SyncBuilding();
				sb.buildingID = a.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
				sb.pos = a.Transform.Position.ToMsgVector();
				sb.index = kv.Key;
				sb.group = pid2 | (pid << 2);
				syncBuildings.Add(sb);
			}
			foreach (System.Collections.Generic.KeyValuePair<int, Actor> kv in p.ReinBuildings)
			{
				Actor a = kv.Value;
				int pid = Battle.getReinforcementPlayerID(a.Player.ID);
				int pid2 = a.Player.ID;
				SyncBuilding sb = new SyncBuilding();
				sb.buildingID = a.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
				sb.pos = a.Transform.Position.ToMsgVector();
				sb.index = kv.Key;
				sb.group = pid2 | (pid << 2);
				syncBuildings.Add(sb);
			}
		}
		foreach (Player p in _battle.RightPlayers)
		{
			foreach (System.Collections.Generic.KeyValuePair<int, Actor> kv in p.Buildings)
			{
				Actor a = kv.Value;
				int pid = a.Player.ID;
				int pid2 = a.Player.ID;
				SyncBuilding sb = new SyncBuilding();
				sb.buildingID = a.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
				sb.pos = a.Transform.Position.ToMsgVector();
				sb.index = kv.Key;
				sb.group = pid2 | (pid << 2);
				syncBuildings.Add(sb);
			}
			foreach (System.Collections.Generic.KeyValuePair<int, Actor> kv in p.ReinBuildings)
			{
				Actor a = kv.Value;
				int pid = Battle.getReinforcementPlayerID(a.Player.ID);
				int pid2 = a.Player.ID;
				SyncBuilding sb = new SyncBuilding();
				sb.buildingID = a.GetComponent<CreatorComponent>(ComponentType.CreatorComponent).BuildUnitID;
				sb.pos = a.Transform.Position.ToMsgVector();
				sb.index = kv.Key;
				sb.group = pid2 | (pid << 2);
				syncBuildings.Add(sb);
			}
		}
		state.goldCount = localPlayer.MyGold;
		state.productivityCount = localPlayer.MyProductivity;
		state.frameCount = battle.FrameCount;
		System.Collections.Generic.List<int> cards = localPlayer.CurrentBuildingCards;
		for (int ci = 0; ci < cards.Count; ci++)
		{
			state.card_list.Add(cards[ci]);
		}
		SkillComponent skillComp = localPlayer.GeneralSkillActor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		foreach (System.Collections.Generic.KeyValuePair<int, SkillBase> kv in skillComp.UnitAllSkills)
		{
			SkillData sd = new SkillData();
			sd.id = kv.Key;
			sd.cool_time = kv.Value.GetCurCD();
			sd.args = kv.Value.SkillLevel + kv.Value.MagicBottonIndex * 10;
			if (sd.id == 0xaae6e)
			{
				PridictionSkill ps = (PridictionSkill)kv.Value;
				sd.args = ps.RemindCount + ps.PredictionIndex * 10;
				sd.cool_time = ps.PredictionCD;
			}
			if (sd.id == 0xaae72)
			{
				UnionPridictionSkill ups = (UnionPridictionSkill)kv.Value;
				sd.args = ups.RemindCount + ups.PredictionIndex * 10;
				sd.cool_time = ups.PredictionCD;
			}
			if (sd.id == 0xaae63 || sd.id == 0xaae64)
			{
				sd.args = kv.Value.GetCastCount();
			}
			state.skill_list.Add(sd);
		}
		return state;
	}

	// RVA 0xD306E4
	public BattleSyncSystem()
	{
		_frameEvents = new SyncFrameEvent();
	}
}
