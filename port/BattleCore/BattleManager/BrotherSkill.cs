using System.Collections.Generic;

namespace BattleManager;

public class BrotherSkill : SkillBase
{
	// RVA 0xD36D58
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines Brother here (identical statements, reading _owner / _data)
		Brother(_owner, _skillTargetList, _data);
	}

	// RVA 0xD36D70
	private void Brother(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("召唤哥哥");
		Vector3 pos = owner.Transform.Position;
		Battle battle = owner.Battle;
		Player player = owner.Player;
		int summonID = skillData.SummonID[0];
		int battleLine = owner.MyBattleLine;
		Actor brother = battle.AddActor(ActorType.Creature, pos, player, summonID, battleLine, CreateActorType.Normal);
		owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add((AttriType)0xa2, (float)brother.ActorID);
		// the original inlines AttriComponent.Add(0xa2, ...) on the brother here (read old, add, fire OnActorAttriChgEventHandler if changed)
		brother.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add((AttriType)0xa2, (float)owner.ActorID);
	}

	// RVA 0xD36FB8
	public BrotherSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
