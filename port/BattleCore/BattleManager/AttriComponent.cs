using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BattleManager;

public class AttriComponent : ActorComponent
{
	private class IntFloat
	{
		public int k;

		public float v;

		// RVA 0xBF4FDC
		public IntFloat(int k, float v)
		{
			// extra (not in batch b08's list, no other batch owns it): nested IntFloat ctor needed by AddTmpAttris
			this.k = k;
			this.v = v;
		}
	}

	protected float[] _attriData;

	protected float[] _rawData;

	private List<IntFloat> _tmpAtriList;

	private DamageResult _dmgResult;

	private DataUnit _myData;

	public Dictionary<int, List<Actor>> linkActors;

	public float linkPercent;

	public List<Actor> SisterActors;

	public float SisterPercent;

	// RVA 0xBF4498
	public override void Init()
	{
		ActorUnderAttackEventHandler h1 = new ActorUnderAttackEventHandler(OnActorUnderAttackEvent);
		_actor.ActorUnderAttackEvent += h1;
		ActorBreakoutEventHandler h2 = new ActorBreakoutEventHandler(OnActorBreakoutEvent);
		_actor.ActorBreakoutEvent += h2;
		ActorBuildDoneEventHandler h3 = new ActorBuildDoneEventHandler(OnActorBuildDoneEvent);
		_actor.ActorBuildDoneEvent += h3;
		// PORT-CHECK: the OnTime delegate construction is not shown in the decompile (ctor args dropped); assumed PerSecond (1s interval, 0xe10 = 3600 ticks)
		OnTime task = new OnTime(PerSecond);
		_actor.AddTimer(1.0f, 0xe10, task);
		_myData = _actor.GetComponent<DataComponent>(ComponentType.DataComponent).GetData();
	}

	// RVA 0xBEF6A4
	public float Get(AttriType eType)
	{
		float fVar4;
		if ((int)eType == 0x11)
		{
			fVar4 = Get((AttriType)0x75);
			bool bVar1 = false;
			if ((-200.0f < fVar4) && !float.IsNaN(fVar4))
			{
				bVar1 = fVar4 < -90.0f;
			}
			float fVar5 = -90.0f;
			if (!bVar1)
			{
				fVar5 = fVar4;
			}
			fVar4 = 0.0f;
			if (-100.0f < fVar5)
			{
				fVar4 = GetRawData((AttriType)0x11);
				fVar4 = (fVar5 * 0.01f + 1.0f) * fVar4;
			}
		}
		else
		{
			fVar4 = _attriData[(int)eType];
		}
		return fVar4;
	}

	// RVA 0xBF1060
	public float Set(AttriType eType, float value)
	{
		float fVar4 = _attriData[(int)eType];
		_attriData[(int)eType] = value;
		float resultValue = _attriData[(int)eType];
		if (fVar4 != resultValue)
		{
			_actor.OnActorAttriChgEventHandler(eType, resultValue);
		}
		return resultValue;
	}

	// RVA 0xBEFFEC
	public float Add(AttriType eType, float value)
	{
		if (((int)eType == 0x34) && (value == 1.0f))
		{
			// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < BuffList.Count; slot 7 of BuffBase = OnBuffVanish
			List<BuffBase> buffList = _actor.GetComponent<BuffComponent>(ComponentType.BuffComponent).BuffList;
			for (int index = 0; index < buffList.Count; index++)
			{
				BuffBase buff = buffList[index];
				DataBuff buffData = BuffConfig.Instance.GetData(buff.ID);
				if (buffData.CanDispel)
				{
					buffList[index].OnBuffVanish();
				}
			}
		}
		float fVar10 = _attriData[(int)eType];
		if ((int)eType == 0xf)
		{
			if (value <= 0.0f)
			{
				if (0.0f <= value)
				{
					_attriData[0xf] = 1.0f;
				}
				else
				{
					// FP-ORDER: items[0xf] / (value * -0.01f)
					_attriData[0xf] = _attriData[0xf] / (value * -0.01f);
				}
			}
			else
			{
				_attriData[0xf] = value * 0.01f * _attriData[0xf];
			}
		}
		else
		{
			_attriData[(int)eType] = _attriData[(int)eType] + value;
		}
		float fVar9 = _attriData[(int)eType];
		if (fVar9 != fVar10)
		{
			_actor.OnActorAttriChgEventHandler(eType, fVar9);
		}
		return fVar9;
	}

	// RVA 0xBF08F4
	public void ShareHp(float targetHp, Actor caster)
	{
		float fVar24 = Get((AttriType)0xa2);
		if ((int)fVar24 < 1)
		{
			return;
		}
		Actor target = _actor.Battle.GetActor((int)fVar24);
		if (target == null)
		{
			return;
		}
		if (target.Dead)
		{
			return;
		}
		AttriComponent targetAttri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		targetAttri.Set((AttriType)1, targetHp);
		fVar24 = targetAttri.Get((AttriType)2);
		targetAttri.Set((AttriType)0x65, (targetHp / fVar24) * 100.0f);
		if (0.0f < targetHp)
		{
			return;
		}
		caster.OnActorKill(target);
		if (target.Dead)
		{
			return;
		}
		// PORT-CHECK: the decompile inlines Actor.OnActorDeadEvent(caster) here (ActorDeadEvent/ActorAfterDeadEvent invoke, _dead = true, _currentState = Dead, virtual Destroy; or the Bury branch when Get(0x52) != 0); those events/fields are private in Actor so the call is used
		target.OnActorDeadEvent(caster);
	}

