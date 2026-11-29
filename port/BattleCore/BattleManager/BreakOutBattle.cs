using System.Collections.Generic;
using System.Runtime.InteropServices;
using MsgDef;

namespace BattleManager;

public class BreakOutBattle : Battle
{
	// RVA 0xD36238
	public override void Init(List<UserData> UserList = default, int seed = 0, int ai = 0, int battleData = 1, int gameMode = 1)
	{
		base.Init(UserList, seed, ai, battleData, gameMode);
		AttriComponent boLeft = _leftGOW.GetComponent<AttriComponent>((ComponentType)7);
		if (boLeft != null)
		{
			boLeft.Set((AttriType)0x33, 1f);
		}
		AttriComponent boRight = _rightGOW.GetComponent<AttriComponent>((ComponentType)7);
		if (boRight == null)
		{
			return;
		}
		// the original open-codes AttriComponent.Set(0x33, 1f) here (store, re-read, OnActorAttriChgEventHandler when changed)
		boRight.Set((AttriType)0x33, 1f);
	}

	// RVA 0xD36348
	public override bool SpecialBreakout()
	{
		return true;
	}

	// RVA 0xD36350
	protected override bool checkBattleEnd()
	{
		foreach (KeyValuePair<int, Player> boEntry in _allPlayers)
		{
			Player boPlayer = boEntry.Value;
			int boPoints = boPlayer.AllBreakOut;
			int boNeed = int.Parse(ConstConfig.Instance.GetData("break_out_war_point").value);
			if (boPoints < boNeed)
			{
				continue;
			}
			_battleEnd = true;
			_winner = (int)boPlayer.MyGroup;
			break;
		}
		if (!_battleEnd)
		{
			return false;
		}
		MsgDef.SyncEvent boEvent = new MsgDef.SyncEvent();
		boEvent.eventType = 0x1c;
		boEvent.id = _winner % 2 + 1;
		_battleSyncSystem.PushBattleEvent(boEvent);
		return _battleEnd;
	}

	// RVA 0xD36614
	protected override bool CheckFinalRound()
	{
		int round = _currentRound;
		if (_battleData.FinalRound <= round)
		{
			int a = _allPlayers[0].AllBreakOut;
			int b = _allPlayers[1].AllBreakOut;
			int w = 1;
			if (a <= b)
			{
				if (a < b)
				{
					w = 2;
				}
				else
				{
					w = (int)_firstBloodGroup;
				}
			}
			_battleEnd = true;
			_winner = w;
			MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
			ev.eventType = 0x1c;
			ev.id = _winner % 2 + 1;
			_battleSyncSystem.PushBattleEvent(ev);
		}
		return _battleEnd;
	}

	// RVA 0xD367C8
	public override void ActorChangeBattleLine(Actor actor, int nextBattleLine)
	{
		Player cbPlayer = actor.Player;
		int cbGroup = (int)cbPlayer.MyGroup;
		removeActorFormBattline(actor.MyBattleLine, cbGroup, actor);
		actor.OnActorBuryEvent(actor);
		DataComponent cbData = actor.GetComponent<DataComponent>((ComponentType)10);
		if (cbData.GetData().UnitSpType == 0)
		{
			cbPlayer.AllBreakOut = cbPlayer.AllBreakOut + 1;
		}
		MsgDef.SyncEvent cbEvent = new MsgDef.SyncEvent();
		cbEvent.eventType = 0x58;
		cbEvent.id = cbPlayer.ID;
		cbEvent.iArg1 = cbPlayer.AllBreakOut;
		// open-coded List<SyncEvent>.Add on _battleSyncSystem._frameEvents.events
		_battleSyncSystem.GetBattleEvents().events.Add(cbEvent);
	}

	// RVA 0xD36A1C
	public override int CalBattleResult(int playerID)
	{
		int w = Winner;
		int r = 3;
		if (playerID % 2 == w - 1)
		{
			r = 1;
		}
		return r;
	}

	// RVA 0xD36A60
	public override SyncBattleState GetCurrentBattleState(int playerID)
	{
		// PORT-CHECK: the decompile calls Battle.GetCurrentBattleState (result unused) before syncAllPlayerAllBreakOut, then inlines BattleSyncSystem.GetCurrentBattleState (same body as the already-ported 0xD2DE1C); written as the calls
		base.GetCurrentBattleState(playerID);
		syncAllPlayerAllBreakOut();
		return SyncSystem.GetCurrentBattleState(playerID);
	}

	// RVA 0xD36AB0
	protected void syncAllPlayerAllBreakOut()
	{
		foreach (KeyValuePair<int, Player> sbEntry in _allPlayers)
		{
			Player sbPlayer = sbEntry.Value;
			MsgDef.SyncEvent sbEv = new MsgDef.SyncEvent();
			sbEv.eventType = 0x58;
			sbEv.id = sbPlayer.ID;
			sbEv.iArg1 = sbPlayer.AllBreakOut;
			_battleSyncSystem.PushBattleEvent(sbEv);
		}
	}

	// RVA 0xD36CF0
	public BreakOutBattle()
	{
		// the field initialisers in the pseudo-C are the inlined Battle() constructor (RVA 0xC0E410), which C# runs through the implicit base() call
	}
}
