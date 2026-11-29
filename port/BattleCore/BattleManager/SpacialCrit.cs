
namespace BattleManager;

public class SpacialCrit : SkillBase
{
	// RVA 0x11323B8
	public override void Excute(params object[] args)
	{
		AttackComponent attackComp = _owner.GetComponent<AttackComponent>(ComponentType.AttackComponent);
		Actor target = attackComp.Target;
		if (target == null)
		{
			return;
		}
		Actor atker = _owner;
		_castCount = _castCount + 1;
		DamageSource ds = new DamageSource(atker, 1.0f, (eDamageType)1);
		ds.CritRate = 100.0f;
		ds.CritValue = _data.ChangeAttriNum[1] / 100.0f;
		// PORT-CHECK: Random.Range(1, 99) is the original's inlined System.Random.Next(1, 99) on Random.random
		int roll = target.Battle.random.Range(1, 99);
		AttriComponent targetAttri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if ((float)roll <= targetAttri.Get((AttriType)0x15))
		{
			DataUnit unit = DataBaseConfig<UnitConfig>.Instance.GetData(_owner.DataID);
			Vector3 ownerPos = _owner.Transform.Position;
			// PORT-CHECK: the Vector3 built by the rt_da5bb8 ctor (0, unit.CosY, 0) is lost in the decompile (a zero vector is shown being added); assumed it is the operand of op_Addition
			Vector3 fontPos = ownerPos + new Vector3(0.0f, unit.CosY, 0.0f);
			_owner.OnActorShowDodgeFontEvent(fontPos);
			return;
		}
		// PORT-CHECK: the inlined multicast invoke of target.ActorUnderAttackEvent(ds); OnActorUnderAttackEvent wraps the same delegate
		target.OnActorUnderAttackEvent(ds);
	}

	// RVA 0x1130E80
	public SpacialCrit()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