	// RVA 0xBF4AA0
	public void SubHp(float hp)
	{
		float fVar20 = Get((AttriType)1);
		if (hp < fVar20)
		{
			Set((AttriType)1, fVar20 - hp);
			float maxHp = Get((AttriType)2);
			float oldPct = _attriData[0x65];
			_attriData[0x65] = ((fVar20 - hp) / maxHp) * 100.0f;
			float newPct = _attriData[0x65];
			if (oldPct != newPct)
			{
				_actor.OnActorAttriChgEventHandler((AttriType)0x65, newPct);
			}
			return;
		}
		Set((AttriType)1, 0.0f);
		Set((AttriType)0x65, 0.0f);
		_actor.OnActorDeadEvent(_actor, true);
		Set((AttriType)0x7f, 0.0f);
		Actor killer = _actor.Player.Target.GeneralSkillActor;
		Actor deadActor = _actor;
		Player rewardPlayer;
		int gold;
		bool crowded;
		if (_actor.Battle.GameMode == eGameMode.Crowded)
		{
			gold = _myData.KillGold;
			float extra = Get((AttriType)0x51);
			gold = gold + (int)extra;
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
			gold = _myData.KillGold;
			float extra = Get((AttriType)0x51);
			gold = gold + (int)extra;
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
		// PORT-CHECK: original does _totalkill = _totalkill + 1 on the private Player field; helper added to Player via NEW (b08)
		rewardPlayer.IncTotalKillFromAttri();
	}

	// RVA 0xBF4E84
	public void AddTmpAttris(int[] eType, float[] values)
	{
		DYLog.Log("attTmpAttris");
		for (int i = 0; i < eType.Length; i++)
		{
			int t = eType[i];
			float value = values[i];
			Add((AttriType)t, value);
			_tmpAtriList.Add(new IntFloat(t, value));
		}
	}

	// RVA 0xBF37C4
	public void SubTmpAtkAttris()
	{
		if (_tmpAtriList.Count > 0)
		{
			// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < _tmpAtriList.Count
			for (int index = 0; index < _tmpAtriList.Count; index++)
			{
				IntFloat item = _tmpAtriList[index];
				int eType = item.k;
				if ((eType < 0x1f) || ((uint)(eType - 0x65) < 0x1eu))
				{
					Add((AttriType)eType, -item.v);
					_tmpAtriList.Remove(item);
					index = index - 1;
				}
			}
		}
	}

	// RVA 0xBF5018
	public void SubTmpDefAttris()
	{
		if (_tmpAtriList.Count > 0)
		{
			// PORT-CHECK: loop exit test was optimised away in the decompile; assumed index < _tmpAtriList.Count
			for (int index = 0; index < _tmpAtriList.Count; index++)
			{
				IntFloat item = _tmpAtriList[index];
				int eType = item.k;
				if ((0x1e < eType) && (0x1eu < (uint)(eType - 100)))
				{
					Add((AttriType)eType, -item.v);
					_tmpAtriList.Remove(item);
					index = index - 1;
				}
			}
		}
	}

	// RVA 0xBF5154
	private void PerSecond()
	{
		float fVar4 = Get((AttriType)3);
		RecoverHp(fVar4, false);
		fVar4 = Get((AttriType)6);
		if (fVar4 == 0.0f)
		{
			return;
		}
		float value2 = Get((AttriType)5);
		float fVar5 = Get((AttriType)4);
		fVar4 = MathHelper.Min(fVar5 + fVar4, value2);
		Set((AttriType)4, fVar4);
		fVar5 = _attriData[0x68];
		_attriData[0x68] = (fVar4 / value2) * 100.0f;
		fVar4 = _attriData[0x68];
		if (fVar5 != fVar4)
		{
			_actor.OnActorAttriChgEventHandler((AttriType)0x68, fVar4);
		}
	}

	// RVA 0xBEFA7C
	public void RecoverHp(float hp, bool isJiban = false)
	{
		if (hp == 0.0f)
		{
			return;
		}
		if (_actor.Dead)
		{
			return;
		}
		float fVar25 = Get((AttriType)0x7f);
		if (fVar25 == 0.0f)
		{
			fVar25 = Get((AttriType)2);
			float fVar26 = Get((AttriType)1);
			float fVar27 = Get((AttriType)0xa1);
			fVar27 = MonoMath.Max((1.0f - fVar27 / 100.0f) * hp, 0.0f);
			fVar27 = MathHelper.Min(fVar26 + fVar27, fVar25);
			Set((AttriType)1, fVar27);
			Set((AttriType)0x65, (fVar27 / fVar25) * 100.0f);
			ShareHp(fVar27, _actor);
			float fVar28 = Get((AttriType)0x5d);
			if (((int)fVar28 != 0) && !isJiban)
			{
				Actor linked = _actor.Battle.GetActor((int)fVar28);
				if (linked != null && !linked.Dead)
				{
					fVar26 = MonoMath.Max(fVar27 - fVar26, 0.0f);
					linked.GetComponent<AttriComponent>(ComponentType.AttriComponent).RecoverHp(fVar26, true);
				}
			}
			if (_actor.ActorType != (ActorType)5)
			{
				return;
			}
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x31;
			ev.id = _actor.Player.ID % 2 + 1;
			fVar26 = Get((AttriType)1);
			ev.iArg1 = (int)fVar26;
			ev.fArg2 = fVar25;
			_actor.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
			return;
		}
		fVar25 = Get((AttriType)1);
		if (hp < fVar25)
		{
			Set((AttriType)1, fVar25 - hp);
			float maxHp = Get((AttriType)2);
			float oldPct = _attriData[0x65];
			_attriData[0x65] = ((fVar25 - hp) / maxHp) * 100.0f;
			float newPct = _attriData[0x65];
			if (oldPct != newPct)
			{
				_actor.OnActorAttriChgEventHandler((AttriType)0x65, newPct);
			}
			return;
		}
		Set((AttriType)1, 0.0f);
		Set((AttriType)0x65, 0.0f);
		_actor.OnActorDeadEvent(_actor, true);
		Set((AttriType)0x7f, 0.0f);
		Actor killer = _actor.Player.Target.GeneralSkillActor;
		Actor deadActor = _actor;
		Player rewardPlayer;
		int gold;
		bool crowded;
		if (_actor.Battle.GameMode == eGameMode.Crowded)
		{
			gold = _myData.KillGold;
			fVar25 = Get((AttriType)0x51);
			gold = gold + (int)fVar25;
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
			gold = _myData.KillGold;
			fVar25 = Get((AttriType)0x51);
			gold = gold + (int)fVar25;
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
		// PORT-CHECK: original does _totalkill = _totalkill + 1 on the private Player field; helper added to Player via NEW
		rewardPlayer.IncTotalKillFromAttri();
	}

	// RVA 0xBF5228
	private void OnActorBreakoutEvent()
	{
		float fVar20 = Get((AttriType)0x3f);
		if ((int)fVar20 == 4)
		{
			return;
		}
		if (_actor.Battle.HasFirstBlood)
		{
			Battle fbBattle = _actor.Battle;
			fbBattle.FirstBlood(_actor.Player);
		}
		DataBattle battleData = _actor.Battle.BattleData;
		int iVar3 = _myData.KillGold;
		int iVar14 = battleData.BreakGoldRate;
		int iVar6 = _actor.Battle.random.Range(0, 99);
		fVar20 = _actor.Player.MyRuneDic.GetValue(0xc, 0.0f);
		int iVar7 = _actor.Player.DoubleBreaken;
		float fVar21 = _actor.Player.NewMyRune.GetValue(0x14, 0.0f);
		eGameMode gameMode = _actor.Battle.GameMode;
		iVar3 = (iVar3 * iVar14 * 2) << (((float)iVar6 < fVar20 + (float)iVar7 + fVar21) ? 1 : 0);
		Player pBVar9 = _actor.Player;
		if (gameMode == eGameMode.Crowded)
		{
			int half = iVar3;
			if (iVar3 < 0)
			{
				half = iVar3 + 1;
			}
			half = half >> 1;
			_actor.Player.ChangeMyGold(half, eGoldChange.Breakout);
			int pid = _actor.Player.ID;
			pBVar9 = _actor.Battle.GetPlayer((pid + 2) % 4);
			iVar14 = half;
		}
		else
		{
			iVar14 = iVar3;
		}
		pBVar9.ChangeMyGold(iVar14, eGoldChange.Breakout);
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x1b;
		ev.id = _actor.ActorID;
		ev.iArg1 = iVar3;
		ev.fArg2 = (float)_actor.Player.ID;
		ev.pos = new MsgDef.Vector3();
		ev.pos.vX = (float)(int)_actor.Player.MyGroup;
		_actor.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0xBF586C
	private void OnActorBuildDoneEvent()
	{
		float fVar8 = Get((AttriType)0x1c);
		if (_actor.ActorType != (ActorType)0)
		{
			return;
		}
		int id = (int)fVar8;
		AddRuneAttri(id);
		NewAddRuneAttri(id);
		// PORT-CHECK: the tail of the decompile is Hero-linghun code inlined from NewHeroAttriChange (same guard and body); calling it
		NewHeroAttriChange(id);
	}

	// RVA 0xBF6014
	private void NewHeroAttriChange(int id)
	{
		if ((uint)(id - 0x1401) > 1u)
		{
			return;
		}
		Linghun linghun = _actor.Player.LinghunData;
		int iVar7 = linghun.count2;
		int iVar4 = linghun.add1;
		int iVar5 = linghun.count1;
		float fVar8 = (float)(iVar4 * (iVar5 / 10) + linghun.add2 * (iVar7 / 10));
		Add((AttriType)7, fVar8);
		float fVar9 = _attriData[8];
		_attriData[8] = _attriData[8] + fVar8;
		fVar8 = _attriData[8];
		if (fVar8 != fVar9)
		{
			_actor.OnActorAttriChgEventHandler((AttriType)8, fVar8);
		}
	}

	// RVA 0xBF5194
	public void RecoverMp(float mp)
	{
		if (mp == 0.0f)
		{
			return;
		}
		float maxMp = Get((AttriType)5);
		float curMp = Get((AttriType)4);
		float newMp = MathHelper.Min(curMp + mp, maxMp);
		Set((AttriType)4, newMp);
		float oldPct = _attriData[0x68];
		_attriData[0x68] = (newMp / maxMp) * 100.0f;
		float newPct = _attriData[0x68];
		if (oldPct != newPct)
		{
			_actor.OnActorAttriChgEventHandler((AttriType)0x68, newPct);
		}
	}

	// RVA 0xBF6140
	private void OnActorUnderAttackEvent(DamageSource source)
	{
		_actor.OnActorBeforeHurtEvent(source);
		DamageSource src = source;
		int normalHarm = 0;
		int addHarm = 0;
		eDamageResult dmgResult = (eDamageResult)0;
		Actor atker = _actor;
		if (!_actor.Dead && Get((AttriType)0x33) <= 0f && Get((AttriType)0x3d) <= 0f && 0f < Get((AttriType)1))
		{
			if ((int)source.Damagetype == 4)
			{
				Set((AttriType)1, 0f);
				Set((AttriType)0x65, 0f);
				atker = source.Atker;
				Player killerPlayer = atker.Player;
				DataUnit selfD = _myData;
				int killGold = selfD.KillGold;
				float killBonus = Get((AttriType)0x51);
				killerPlayer.KillReward(killGold + (int)killBonus, source.Atker, _actor, true, false);
				if (source.EffectID != 0)
				{
					Actor me = _actor;
					int meId = me.ActorID;
					int effId = source.EffectID;
					Vector3 mePos = _actor.Transform.Position;
					me.OnActorCreateEffectEvent(meId, effId, mePos, 0f);
				}
				_actor.OnActorDeadEvent(source.Atker, false);
				ShareHp(0f, source.Atker);
			}
			else
			{
				atker = source.Atker;
				CheckDamnedBlood(atker);
				DataUnit selfData = UnitConfig.Instance.GetData((int)Get((AttriType)0x1c));
				AttriComponent atkAttr = atker.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				DataUnit atkData = UnitConfig.Instance.GetData((int)atkAttr.Get((AttriType)0x1c));
				normalHarm = 0;
				addHarm = 0;
				dmgResult = (eDamageResult)0;
				if (atkAttr.Get((AttriType)10) == 1f)
				{
					if ((int)source.Damagetype == 1)
					{
						if (0f < atkAttr.Get((AttriType)0x3c))
						{
							return;
						}
						if (0f < atkAttr.Get((AttriType)0x4b))
						{
							return;
						}
					}
				}
				if ((int)source.Damagetype != 2)
				{
					atkAttr.Add((AttriType)0x28, 1f);
				}
				if ((int)Get((AttriType)0x1c) == 0x606 || (int)Get((AttriType)0x1c) == 0x60a)
				{
					if ((int)source.Damagetype != 2)
					{
						if (source.Atker != null)
						{
							if (source.Atker.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)10) == 2f)
							{
								if (source.Atker.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x34) < 1f)
								{
									DamageSource reflect = new DamageSource(_actor, 1f, 15f, 7, (eDamageType)2);
									reflect.A1_baseAtkValue = 0f;
									atkAttr.TakenDamage(reflect);
									DYLog.Log("战龙护甲，龟派的反弹");
								}
							}
						}
					}
				}
				if (source.HitRate < 1f && 0f < Get((AttriType)0x15))
				{
					if ((int)source.Damagetype != 2)
					{
						int roll = source.Atker.Battle.random.Range(0, 100);
						if (roll < (int)Get((AttriType)0x15))
						{
							dmgResult = (eDamageResult)3;
							DataUnit dodgeData = UnitConfig.Instance.GetData(atker.DataID);
							Vector3 dodgePos = atker.Transform.Position;
							// PORT-CHECK: rt_da5bb8(0, CosY, 0, &v) read as the Vector3(x, y, z) constructor
							Vector3 dodgeOff = new Vector3(0f, dodgeData.CosY, 0f);
							dodgePos = dodgePos + dodgeOff;
							_actor.OnActorShowDodgeFontEvent(dodgePos);
							return;
						}
					}
				}
				source.ShiledReduce = 0f;
				source.ShiledReduceAddtion = 0f;
				float shieldV = Get((AttriType)0x4a);
				if (0f < shieldV)
				{
					MagicShield(ref src, shieldV);
				}
				shieldV = Get((AttriType)0x3a);
				if (0f < shieldV)
				{
					ManaShield(ref src, shieldV);
				}
				shieldV = Get((AttriType)0x3b);
				if (0f < shieldV)
				{
					GnomeManaShield(ref src, shieldV);
				}
				shieldV = Get((AttriType)0x49);
				if (0f < shieldV)
				{
					OracleShield(ref src, shieldV);
				}
				if (atkData.IfHero == 1)
				{
					if (source.CritRate <= 0f)
					{
						int critRoll = atker.Battle.random.Range(0, 100);
						float critRune = atker.Player.NewMyRune.GetValue(6, 0f);
						if ((float)critRoll < critRune)
						{
							source.CritRate = 1f;
							source.CritValue = 2f;
						}
					}
				}
				int harm = Caculate.CaculateHarm(source, this, ref dmgResult, ref normalHarm, ref addHarm);
				if (0f < Get((AttriType)0x4f))
				{
					if (Get((AttriType)0x4f) < (float)harm)
					{
						float reducePct = Get((AttriType)0x50);
						int selfId = _actor.ActorID;
						harm = (int)((reducePct / -100f + 1f) * (float)harm);
						Vector3 selfPos = _actor.Transform.Position;
						_actor.OnActorCreateEffectEvent(selfId, 0x65d62, selfPos, 0f);
					}
				}
				SubTmpDefAttris();
				if (src.EffectID != 0)
				{
					int selfId2 = _actor.ActorID;
					int effId2 = src.EffectID;
					Vector3 selfPos2 = _actor.Transform.Position;
					_actor.OnActorCreateEffectEvent(selfId2, effId2, selfPos2, 0f);
				}
				float steal = atkAttr.Get((AttriType)0x70);
				steal = steal * 0.01f;
				if (0f < steal)
				{
					if ((int)_actor.ActorType != 5)
					{
						if ((int)src.Damagetype != 2)
						{
							float stealAmt = steal * (float)normalHarm;
							DYLog.Log("生命偷取 " + Compat.F2S(stealAmt));
							atkAttr.RecoverHp(steal * (float)normalHarm, false);
							atkAttr.Add((AttriType)0x9f, steal * (float)normalHarm);
							int atkId = atker.ActorID;
							Vector3 atkPos = atker.Transform.Position;
							atker.OnActorCreateEffectEvent(atkId, 0x61a82, atkPos, 0f);
						}
					}
				}
				steal = atkAttr.Get((AttriType)0x77);
				steal = steal * 0.01f;
				if (0f < steal)
				{
					if ((int)_actor.ActorType != 5 && 0 < addHarm)
					{
						float stealAmt2 = steal * (float)addHarm;
						DYLog.Log("生命偷取 " + Compat.F2S(stealAmt2));
						atkAttr.RecoverHp(steal * (float)addHarm, false);
						atkAttr.Add((AttriType)0x9f, steal * (float)addHarm);
						int atkId2 = atker.ActorID;
						Vector3 atkPos2 = atker.Transform.Position;
						atker.OnActorCreateEffectEvent(atkId2, 0x61a82, atkPos2, 0f);
					}
				}
				if ((int)atkAttr.Get((AttriType)0x3f) == 5)
				{
					if ((int)_actor.ActorType == 5)
					{
						harm = (int)((double)harm * 0.5);
					}
				}
				if ((int)Get((AttriType)0x48) != 0)
				{
					harm = SoulLink(harm);
				}
				if ((int)Get((AttriType)0x7b) != 0)
				{
					if (atkAttr.Get((AttriType)10) == 2f)
					{
						if ((int)src.Damagetype != 2)
						{
							if ((int)atker.ActorType != 5)
							{
								harm = (int)((Get((AttriType)0x7b) / -100f + 1f) * (float)harm);
							}
						}
					}
				}
				DataComponent atkDataComp = atker.GetComponent<DataComponent>(ComponentType.DataComponent);
				atkData = atkDataComp.GetData();
				Dictionary<int, float> defRune = _actor.Player.NewMyRune;
				float defTypeRune = 0f;
				uint defIdx = (uint)(selfData.DefType - 1);
				if (defIdx < 4u)
				{
					// PORT-CHECK: rune key table read from libil2cpp.so data at 0x25f285c (16, 17, 18, 15)
					int[] defRuneKeys = new int[] { 16, 17, 18, 15 };
					defTypeRune = defRune.GetValue(defRuneKeys[(int)defIdx], 0f);
				}
				float runeA = atker.Player.NewMyRune.GetValue(0x1b, 0f);
				float selfPct = Get((AttriType)0x65);
				runeA = runeA + 0f;
				if (40f <= selfPct)
				{
					runeA = 0f;
				}
				float runeB = atker.Player.NewMyRune.GetValue(0x1c, 0f);
				IArea halfArea = _actor.Player.HalfArea;
				Vector3 atkPos3 = atker.Transform.Position;
				bool atkInArea = halfArea.IsInArea(atkPos3);
				runeB = runeA + runeB;
				if (!atkInArea)
				{
					runeB = runeA;
				}
				float runeC = _actor.Player.NewMyRune.GetValue(0x1e, 0f);
				IArea halfArea2 = _actor.Player.HalfArea;
				Vector3 selfPos3 = _actor.Transform.Position;
				bool selfInArea = halfArea2.IsInArea(selfPos3);
				runeC = defTypeRune + 0f + runeC;
				if (!selfInArea)
				{
					runeC = defTypeRune + 0f;
				}
				float runeD = atker.Player.NewMyRune.GetValue(0x1a, 0f);
				float flag78 = Get((AttriType)0x78);
				runeD = runeB + runeD;
				if (flag78 <= 0f)
				{
					runeD = runeB;
				}
				float runeE = atker.Player.NewMyRune.GetValue(0x1d, 0f);
				float flag79 = Get((AttriType)0x79);
				if (0f < flag79)
				{
					if ((int)atkAttr.Get((AttriType)0x1c) != 1000)
					{
						if ((int)atkAttr.Get((AttriType)0x1c) != 0x3ee)
						{
							runeD = runeD + runeE;
						}
					}
				}
				float skillBonus = 0f;
				if ((int)src.Damagetype == 2)
				{
					skillBonus = atkAttr.Get((AttriType)0x5b);
				}
				DamageResult dr = _dmgResult;
				eDamageResult drCode = dmgResult;
				// FP-ORDER: (((1.0f - (fVar35 * 0.01f)) * (((fVar34 * 0.01f) + 1.0f) * (float)iVar2)) * ((fVar36 * 0.01f) + 1.0f))
				int finalDmg = (int)(((1f - (runeC * 0.01f)) * (((runeD * 0.01f) + 1f) * (float)harm)) * ((skillBonus * 0.01f) + 1f));
				dr.Set(drCode, (float)finalDmg, _actor, 0);
				linkActor(finalDmg, atker);
				int dmg = SisterActor(finalDmg);
				if (0f < Get((AttriType)0x5e) && Get((AttriType)0x5f) <= (float)dmg)
				{
					int fsv = (int)Get((AttriType)0x5e);
					dmg = ForceShield(dmg, fsv);
				}
				float curHp = Add((AttriType)1, (float)(-dmg));
				float maxHp = Get((AttriType)2);
				Set((AttriType)0x65, (curHp / maxHp) * 100f);
				ShareHp(curHp, src.Atker);
				curHp = Get((AttriType)1);
				float flag4b = Get((AttriType)0x4b);
				if ((int)flag4b != 0)
				{
					Set((AttriType)0x4b, 0f);
					BuffComponent buffComp = _actor.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					List<BuffBase> buffList = buffComp.BuffList;
					// PORT-CHECK: loop bounds are not visible in the decompile (exit tests optimised away); assumed i < Count and j < AddAttri.Length
					// PORT-CHECK: BuffConfig instance is not visible (pseudo-C shows a stale UnitConfig instance); assumed BuffConfig.Instance
					for (int i = 0; i < buffList.Count; i++)
					{
						DataBuff buffCfg = BuffConfig.Instance.GetData(buffList[i].ID);
						for (int j = 0; j < buffCfg.AddAttri.Length; j++)
						{
							if (buffCfg.AddAttri[j] == 0x4b)
							{
								// vtable slot 7 of BuffBase = OnBuffVanish
								buffList[i].OnBuffVanish();
							}
						}
					}
				}
				Add((AttriType)0x56, 1f);
				if ((int)src.Damagetype != 2)
				{
					Add((AttriType)0x29, 1f);
					src.Atker.OnActorAfterApplyDamageEvent(_dmgResult);
					if (0f < Get((AttriType)0x1a))
					{
						if (atkAttr.Get((AttriType)10) == 1f)
						{
							DamageSource thorns = new DamageSource(_actor, 1f, (float)normalHarm, 7, (eDamageType)2);
							thorns.A1_baseAtkValue = 0f;
							float thornPct = Get((AttriType)0x1a);
							thorns.A3_addtionAtkValue = thornPct * (float)dmg * 0.01f;
							thorns.A4_addtionAtkType = (eAttackType)7;
							atkAttr.TakenDamage(thorns);
							DYLog.Log("弹弹弹，弹死你 " + Compat.F2S(thorns.A3_addtionAtkValue));
						}
					}
				}
				_actor.OnActorAfterHurtEvent(src.Atker, dmg);
				if ((int)_actor.ActorType == 5)
				{
					MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
					ev.eventType = 0x31;
					ev.id = _actor.Player.ID % 2 + 1;
					ev.iArg1 = (int)Get((AttriType)1);
					ev.fArg2 = -Get((AttriType)2);
					_actor.Battle.SyncSystem.PushBattleEvent(ev);
					src.Atker.Player.AddGoldBlood(dmg);
				}
				if (curHp <= 0f)
				{
					ActorDead(atker);
				}
			}
		}
	}

