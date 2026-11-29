
namespace BattleManager;

public class SkillMagicActive : SkillBase
{
	// RVA 0x1130EAC
	public override void Excute(params object[] args)
	{
		List<Actor> targetList = _skillTargetList;
		Actor owner = _owner;
		for (int i = 0; i < targetList.Count; i++)
		{
			Battle battle = owner.Battle;
			Vector3 pos = owner.Transform.Position;
			Player player = owner.Player;
			int bulletID = _data.BulletID;
			int battleLine = owner.MyBattleLine;
			Projectile bullet = battle.AddBullet(pos, player, bulletID, battleLine, null);
			int bulletActorID = bullet.ActorID;
			int configID = bullet.Config.id;
			owner.OnActorCreateBulletEvent(bulletActorID, configID, (float)owner.ActorID, (float)targetList[i].ActorID);
			bullet.InitProjectile(owner, targetList[i], (eDamageType)_data.BulletType);
		}
		// the original inlines PowerUp here (identical statements)
		PowerUp();
	}

	// RVA 0x1131174
	private void PowerUp()
	{
		BuffComponent ownerBuff = _owner.GetComponent<BuffComponent>(ComponentType.BuffComponent);
		// the original inlines BuffComponent.AddBuff(_owner, BuffId[0], 0f) here (identical statements)
		ownerBuff.AddBuff(_owner, _data.BuffId[0], 0f);
	}

	// RVA 0x1130E70
	public SkillMagicActive()
	{
		// SkillBase()/GeneralSkill() (FriendList, _skillTargetList(0x20), _spacialValue = -1) is inlined in the pseudo-C and already done by the base constructor
	}
}
