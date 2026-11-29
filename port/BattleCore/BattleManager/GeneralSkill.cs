
namespace BattleManager;

public class GeneralSkill : SkillBase
{
	// RVA 0x10F3A38
	public override bool CheckCondition(params object[] args)
	{
		if (TriggerType == 8)
		{
			goto Start;
		}
		if (_data.Id == 0xaae63)
		{
			IArea area = _owner.Player.TroopsArea;
			Vector3 areaPoint = (Vector3)args[1];
			if (area.IsInArea(areaPoint))
			{
				goto AfterArea;
			}
			SendShowLackTips((ResouceLackType)10);
			return false;
		}
		AfterArea:
		if (_data.Id == 0xaae63)
		{
			if ((int)_owner.Battle.GameMode == 3)
			{
				return false;
			}
		}
		if (_data.CanOtherBattleLine == false)
		{
			Battle b = _owner.Battle;
			int playerLine = _owner.Player.PlayerBattleLine;
			Map lineMap = b.GetBattleLineMap(playerLine);
			Vector3 p = (Vector3)args[1];
			if (p.X < lineMap.DownLeft.X || p.Z < lineMap.DownLeft.Z || lineMap.UpRight.X < p.X || lineMap.UpRight.Z < p.Z)
			{
				SendShowLackTips((ResouceLackType)8);
				return false;
			}
		}
		Dictionary<int, Map> maps = _owner.Battle.GetBattleMaps();
		List<BattleLine> lines = _owner.Battle.BattleLines;
		// PORT-CHECK: decompiled loop is rotated (exit test at the bottom: i == Count - 1); read as for (i = 0; i < Count; i++)
		for (int i = 0; i < lines.Count; i++)
		{
			int lineKey = (int)lines[i];
			Map m = maps[lineKey];
			Vector3 q = (Vector3)args[1];
			// PORT-CHECK: Map fields read by raw offset; mapped to DownLeft.X/Z and UpRight.X/Z (offsets 0x34/0x3c/0x40/0x48)
			if (m.DownLeft.X <= q.X && m.DownLeft.Z <= q.Z && q.X <= m.UpRight.X && q.Z <= m.UpRight.Z)
			{
				int myLine = _owner.Player.PlayerBattleLine;
				if (i != 2 && myLine != i)
				{
					Dictionary<int, int> achieve = _owner.Player.MyAchieve;
					bool has = achieve.ContainsKey(5);
					achieve = _owner.Player.MyAchieve;
					if (has)
					{
						int cnt = achieve[5];
						achieve[5] = cnt + 1;
					}
					else
					{
						achieve.Add(5, 1);
					}
				}
				int lineArg = (int)lines[i];
				short h = m.Height;
				Point newPoint = new Point(m.Width - 1, (int)(((uint)(ushort)h + (uint)((ushort)h >> 15)) * 0x10000) >> 0x11);
				_owner.ChangeBattleLine(lineArg, newPoint);
				goto Start;
			}
		}
		SendShowLackTips((ResouceLackType)10);
		return false;
		Start:
		if (_triggerCondition.MaxCastCount != -1)
		{
			if (_triggerCondition.MaxCastCount <= _castCount)
			{
				SendShowLackTips((ResouceLackType)6);
				return false;
			}
		}
		if (_isCoolDown == false)
		{
			GetTarget(args);
			if (checkCouldCast())
			{
				onExcute(args);
				return true;
			}
		}
		return false;
	}

	// RVA 0x10F47F0
	public override void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		ChooseTarget.ChooseDetailDic[(eTargetDetailType)_targetCfg.TargetType](ref _skillTargetList, _owner, _targetCfg, args);
	}

	// RVA 0x10F48FC
	protected override bool checkCouldCast()
	{
		return true;
	}

	// RVA 0x10F42F8
	protected void onExcute(params object[] args)
	{
		_owner.Transform.Position = (Vector3)args[1];
		if (_data.RuneBuffId[0] != 0)
		{
			for (int index = 0; index < _skillTargetList.Count; index++)
			{
				// PORT-CHECK: inner loop condition dropped by the decompiler; read as j < RuneBuffId.Length
				for (int j = 0; j < _data.RuneBuffId.Length; j++)
				{
					BuffComponent buff = _skillTargetList[index].GetComponent<BuffComponent>(ComponentType.BuffComponent);
					buff.AddBuff(_owner, _data.RuneBuffId[j], 0f);
				}
			}
		}
		if (0f < _triggerCondition.CD)
		{
			_isCoolDown = true;
			float runeCd = _owner.Player.MyRuneDic.GetValue(0x14, 0f);
			float newRuneCd = _owner.Player.NewMyRune.GetValue(0x16, 0f);
			float cd;
			if (runeCd + newRuneCd == 0f)
			{
				cd = _triggerCondition.CD;
			}
			else
			{
				cd = ((runeCd + newRuneCd) / -100f + 1f) * _triggerCondition.CD;
			}
			_curCDTime = cd;
		}
		Excute(args);
		if (_data.EffectMe == 0)
		{
			return;
		}
		if (_data.SkillType == 3)
		{
			return;
		}
		// inlined Actor.OnActorCreateEffectEvent(actorID, effectID, pos, -1f)
		// PORT-CHECK: original invokes the ActorCreateEffectEvent delegate inline (null -> return); assumed equal to OnActorCreateEffectEvent
		int ownerActorID = _owner.ActorID;
		int effectID = _data.EffectMe;
		Vector3 effectPos = (Vector3)args[1];
		_owner.OnActorCreateEffectEvent(ownerActorID, effectID, effectPos, -1f);
	}

	// RVA 0x10F4158
	public void SendShowLackTips(ResouceLackType arg1)
	{
		MsgDef.SyncEvent ev = new MsgDef.SyncEvent();
		ev.eventType = 0x19;
		ev.id = _owner.Player.ID;
		ev.iArg1 = (int)arg1;
		// PORT-CHECK: original reads BattleSyncSystem._frameEvents (private) directly and appends to its events list; GetBattleEvents() assumed to return that field
		_owner.Battle.SyncSystem.GetBattleEvents().events.Add(ev);
	}

	// RVA 0x10F34E8
	public float HarmAddByRune(float value)
	{
		float rune = _owner.Player.MyRuneDic.GetValue(0x15, 0f);
		float newRune = _owner.Player.NewMyRune.GetValue(0x19, 0f);
		return (rune / 100f + 1f) * value * (newRune / 100f + 1f);
	}

	// RVA 0x10F4904
	public float CureAddByRune(float value)
	{
		float runeValue = _owner.Player.MyRuneDic.GetValue(0x1f, 0f);
		if (runeValue != 0f)
		{
			value = (runeValue / 100f + 1f) * value;
		}
		return value;
	}

	// RVA 0x10F2528
	public GeneralSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
