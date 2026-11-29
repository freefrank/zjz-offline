
namespace BattleManager;

public class NagaBaotuCrit : SkillBase
{
	// RVA 0xD5205C
	public override void Excute(params object[] args)
	{
		Actor atkTarget = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent).Target;
		if (atkTarget == null)
		{
			return;
		}
		_castCount = _castCount + 1;
		DamageSource ds = new DamageSource(_owner, 1.0f, (eDamageType)1);
		ds.CritRate = 100.0f;
		ds.CritValue = 1.5f;
		int roll = atkTarget.Battle.random.Range(1, 99);
		float dodge = atkTarget.GetComponent<AttriComponent>(ComponentType.AttriComponent).Get((AttriType)0x15);
		if ((float)roll <= dodge)
		{
			DataUnit unitData = UnitConfig.Instance.GetData(_owner.DataID);
			Vector3 ownerPos = _owner.Transform.Position;
			// PORT-CHECK: rt_da5bb8(0, CosY, 0, &v) read as new Vector3(0f, CosY, 0f); the dodge font is shown on the owner (as in the pseudo-C), not on the target
			Vector3 offset = new Vector3(0f, unitData.CosY, 0f);
			Vector3 fontPos = ownerPos + offset;
			_owner.OnActorShowDodgeFontEvent(fontPos);
			return;
		}
		atkTarget.OnActorUnderAttackEvent(ds);
		BuffComponent targetBuff = atkTarget.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		// PORT-CHECK: the remainder of the pseudo-C is BuffComponent.AddBuff(caster=_owner, buffId, 0f) inlined statement for statement (GetData, _buffCount GetValue, ActorType==5 / ActiveToGod, MaxCount, CreateBuff, NoRefresh refresh loop); written as the call
		targetBuff.AddBuff(_owner, _data.BuffId[0], 0f);
	}

	// RVA 0xD523F0
	public NagaBaotuCrit()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
