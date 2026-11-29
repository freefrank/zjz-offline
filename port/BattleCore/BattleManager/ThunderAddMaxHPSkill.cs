using System.Collections.Generic;

namespace BattleManager;

public class ThunderAddMaxHPSkill : SkillBase
{
	// RVA 0xDA5BDC
	public override void Excute(params object[] args)
	{
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("雷霆之怒，全体加血");
		float rate = data.SpecialValue / 100.0f + 1.0f;
		// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < _skillTargetList.Count
		for (int index = 0; index < _skillTargetList.Count; index++)
		{
			Actor a = _skillTargetList[index];
			AttriComponent attri = a.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float maxHp = attri.Get((AttriType)2);
			float hp = attri.Get((AttriType)1);
			attri.Set((AttriType)2, rate * maxHp);
			attri.Set((AttriType)1, rate * hp);
		}
	}

	// RVA 0xDA5BF0
	private void AddHP(List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("雷霆之怒，全体加血");
		float rate = skillData.SpecialValue / 100.0f + 1.0f;
		// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < _skillTargetList.Count (the pseudo-C iterates this._skillTargetList, not the parameter `targets`)
		for (int index = 0; index < _skillTargetList.Count; index++)
		{
			Actor a = _skillTargetList[index];
			AttriComponent attri = a.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float maxHp = attri.Get((AttriType)2);
			float hp = attri.Get((AttriType)1);
			attri.Set((AttriType)2, rate * maxHp);
			attri.Set((AttriType)1, rate * hp);
		}
	}

	// RVA 0xDA5DC4
	public ThunderAddMaxHPSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
