using System.Collections.Generic;

namespace BattleManager;

public class AddMaxHpSkill : SkillBase
{
	// RVA 0xBEFE3C
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// the original inlines AddMaxHp here (identical statements, reading _owner / _data)
		AddMaxHp(_owner, _skillTargetList, _data);
	}

	// RVA 0xBEFE54
	private void AddMaxHp(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("堆肉肉");
		int structureCount = _owner.Player.StructureNum.GetValue(0x6c5, 0);
		if (4 < structureCount)
		{
			structureCount = 5;
		}
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float maxHp = attri.Get((AttriType)2);
		float addValue = ((maxHp * skillData.ChangeAttriNum[0]) / 100f) * (float)structureCount;
		attri.Add((AttriType)2, addValue);
		// the original inlines AttriComponent.Add(1, addValue) here (read old, add, fire OnActorAttriChgEventHandler if changed)
		attri.Add((AttriType)1, addValue);
	}

	// RVA 0xBF034C
	public AddMaxHpSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
