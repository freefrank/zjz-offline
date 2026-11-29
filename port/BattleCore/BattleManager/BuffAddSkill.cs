
namespace BattleManager;

public class BuffAddSkill : BuffBase
{
	// RVA 0xD36FC0
	public override void OnApply()
	{
		// PORT-CHECK: the pseudo-C is AddSkills(int[]) inlined by the compiler with a one-element array {AddSkillID}
		// (loop exit lost by the decompiler); expressed as a call, the result is identical.
		AddAttri();
		SkillComponent skillComponent = _owner.GetComponent<SkillComponent>(ComponentType.SkillComponent);
		skillComponent.AddSkills(new int[] { _config.AddSkillID });
	}

	// RVA 0xD370C0
	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);
		SkillBase skill = null;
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

	// RVA 0xD37410
	public override void OnBuffVanish()
	{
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

	// RVA 0xD37634
	public BuffAddSkill()
	{
		throw null;
	}
}
