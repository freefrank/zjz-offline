using System.Collections.Generic;

namespace BattleManager;

public class AbsorbBuffSkill : SkillBase
{
	// RVA 0x238D448
	public override void Excute(params object[] args)
	{
		List<Actor> targets = _skillTargetList;
		Actor atker = _owner;
		_castCount = _castCount + 1;
		DYLog.Log(string.Concat("吸收BUFF获取的目标个数：", targets.Count.ToString()));
		for (int index = 0; index < targets.Count; index++)
		{
			List<BuffBase> buffList = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent).BuffList;
			// PORT-CHECK: loop exit tests are not visible in the decompile; reconstructed as index < Count
			for (int j = 0; j < buffList.Count; j++)
			{
				// PORT-CHECK: the BuffConfig instance is not visible (stale local in the pseudo-C); assumed BuffConfig.Instance
				DataBuff buffData = BuffConfig.Instance.GetData(buffList[j].ID);
				if (buffData.CanDispel)
				{
					DYLog.Log(string.Concat(targets[index].ActorID.ToString(), "被吸收BUFF", buffData.Name));
					buffList[j].OnBuffVanish();
				}
			}
			AttriComponent attri = targets[index].GetComponent<AttriComponent>(ComponentType.AttriComponent);
			if ((int)attri.Get((AttriType)0x3f) == 1)
			{
				if (targets[index].Player.ID != atker.Player.ID)
				{
					DamageSource source = new DamageSource(atker, 0f, 90f, 7, (eDamageType)2);
					attri.TakenDamage(source);
				}
			}
		}
	}

	// RVA 0x238D45C
	private void AbsorbBuff(Actor owner, List<Actor> targets, DataSkill skillData)
	{
		DYLog.Log(string.Concat("吸收BUFF获取的目标个数：", targets.Count.ToString()));
		for (int index = 0; index < targets.Count; index++)
		{
			List<BuffBase> buffList = targets[index].GetComponent<BuffComponent>(ComponentType.BuffComponent).BuffList;
			// PORT-CHECK: loop exit tests are not visible in the decompile; reconstructed as index < Count
			for (int j = 0; j < buffList.Count; j++)
			{
				// PORT-CHECK: the BuffConfig instance is not visible (stale local in the pseudo-C); assumed BuffConfig.Instance
				DataBuff buffData = BuffConfig.Instance.GetData(buffList[j].ID);
				if (buffData.CanDispel)
				{
					DYLog.Log(string.Concat(targets[index].ActorID.ToString(), "被吸收BUFF", buffData.Name));
					buffList[j].OnBuffVanish();
				}
			}
			AttriComponent attri = targets[index].GetComponent<AttriComponent>(ComponentType.AttriComponent);
			if ((int)attri.Get((AttriType)0x3f) == 1)
			{
				if (targets[index].Player.ID != owner.Player.ID)
				{
					DamageSource source = new DamageSource(owner, 0f, 90f, 7, (eDamageType)2);
					attri.TakenDamage(source);
				}
			}
		}
	}

	// RVA 0x238D868
	public AbsorbBuffSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
