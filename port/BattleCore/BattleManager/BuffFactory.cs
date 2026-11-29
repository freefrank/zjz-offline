
namespace BattleManager;

public class BuffFactory
{
	// RVA 0xD3966C
	public static BuffBase CreateBuff(Actor owner, Actor caster, DataBuff buffConfig, float durationTime)
	{
		if (owner == null || caster == null)
		{
			DYLog.Error(buffConfig.ID.ToString() + "目标为空");
			return null;
		}
		BuffBase buff;
		switch (buffConfig.BuffType)
		{
			case 1:
				buff = new BuffNoraml();
				break;
			case 2:
				buff = new BuffStun();
				break;
			case 3:
				buff = new BuffAureole();
				break;
			case 4:
				buff = new BuffDamage();
				break;
			case 5:
				buff = new BuffAirLock();
				break;
			case 6:
				buff = new BuffHide();
				break;
			case 7:
				buff = new BuffPercentDamage();
				break;
			case 8:
				buff = new BuffSaman();
				break;
			case 9:
				buff = new BuffParasite();
				break;
			case 10:
				buff = new BuffAddSkill();
				break;
			case 0xb:
				buff = new BuffBaseAureole();
				break;
			case 0xd:
				buff = new BuffPetrified();
				break;
			case 0xe:
				buff = new BuffShield();
				break;
			case 0xf:
				buff = new BuffSleep();
				break;
			case 0x10:
				buff = new BuffAureoleAddSkill();
				break;
			case 0x11:
				buff = new BuffChangeAtkType();
				break;
			default:
				// no buff class for this BuffType: the original then calls the virtual OnInit on null (NullReferenceException)
				buff = null;
				break;
		}
		buff.OnInit(owner, caster, buffConfig, durationTime);
		return buff;
	}

	// RVA 0xD3A3B8
	public BuffFactory()
	{
		throw null;
	}
}
