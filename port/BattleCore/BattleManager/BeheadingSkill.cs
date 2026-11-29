using System.Collections.Generic;

namespace BattleManager;

public class BeheadingSkill : SkillBase
{
	// RVA 0xD310F0
	public override void Excute(params object[] args)
	{
		_castCount++;
		Beheading(_skillTargetList, _data);
	}

	// RVA 0xD31108
	private void Beheading(List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("大将军斩杀");
		Actor target = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		if (target != null)
		{
			AttriComponent targetAttri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			targetAttri.Set(AttriType.curHp, 0f);
			targetAttri.Set((AttriType)0x65, 0f);
			DataUnit targetData = target.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
			int gold = targetData.KillGold;
			Player rewardPlayer;
			bool is2v2Mid;
			if (_owner.Battle.GameMode == (eGameMode)2)
			{
				float bonus = targetAttri.Get((AttriType)0x51);
				gold = gold + (int)bonus;
				if (gold < 0)
				{
					gold = gold + 1;
				}
				gold = gold >> 1;
				_owner.Player.KillReward(gold, _owner, target, false, false);
				int reinforcementID = Battle.getReinforcementPlayerID(_owner.Player.ID);
				rewardPlayer = _owner.Battle.GetPlayer(reinforcementID);
				is2v2Mid = true;
			}
			else
			{
				rewardPlayer = _owner.Player;
				float bonus2 = targetAttri.Get((AttriType)0x51);
				gold = gold + (int)bonus2;
				is2v2Mid = false;
			}
			rewardPlayer.KillReward(gold, _owner, target, false, is2v2Mid);
			_owner.OnActorKill(target);
			target.OnActorDeadEvent(_owner, true);
			targetAttri.ShareHp(0f, _owner);
		}
		for (int index = 0; index < targets.Count; index++)
		{
			// PORT-CHECK: inner loop condition was dropped by the decompiler; read as j < skillData.BuffId.Length
			for (int j = 0; j < skillData.BuffId.Length; j++)
			{
				targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(_owner, skillData.BuffId[j], 0f);
			}
		}
		_owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add((AttriType)0x57, 1f);
		float rage = _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x57);
		DYLog.Log("怒气：" + Compat.F2S(rage));
	}

	// RVA 0xD31970
	public BeheadingSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
