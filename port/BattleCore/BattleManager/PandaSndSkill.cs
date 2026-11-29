using System.Collections.Generic;

namespace BattleManager;

public class PandaSndSkill : SkillBase
{
	// RVA 0xD56A70
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		_castCount = _castCount + 1;
		DYLog.Log("日食万钱");
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (attri == null)
		{
			return;
		}
		float playerKey = attri.Get((AttriType)0x4c);
		Battle battle = owner.Battle;
		int add = (int)_data.SpecialValue;
		Player ply;
		// PORT-CHECK: the pseudo-C lost the TryGetValue out variable (shows Player.get_DoubleBreaken on a null pointer); reading it as the looked-up player
		if (battle.PandaTryGetPlayerRaw((int)playerKey, out ply))
		{
			ply.DoubleBreaken = ply.DoubleBreaken + add;
		}
	}

	// RVA 0xD56A84
	private void PandaSnd(Actor owner, List<Actor> targets)
	{
		DYLog.Log("日食万钱");
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (attri == null)
		{
			return;
		}
		float playerKey = attri.Get((AttriType)0x4c);
		Battle battle = owner.Battle;
		int add = (int)_data.SpecialValue;
		Player ply;
		// PORT-CHECK: the pseudo-C lost the TryGetValue out variable (shows Player.get_DoubleBreaken on a null pointer); reading it as the looked-up player
		if (battle.PandaTryGetPlayerRaw((int)playerKey, out ply))
		{
			ply.DoubleBreaken = ply.DoubleBreaken + add;
		}
	}

	// RVA 0xD56B84
	public PandaSndSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
