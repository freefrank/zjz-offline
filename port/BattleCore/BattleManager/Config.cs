
namespace BattleManager;

public class Config
{
	public static class PATH
	{
		private const string ROOT_PATH = "../../common_modules/";

		private static string CONFIG_PATH;

		public static string UNIT_CONFIG;

		public static string WARBOSS_CONFIG;

		public static string EFFECT_CONFIG;

		public static string BUFF_CONFIG;

		public static string PROJECTILE_CONFIG;

		public static string SKILL_CONFIG;

		public static string SKILL_CONDITION_CONFIG;

		public static string TARGET_CONFIG;

		public static string BATTLE_CONFIG;

		public static string BUILDING_CONFIG;

		public static string SOUNDATKMELEE_CONFIG;

		public static string SYSTEMSOUND_CONFIG;

		public static string BGM_CONFIG;

		public static string Magic_CONFIG;

		public static string RUNE_CONFIG;

		public static string Head_CONFIG;

		public static string AIstrategy_CONFIG;

		public static string Title_CONFIG;

		public static string Const_Config;

		public static string String_Config;

		public static string PVE_Config;

		public static string Mer_Config;

		public static string Tower_Config;

		public static string ST_Config;

		public static string CLANAI_CONFIG;

		public const string AUDIO_SOUND_CONFIG = "Audio/Sound/";

		public const string GUIDE_SOUND_CONFIG = "Audio/GuideSound/";

		public const string EFFECT_SOUND_CONFIG = "Audio/EffectSound/";

		public const string SYSTEM_SOUND_CONFIG = "Audio/SystemSound/";

		public const string BGM_SOUND_CONFIG = "Audio/BGM/";

		public const string EN_AUDIO_SOUND_CONFIG = "Audio_en_/Sound/";

		public const string EN_GUIDE_SOUND_CONFIG = "Audio_en_/GuideSound/";

		public const string EN_EFFECT_SOUND_CONFIG = "Audio_en_/EffectSound/";

		public const string EN_SYSTEM_SOUND_CONFIG = "Audio_en_/SystemSound/";

		public const string EN_BGM_SOUND_CONFIG = "Audio_en_/BGM/";

		public const string JA_AUDIO_SOUND_CONFIG = "Audio_ja_/Sound/";

		public const string JA_GUIDE_SOUND_CONFIG = "Audio_ja_/GuideSound/";

		public const string JA_EFFECT_SOUND_CONFIG = "Audio_ja_/EffectSound/";

		public const string JA_SYSTEM_SOUND_CONFIG = "Audio_ja_/SystemSound/";

		public const string JA_BGM_SOUND_CONFIG = "Audio_ja_/BGM/";

		public const string TW_AUDIO_SOUND_CONFIG = "Audio_zh_tw_/Sound/";

		public const string TW_GUIDE_SOUND_CONFIG = "Audio_zh_tw_/GuideSound/";

		public const string TW_EFFECT_SOUND_CONFIG = "Audio_zh_tw_/EffectSound/";

		public const string TW_SYSTEM_SOUND_CONFIG = "Audio_zh_tw_/SystemSound/";

		public const string TW_BGM_SOUND_CONFIG = "Audio_zh_tw_/BGM/";

		// @@new Config.PATH: // RVA 0x10ECC0C (.cctor)
		// RVA 0x10ECC0C (.cctor)
		static PATH()
		{
			CONFIG_PATH = "configs/";
			UNIT_CONFIG = ROOT_PATH + CONFIG_PATH + "Unit.json";
			WARBOSS_CONFIG = ROOT_PATH + CONFIG_PATH + "WarBoss.json";
			EFFECT_CONFIG = ROOT_PATH + CONFIG_PATH + "EffectConfig.json";
			BUFF_CONFIG = ROOT_PATH + CONFIG_PATH + "BuffCfg.json";
			PROJECTILE_CONFIG = ROOT_PATH + CONFIG_PATH + "ProjectileCfg.json";
			SKILL_CONFIG = ROOT_PATH + CONFIG_PATH + "SkillCfg.json";
			SKILL_CONDITION_CONFIG = ROOT_PATH + CONFIG_PATH + "TriggerConditionCfg.json";
			TARGET_CONFIG = ROOT_PATH + CONFIG_PATH + "TargetCfg.json";
			BATTLE_CONFIG = ROOT_PATH + CONFIG_PATH + "BattleConfig.json";
			BUILDING_CONFIG = ROOT_PATH + CONFIG_PATH + "Building.json";
			SOUNDATKMELEE_CONFIG = ROOT_PATH + CONFIG_PATH + "SoundAtkMelee.json";
			SYSTEMSOUND_CONFIG = ROOT_PATH + CONFIG_PATH + "SystemSound.json";
			BGM_CONFIG = ROOT_PATH + CONFIG_PATH + "BGM.json";
			Magic_CONFIG = ROOT_PATH + CONFIG_PATH + "MagicCfg.json";
			RUNE_CONFIG = ROOT_PATH + CONFIG_PATH + "RuneConfig.json";
			Head_CONFIG = ROOT_PATH + CONFIG_PATH + "HeadConfig.json";
			AIstrategy_CONFIG = ROOT_PATH + CONFIG_PATH + "AIstrategy.json";
			Title_CONFIG = ROOT_PATH + CONFIG_PATH + "Title.json";
			Const_Config = ROOT_PATH + CONFIG_PATH + "const_def.json";
			String_Config = ROOT_PATH + CONFIG_PATH + "ShowDesc.json";
			PVE_Config = ROOT_PATH + CONFIG_PATH + "PVE.json";
			Mer_Config = ROOT_PATH + CONFIG_PATH + "Mercenary.json";
			Tower_Config = ROOT_PATH + CONFIG_PATH + "Tower.json";
			ST_Config = ROOT_PATH + CONFIG_PATH + "ST.json";
			CLANAI_CONFIG = ROOT_PATH + CONFIG_PATH + "Guild_AI.json";
		}
		// @@end
	}

	// RVA 0x10ECC04
	public Config()
	{

	}
}
