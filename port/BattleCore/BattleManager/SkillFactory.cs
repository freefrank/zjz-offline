
namespace BattleManager;

public class SkillFactory
{
	// RVA 0x112C874
	public static SkillBase CreateSkill(int skillID)
	{
		// PORT-CHECK: the original is a nested if/goto binary search over skillID (decompiled as a maze of labels); this switch was extracted by executing that control flow for every skillID 0..0xBFFFF and regrouping
		DataSkill data = DataBaseConfig<SkillConfig>.Instance.GetData(skillID);
		if (data.SkillType != 9)
		{
			return new SkillBase();
		}
		switch (skillID)
		{
			case 0x31135:
				return new KillSkill();
			case 0x31903:
			case 0x31906:
				return new PandaSndSkill();
			case 0x31904:
				return new PandaTriSkill();
			case 0x31905:
				return new PandaForSkill();
			case 0x31CEC:
				return new BloodSacrificeSkill();
			case 0x33AA5:
				return new SkillMagicActive();
			case 0x33B13:
				return new PhoenixSkill();
			case 0x33CA3:
				return new MadOrcaCritSkill();
			case 0x33CA4:
				return new MadOrcaSkill();
			case 0x33CFD:
			case 0x33D07:
				return new TrollHunterSkill();
			case 0x33D57:
			case 0x33D61:
				return new RobGoldSkill();
			case 0x33DCF:
				return new EngulfSkill();
			case 0x33E97:
				return new SoulLinkSkill();
			case 0x33EF1:
				return new SoulAttackSkill();
			case 0x3414B:
				return new SKillStoneSkin();
			case 0x34335:
			case 0x3433F:
			case 0x36A43:
			case 0x36A4D:
			case 0x36A57:
			case 0x36A61:
			case 0x36A6B:
			case 0x36A75:
			case 0x36A7F:
			case 0x36A89:
				return new MirrorSkill();
			case 0x3447D:
				return new PullAirSkill();
			case 0x34533:
				return new DeadBackSkill();
			case 0x3459F:
				return new SpectreSkill();
			case 0x345F9:
				return new SkeletonSummonSkill();
			case 0x3460D:
			case 0x3460E:
				return new StrengthSkeleton();
			case 0x3465E:
				return new AbsorbBuffSkill();
			case 0x3471E:
			case 0x34728:
				return new BeheadedSkill();
			case 0x34722:
			case 0x3472C:
				return new ReviveSkill();
			case 0x348B5:
			case 0x348BF:
				return new GreenDragonSkill();
			case 0x348C9:
				return new ReefElementSkill();
			case 0x34919:
				return new NagaBaotuCrit();
			case 0x34987:
				return new HatchSkill();
			case 0x34A9F:
			case 0x34AA9:
				return new FlySnakeSkill();
			case 0x34B04:
			case 0x34B0E:
				return new PurifySkill();
			case 0x34C4D:
				return new GodPowerSkill();
			case 0x34C9D:
			case 0x34CA7:
				return new AbsorbSpiritSkill();
			case 0x34CB1:
				return new CtrlSummonSkill();
			case 0x34D0C:
				return new HellFlamesSkill();
			case 0x34E23:
			case 0x34E2D:
			case 0x4731B:
			case 0x47325:
				return new TwoBuffSkill();
			case 0x34E37:
				return new AnnihilateSkill();
			case 0x34E9B:
			case 0x375AB:
				return new BlackDragonSkill();
			case 0x34E9C:
			case 0x375AC:
			case 0x473E8:
			case 0x473F2:
				return new BlackBombSkill();
			case 0x34EEC:
			case 0x34EF6:
			case 0x375FB:
			case 0x37605:
			case 0x3760F:
			case 0x37619:
			case 0x37623:
			case 0x3762D:
			case 0x37637:
			case 0x37641:
				return new SummonHellFireSkill();
			case 0x350F3:
				return new AddMaxHpSkill();
			case 0x35143:
				return new OverloadSkill();
			case 0x351A7:
				return new KillRewardSkill();
			case 0x351B1:
				return new AddAtcSpeedSkill();
			case 0x351BB:
				return new MixingDrugsSkill();
			case 0x352D4:
			case 0x352DE:
			case 0x379E3:
			case 0x379ED:
				return new MissileSkill();
			case 0x35482:
				return new FightAwakenSkill();
			case 0x354D1:
				return new SnowSignSkill();
			case 0x3558F:
			case 0x35599:
				return new OgreMultiHarmSkill();
			case 0x3559B:
				return new OgreMultiCDSkill();
			case 0x356BB:
			case 0x356C5:
			case 0x37DCB:
			case 0x37DD5:
				return new FrendsSkill();
			case 0x356BD:
			case 0x356C7:
			case 0x37DCD:
			case 0x37DD7:
				return new AddFriendHpSkill();
			case 0x356BE:
			case 0x356C8:
			case 0x37DCE:
			case 0x37DD8:
				return new WildSputterSkill();
			case 0x357E8:
			case 0x357F2:
			case 0x3584B:
			case 0x35855:
			case 0x37EF8:
			case 0x37F02:
			case 0x37F20:
			case 0x37F2A:
			case 0x37F5B:
			case 0x37F5F:
			case 0x37F65:
			case 0x37F69:
				return new SpacialCrit();
			case 0x357E9:
			case 0x357F3:
			case 0x37EF9:
			case 0x37F03:
			case 0x37F21:
			case 0x37F2B:
				return new BladeMasterSkill();
			case 0x358B0:
			case 0x358BA:
			case 0x37FC0:
			case 0x37FCA:
				return new MagicStoreSkill();
			case 0x35978:
			case 0x38088:
			case 0x3A798:
			case 0x3F810:
				return new DarkArrowSkill();
			case 0x359DB:
			case 0x359E5:
			case 0x380EB:
			case 0x380F5:
				return new QiGongSkill();
			case 0x359DC:
			case 0x359E6:
				return new GoAlongSkill();
			case 0x359DE:
			case 0x359E8:
			case 0x380EE:
			case 0x380F8:
				return new GoAlongCDSkill();
			case 0x35A3F:
			case 0x35A49:
			case 0x3814F:
			case 0x38159:
			case 0x38177:
			case 0x38181:
				return new IceShockSkill();
			case 0x35B07:
			case 0x35B11:
			case 0x38217:
			case 0x38221:
				return new DeadAimSkill();
			case 0x3A7FB:
			case 0x3A805:
			case 0x41D2B:
			case 0x41D35:
				return new BeheadingSkill();
			case 0x3A7FC:
			case 0x3A806:
			case 0x41D2C:
			case 0x41D36:
				return new AngrySkill();
			case 0x3A7FD:
			case 0x3A807:
			case 0x41D2D:
			case 0x41D37:
				return new FullPowerSkill();
			case 0x3A860:
			case 0x3A86A:
			case 0x3CF70:
			case 0x3CF7A:
				return new DeadlyLinkSkill();
			case 0x3A863:
			case 0x3A86D:
			case 0x3CF73:
			case 0x3CF7D:
			{
				var s = new RecoveryContractSkill();
				s.SetIsEffectiveFlag(true);
				return s;
			}
			case 0x3A8C4:
			case 0x3A8CE:
			case 0x3CFD4:
			case 0x3CFDE:
				return new ThunderChargeSkill();
			case 0x3A8C6:
			case 0x3A8D0:
			case 0x3CFE0:
				return new ThunderBackSkill();
			case 0x3A8D1:
				return new ThunderAddMaxHPSkill();
			case 0x3A8D2:
			case 0x3CFE2:
				return new ThunderDieSkill();
			case 0x3A927:
			case 0x3A931:
				return new NinjaMarkSkill();
			case 0x3A928:
			case 0x3A932:
			case 0x3D038:
			case 0x3D042:
			case 0x3D04C:
			case 0x3D056:
			case 0x3D060:
			case 0x3D06A:
				return new NinjaAtcSkill();
			case 0x3D0FF:
			case 0x3D109:
				return new StrikeHeroSkill();
			case 0x3D100:
			case 0x3D10A:
				return new StiffSkill();
			case 0x3D164:
			case 0x3D16E:
			case 0x3F874:
			case 0x3F87E:
				return new SwordRainSkill();
			case 0x3D1C7:
			case 0x3D1D1:
			case 0x3F8D7:
			case 0x3F8E1:
				return new PullSkill();
			case 0x3D1C8:
			case 0x3D1D2:
			case 0x3F8D8:
			case 0x3F8E2:
				return new PowerAtkSkill();
			case 0x3D22E:
			case 0x3D238:
			case 0x3F93E:
			case 0x3F948:
				return new ZaiESkill();
			case 0x3D28F:
			case 0x3D299:
			case 0x3F99F:
			case 0x3F9A9:
				return new JibanSkill();
			case 0x3D290:
			case 0x3D29A:
			case 0x3F9A0:
			case 0x3F9AA:
				return new JibanBuffSkill();
			case 0x3D291:
			case 0x3D29B:
			case 0x3F9A1:
			case 0x3F9AB:
				return new SummonCometSkill();
			case 0x3D293:
			case 0x3D29D:
			case 0x3F9A3:
			case 0x3F9AD:
				return new JibanDeadSkill();
			case 0x3D2F3:
			case 0x3D2FD:
				return new BloodWellSkill();
			case 0x3D2F4:
			case 0x3D2FE:
				return new BloodBoomSkill();
			case 0x3D2F5:
			case 0x3D2FF:
				return new ExtinctionSkill();
			case 0x3D2F6:
			case 0x3D300:
				return new BloodBoomDeadSkill();
			case 0x3D357:
			case 0x3D361:
			case 0x3FA67:
			case 0x3FA71:
				return new ThreeSelfSkill();
			case 0x3D3BB:
			case 0x3D3C5:
			case 0x3FACB:
			case 0x3FAD5:
				return new DivisionSkill();
			case 0x3D420:
			case 0x3D42A:
				return new AbyssgazeSkill();
			case 0x3D421:
			case 0x3D42B:
				return new BaseAtkHarmSkill();
			case 0x3D483:
			case 0x3D48D:
			case 0x3FB93:
			case 0x3FB9D:
				return new SisterSkill();
			case 0x3D485:
			case 0x3D48F:
			case 0x3FB95:
			case 0x3FB9F:
				return new BrotherSkill();
			case 0x3D4E9:
			case 0x3D4F3:
				return new DamnedBloodSkill();
			case 0x3D54E:
			case 0x3D558:
				return new HunLingSkill();
			case 0x471FA:
				return new DissolutionSkill();
			case 0x473E4:
			case 0x473EE:
				return new ImprisonmentSkill();
			case 0x4757D:
				return new JumpSkill();
			case 0xABA35:
				return new StartFallSkill();
			default:
				return null;
		}
	}

