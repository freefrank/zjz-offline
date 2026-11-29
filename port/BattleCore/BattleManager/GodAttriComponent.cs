using System.Runtime.InteropServices;

namespace BattleManager;

public class GodAttriComponent : AttriComponent
{
	// RVA 0x10F5060
	public override void InitData(int id, DataBattle battleData = default)
	{
		DataUnit unit = DataBaseConfig<UnitConfig>.Instance.GetData(id);
		float hpV = unit.HP;
		int dmgMin = unit.DmgMin;
		int dmgMax = unit.DmgMax;
		SetRawData((AttriType)1, hpV);
		SetRawData((AttriType)2, hpV);
		SetRawData((AttriType)4, (float)unit.ManaO);
		SetRawData((AttriType)5, (float)unit.ManaN);
		SetRawData((AttriType)3, unit.RegenHP);
		SetRawData((AttriType)6, unit.RegenMana);
		SetRawData((AttriType)7, (float)dmgMin);
		SetRawData((AttriType)8, (float)dmgMax);
		SetRawData((AttriType)9, unit.AtkCool);
		SetRawData((AttriType)0x6d, 0f);
		SetRawData((AttriType)10, (float)unit.WeaponType);
		SetRawData((AttriType)0xd, unit.RangeN * 0.01f);
		SetRawData((AttriType)0xe, 0f);
		SetRawData((AttriType)0xf, 150.0f);
		SetRawData((AttriType)0x11, unit.MoveSpeed);
		SetRawData((AttriType)0x12, (float)unit.DefNum);
		SetRawData((AttriType)0x13, (float)unit.DefType);
		SetRawData((AttriType)0x15, 0f);
		SetRawData((AttriType)0x14, (float)unit.UnitType);
		SetRawData((AttriType)0x3f, (float)unit.UnitSpType);
		SetRawData((AttriType)0x1c, (float)unit.ID);
		SetRawData((AttriType)0x65, 100.0f);
		SetRawData((AttriType)0x3e, (float)unit.AtkType);
		int aliveTime = unit.AliveTime;
		float aliveF = 3600.0f;
		if (aliveTime != 0)
		{
			aliveF = (float)aliveTime;
		}
		SetRawData((AttriType)0x36, aliveF);
		SetRawData((AttriType)0x37, 1.0f);
		SetRawData((AttriType)0x38, -1.0f);
		SetRawData((AttriType)0x39, 0f);
		SetRawData((AttriType)0x47, 0f);
		SetRawData((AttriType)0x28, 1.0f);
		SetRawData((AttriType)0xa0, 0f);
		// PORT-CHECK: the copy loop was garbled in the decompile; same tail as AttriComponent.InitData (_attriData[i] = _rawData[i] over _rawData.Length)
		for (int i = 0; i < _rawData.Length; i++)
		{
			_attriData[i] = _rawData[i];
		}
	}

	// RVA 0x10F564C
	public GodAttriComponent()
	{
		// the pseudo-C inlines the AttriComponent() field setup (_attriData/_rawData float[0xA3], _tmpAtriList, _dmgResult, linkActors, SisterActors); the implicit base constructor does exactly that
	}
}
