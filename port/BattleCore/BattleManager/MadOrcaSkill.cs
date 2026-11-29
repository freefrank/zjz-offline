using System.Collections.Generic;

namespace BattleManager;

public class MadOrcaSkill : SkillBase
{
	private int _lastrate;

	// RVA 0x10FA710
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		if (_skillTargetList.Count != 0)
		{
			Actor target = _skillTargetList[0];
			AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float cur = attri.Get((AttriType)0x65);
			int rate = (int)((100f - cur) / 10f);
			if (_lastrate != rate)
			{
				int attriId = _data.ChangeAttriId[0];
				int last = _lastrate;
				float num = _data.ChangeAttriNum[0];
				attri.Add((AttriType)attriId, num * (float)(rate - last));
				_lastrate = rate;
			}
		}
	}

	// RVA 0x10FA728
	private void MadOrca(List<Actor> targets, DataSkill skillData)
	{
		if (targets.Count != 0)
		{
			Actor target = targets[0];
			AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float cur = attri.Get((AttriType)0x65);
			int rate = (int)((100f - cur) / 10f);
			if (_lastrate != rate)
			{
				int attriId = skillData.ChangeAttriId[0];
				int last = _lastrate;
				float num = skillData.ChangeAttriNum[0];
				attri.Add((AttriType)attriId, num * (float)(rate - last));
				_lastrate = rate;
			}
		}
	}

	// RVA 0x10FA8C8
	public MadOrcaSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
