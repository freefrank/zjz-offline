using System;
using System.Collections.Generic;
using ProtoBuf;

namespace NetworkLib;

public class MsgFormat
{
	public enum eMsgID
	{
		RegisterAccount = 100,
		RegisterAccountRet = 101,
		AccountLogin = 102,
		AccountLoginRet = 103,
		UserRelogin = 104,
		RefreshRandomKey = 105,
		HeartBeat = 106,
		KickOutUser = 107,
		CommonMsg = 108,
		PushNetworkConfig = 109,
		FightUnitLogin = 400,
		CloseFightUnit = 401,
		NewFight = 402,
		EndFight = 403,
		SyncFrameEvent = 404,
		BattleStateReq = 405,
		SyncBattleState = 406,
		FightInputList = 407,
		FightOutputList = 408,
		SyncFrameEventData = 409,
		SyncBattleStateData = 410,
		SyncFightNum = 411,
		UpdatafsuConfigs = 412,
		FightEvent = 500,
		UploadLoadingProgress = 501
	}

	public enum eFightEvent
	{
		CreateBuilding = 1,
		UpgradeBuilding,
		DestroyBuilding,
		CancelBuilding,
		RefreshBuilding,
		UpgradeWoodSpeed,
		UpgradewoodRate,
		UpgradeFood,
		StopOrQuicken,
		UseSpeedFlag,
		BuyMonster,
		BuySkill,
		UpgradeSkill,
		UseSkill,
		KillAllMonster,
		SetFightingPos,
		GetUnitCard,
		SendEmot,
		GiveUpFight,
		ForceEnd,
		SetFocusActor,
		StartGiveUp,
		RefuseGiveUp,
		ChangeGodAttackType,
		DealHelpRefresh,
		SendChat2v2,
		CancelAIReplace,
		FinishiChooseRune
	}

	public enum eStatID
	{
		PredictionCount = 1,
		Troopskill,
		Engulfkill,
		Updatehero,
		Totalkill,
		Godblood,
		Helpbuilding,
		Breakout,
		Hammer,
		ChargeTroops,
		SpeedUpSlow,
		HasReplace,
		RecycleNum,
		TotalPlaceNum,
		TotalUpdateNum,
		ChargeNum,
		TroopsNum,
		BoomNum,
		HelpbuildingNum
	}

	private static Dictionary<eMsgID, Type> MsgType;

	public static MsgPacket EncodeMsg<T>(eMsgID msgID, T msg) where T : IExtensible
	{
		return null;
	}

	public static byte[] Serialize<T>(T model)
	{
		throw null;
	}

	// RVA 0xD97E94
	public static object DeSerialize(eMsgID msgID, byte[] msg)
	{
		throw null;
	}

	// RVA 0xD94DD0
	public static object DecodeMsg(eMsgID msgID, byte[] msg)
	{
		throw null;
	}

	// RVA 0xD9A3D8
	public MsgFormat()
	{
		throw null;
	}
}