	// RVA 0xBF7E7C
	private void ManaShield(ref DamageSource source, float manaShieldValue)
	{
		if ((int)source.A2_baseAtkType == 3 || (int)source.A2_baseAtkType == 7)
		{
			float reduce;
			if (manaShieldValue <= source.A1_baseAtkValue)
			{
				manaShieldValue = Set((AttriType)0x3a, 0f);
				reduce = manaShieldValue + source.ShiledReduce;
			}
			else
			{
				manaShieldValue = Add((AttriType)0x3a, -source.A1_baseAtkValue);
				reduce = source.ShiledReduce + source.A1_baseAtkValue;
			}
			source.ShiledReduce = reduce;
		}
		if ((int)source.A4_addtionAtkType != 3 && (int)source.A4_addtionAtkType != 7)
		{
			return;
		}
		float reduceAdd;
		if (manaShieldValue <= source.A3_addtionAtkValue)
		{
			Set((AttriType)0x3a, 0f);
			reduceAdd = manaShieldValue + source.ShiledReduceAddtion;
		}
		else
		{
			Add((AttriType)0x3a, -source.A3_addtionAtkValue);
			reduceAdd = source.ShiledReduceAddtion + source.A3_addtionAtkValue;
		}
		source.ShiledReduceAddtion = reduceAdd;
	}

