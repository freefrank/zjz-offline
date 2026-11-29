using System.Collections.Generic;

namespace BattleManager;

public class AddFriendHpSkill : SkillBase
{
	// RVA 0xBEF1B0
	public override void Excute(params object[] args)
	{
		_castCount++;
		// PORT-CHECK: Excute inlines AddFriendHp (RVA 0xBEF1C8) with the same body; written as the call (owner arg is unused by AddFriendHp)
		AddFriendHp(_owner, _skillTargetList, _data);
	}

	// RVA 0xBEF310
	public override void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		SkillComponent skillComp = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		SkillBase entry;
		// PORT-CHECK: the pseudo-C reads a Dictionary<int, X> at SkillComponent+0x40 and an X.List<Actor> at X+0x10; read as UnitAllSkills / SkillBase.FriendList (first-declared fields)
		if (skillComp.UnitAllSkills.TryGetValue((int)_data.SpecialValue, out entry))
		{
			Actor best = null;
			int bestMissing = 0;
			// PORT-CHECK: loop bound lost in pseudo-C; read as index < FriendList.Count
			for (int index = 0; index < entry.FriendList.Count; index++)
			{
				if (entry.FriendList[index] != null)
				{
					if (!entry.FriendList[index].Dead)
					{
						Actor cand = entry.FriendList[index];
						AttriComponent ca = cand.GetComponent<AttriComponent>(ComponentType.AttriComponent);
						float cur = ca.Get((AttriType)1);
						float max = ca.Get((AttriType)2);
						if (CheckAttri(entry.FriendList[index], _data.AttriId, _data.CheckCon, _data.AttriValue) && bestMissing <= (int)(max - cur))
						{
							best = entry.FriendList[index];
							bestMissing = (int)(max - cur);
						}
					}
				}
			}
			if (best != null)
			{
				_skillTargetList.Add(best);
			}
		}
	}

	// RVA 0xBEF778
	public bool CheckAttri(Actor aCandidate, int[] attribute, int[] checkCon, float[] checkNum)
	{
		AttriComponent attri = aCandidate.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		for (int i = 0; i < attribute.Length; i++)
		{
			switch (checkCon[i])
			{
				case 0:
					if (attri.Get((AttriType)attribute[i]) != checkNum[i])
					{
						return false;
					}
					break;
				case 1:
					if (attri.Get((AttriType)attribute[i]) <= checkNum[i])
					{
						return false;
					}
					break;
				case 2:
					if (attri.Get((AttriType)attribute[i]) == checkNum[i])
					{
						return false;
					}
					break;
				case -1:
					if (checkNum[i] <= attri.Get((AttriType)attribute[i]))
					{
						return false;
					}
					break;
				default:
					return false;
			}
		}
		return true;
	}

	// RVA 0xBEF1C8
	private void AddFriendHp(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log("兽王帮小伙伴回复。");
		if (targets[0] == null)
		{
			return;
		}
		Actor self = targets[0];
		if (self.Dead)
		{
			return;
		}
		AttriComponent attri = self.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float hp = skillData.AHarmValue;
		if (hp == 0.0f)
		{
			return;
		}
		// PORT-CHECK: original reads attri._actor (protected field of ActorComponent); it is the same actor as targets[0], used here
		if (self.Dead)
		{
			return;
		}
		float fVar26 = attri.Get((AttriType)0x7f);
		if (fVar26 == 0.0f)
		{
			fVar26 = attri.Get((AttriType)2);
			float fVar27 = attri.Get((AttriType)1);
			float fVar28 = attri.Get((AttriType)0xa1);
			hp = MonoMath.Max((1.0f - fVar28 / 100.0f) * hp, 0.0f);
			hp = MathHelper.Min(fVar27 + hp, fVar26);
			attri.Set((AttriType)1, hp);
			attri.Set((AttriType)0x65, (hp / fVar26) * 100.0f);
			attri.ShareHp(hp, self);
			fVar28 = attri.Get((AttriType)0x5d);
			if ((int)fVar28 != 0)
			{
				Actor linked = self.Battle.GetActor((int)fVar28);
				if (linked != null && !linked.Dead)
				{
					hp = MonoMath.Max(hp - fVar27, 0.0f);
					linked.GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(hp, true);
				}
			}
			if (self.ActorType != (ActorType)5)
			{
				return;
			}
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x31;
			ev.id = self.Player.ID % 2 + 1;
			float curHp = attri.Get((AttriType)1);
			ev.iArg1 = (int)curHp;
			ev.fArg2 = fVar26;
			self.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
			return;
		}
		fVar26 = attri.Get((AttriType)1);
		if (hp < fVar26)
		{
			// the original inlines AttriComponent.Set(0x65, ...) here (read old, write, read new, fire OnActorAttriChgEventHandler if changed)
			attri.Set((AttriType)1, fVar26 - hp);
			float maxHpV = attri.Get((AttriType)2);
			attri.Set((AttriType)0x65, ((fVar26 - hp) / maxHpV) * 100.0f);
			return;
		}
		attri.Set((AttriType)1, 0.0f);
		attri.Set((AttriType)0x65, 0.0f);
		self.OnActorDeadEvent(self, true);
		attri.Set((AttriType)0x7f, 0.0f);
		Actor killer = self.Player.Target.GeneralSkillActor;
		Actor deadActor = self;
		Player rewardPlayer;
		int gold;
		bool crowded;
		if (self.Battle.GameMode == eGameMode.Crowded)
		{
			gold = attri.KillGoldOfMyDataAddFriendHp();
			float kg = attri.Get((AttriType)0x51);
			gold = gold + (int)kg;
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
			gold = attri.KillGoldOfMyDataAddFriendHp();
			float kg = attri.Get((AttriType)0x51);
			gold = gold + (int)kg;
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
		// PORT-CHECK: original does _totalkill = _totalkill + 1 on the private Player field; uses the helper added to Player by b08's NEW (IncTotalKillFromAttri)
		rewardPlayer.IncTotalKillFromAttri();
	}

	// RVA 0xBEFE34
	public AddFriendHpSkill()
	{
		// base SkillBase() constructor body is inlined in the pseudo-C (FriendList, _skillTargetList capacity 0x20, _spacialValue = -1)
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
