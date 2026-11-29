using System.Collections.Generic;

namespace BattleManager;

public class QiGongSkill : SkillBase
{
	// RVA 0xD63EE4
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		QiGong(_owner, _skillTargetList);
	}

	// RVA 0xD63EF8
	private void QiGong(Actor owner, List<Actor> targets)
	{
		DYLog.Log("气功");
		float perTarget = _data.AHarmValue;
		float quotient = perTarget / (float)targets.Count;
		float harm;
		if (_data.SpecialValue <= quotient)
		{
			harm = _data.AHarmValue / (float)targets.Count;
		}
		else
		{
			harm = _data.SpecialValue;
		}
		// PORT-CHECK: loop condition was dropped by the decompiler; read as index < targets.Count (get_Count is called every iteration)
		for (int index = 0; index < targets.Count; index++)
		{
			Actor target = targets[index];
			DamageSource source = new DamageSource(owner, 1.0f, (eDamageType)2);
			source.A3_addtionAtkValue = harm;
			source.A4_addtionAtkType = (eAttackType)_data.AHarmType;
			source.A1_baseAtkValue = 0f;
			source.EffectID = _data.EffectTarget;
			target.OnActorUnderAttackEvent(source);
		}
	}

	// RVA 0xD64174
	public QiGongSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
