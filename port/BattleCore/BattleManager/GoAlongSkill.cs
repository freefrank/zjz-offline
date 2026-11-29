using System.Collections.Generic;

namespace BattleManager;

public class GoAlongSkill : SkillBase
{
	// RVA 0x10F4EC8
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		GoAlong(_owner, _skillTargetList);
	}

	// RVA 0x10F4EDC
	private void GoAlong(Actor owner, List<Actor> targets)
	{
		float special = _data.SpecialValue;
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		uint attriType = (uint)_data.ChangeAttriId[0];
		int mod = (int)special + 1;
		float value = _data.ChangeAttriNum[0];
		// PORT-CHECK: decompiler shows castCount == (castCount / mod) * mod, i.e. castCount % mod == 0 (zero divisor handled by exception path)
		if (_castCount % mod == 0)
		{
			value = -(value * _data.SpecialValue);
		}
		// the rest is AttriComponent.Add inlined (identical body)
		attri.Add((AttriType)attriType, value);
	}

	// RVA 0x10F5058
	public GoAlongSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
