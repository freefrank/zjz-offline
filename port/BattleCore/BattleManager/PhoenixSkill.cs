
namespace BattleManager;

public class PhoenixSkill : SkillBase
{
	// RVA 0xD5A250
	public override void Excute(params object[] args)
	{
		Actor owner = _owner;
		AttriComponent attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
		if (attri.Get((AttriType)0xe) <= 0f)
		{
			// the pseudo-C inlines AttriComponent.AddTmpAttris(ChangeAttriId, ChangeAttriNum) (DYLog "attTmpAttris", Add, _tmpAtriList.Add(IntFloat))
			attri = owner.GetComponent<AttriComponent>(ComponentType.AttriComponent);
			attri.AddTmpAttris(_data.ChangeAttriId, _data.ChangeAttriNum);
		}
	}

	// RVA 0xD5A35C
	public PhoenixSkill()
	{
		FriendList = new List<Actor>();
		_skillTargetList = new List<Actor>(0x20);
		_spacialValue = -1;
	}
}
