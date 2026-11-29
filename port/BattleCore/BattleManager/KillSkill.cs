using System.Collections.Generic;

namespace BattleManager;

public class KillSkill : SkillBase
{
	// RVA 0x10F9F54
	public override void Excute(params object[] args)
	{
		_castCount++;
		// PORT-CHECK: Ghidra shows KillSkill.Kill inlined here (same body as RVA 0x10F9F68); written as the call. Kill is invoked with (_owner, _skillTargetList).
		Kill(_owner, _skillTargetList);
	}

	// RVA 0x10F9F68
	private void Kill(Actor owner, List<Actor> targets)
	{
		if (targets[0] == null)
		{
			return;
		}
		Actor target = targets[0];
		AttriComponent attri = target.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		// PORT-CHECK: Ghidra shows AttriComponent.TakenDamage (RVA 0xBF6190) inlined here, verified identical body; written as the call.
		DamageSource source = new DamageSource(owner, 1.0f, (eDamageType)4);
		source.EffectID = _data.EffectTarget;
		attri.TakenDamage(source);
	}

	// RVA 0x10FA098
	public KillSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(32);
		_spacialValue = -1;
	}
}