	// RVA 0x112BFDC
	public static SkillBase CreateGeneralSkill(int skillID)
	{
		DataSkill data = DataBaseConfig<SkillConfig>.Instance.GetData(skillID);
		if (data.SkillType != 9)
		{
			return new GeneralSkill();
		}
		switch (skillID)
		{
			case 0xAAE61:
				return new StationTroopsSkill();
			case 0xAAE62:
				return new ChargeSkill();
			case 0xAAE63:
				return new TroopsSkill();
			case 0xAAE64:
				return new InverseStrategySkill();
			case 0xAAE6E:
				return new PridictionSkill();
			case 0xAAE70:
				return new HelpRefreshSkill();
			case 0xAAE71:
				return new AssistTeammateSkill();
			case 0xAAE72:
				return new UnionPridictionSkill();
			case 0xAB253:
				return new FireBirdSkill();
			case 0xAB64F:
				return new GroundFissureSkill();
			case 0xABE0B:
				return new HolyLightSkill();
			case 0xABE15:
				return new FrostNovaSkill();
			case 0xABE3D:
				return new BoneSurgerySkill();
			case 0xABE51:
				return new UnholyFrenzySkill();
			case 0xABE5B:
				return new ObsessionSkill();
			default:
				return null;
		}
	}

	// RVA 0x1130EA4
	public SkillFactory()
	{
		throw null;
	}
}
