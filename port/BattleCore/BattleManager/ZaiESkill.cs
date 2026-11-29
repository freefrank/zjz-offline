using System.Collections.Generic;

namespace BattleManager;

public class ZaiESkill : SkillBase
{
	// RVA 0xDAFF04
	public override void Excute(params object[] args)
	{
		// the pseudo-C has ZaiE() inlined here (same body, owner = _owner, targets = _skillTargetList)
		List<Actor> targets = _skillTargetList;
		Actor owner = _owner;
		_castCount = _castCount + 1;
		ZaiE(owner, targets);
	}

	// RVA 0xDAFF18
	private void ZaiE(Actor owner, List<Actor> targets)
	{
		DYLog.Log("灾厄杀人回血");
		// PORT-CHECK: loop exit test was lost by the decompiler; assumed i < targets.Count
		for (int i = 0; i < targets.Count; i++)
		{
			Actor t = targets[i];
			if (t != owner)
			{
				AttriComponent tAttri = t.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float harm = _data.AHarmValue;
				tAttri.RecoverHp(-harm, false);
			}
		}
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		float special = _data.SpecialValue;
		if (special == 0.0f)
		{
			return;
		}
		// AttriComponent._actor is the actor that owns the component, i.e. owner
		if (owner.Dead)
		{
			return;
		}
		float shield = attri.Get((AttriType)0x7f);
		if (shield == 0.0f)
		{
			float maxHp = attri.Get((AttriType)2);
			float curHp = attri.Get((AttriType)1);
			float healReduce = attri.Get((AttriType)0xa1);
			float heal = MonoMath.Max((1.0f - healReduce / 100.0f) * special, 0.0f);
			float newHp = MathHelper.Min(curHp + heal, maxHp);
			attri.Set((AttriType)1, newHp);
			attri.Set((AttriType)0x65, (newHp / maxHp) * 100.0f);
			attri.ShareHp(newHp, owner);
			float shareId = attri.Get((AttriType)0x5d);
			if ((int)shareId != 0)
			{
				Actor shareActor = owner.Battle.GetActor((int)shareId);
				if (shareActor != null && !shareActor.Dead)
				{
					float delta = MonoMath.Max(newHp - curHp, 0.0f);
					shareActor.GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(delta, true);
				}
			}
			if (owner.ActorType != ActorType.GodOfWar)
			{
				return;
			}
			MsgDef.SyncEvent hpEv = new MsgDef.SyncEvent();
			hpEv.eventType = 0x31;
			hpEv.id = owner.Player.ID % 2 + 1;
			float hpNow = attri.Get((AttriType)1);
			hpEv.iArg1 = (int)hpNow;
			hpEv.fArg2 = maxHp;
			// inlined List.Add on the frame event list of the sync system
			owner.Battle.SyncSystem.GetBattleEvents().events.Add(hpEv);
			return;
		}
		float hpBefore = attri.Get((AttriType)1);
		if (special < hpBefore)
		{
			attri.Set((AttriType)1, hpBefore - special);
			float maxHp2 = attri.Get((AttriType)2);
			// the pseudo-C writes _attriData[0x65] directly and raises OnActorAttriChgEventHandler when it changed: that is AttriComponent.Set
			attri.Set((AttriType)0x65, ((hpBefore - special) / maxHp2) * 100.0f);
			return;
		}
		attri.Set((AttriType)1, 0.0f);
		attri.Set((AttriType)0x65, 0.0f);
		owner.OnActorDeadEvent(owner, true);
		attri.Set((AttriType)0x7f, 0.0f);
		Actor killer = owner.Player.Target.GeneralSkillActor;
		Actor dead = owner;
		Player rewardPlayer;
		int gold;
		bool reinforce;
		// PORT-CHECK: AttriComponent._myData is private; read through DataComponent.GetData() (AttriComponent.Init assigns _myData from it)
		DataUnit myData = owner.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
		if (owner.Battle.GameMode == (eGameMode)2)
		{
			gold = myData.KillGold;
			float extra = attri.Get((AttriType)0x51);
			gold = gold + (int)extra;
			if (gold < 0)
			{
				gold = gold + 1;
			}
			gold = gold >> 1;
			killer.Player.KillReward(gold, killer, dead, false, false);
			int killerId = killer.Player.ID;
			rewardPlayer = killer.Battle.GetPlayer((killerId + 2) % 4);
			reinforce = true;
		}
		else
		{
			rewardPlayer = killer.Player;
			gold = myData.KillGold;
			float extra = attri.Get((AttriType)0x51);
			gold = gold + (int)extra;
			reinforce = false;
		}
		int goldRate = rewardPlayer.Battle.BattleData.KillGoldRate;
		int roll = killer.Battle.random.Range(0, 99);
		float runeChance = rewardPlayer.MyRuneDic.GetValue(0xd, 0.0f);
		gold = goldRate * gold << ((float)roll < runeChance ? 1 : 0);
		rewardPlayer.ChangeMyGold(gold, (eGoldChange)1);
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x21;
		ev.id = dead.ActorID;
		int argPlayer;
		if (reinforce)
		{
			if (killer == null)
			{
				argPlayer = -1;
			}
			else
			{
				argPlayer = Battle.getReinforcementPlayerID(killer.Player.ID);
			}
		}
		else if (killer == null)
		{
			argPlayer = -1;
		}
		else
		{
			argPlayer = killer.Player.ID;
		}
		ev.iArg1 = argPlayer;
		ev.fArg2 = (float)gold;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = dead.Transform.Position.X;
		ev.pos.vZ = dead.Transform.Position.Z;
		rewardPlayer.Battle.SyncSystem.PushBattleEvent(ev);
		// PORT-CHECK: the original increments Player._totalkill inline (private field); uses the internal helper declared by batch b08
		rewardPlayer.IncTotalKillFromAttri();
	}

	// RVA 0xDB00AC
	public ZaiESkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
