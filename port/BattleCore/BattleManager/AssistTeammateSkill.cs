using System.Collections.Generic;

namespace BattleManager;

public class AssistTeammateSkill : GeneralSkill
{
	private int _remindCount;

	private List<int> selectedPos;

	public int RemindCount
	{
		// RVA 0xBF14DC
		get
		{
			return _remindCount;
		}
	}

	// RVA 0xBF14E4
	public void AddCount()
	{
		int max = 100;
		int.TryParse(ConstConfig.Instance.GetData("assist_teammate_max").value, out max);
		if (_remindCount < max)
		{
			_remindCount = _remindCount + 1;
		}
	}

	// RVA 0xBF159C
	public void ClearSelection()
	{
		// Ghidra's "_remindCount" at this slot is selectedPos (shifted names); inlined List<int>.Clear()
		selectedPos.Clear();
	}

	// RVA 0xBF15FC
	public override bool CheckCondition(params object[] args)
	{
		int arg1;
		if (_remindCount < 1)
		{
			arg1 = 0x1d;
		}
		else
		{
			List<int> sel = selectedPos;
			int placement = (int)args[2];
			if (!sel.Contains(placement))
			{
				Excute(args);
				return true;
			}
			arg1 = 0x1e;
		}
		SendShowLackTips((ResouceLackType)arg1);
		return false;
	}

	// RVA 0xBF16F8
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		int playerID = (int)args[0];
		int placementIndex = (int)args[2];
		DYLog.Warn("援助技能!!!!");
		_owner.Player.Battle.AssistTeammate(placementIndex, playerID);
		_remindCount = _remindCount - 1;
		selectedPos.Add(placementIndex);
	}

	// RVA 0xBF17C8
	private void AssistTeammate(Actor owner, List<Actor> targets, DataSkill skillData, int playerID, int flag)
	{
		DYLog.Warn("援助技能!!!!");
		_owner.Player.Battle.AssistTeammate(flag, playerID);
		_remindCount = _remindCount - 1;
		selectedPos.Add(flag);
	}

	// RVA 0xBF1A8C
	public AssistTeammateSkill()
	{
		_remindCount = 1;
		selectedPos = new List<int>();
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