	// RVA 0xBF8168
	private void OracleShield(ref DamageSource source, float ShieldValue)
	{
		if ((int)source.A2_baseAtkType == 2)
		{
			float reduce;
			if (ShieldValue <= source.A1_baseAtkValue)
			{
				ShieldValue = Set((AttriType)0x49, 0f);
				reduce = ShieldValue + source.ShiledReduce;
			}
			else
			{
				ShieldValue = Add((AttriType)0x49, -source.A1_baseAtkValue);
				reduce = source.ShiledReduce + source.A1_baseAtkValue;
			}
			source.ShiledReduce = reduce;
		}
		if ((int)source.A4_addtionAtkType != 2)
		{
			return;
		}
		float reduceAdd;
		if (ShieldValue <= source.A3_addtionAtkValue)
		{
			Set((AttriType)0x49, 0f);
			reduceAdd = ShieldValue + source.ShiledReduceAddtion;
		}
		else
		{
			Add((AttriType)0x49, -source.A3_addtionAtkValue);
			reduceAdd = source.ShiledReduceAddtion + source.A3_addtionAtkValue;
		}
		source.ShiledReduceAddtion = reduceAdd;
	}

	// RVA 0xBF840C
	private void GnomeManaShield(ref DamageSource source, float shieldValue)
	{
		float absorb = source.A1_baseAtkValue * source.NormalReduce;
		float remain;
		float reduce;
		if (shieldValue <= absorb)
		{
			remain = Set((AttriType)0x3b, 0f);
			reduce = remain + source.ShiledReduce;
		}
		else
		{
			remain = Add((AttriType)0x3b, -absorb);
			reduce = absorb + source.ShiledReduce;
		}
		source.ShiledReduce = reduce;
		float reduceAdd;
		if (remain <= source.A3_addtionAtkValue)
		{
			Set((AttriType)0x3b, 0f);
			reduceAdd = remain + source.ShiledReduceAddtion;
		}
		else
		{
			Add((AttriType)0x3b, -source.A3_addtionAtkValue);
			reduceAdd = source.ShiledReduceAddtion + source.A3_addtionAtkValue;
		}
		source.ShiledReduceAddtion = reduceAdd;
	}

	// RVA 0xBF8648
	private void MagicShield(ref DamageSource source, float shieldValue)
	{
		float absorb = source.A1_baseAtkValue * source.NormalReduce;
		float remain;
		float reduce;
		if (shieldValue <= absorb)
		{
			remain = Set((AttriType)0x4a, 0f);
			reduce = remain + source.ShiledReduce;
		}
		else
		{
			remain = Add((AttriType)0x4a, -absorb);
			reduce = absorb + source.ShiledReduce;
		}
		source.ShiledReduce = reduce;
		float reduceAdd;
		if (remain <= source.A3_addtionAtkValue)
		{
			Set((AttriType)0x4a, 0f);
			reduceAdd = remain + source.ShiledReduceAddtion;
		}
		else
		{
			Add((AttriType)0x4a, -source.A3_addtionAtkValue);
			reduceAdd = source.ShiledReduceAddtion + source.A3_addtionAtkValue;
		}
		source.ShiledReduceAddtion = reduceAdd;
	}

	// RVA 0xBF8884
	private int ForceShield(int dmg, int shieldValue)
	{
		int rest = dmg - shieldValue;
		if (dmg < shieldValue)
		{
			Set((AttriType)0x5e, (float)(shieldValue - dmg));
			rest = 0;
		}
		else
		{
			Set((AttriType)0x5e, 0f);
		}
		return rest;
	}

