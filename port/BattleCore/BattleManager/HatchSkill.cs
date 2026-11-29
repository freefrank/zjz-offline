using System.Collections.Generic;

namespace BattleManager;

public class HatchSkill : SkillBase
{
	// RVA 0x10F62D0
	public override void Excute(params object[] args)
	{
		_castCount++;
		Hatch(_owner, _skillTargetList, _data);
	}

	// RVA 0x10F62E8
	private void Hatch(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		_003C_003Ec__DisplayClass1_0 closure = new _003C_003Ec__DisplayClass1_0();
		closure.owner = owner;
		closure.skillData = skillData;
		// uses the skill's own _skillTargetList field, not the targets parameter
		AttriComponent attri = _skillTargetList[0].GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (attri.Get((AttriType)0x3f) == 0f)
		{
			float px = closure.owner.Transform.Position.X;
			float py = closure.owner.Transform.Position.Y;
			float pz = closure.owner.Transform.Position.Z;
			closure.pos = new Vector3(px, py, pz);
			closure.battleLine = closure.owner.MyBattleLine;
			Vector3 back = Vector3.Normalize(closure.owner.Transform.Heading);
			back = -back;
			back = back * 0.9f;
			closure.pos = closure.pos + back;
			if (closure.skillData.EffectTarget != 0)
			{
				closure.owner.OnActorCreateEffectEvent(closure.owner.ActorID, closure.skillData.EffectTarget, closure.pos, 1f);
			}
			Actor skillActor = closure.owner.Player.GeneralSkillActor;
			OnTime task = new OnTime(closure._003CHatch_003Eb__0);
			skillActor.AddTimer(4.1f, 1, task);
		}
	}

	// RVA 0x10F66D4
	public HatchSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new HatchSkill: // compiler-generated closure of Hatch (RVAs 0x10F66CC .ctor, 0x10F66DC b__0); not in the skeleton
	// compiler-generated closure of Hatch (RVAs 0x10F66CC .ctor, 0x10F66DC b__0); not in the skeleton
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Actor owner;

		public Vector3 pos;

		public DataSkill skillData;

		public int battleLine;

		// RVA 0x10F66CC
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		// RVA 0x10F66DC
		public void _003CHatch_003Eb__0()
		{
			int roll = owner.Battle.random.Range(0, 100);
			if (roll > 0x32)
			{
				owner.Battle.AddActor(ActorType.Creature, pos, owner.Player, skillData.SummonID[0], battleLine, (CreateActorType)0);
			}
			// the second call is a tail call into Battle.AddActor (its body shows up inlined in the pseudo-C)
			owner.Battle.AddActor(ActorType.Creature, pos, owner.Player, skillData.SummonID[0], battleLine, (CreateActorType)0);
		}
	}
	// @@end
}
