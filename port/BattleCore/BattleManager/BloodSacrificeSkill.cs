using System.Collections.Generic;

namespace BattleManager;

public class BloodSacrificeSkill : SkillBase
{
	private int _lastrate;

	// RVA 0xD343C8
	public override void Excute(params object[] args)
	{
		List<Actor> targets = _skillTargetList;
		DataSkill data = _data;
		_castCount = _castCount + 1;
		DYLog.Log("法神血祭。");
		if (targets.Count != 0)
		{
			Actor target = targets[0];
			AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float sv = data.SpecialValue;
			float raw = attri.GetRawData((AttriType)8);
			float hpPct = attri.Get((AttriType)0x65);
			int last = _lastrate;
			int rate = (int)((100.0f - hpPct) / 10.0f);
			if (last != rate)
			{
				sv = (sv * raw) / 100.0f;
				attri.Add((AttriType)7, sv * (float)(rate - last));
				last = _lastrate;
				attri.Add((AttriType)8, sv * (float)(rate - last));
				_lastrate = rate;
			}
		}
	}

	// RVA 0xD343E0
	private void BloodSacrifice(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("法神血祭。");
		if (targets.Count != 0)
		{
			Actor target = targets[0];
			AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float sv = skillData.SpecialValue;
			float raw = attri.GetRawData((AttriType)8);
			float hpPct = attri.Get((AttriType)0x65);
			int last = _lastrate;
			int rate = (int)((100.0f - hpPct) / 10.0f);
			if (last != rate)
			{
				sv = (sv * raw) / 100.0f;
				attri.Add((AttriType)7, sv * (float)(rate - last));
				last = _lastrate;
				attri.Add((AttriType)8, sv * (float)(rate - last));
				_lastrate = rate;
			}
		}
	}

	// RVA 0xD345A8
	public BloodSacrificeSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