	// RVA 0xBF88CC
	private int SoulLink(int damage)
	{
		NeighbourComponent neighbour = _actor.GetComponent<NeighbourComponent>(ComponentType.NeighbourComponent);
		List<Actor> allies = neighbour.Allies;
		List<Actor> linked = new List<Actor>();
		// PORT-CHECK: loop bound is not visible in the decompile (exit test optimised away); assumed i < allies.Count
		// PORT-CHECK: rt_da6824(&diff) read as Vector3.Length()
		for (int i = 0; i < allies.Count; i++)
		{
			Actor ally = allies[i];
			if (ally.ActorID != _actor.ActorID)
			{
				Vector3 diff = ally.Transform.Position - _actor.Transform.Position;
				float dist = diff.Length();
				AttriComponent allyAttr = ally.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				if (dist < 49f)
				{
					if ((int)allyAttr.Get((AttriType)0x48) != 0)
					{
						if (200 < (int)allyAttr.Get((AttriType)1))
						{
							linked.Add(ally);
						}
					}
				}
			}
		}
		if (linked.Count != 0)
		{
			int share = (int)(((double)damage * 0.4) / (double)linked.Count);
			float shareF = (float)share;
			// PORT-CHECK: loop bound assumed i < linked.Count
			for (int k = 0; k < linked.Count; k++)
			{
				Actor la = linked[k];
				AttriComponent laAttr = la.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				float hp;
				if (laAttr.Get((AttriType)1) <= shareF)
				{
					hp = laAttr.Set((AttriType)1, 1f);
				}
				else
				{
					hp = laAttr.Add((AttriType)1, (float)(-share));
				}
				float maxHp = laAttr.Get((AttriType)2);
				laAttr.Set((AttriType)0x65, (hp / maxHp) * 100f);
				laAttr.ShareHp(hp, _actor);
			}
			damage = (int)((double)damage * 0.6);
		}
		return damage;
	}

	// RVA 0xBF8DAC
	public int SisterActor(int dmg)
	{
		int each = (int)((SisterPercent * (float)dmg) / 100f);
		int absorbed = 0;
		for (int i = 0; i < SisterActors.Count; i++)
		{
			if (SisterActors[i] != null)
			{
				if (!SisterActors[i].Dead)
				{
					AttriComponent sisterAttr = SisterActors[i].GetComponent<AttriComponent>(ComponentType.AttriComponent);
					float hp;
					int taken;
					if (sisterAttr.Get((AttriType)1) <= (float)each)
					{
						hp = sisterAttr.Set((AttriType)1, 1f);
						taken = (int)hp + -1;
					}
					else
					{
						hp = sisterAttr.Add((AttriType)1, (float)(-each));
						taken = each;
					}
					float maxHp = sisterAttr.Get((AttriType)2);
					absorbed = taken + absorbed;
					sisterAttr.Set((AttriType)0x65, (hp / maxHp) * 100f);
					sisterAttr.ShareHp(hp, _actor);
				}
			}
		}
		int left = 0;
		if (-1 < dmg - absorbed)
		{
			left = dmg - absorbed;
		}
		return left;
	}

