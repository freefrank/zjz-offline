
namespace BattleManager;

public class ThunderChargeSkill : SkillBase
{
	// RVA 0xDA6048
	public override bool CheckCondition(params object[] args)
	{
		if (_triggerCondition.MaxCastCount != -1)
		{
			if (_triggerCondition.MaxCastCount <= _castCount)
			{
				return false;
			}
		}
		GetTarget(args);
		if (_skillTargetList.Count > 0 && checkCouldCast())
		{
			AttriComponent attri = _owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			float charge = attri.Get((AttriType)0x56);
			if (_data.SpecialValue + -1.0f < charge)
			{
				DYLog.Log(string.Concat("雷霆充能 层数叠满 晕眩 ", _data.Name));
				readyCast();
				attri.Set((AttriType)0x56, 0.0f);
				return true;
			}
		}
		return false;
	}

	// RVA 0xDA6200
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		ChooseSkillType.ChooseSkillTypeHandler skillHandler = ChooseSkillType.ChooseSkillDic[(eSkillType)2];
		skillHandler(_owner, _skillTargetList, _data, args);
	}

	// RVA 0xDA62DC
	public ThunderChargeSkill()
	{
		// base SkillBase() constructor initializes FriendList, _skillTargetList (capacity 0x20) and _spacialValue = -1 (inlined in the pseudo-C)
	}
}
