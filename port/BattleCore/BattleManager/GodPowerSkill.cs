using System.Collections.Generic;

namespace BattleManager;

public class GodPowerSkill : SkillBase
{
	// RVA 0x10F5654
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		// PORT-CHECK: Ghidra shows GodPower's body inlined (fall-through); written as the call
		GodPower(_owner, _skillTargetList);
	}

	// RVA 0x10F56A8
	private void GodPower(Actor owner, List<Actor> targets)
	{
		_attriComponent.Add((AttriType)_data.ChangeAttriId[0], _data.ChangeAttriNum[0]);
		owner.GetComponent<BuffComponent>(ComponentType.BuffComponent).AddBuff(owner, _data.BuffId[0], 0f);
		float duration = _data.SpecialValue;
		OnTime task = new OnTime(_003CGodPower_003Eb__1_0);
		// PORT-CHECK: original inlines TimerSystem.AddTimer (new Timer(duration, 1, timeSinceStart, task, owner) then _timerList.Add); private fields, so go through AddTimer. The OnTime ctor args are dropped by the decompiler; the delegate is <GodPower>b__1_0 on this
		owner.Battle.TimerSystem.AddTimer(duration, 1, task, owner);
	}

	// RVA 0x10F5888
	public GodPowerSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}

	// RVA 0x10F5890
	private void _003CGodPower_003Eb__1_0()
	{
		_attriComponent.Add((AttriType)_data.ChangeAttriId[0], -_data.ChangeAttriNum[0]);
		float cur = _attriComponent.Get((AttriType)_data.ChangeAttriId[1]);
		float dmg = (cur * _data.ChangeAttriNum[1]) / 100.0f;
		float hp = _attriComponent.Get((AttriType)1);
		if (hp <= dmg)
		{
			dmg = hp + -1.0f;
		}
		float newHp = _attriComponent.Add((AttriType)1, -dmg);
		float maxHp = _attriComponent.Get((AttriType)2);
		// PORT-CHECK: the tail is AttriComponent.Set(0x65, value) inlined (read _attriData[0x65], store, fire OnActorAttriChgEventHandler(0x65, new) if changed); written as the call
		_attriComponent.Set((AttriType)0x65, (newHp / maxHp) * 100.0f);
	}
}
