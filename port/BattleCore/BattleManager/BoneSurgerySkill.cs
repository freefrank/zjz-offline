using System.Collections.Generic;

namespace BattleManager;

public class BoneSurgerySkill : GeneralSkill
{
	// RVA 0xD34760
	public override void Excute(params object[] args)
	{
		_castCount++;
		BoneSurgery(_owner, _skillTargetList, _data);
	}

	// RVA 0xD34778
	private void BoneSurgery(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("这才是真的献祭啊，我不服。。。。");
		// PORT-CHECK: loop exit test was lost in the decompile (while(true)); assumed index < targets.Count (Count is re-read every iteration)
		for (int i = 0; i < targets.Count; i++)
		{
			Actor t = targets[i];
			t.OnActorBuryEvent(owner);
			if (skillData.EffectTarget != 0)
			{
				t.OnActorCreateEffectEvent(t.ActorID, skillData.EffectTarget, t.Transform.Position, 0f);
			}
		}
		Actor gow;
		if ((int)owner.Player.MyGroup == 1)
		{
			gow = owner.Battle.LeftGOW;
		}
		else
		{
			gow = owner.Battle.RightGOW;
		}
		AttriComponent gowAttri = gow.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float harm = skillData.AHarmValue;
		harm = harm * (float)targets.Count;
		if (harm == 0.0f)
		{
			return;
		}
		// the pseudo-C reads gowAttri._actor (protected in ActorComponent); that is gow
		if (gow.Dead)
		{
			return;
		}
		float shield = gowAttri.Get((AttriType)0x7f);
		if (shield == 0.0f)
		{
			float maxHp = gowAttri.Get((AttriType)2);
			float curHp = gowAttri.Get((AttriType)1);
			float healRate = gowAttri.Get((AttriType)0xa1);
			harm = MonoMath.Max((1.0f - (healRate / 100.0f)) * harm, 0.0f);
			harm = MathHelper.Min(curHp + harm, maxHp);
			gowAttri.Set((AttriType)1, harm);
			gowAttri.Set((AttriType)0x65, (harm / maxHp) * 100.0f);
			gowAttri.ShareHp(harm, gow);
			float linkId = gowAttri.Get((AttriType)0x5d);
			if ((int)linkId != 0)
			{
				Actor linked = gow.Battle.GetActor((int)linkId);
				if (linked != null && !linked.Dead)
				{
					harm = MonoMath.Max(harm - curHp, 0.0f);
					linked.GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(harm, true);
				}
			}
			if (gow.ActorType != (ActorType)5)
			{
				return;
			}
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x31;
			ev.id = gow.Player.ID % 2 + 1;
			harm = gowAttri.Get((AttriType)1);
			ev.iArg1 = (int)harm;
			ev.fArg2 = maxHp;
			gow.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
			return;
		}
		float hpNow = gowAttri.Get((AttriType)1);
		if (harm < hpNow)
		{
			gowAttri.Set((AttriType)1, hpNow - harm);
			float maxHp2 = gowAttri.Get((AttriType)2);
			// the pseudo-C inlines Set(0x65, ...) (raw write plus change event when the value moved), identical to AttriComponent.Set
			gowAttri.Set((AttriType)0x65, ((hpNow - harm) / maxHp2) * 100.0f);
			return;
		}
		gowAttri.Set((AttriType)1, 0.0f);
		gowAttri.Set((AttriType)0x65, 0.0f);
		gow.OnActorDeadEvent(gow, true);
		gowAttri.Set((AttriType)0x7f, 0.0f);
		Actor killer = gow.Player.Target.GeneralSkillActor;
		Actor deadActor = gow;
		Player rewardPlayer;
		int gold;
		bool crowded;
		if (gow.Battle.GameMode == eGameMode.Crowded)
		{
			// PORT-CHECK: AttriComponent._myData (private) is read through DataComponent.GetData(), as in the Beheaded port
			gold = gow.GetComponent<DataComponent>(ComponentType.DataComponent).GetData().KillGold;
			float bonus = gowAttri.Get((AttriType)0x51);
			gold = gold + (int)bonus;
			if (gold < 0)
			{
				gold = gold + 1;
			}
			gold = gold >> 1;
			killer.Player.KillReward(gold, killer, deadActor, false, false);
			int pid = killer.Player.ID;
			rewardPlayer = killer.Battle.GetPlayer((pid + 2) % 4);
			crowded = true;
		}
		else
		{
			rewardPlayer = killer.Player;
			gold = gow.GetComponent<DataComponent>(ComponentType.DataComponent).GetData().KillGold;
			float bonus2 = gowAttri.Get((AttriType)0x51);
			gold = gold + (int)bonus2;
			crowded = false;
		}
		int killGoldRate = rewardPlayer.Battle.BattleData.KillGoldRate;
		int rnd = killer.Battle.random.Range(0, 99);
		float runeChance = rewardPlayer.MyRuneDic.GetValue(0xd, 0.0f);
		gold = (killGoldRate * gold) << (((float)rnd < runeChance) ? 1 : 0);
		rewardPlayer.ChangeMyGold(gold, eGoldChange.KillUnit);
		MsgDef.SyncEvent kev = new MsgDef.SyncEvent();
		kev.eventType = 0x21;
		kev.id = deadActor.ActorID;
		int arg1;
		if (crowded)
		{
			if (killer == null)
			{
				arg1 = -1;
			}
			else
			{
				arg1 = Battle.getReinforcementPlayerID(killer.Player.ID);
			}
		}
		else if (killer == null)
		{
			arg1 = -1;
		}
		else
		{
			arg1 = killer.Player.ID;
		}
		kev.iArg1 = arg1;
		kev.fArg2 = (float)gold;
		kev.pos = new MsgDef.Vector3();
		Vector3 deadPos = deadActor.Transform.Position;
		kev.pos.vX = deadPos.X;
		deadPos = deadActor.Transform.Position;
		kev.pos.vZ = deadPos.Z;
		rewardPlayer.Battle.SyncSystem.PushBattleEvent(kev);
		// PORT-CHECK: _totalkill is private in Player; uses Player.IncTotalKillFromAttri declared by the b08 snippet (NEW Player)
		rewardPlayer.IncTotalKillFromAttri();
	}

	// RVA 0xD34A18
	public BoneSurgerySkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
