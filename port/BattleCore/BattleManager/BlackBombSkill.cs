
namespace BattleManager;

public class BlackBombSkill : SkillBase
{
	// RVA 0xD32C74
	public override void GetTarget(params object[] args)
	{
		// PORT-CHECK: 8-byte stub (mov x2,0; b SkillBase.GetTarget); pseudo-C shows the SkillBase.GetTarget body inlined, so this is base.GetTarget(args)
		base.GetTarget(args);
	}

	// RVA 0xD32C7C
	public override void Excute(params object[] args)
	{
		// PORT-CHECK: loop bounds (i < Count) were dropped by the decompiler; first loop removes the owner from the target list and breaks
		for (int i = 0; i < _skillTargetList.Count; i++)
		{
			if (_skillTargetList[i].ActorID == _owner.ActorID)
			{
				_skillTargetList.RemoveAt(i);
				break;
			}
		}
		_castCount = _castCount + 1;
		DamageSource ds = new DamageSource(TrueOwner, 1f, (eDamageType)2);
		ds.A3_addtionAtkValue = _data.AHarmValue;
		ds.A4_addtionAtkType = (eAttackType)_data.AHarmType;
		ds.A1_baseAtkValue = 0f;
		ds.EffectID = _data.EffectTarget;
		for (int i = 0; i < _skillTargetList.Count; i++)
		{
			if (!_skillTargetList[i].Dead)
			{
				_skillTargetList[i].OnActorUnderAttackEvent(ds);
			}
		}
	}

	// RVA 0xD32F4C
	public BlackBombSkill()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
