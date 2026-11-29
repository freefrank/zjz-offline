using System.Collections.Generic;

namespace BattleManager;

public class BloodWellSkill : SkillBase
{
	private int _lastrate;

	// RVA 0xD345B0
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		Actor owner = _owner;
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float cur = attri.Get((AttriType)0x9f);
		int rate = System.Math.Min(100, (int)(cur / _data.SpecialValue));
		if (rate != _lastrate)
		{
			int attriId = _data.ChangeAttriId[0];
			int last = _lastrate;
			float num = _data.ChangeAttriNum[0];
			attri.Add((AttriType)attriId, num * (float)(rate - last));
			_lastrate = rate;
		}
	}

	// RVA 0xD345C4
	private void BloodWell(List<Actor> targets, DataSkill skillData)
	{
		Actor owner = _owner;
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float cur = attri.Get((AttriType)0x9f);
		// the divisor is this._data.SpecialValue (not skillData's), as in the pseudo-C
		int rate = System.Math.Min(100, (int)(cur / _data.SpecialValue));
		if (rate != _lastrate)
		{
			int attriId = skillData.ChangeAttriId[0];
			int last = _lastrate;
			float num = skillData.ChangeAttriNum[0];
			attri.Add((AttriType)attriId, num * (float)(rate - last));
			_lastrate = rate;
		}
	}

	// RVA 0xD34758
	public BloodWellSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
