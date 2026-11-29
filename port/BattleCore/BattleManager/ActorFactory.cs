using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class ActorFactory
{
	// RVA 0xBE84BC
	public static Actor BuildActor(ActorType type, Vector3 pos, int dataID, int actorID, List<Actor> targets = default, DataBattle battleData = default)
	{
		Actor actor;
		switch (type)
		{
		case ActorType.Creature:
			actor = buildCreature(pos, dataID, battleData);
			break;
		case ActorType.Structure:
			actor = buildStructure(pos, dataID);
			break;
		case ActorType.Projectile:
			actor = buildProjectile(dataID, pos, targets);
			break;
		case ActorType.GeneralSkillActor:
			actor = buildGeneralSkillActor(pos, dataID);
			break;
		case ActorType.totem:
			battleData = null;
			actor = buildCreature(pos, dataID, battleData);
			break;
		case ActorType.GodOfWar:
			actor = buildGodOfWar(pos, dataID, battleData);
			break;
		case ActorType.OpenFOW:
			actor = buildOpenFOW(pos, dataID);
			break;
		default:
			actor = null;
			break;
		}
		// a null actor throws NullReferenceException here, as on the phone
		actor.ActorID = actorID;
		actor.BuildDone();
		return actor;
	}

	// RVA 0xBE93F8
	private static Actor buildOpenFOW(Vector3 pos, int dataID)
	{
		Actor actor = new Actor(pos);
		actor.ActorType = ActorType.OpenFOW;
		actor.DataID = dataID;
		actor.AddComponent(ComponentType.SyncEventComponent, new SyncEventComponent());
		AttriComponent attri = new AttriComponent();
		actor.AddComponent(ComponentType.AttriComponent, attri);
		attri.InitData(dataID, null);
		DataComponent dataComponent = new DataComponent();
		actor.AddComponent(ComponentType.DataComponent, dataComponent);
		dataComponent.SetData(actor.DataID);
		return actor;
	}

	// RVA 0xBE8DB0
	private static Actor buildStructure(Vector3 pos, int dataID)
	{
		Actor actor = new Actor(pos);
		actor.AddComponent(ComponentType.CreatorComponent, new CreatorComponent());
		actor.ActorType = ActorType.Structure;
		actor.DataID = dataID;
		return actor;
	}

	// RVA 0xBE85A8
	private static Actor buildCreature(Vector3 pos, int dataID, DataBattle battleData = default)
	{
		Actor actor = new Actor(pos);
		actor.AddComponent(ComponentType.SyncEventComponent, new SyncEventComponent());
		actor.AddComponent(ComponentType.MovementComponent, new MovementComponent());
		AttriComponent attri = new AttriComponent();
		actor.AddComponent(ComponentType.AttriComponent, attri);
		attri.InitData(dataID, battleData);
		actor.AddComponent(ComponentType.AIComponent, new AIComponent());
		actor.AddComponent(ComponentType.AttackComponent, new AttackComponent());
		actor.AddComponent(ComponentType.NeighbourComponent, new NeighbourComponent());
		actor.AddComponent(ComponentType.SkillComponent, new SkillComponent());
		actor.AddComponent(ComponentType.BuffComponent, new BuffComponent());
		actor.AddComponent(ComponentType.ForcusComponent, new FocusComponent());
		actor.AddComponent(ComponentType.AliveComponent, new AliveComponent());
		actor.DataID = dataID;
		DataComponent dataComponent = new DataComponent();
		actor.AddComponent(ComponentType.DataComponent, dataComponent);
		dataComponent.SetData(actor.DataID);
		actor.ActorType = ActorType.Creature;
		actor.TypeID = 1;
		return actor;
	}

	// RVA 0xBE89B4
	private static Actor buildGodOfWar(Vector3 pos, int dataID, DataBattle battleData = default)
	{
		Actor actor = new Actor(pos);
		actor.ActorType = ActorType.GodOfWar;
		actor.AddComponent(ComponentType.SyncEventComponent, new SyncEventComponent());
		actor.AddComponent(ComponentType.MovementComponent, new MovementComponent());
		AttriComponent attri = new AttriComponent();
		actor.AddComponent(ComponentType.AttriComponent, attri);
		attri.InitData(dataID, battleData);
		actor.AddComponent(ComponentType.AIComponent, new AIComponent());
		actor.AddComponent(ComponentType.AttackComponent, new AttackComponent());
		actor.AddComponent(ComponentType.NeighbourComponent, new NeighbourComponent());
		actor.AddComponent(ComponentType.SkillComponent, new SkillComponent());
		actor.AddComponent(ComponentType.BuffComponent, new BuffComponent());
		actor.AddComponent(ComponentType.ForcusComponent, new FocusComponent());
		actor.AddComponent(ComponentType.AliveComponent, new AliveComponent());
		actor.DataID = dataID;
		DataComponent dataComponent = new DataComponent();
		actor.AddComponent(ComponentType.DataComponent, dataComponent);
		dataComponent.SetData(actor.DataID);
		actor.TypeID = 1;
		return actor;
	}

	// RVA 0xBE8ED4
	private static Actor buildProjectile(int id, Vector3 position, List<Actor> targets = default)
	{
		Actor actor = new Actor(position);
		DataProjectile projectileData = DataBaseConfig<ProjectileConfig>.Instance.GetData(id);
		Projectile projectile;
		switch (projectileData.type)
		{
		case 4:
			projectile = new BounceArrow(id);
			break;
		case 5:
		case 0xb:
			projectile = new NoTargetedProjectile(id);
			break;
		case 7:
			projectile = new AddtionArrow(id);
			break;
		case 8:
			projectile = new BounceCure(id);
			break;
		case 9:
			projectile = new RangeHarm(id);
			break;
		case 10:
			projectile = new SoulLink(id, targets);
			break;
		case 0xc:
			projectile = new TouchHurtArrow(id);
			break;
		default:
			projectile = new TargetedProjectile(id);
			break;
		}
		actor.AddComponent(ComponentType.ProjectComponet, projectile);
		// pseudo-C stores projectile._actor = actor directly (== ActorComponent.SetOwner)
		projectile.SetOwner(actor);
		actor.AddComponent(ComponentType.NeighbourComponent, new NeighbourComponent());
		actor.ActorType = ActorType.Projectile;
		return actor;
	}

	// RVA 0xBE9198
	private static Actor buildGeneralSkillActor(Vector3 pos, int dataID)
	{
		Actor actor = new Actor(pos);
		actor.AddComponent(ComponentType.SyncEventComponent, new SyncEventComponent());
		actor.AddComponent(ComponentType.SkillComponent, new SkillComponent());
		actor.AddComponent(ComponentType.NeighbourComponent, new NeighbourComponent());
		AttriComponent attri = new AttriComponent();
		actor.AddComponent(ComponentType.AttriComponent, attri);
		attri.InitData(dataID, null);
		actor.DataID = dataID;
		DataComponent dataComponent = new DataComponent();
		actor.AddComponent(ComponentType.DataComponent, dataComponent);
		dataComponent.SetData(actor.DataID);
		actor.ActorType = ActorType.GeneralSkillActor;
		return actor;
	}

	// RVA 0xBE97D0
	public static void DeposeActor(Actor actor)
	{
		throw null;
	}

	// RVA 0xBE97D4
	public ActorFactory()
	{
		throw null;
	}
}
