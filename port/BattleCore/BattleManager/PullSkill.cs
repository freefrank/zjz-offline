using System.Collections.Generic;

namespace BattleManager;

public class PullSkill : SkillBase
{
	public Timer timer;

	// RVA 0xD62ED0
	public override void Excute(params object[] args)
	{
		_castCount = _castCount + 1;
		PullProjectile(_owner, _skillTargetList);
	}

	// RVA 0xD62EE4
	public void PullProjectile(Actor owner, List<Actor> targets)
	{
		// PullProjectile: not in the batch list, but its body was merged into Excute's chunk by the decompiler
		_003C_003Ec__DisplayClass2_0 closure = new _003C_003Ec__DisplayClass2_0();
		closure.__4__this = this;
		closure.owner = owner;
		closure.targets = targets;
		if (!closure.targets[0].Dead)
		{
			DataBaseConfig<ProjectileConfig>.Instance.GetData(_data.BulletID);
			Battle battle = closure.owner.Battle;
			Vector3 pos = closure.owner.Transform.Position;
			Player player = closure.owner.Player;
			Projectile projectile = battle.AddBullet(pos, player, _data.BulletID, closure.owner.MyBattleLine, null);
			int projectileActorID = projectile.ActorID;
			int configID = projectile.Config.id;
			int ownerActorID = closure.owner.ActorID;
			int targetActorID = closure.targets[0].ActorID;
			closure.owner.OnActorCreateBulletEvent(projectileActorID, configID, (float)ownerActorID, (float)targetActorID);
			projectile.InitProjectile(closure.owner, closure.targets[0], (eDamageType)_data.BulletType);
			_skillComponent.ProjectileSkill = null;
			SkillComponent skillComponent = _skillComponent;
			skillComponent.ProjectileSkill = (System.Action)System.Delegate.Combine(skillComponent.ProjectileSkill, new System.Action(closure._003CPullProjectile_003Eb__0));
		}
	}

	// RVA 0xD633EC
	private void Pull(Actor owner, List<Actor> targets)
	{
		_003C_003Ec__DisplayClass3_0 closure = new _003C_003Ec__DisplayClass3_0();
		closure.__4__this = this;
		DYLog.Log("拉拉拉");
		Point point = default(Point);
		closure.target = targets[0];
		if (closure.target.MyBattleLine == owner.MyBattleLine)
		{
			Map map = owner.GetBattleMap();
			Vector3 ownerPos = owner.Transform.Position;
			Vector3 heading = owner.Transform.Heading;
			Vector3 scaled = heading * 0.5f;
			Vector3 want = ownerPos + scaled;
			if (map.GetUnitValidPosition(want, ref point))
			{
				Vector3 gridPos = map.GetGridPosition(point.X, point.Y);
				closure.target.Transform.Position = gridPos;
				closure.target.OnActorChgPositionEvent(gridPos);
			}
			closure.target.GetComponent<FocusComponent>(ComponentType.ForcusComponent).onFocusStateChangeEvent();
			// PORT-CHECK: loop exit was lost by the decompiler; assumed i < _data.BuffId.Length
			for (int i = 0; i < _data.BuffId.Length; i++)
			{
				BuffComponent buffComponent = closure.target.GetComponent<BuffComponent>(ComponentType.BuffComponent);
				buffComponent.AddBuff(_owner, _data.BuffId[i], 0f);
			}
			if (_data.EffectTarget != 0)
			{
				int targetID = closure.target.ActorID;
				Actor effectTarget = closure.target;
				int effectID = _data.EffectTarget;
				Vector3 effectPos = effectTarget.Transform.Position;
				closure.target.OnActorCreateEffectEvent(targetID, effectID, effectPos, 0f);
			}
			DataBuff buff = DataBaseConfig<BuffConfig>.Instance.GetData(_data.BuffId[1]);
			float duration = buff.BuffDuration;
			OnTime task = new OnTime(closure._003CPull_003Eb__0);
			timer = owner.AddTimer(0.1f, (int)duration * 10, task);
		}
	}

	// RVA 0xD6399C
	public PullSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}

	// @@new PullSkill: // compiler-generated closure of PullProjectile (RVAs 0xD633E4 .ctor, 0xD639A4 b__0)
	// compiler-generated closure of PullProjectile (RVAs 0xD633E4 .ctor, 0xD639A4 b__0)
	// PORT-CHECK: skeleton has no closure class; if another batch's NEW already declares _003C_003Ec__DisplayClass2_0, keep only one
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public PullSkill __4__this;

		public Actor owner;

		public List<Actor> targets;

		// RVA 0xD633E4 (.ctor)
		public _003C_003Ec__DisplayClass2_0()
		{
		}

		// RVA 0xD639A4
		public void _003CPullProjectile_003Eb__0()
		{
			// PORT-CHECK: the pseudo-C shows Pull(owner, targets) inlined into this lambda; calling Pull is equivalent
			__4__this.Pull(owner, targets);
		}
	}
	// @@end

	// @@new PullSkill: // compiler-generated closure of Pull (RVAs 0xD63994 .ctor, 0xD639E4 b__0)
	// compiler-generated closure of Pull (RVAs 0xD63994 .ctor, 0xD639E4 b__0)
	// PORT-CHECK: skeleton has no closure class; if another batch's NEW already declares _003C_003Ec__DisplayClass3_0, keep only one
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public Actor target;

		public PullSkill __4__this;

		// RVA 0xD63994 (.ctor)
		public _003C_003Ec__DisplayClass3_0()
		{
		}

		// RVA 0xD639E4
		public void _003CPull_003Eb__0()
		{
			SkillBase skill = null;
			if (target == null || target.Dead)
			{
				skill = null;
				__4__this._skillComponent.UnitAllSkills.TryGetValue((int)__4__this._data.SpecialValue, out skill);
				if (skill != null)
				{
					// PORT-CHECK: vtable slot 4 of SkillBase called with Array.Empty<object>(); mapped to CheckCondition(params object[])
					skill.CheckCondition(System.Array.Empty<object>());
				}
				__4__this.timer.DeposeTimer();
			}
		}
	}
	// @@end
}
