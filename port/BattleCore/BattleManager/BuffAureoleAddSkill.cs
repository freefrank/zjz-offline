
namespace BattleManager;

public class BuffAureoleAddSkill : BuffAureole
{
	// RVA 0xD38030
	public override void OnApply()
	{
		// PORT-CHECK: the pseudo-C is AddSkills(int[]) inlined by the compiler with a one-element array {AddSkillID}
		// (loop exit lost by the decompiler); expressed as a call, the result is identical.
		AddAttri();
		SkillComponent skillComponent = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		skillComponent.AddSkills(new int[] { _config.AddSkillID });
	}

	// RVA 0xD38124
	public override void Update(float deltaTime)
	{
		SkillBase skill = null;
		if (!CheckActive())
		{
			OnBuffVanish();
		}
		skill = null;
		SkillComponent skillComponent = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		if (skillComponent.UnitAllSkills.TryGetValue(_config.AddSkillID, out skill))
		{
			if (_config.BuffAtkCount != 0)
			{
				int castCount = skill.GetCastCount();
				if (_config.BuffAtkCount <= castCount)
				{
					OnBuffVanish();
				}
			}
		}
	}

	// RVA 0xD3826C
	public override void OnBuffVanish()
	{
		// BuffAureole.OnBuffVanish (BuffBase.OnBuffVanish + RemoveAttri) was inlined by the compiler
		base.OnBuffVanish();
		SkillComponent skillComponent = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		int key = _config.AddSkillID;
		SkillBase skill = null;
		if (skillComponent.UnitAllSkills.TryGetValue(key, out skill))
		{
			// PORT-CHECK: delegate removal from _skillArray[TriggerType] (private) + Dictionary.Remove == RemoveASkill(key)
			skillComponent.RemoveASkill(key);
		}
	}

	// RVA 0xD3831C
	public BuffAureoleAddSkill()
	{
		throw null;
	}
}