	// RVA 0xBF6190
	public void TakenDamage(DamageSource source)
	{
		DamageSource src = source;
		int normalHarm = 0;
		int addHarm = 0;
		eDamageResult dmgResult = (eDamageResult)0;
		Actor atker = _actor;
		if (!_actor.Dead && Get((AttriType)0x33) <= 0f && Get((AttriType)0x3d) <= 0f && 0f < Get((AttriType)1))
		{
			if ((int)source.Damagetype == 4)
			{
				Set((AttriType)1, 0f);
				Set((AttriType)0x65, 0f);
				atker = source.Atker;
				Player killerPlayer = atker.Player;
				DataUnit selfD = _myData;
				int killGold = selfD.KillGold;
				float killBonus = Get((AttriType)0x51);
				killerPlayer.KillReward(killGold + (int)killBonus, source.Atker, _actor, true, false);
				if (source.EffectID != 0)
				{
					Actor me = _actor;
					int meId = me.ActorID;
					int effId = source.EffectID;
					Vector3 mePos = _actor.Transform.Position;
					me.OnActorCreateEffectEvent(meId, effId, mePos, 0f);
				}
				_actor.OnActorDeadEvent(source.Atker, false);
				ShareHp(0f, source.Atker);
			}
			else
			{
				atker = source.Atker;
				CheckDamnedBlood(atker);
				DataUnit selfData = UnitConfig.Instance.GetData((int)Get((AttriType)0x1c));
				AttriComponent atkAttr = atker.GetComponent<AttriComponent>(ComponentType.AttriComponent);
				DataUnit atkData = UnitConfig.Instance.GetData((int)atkAttr.Get((AttriType)0x1c));
				normalHarm = 0;
				addHarm = 0;
				dmgResult = (eDamageResult)0;
				if (atkAttr.Get((AttriType)10) == 1f)
				{
					if ((int)source.Damagetype == 1)
					{
						if (0f < atkAttr.Get((AttriType)0x3c))
						{
							return;
						}
						if (0f < atkAttr.Get((AttriType)0x4b))
						{
							return;
						}
					}
				}
				if ((int)source.Damagetype != 2)
				{
					atkAttr.Add((AttriType)0x28, 1f);
				}
				if ((int)Get((AttriType)0x1c) == 0x606 || (int)Get((AttriType)0x1c) == 0x60a)
				{
					if ((int)source.Damagetype != 2)
					{
						if (source.Atker != null)
						{
							if (source.Atker.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)10) == 2f)
							{
								if (source.Atker.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x34) < 1f)
								{
									DamageSource reflect = new DamageSource(_actor, 1f, 15f, 7, (eDamageType)2);
									reflect.A1_baseAtkValue = 0f;
									atkAttr.TakenDamage(reflect);
									DYLog.Log("战龙护甲，龟派的反弹");
								}
							}
						}
					}
				}
				if (source.HitRate < 1f && 0f < Get((AttriType)0x15))
				{
					if ((int)source.Damagetype != 2)
					{
						int roll = source.Atker.Battle.random.Range(0, 100);
						if (roll < (int)Get((AttriType)0x15))
						{
							dmgResult = (eDamageResult)3;
							DataUnit dodgeData = UnitConfig.Instance.GetData(atker.DataID);
							Vector3 dodgePos = atker.Transform.Position;
							// PORT-CHECK: rt_da5bb8(0, CosY, 0, &v) read as the Vector3(x, y, z) constructor
							Vector3 dodgeOff = new Vector3(0f, dodgeData.CosY, 0f);
							dodgePos = dodgePos + dodgeOff;
							_actor.OnActorShowDodgeFontEvent(dodgePos);
							return;
						}
					}
				}
				source.ShiledReduce = 0f;
				source.ShiledReduceAddtion = 0f;
				float shieldV = Get((AttriType)0x4a);
				if (0f < shieldV)
				{
					MagicShield(ref src, shieldV);
				}
				shieldV = Get((AttriType)0x3a);
				if (0f < shieldV)
				{
					ManaShield(ref src, shieldV);
				}
				shieldV = Get((AttriType)0x3b);
				if (0f < shieldV)
				{
					GnomeManaShield(ref src, shieldV);
				}
				shieldV = Get((AttriType)0x49);
				if (0f < shieldV)
				{
					OracleShield(ref src, shieldV);
				}
				if (atkData.IfHero == 1)
				{
					if (source.CritRate <= 0f)
					{
						int critRoll = atker.Battle.random.Range(0, 100);
						float critRune = atker.Player.NewMyRune.GetValue(6, 0f);
						if ((float)critRoll < critRune)
						{
							source.CritRate = 1f;
							source.CritValue = 2f;
						}
					}
				}
				int harm = Caculate.CaculateHarm(source, this, ref dmgResult, ref normalHarm, ref addHarm);
				if (0f < Get((AttriType)0x4f))
				{
					if (Get((AttriType)0x4f) < (float)harm)
					{
						float reducePct = Get((AttriType)0x50);
						int selfId = _actor.ActorID;
						harm = (int)((reducePct / -100f + 1f) * (float)harm);
						Vector3 selfPos = _actor.Transform.Position;
						_actor.OnActorCreateEffectEvent(selfId, 0x65d62, selfPos, 0f);
					}
				}
				SubTmpDefAttris();
				if (src.EffectID != 0)
				{
					int selfId2 = _actor.ActorID;
					int effId2 = src.EffectID;
					Vector3 selfPos2 = _actor.Transform.Position;
					_actor.OnActorCreateEffectEvent(selfId2, effId2, selfPos2, 0f);
				}
				float steal = atkAttr.Get((AttriType)0x70);
				steal = steal * 0.01f;
				if (0f < steal)
				{
					if ((int)_actor.ActorType != 5)
					{
						if ((int)src.Damagetype != 2)
						{
							float stealAmt = steal * (float)normalHarm;
							DYLog.Log("生命偷取 " + Compat.F2S(stealAmt));
							atkAttr.RecoverHp(steal * (float)normalHarm, false);
							atkAttr.Add((AttriType)0x9f, steal * (float)normalHarm);
							int atkId = atker.ActorID;
							Vector3 atkPos = atker.Transform.Position;
							atker.OnActorCreateEffectEvent(atkId, 0x61a82, atkPos, 0f);
						}
					}
				}
				steal = atkAttr.Get((AttriType)0x77);
				steal = steal * 0.01f;
				if (0f < steal)
				{
					if ((int)_actor.ActorType != 5 && 0 < addHarm)
					{
						float stealAmt2 = steal * (float)addHarm;
						DYLog.Log("生命偷取 " + Compat.F2S(stealAmt2));
						atkAttr.RecoverHp(steal * (float)addHarm, false);
						atkAttr.Add((AttriType)0x9f, steal * (float)addHarm);
						int atkId2 = atker.ActorID;
						Vector3 atkPos2 = atker.Transform.Position;
						atker.OnActorCreateEffectEvent(atkId2, 0x61a82, atkPos2, 0f);
					}
				}
				if ((int)atkAttr.Get((AttriType)0x3f) == 5)
				{
					if ((int)_actor.ActorType == 5)
					{
						harm = (int)((double)harm * 0.5);
					}
				}
				if ((int)Get((AttriType)0x48) != 0)
				{
					harm = SoulLink(harm);
				}
				if ((int)Get((AttriType)0x7b) != 0)
				{
					if (atkAttr.Get((AttriType)10) == 2f)
					{
						if ((int)src.Damagetype != 2)
						{
							if ((int)atker.ActorType != 5)
							{
								harm = (int)((Get((AttriType)0x7b) / -100f + 1f) * (float)harm);
							}
						}
					}
				}
				DataComponent atkDataComp = atker.GetComponent<DataComponent>(ComponentType.DataComponent);
				atkData = atkDataComp.GetData();
				Dictionary<int, float> defRune = _actor.Player.NewMyRune;
				float defTypeRune = 0f;
				uint defIdx = (uint)(selfData.DefType - 1);
				if (defIdx < 4u)
				{
					// PORT-CHECK: rune key table read from libil2cpp.so data at 0x25f285c (16, 17, 18, 15)
					int[] defRuneKeys = new int[] { 16, 17, 18, 15 };
					defTypeRune = defRune.GetValue(defRuneKeys[(int)defIdx], 0f);
				}
				float runeA = atker.Player.NewMyRune.GetValue(0x1b, 0f);
				float selfPct = Get((AttriType)0x65);
				runeA = runeA + 0f;
				if (40f <= selfPct)
				{
					runeA = 0f;
				}
				float runeB = atker.Player.NewMyRune.GetValue(0x1c, 0f);
				IArea halfArea = _actor.Player.HalfArea;
				Vector3 atkPos3 = atker.Transform.Position;
				bool atkInArea = halfArea.IsInArea(atkPos3);
				runeB = runeA + runeB;
				if (!atkInArea)
				{
					runeB = runeA;
				}
				float runeC = _actor.Player.NewMyRune.GetValue(0x1e, 0f);
				IArea halfArea2 = _actor.Player.HalfArea;
				Vector3 selfPos3 = _actor.Transform.Position;
				bool selfInArea = halfArea2.IsInArea(selfPos3);
				runeC = defTypeRune + 0f + runeC;
				if (!selfInArea)
				{
					runeC = defTypeRune + 0f;
				}
				float runeD = atker.Player.NewMyRune.GetValue(0x1a, 0f);
				float flag78 = Get((AttriType)0x78);
				runeD = runeB + runeD;
				if (flag78 <= 0f)
				{
					runeD = runeB;
				}
				float runeE = atker.Player.NewMyRune.GetValue(0x1d, 0f);
				float flag79 = Get((AttriType)0x79);
				if (0f < flag79)
				{
					if ((int)atkAttr.Get((AttriType)0x1c) != 1000)
					{
						if ((int)atkAttr.Get((AttriType)0x1c) != 0x3ee)
						{
							runeD = runeD + runeE;
						}
					}
				}
				float skillBonus = 0f;
				if ((int)src.Damagetype == 2)
				{
					skillBonus = atkAttr.Get((AttriType)0x5b);
				}
				DamageResult dr = _dmgResult;
				eDamageResult drCode = dmgResult;
				// FP-ORDER: (((1.0f - (fVar35 * 0.01f)) * (((fVar34 * 0.01f) + 1.0f) * (float)iVar2)) * ((fVar36 * 0.01f) + 1.0f))
				int finalDmg = (int)(((1f - (runeC * 0.01f)) * (((runeD * 0.01f) + 1f) * (float)harm)) * ((skillBonus * 0.01f) + 1f));
				dr.Set(drCode, (float)finalDmg, _actor, 0);
				linkActor(finalDmg, atker);
				int dmg = SisterActor(finalDmg);
				if (0f < Get((AttriType)0x5e) && Get((AttriType)0x5f) <= (float)dmg)
				{
					int fsv = (int)Get((AttriType)0x5e);
					dmg = ForceShield(dmg, fsv);
				}
				float curHp = Add((AttriType)1, (float)(-dmg));
				float maxHp = Get((AttriType)2);
				Set((AttriType)0x65, (curHp / maxHp) * 100f);
				ShareHp(curHp, src.Atker);
				curHp = Get((AttriType)1);
				float flag4b = Get((AttriType)0x4b);
				if ((int)flag4b != 0)
				{
					Set((AttriType)0x4b, 0f);
					BuffComponent buffComp = _actor.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					List<BuffBase> buffList = buffComp.BuffList;
					// PORT-CHECK: loop bounds are not visible in the decompile (exit tests optimised away); assumed i < Count and j < AddAttri.Length
					// PORT-CHECK: BuffConfig instance is not visible (pseudo-C shows a stale UnitConfig instance); assumed BuffConfig.Instance
					for (int i = 0; i < buffList.Count; i++)
					{
						DataBuff buffCfg = BuffConfig.Instance.GetData(buffList[i].ID);
						for (int j = 0; j < buffCfg.AddAttri.Length; j++)
						{
							if (buffCfg.AddAttri[j] == 0x4b)
							{
								// vtable slot 7 of BuffBase = OnBuffVanish
								buffList[i].OnBuffVanish();
							}
						}
					}
				}
				Add((AttriType)0x56, 1f);
				if ((int)src.Damagetype != 2)
				{
					Add((AttriType)0x29, 1f);
					src.Atker.OnActorAfterApplyDamageEvent(_dmgResult);
					if (0f < Get((AttriType)0x1a))
					{
						if (atkAttr.Get((AttriType)10) == 1f)
						{
							DamageSource thorns = new DamageSource(_actor, 1f, (float)normalHarm, 7, (eDamageType)2);
							thorns.A1_baseAtkValue = 0f;
							float thornPct = Get((AttriType)0x1a);
							thorns.A3_addtionAtkValue = thornPct * (float)dmg * 0.01f;
							thorns.A4_addtionAtkType = (eAttackType)7;
							atkAttr.TakenDamage(thorns);
							DYLog.Log("弹弹弹，弹死你 " + Compat.F2S(thorns.A3_addtionAtkValue));
						}
					}
				}
				_actor.OnActorAfterHurtEvent(src.Atker, dmg);
				if ((int)_actor.ActorType == 5)
				{
					MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
					ev.eventType = 0x31;
					ev.id = _actor.Player.ID % 2 + 1;
					ev.iArg1 = (int)Get((AttriType)1);
					ev.fArg2 = -Get((AttriType)2);
					_actor.Battle.SyncSystem.PushBattleEvent(ev);
					src.Atker.Player.AddGoldBlood(dmg);
				}
				if (curHp <= 0f)
				{
					ActorDead(atker);
				}
			}
		}
	}

	// RVA 0xBF9050
	public void CheckDamnedBlood(Actor atker)
	{
		if (atker != null)
		{
			AttriComponent atkAttr = atker.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			if ((int)atkAttr.Get((AttriType)0x3f) != 4)
			{
				if (atkAttr.Get((AttriType)0x7d) != 0f)
				{
					float buffId = atkAttr.Get((AttriType)0x7e);
					float skillId = atkAttr.Get((AttriType)0x7d);
					if (Get((AttriType)0x7f) != 0f)
					{
						SkillComponent sc = _actor.GetComponent<SkillComponent>(ComponentType.SkillComponent);
						int[] ids = new int[1];
						ids[0] = (int)skillId;
						sc.AddSkills(ids);
						SkillBase sk;
						if (!sc.UnitAllSkills.TryGetValue((int)skillId, out sk))
						{
							return;
						}
						// PORT-CHECK: the decompile writes Delegate.invoke_impl of a shared-generic Dictionary value; layout offset 0x18 of SkillBase = DamnedBloodOwner
						sk.DamnedBloodOwner = atker;
					}
					BuffComponent bc = _actor.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					bc.AddBuff(atker, (int)buffId, 0f);
				}
				if (Get((AttriType)0x7d) != 0f)
				{
					float buffId2 = Get((AttriType)0x7e);
					float skillId2 = Get((AttriType)0x7d);
					if (atkAttr.Get((AttriType)0x7f) != 0f)
					{
						SkillComponent sc2 = atker.GetComponent<SkillComponent>(ComponentType.SkillComponent);
						int[] ids2 = new int[1];
						ids2[0] = (int)skillId2;
						sc2.AddSkills(ids2);
						SkillBase sk2;
						if (!sc2.UnitAllSkills.TryGetValue((int)skillId2, out sk2))
						{
							return;
						}
						// PORT-CHECK: same as above, DamnedBloodOwner
						sk2.DamnedBloodOwner = _actor;
					}
					BuffComponent bc2 = atker.GetComponent<BuffComponent>(ComponentType.BuffComponent);
					bc2.AddBuff(_actor, (int)buffId2, 0f);
				}
			}
		}
	}

	// RVA 0xBF97C4
	public void ActorDead(Actor from)
	{
		if (from != null)
		{
			Actor selfActor = _actor;
			if (!selfActor.Dead)
			{
				int reward;
				Player killer;
				bool is2v2Mid;
				if (from.Battle.GameMode == (eGameMode)2)
				{
					reward = _myData.KillGold + (int)Get((AttriType)0x51);
					if (reward < 0)
					{
						reward = reward + 1;
					}
					reward = reward >> 1;
					from.Player.KillReward(reward, from, _actor, false, false);
					int pid = from.Player.ID;
					killer = from.Battle.GetPlayer((pid + 2) % 4);
					is2v2Mid = true;
				}
				else
				{
					killer = from.Player;
					reward = _myData.KillGold + (int)Get((AttriType)0x51);
					is2v2Mid = false;
				}
				killer.KillReward(reward, from, _actor, false, is2v2Mid);
			}
		}
		float runeV = _actor.Player.NewMyRune.GetValue(0x1f, 0f);
		if ((int)runeV != 0)
		{
			DamageSource ds = new DamageSource(_actor, 1.0f, (eDamageType)2);
			float curAtk = Get((AttriType)2);
			ds.A3_addtionAtkValue = (runeV * curAtk) / 100.0f;
			ds.A4_addtionAtkType = (eAttackType)7;
			ds.A1_baseAtkValue = 0f;
			from.OnActorUnderAttackEvent(ds);
		}
		if ((int)from.ActorType == 5)
		{
			AttriComponent fromAttri = from.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			int ownerId = (int)fromAttri.Get((AttriType)0x4c);
			Player ownerPlayer = from.Battle.GetPlayer(ownerId);
			float panda = ownerPlayer.NewMyRune.GetValue(0x20, 0f);
			int fromType = (int)from.ActorType;
			if ((int)panda != 0 && fromType == 5)
			{
				int roll = from.Battle.random.Range(0, 100);
				if (fromAttri != null && (float)roll < panda && _actor != null)
				{
					DataComponent dc = _actor.GetComponent<DataComponent>(ComponentType.DataComponent);
					int killGold = dc.GetData().KillGold;
					from.Battle.PandaTriSkill(ownerId, killGold, from, _actor);
					from.OnActorRobGoldEvent(killGold, 2, ownerId);
				}
			}
		}
		from.GetComponent<AttriComponent>(ComponentType.AttriComponent).Add((AttriType)0x54, 1.0f);
		from.OnActorKill(_actor);
		// PORT-CHECK: the pseudo-C inlines Actor.OnActorDeadEvent(from) (dead check, Get(0x52)==0 branch with dead/Destroy, else OnActorBuryEvent + AfterDead delegates); identical to calling it with isOnActorAfterDeadEvent = true
		_actor.OnActorDeadEvent(from);
	}

	// RVA 0xBF9440
	public void linkActor(int dmg, Actor from)
	{
		if (linkActors.Count != 0)
		{
			foreach (KeyValuePair<int, List<Actor>> kv in linkActors)
			{
				if (from.ActorID == kv.Key)
				{
					float pct = linkPercent;
					// PORT-CHECK: loop bound is not visible in the decompile (exit test optimised away); assumed i < kv.Value.Count
					for (int i = 0; i < kv.Value.Count; i++)
					{
						Actor target = kv.Value[i];
						if (target != null)
						{
							if (!target.Dead)
							{
								AttriComponent tAttr = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
								tAttr.Get((AttriType)1);
								float targetHp = tAttr.Add((AttriType)1, (float)(-(int)((pct * (float)dmg) / 100f)));
								if (targetHp <= 0f)
								{
									tAttr.ActorDead(from);
								}
								float tMax = tAttr.Get((AttriType)2);
								tAttr.Set((AttriType)0x65, (targetHp / tMax) * 100f);
								tAttr.ShareHp(targetHp, from);
							}
						}
					}
				}
			}
		}
	}

	// RVA 0xBF9E5C
	public virtual void InitData(int id, DataBattle battleData = default)
	{
		ActorType actorType0 = _actor.ActorType;
		if ((int)actorType0 != 0)
		{
			if ((int)_actor.ActorType != 5)
			{
				if ((int)_actor.ActorType != 6)
				{
					return;
				}
			}
		}
		DataUnit unit = DataBaseConfig<UnitConfig>.Instance.GetData(id);
		int buildingId = id * 10 + 600000;
		float goldAll;
		if (DataBaseConfig<BuildingDataConfig>.Instance.CheckData(buildingId))
		{
			goldAll = (float)DataBaseConfig<BuildingDataConfig>.Instance.GetData(buildingId).GoldALL;
		}
		else
		{
			goldAll = 0f;
		}
		SetRawData((AttriType)0x4d, goldAll);
		float hpV = unit.HP;
		int dmgMin = unit.DmgMin;
		int dmgMax = unit.DmgMax;
		float speed;
		if ((int)_actor.ActorType == 5)
		{
			int godSubAtc = battleData.GodSubAtc;
			int godSubLife = battleData.GodSubLife;
			dmgMin = (godSubAtc * dmgMin) / 100;
			dmgMax = (godSubAtc * dmgMax) / 100;
			hpV = (hpV * (float)godSubLife) / 100.0f;
			DYLog.Log(unit.ID.ToString() + " 当前战神的HP为:" + Compat.F2S(unit.HP));
			speed = unit.MoveSpeed;
			speed = speed * battleData.SpeedUpRate;
		}
		else
		{
			speed = unit.MoveSpeed;
			if (battleData != null)
			{
				speed = speed * battleData.SpeedUpRate;
			}
		}
		SetRawData((AttriType)0x11, speed);
		SetRawData((AttriType)1, hpV);
		SetRawData((AttriType)2, hpV);
		SetRawData((AttriType)4, (float)unit.ManaO);
		SetRawData((AttriType)5, (float)unit.ManaN);
		SetRawData((AttriType)3, unit.RegenHP);
		SetRawData((AttriType)6, unit.RegenMana);
		SetRawData((AttriType)7, (float)dmgMin);
		SetRawData((AttriType)8, (float)dmgMax);
		SetRawData((AttriType)9, unit.AtkCool);
		SetRawData((AttriType)0x6d, 0f);
		SetRawData((AttriType)10, (float)unit.WeaponType);
		SetRawData((AttriType)0xd, unit.RangeN * 0.01f);
		SetRawData((AttriType)0xe, 0f);
		SetRawData((AttriType)0xf, 1.0f);
		SetRawData((AttriType)0x12, (float)unit.DefNum);
		SetRawData((AttriType)0x13, (float)unit.DefType);
		SetRawData((AttriType)0x15, 0f);
		SetRawData((AttriType)0x14, (float)unit.UnitType);
		SetRawData((AttriType)0x3f, (float)unit.UnitSpType);
		SetRawData((AttriType)0x1c, (float)unit.ID);
		SetRawData((AttriType)0x65, 100.0f);
		SetRawData((AttriType)0x3e, (float)unit.AtkType);
		int aliveTime = unit.AliveTime;
		float aliveF = 3600.0f;
		if (aliveTime != 0)
		{
			aliveF = (float)aliveTime;
		}
		SetRawData((AttriType)0x36, aliveF);
		SetRawData((AttriType)0x37, 1.0f);
		SetRawData((AttriType)0x38, -1.0f);
		SetRawData((AttriType)0x39, 0f);
		SetRawData((AttriType)0x47, 0f);
		SetRawData((AttriType)0x28, 1.0f);
		SetRawData((AttriType)0xa0, 0f);
		SetRawData((AttriType)0x59, (float)unit.IfHero);
		if (id == 0x5ad)
		{
			SetRawData((AttriType)0x39, 3.0f);
		}
		for (int i = 0; i < _rawData.Length; i++)
		{
			_attriData[i] = _rawData[i];
		}
	}

	// RVA 0xBF58F0
	private void AddRuneAttri(int id)
	{
		Player player = _actor.Player;
		Dictionary<int, float> dict = player.MyRuneDic;
		DataUnit unit = UnitConfig.Instance.GetData(id);
		float fVar8 = GetRawData((AttriType)1);
		float fVar9 = dict.GetValue(0xf, 0.0f);
		fVar8 = fVar8 * fVar9 * 0.01f;
		Add((AttriType)2, fVar8);
		Add((AttriType)1, fVar8);
		fVar8 = dict.GetValue(0x10, 0.0f);
		Add((AttriType)3, fVar8);
		int iVar5 = 1;
		if (unit.WeaponType != 1)
		{
			iVar5 = 2;
		}
		fVar8 = dict.GetValue(iVar5, 0.0f);
		fVar9 = GetRawData((AttriType)7);
		float fVar10 = GetRawData((AttriType)8);
		Add((AttriType)7, fVar8 * 0.01f * fVar9);
		Add((AttriType)8, fVar8 * 0.01f * fVar10);
		iVar5 = 3;
		if (unit.WeaponType != 1)
		{
			iVar5 = 4;
		}
		fVar8 = dict.GetValue(iVar5, 0.0f);
		Add((AttriType)0x6d, fVar8);
		int iVar1 = unit.AtkType;
		fVar8 = 0.0f;
		if ((uint)(iVar1 - 1) < 4u)
		{
			fVar8 = dict.GetValue(iVar1 + 7, 0.0f);
		}
		fVar9 = GetRawData((AttriType)7);
		fVar10 = GetRawData((AttriType)8);
		Add((AttriType)7, fVar8 * fVar9 * 0.01f);
		Add((AttriType)8, fVar8 * fVar10 * 0.01f);
		fVar8 = dict.GetValue(0x11, 0.0f);
		Add((AttriType)0x76, fVar8);
		fVar8 = dict.GetValue(0x16, 0.0f);
		Add((AttriType)0x43, fVar8 * 0.01f);
		fVar8 = dict.GetValue(0x17, 0.0f);
		Add((AttriType)0x42, fVar8 * 0.01f);
		fVar8 = dict.GetValue(0x18, 0.0f);
		Add((AttriType)0x41, fVar8 * 0.01f);
		fVar8 = dict.GetValue(0x19, 0.0f);
		Add((AttriType)0x44, fVar8 * 0.01f);
		fVar8 = dict.GetValue(0x12, 0.0f);
		fVar9 = _attriData[0x89];
		_attriData[0x89] = _attriData[0x89] + fVar8;
		fVar8 = _attriData[0x89];
		if (fVar8 != fVar9)
		{
			_actor.OnActorAttriChgEventHandler((AttriType)0x89, fVar8);
		}
	}

	// RVA 0xBF5C5C
	private void NewAddRuneAttri(int id)
	{
		Player player = _actor.Player;
		Dictionary<int, float> dict = player.NewMyRune;
		DataUnit unit = UnitConfig.Instance.GetData(id);
		if (unit.IfHero == 1)
		{
			float fVar7 = dict.GetValue(1, 0.0f);
			Add((AttriType)0x40, fVar7);
			fVar7 = dict.GetValue(2, 0.0f);
			float fVar8 = GetRawData((AttriType)7);
			Add((AttriType)7, fVar7 * 0.01f * fVar8);
			fVar8 = GetRawData((AttriType)8);
			Add((AttriType)8, fVar7 * 0.01f * fVar8);
			fVar7 = dict.GetValue(3, 0.0f);
			Add((AttriType)0x8b, fVar7);
			fVar7 = dict.GetValue(4, 0.0f);
			Add((AttriType)0x6d, fVar7);
			fVar7 = dict.GetValue(5, 0.0f);
			Add((AttriType)0x77, fVar7);
		}
		else
		{
			// PORT-CHECK: closure class _003C_003Ec__DisplayClass39_0 (fields _003C_003E4__this, hp, recoverHp; method _003CNewAddRuneAttri_003Eb__0) is declared by batch b10 (RVAs 0xBFA4AC/0xBFA4F4); names assumed
			_003C_003Ec__DisplayClass39_0 closure = new _003C_003Ec__DisplayClass39_0();
			closure.__4__this = this;
			int key = 7;
			if (unit.WeaponType != 1)
			{
				key = 8;
			}
			float fVar9 = 0.0f;
			float fVar7 = dict.GetValue(key, 0.0f);
			float fVar8 = GetRawData((AttriType)7);
			Add((AttriType)7, fVar7 * 0.01f * fVar8);
			fVar8 = GetRawData((AttriType)8);
			Add((AttriType)8, fVar7 * 0.01f * fVar8);
			int iVar1 = unit.AtkType;
			if ((uint)(iVar1 - 1) < 4u)
			{
				fVar9 = dict.GetValue(iVar1 + 8, 0.0f);
			}
			fVar7 = GetRawData((AttriType)7);
			Add((AttriType)7, fVar9 * fVar7 * 0.01f);
			fVar7 = GetRawData((AttriType)8);
			Add((AttriType)8, fVar9 * fVar7 * 0.01f);
			fVar7 = dict.GetValue(0xd, 0.0f);
			fVar8 = GetRawData((AttriType)2);
			fVar7 = fVar7 * fVar8 * 0.01f;
			closure.hp = fVar7;
			Add((AttriType)2, fVar7);
			Add((AttriType)1, closure.hp);
			fVar7 = dict.GetValue(0xe, 0.0f);
			closure.recoverHp = fVar7;
			Add((AttriType)3, fVar7);
			OnTime task = new OnTime(closure._003CNewAddRuneAttri_003Eb__0);
			_actor.AddTimer(45.0f, 1, task);
		}
		float fVar70 = dict.GetValue(0x21, 0.0f);
		float fVar80 = _attriData[0x40];
		_attriData[0x40] = _attriData[0x40] + fVar70;
		fVar70 = _attriData[0x40];
		if (fVar70 != fVar80)
		{
			_actor.OnActorAttriChgEventHandler((AttriType)0x40, fVar70);
		}
	}

	// RVA 0xBFA44C
	public void SetRawData(AttriType eType, float v)
	{
		_rawData[(int)eType] = v;
	}

	// RVA 0xBF1DCC
	public float GetRawData(AttriType eType)
	{
		return _rawData[(int)eType];
	}

	// RVA 0xBFA4B4
	public void SetAddtionHarm(eAttackType attackType, float num)
	{
		Add((AttriType)0xb, (float)(int)attackType);
		float oldHarm = _attriData[0x10];
		_attriData[0x10] = _attriData[0x10] + num;
		float newHarm = _attriData[0x10];
		if (newHarm != oldHarm)
		{
			_actor.OnActorAttriChgEventHandler((AttriType)0x10, newHarm);
		}
	}

	// RVA 0xBE95F0
	public AttriComponent()
	{
		_attriData = new float[0xA3];
		_rawData = new float[0xA3];
		_tmpAtriList = new List<IntFloat>();
		_dmgResult = new DamageResult();
		linkActors = new Dictionary<int, List<Actor>>();
		SisterActors = new List<Actor>();
	}

	// @@new AttriComponent: // compiler-generated closure of NewAddRuneAttri (RVAs 0xBFA4AC ctor, 0xBFA4F4 b__0)
	// compiler-generated closure of NewAddRuneAttri (RVAs 0xBFA4AC ctor, 0xBFA4F4 b__0)
	// PORT-CHECK: skeleton has no closure class; if another batch's NEW already declares _003C_003Ec__DisplayClass39_0, keep only one (fields: hp, recoverHp, __4__this)
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public float hp;

		public float recoverHp;

		public AttriComponent __4__this;

		public _003C_003Ec__DisplayClass39_0()
		{
		}

		public void _003CNewAddRuneAttri_003Eb__0()
		{
			__4__this.Add((AttriType)2, -hp);
			float curHp = __4__this.Get((AttriType)1);
			float delta;
			if (curHp <= hp)
			{
				delta = __4__this.Get((AttriType)1);
				delta = 1.0f - delta;
			}
			else
			{
				delta = -hp;
			}
			__4__this.Add((AttriType)1, delta);
			AttriComponent self = __4__this;
			float rec = recoverHp;
			float oldV = self._attriData[3];
			self._attriData[3] = self._attriData[3] + -rec;
			float newV = self._attriData[3];
			if (newV != oldV)
			{
				self._actor.OnActorAttriChgEventHandler((AttriType)3, newV);
			}
		}
	}
	// @@end

	// @@new AttriComponent: internal int KillGoldOfMyDataAddFriendHp()
	internal int KillGoldOfMyDataAddFriendHp()
	{
		return _myData.KillGold;
	}
	// @@end
}
