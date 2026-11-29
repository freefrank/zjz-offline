
namespace BattleManager;

public class ThunderBackSkill : SkillBase
{
	// RVA 0xDA5DCC
	public override void GetTarget(params object[] args)
	{
		_skillTargetList.Clear();
		if (_triggerCondition.TriggerType != 4)
		{
			return;
		}
		DamageSource damageSource = args[1] as DamageSource;
		if ((int)damageSource.Damagetype != 1)
		{
			if ((int)damageSource.Damagetype != 3)
			{
				return;
			}
		}
		base.GetTarget(args);
	}

	// RVA 0xDA5F64
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		ChooseSkillType.ChooseSkillTypeHandler skillHandler = ChooseSkillType.ChooseSkillDic[(eSkillType)2];
		skillHandler(_owner, _skillTargetList, _data, args);
	}

	// RVA 0xDA6040
	public ThunderBackSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
