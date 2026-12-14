using System;
using System.Collections.Generic;
using data;
using ecs;
using form;
using game;
using java.util;
using kairo.unity.ecs;
using kairo.unity.form;
using kairo.unity.math;
using kairo.unity.ui;
using kairo.unity.util;
using surface;
using system.billing.ui;

namespace main;

public class AppData : SaveRecorder
{
	[Flags]
	public enum GameFlag
	{
		ExplainCustomerFollow = 1,
		FirstWarehouseComplete = 2,
		TownShopOpen = 4,
		DailyRankingStart = 8,
		FriendlyRateMoreThan1 = 0x10
	}

	[Flags]
	public enum StartFlag
	{
		DungeonGeneration = 1,
		RankPointGet = 2,
		VisitorGeneration = 4,
		ResidentAdd = 8,
		HighSpeed = 0x10,
		BuildSkip = 0x20,
		GachaStart = 0x40,
		KingdomStart = 0x80,
		TownShopOpen = 0x100,
		DailyRankingStart = 0x200,
		TropyStart = 0x400,
		ArenaStart = 0x800,
		Campaign = 0x1000,
		MonsterFarm = 0x2000,
		SlotHouse = 0x4000
	}

	private struct EventScript
	{
		public int[] Scr;

		public string Arg;

		public int CharaIndex;
	}

	private static AppData apdat_;

	private static Canvas canvas_;

	private static FormManager formMan_;

	public const sbyte YES = 0;

	public const sbyte NO = 1;

	public const sbyte CANCEL = 2;

	public static int MAP_SIZE;

	public const int APPLI_VERSION = 265;

	public const int LAST_SAVEDATA_VERSION = 265;

	public const int REGIST_WAIT = 1;

	public const int BUILD_TIMESTAMP_ALLOW = 7200;

	public static readonly int DEF_COLOR_BLACK;

	public static readonly int DEF_COLOR_WHITE;

	public static readonly int DEF_COLOR_BROWN;

	public static readonly int DEF_COLOR_BROWN2;

	public static readonly int DEF_COLOR_LIGHT_BROWN;

	public static readonly int DEF_COLOR_DARK_AQUA;

	public static readonly int DEF_COLOR_AQUA;

	public static readonly int DEF_COLOR_LIGHT_AQUA;

	public static readonly int DEF_COLOR_DEEP_BLUE;

	public static readonly int DEF_COLOR_GRAY;

	public static readonly int DEF_COLOR_GRAY2;

	public static readonly int DEF_COLOR_GRAY3;

	public static readonly int DEF_COLOR_GRAY4;

	public static readonly int DEF_COLOR_GRAY5;

	public static readonly int DEF_COLOR_GRAY6;

	public static readonly int DEF_COLOR_LIGHT_GRAY;

	public static readonly int DEF_COLOR_DARK_GRAY;

	public static readonly int DEF_COLOR_DARK_BLUE;

	public static readonly int DEF_COLOR_ORANGE;

	public static readonly int DEF_COLOR_LIGHT_BEIGE;

	public static readonly int DEF_COLOR_GREEN;

	public static readonly int DEF_COLOR_YELLOW_GREEN;

	public static readonly int DEF_COLOR_BLUE;

	public static readonly int DEF_COLOR_BLUE2;

	public static readonly int DEF_COLOR_BLUE3;

	public static readonly int DEF_COLOR_BLUE4;

	public static readonly int DEF_COLOR_PALE_BLUE;

	public static readonly int DEF_COLOR_PALE_BLUE2;

	public static readonly int DEF_COLOR_PALE_BLUE3;

	public static readonly int DEF_COLOR_INDIGO;

	public static readonly int DEF_COLOR_INDIGO2;

	public static readonly int DEF_DEEP_GREEN;

	public static readonly int DEF_COLOR_RED;

	public static readonly int DEF_COLOR_RED2;

	public static readonly int DEF_COLOR_DARK_RED;

	public static readonly int DEF_COLOR_YELLOW;

	public static readonly int DEF_COLOR_YELLOW2;

	public static readonly int DEF_COLOR_YELLOW3;

	public static readonly int DEF_COLOR_DARK_YELLOW;

	public static readonly int DEF_CURSOR_COLOR;

	public static readonly int DEF_CHARA_SHADOW_COLOR;

	public static readonly int DEF_CHARA_LIGHT_SHADOW_COLOR;

	public static readonly int DEF_SCROLL_BAR_BORDER_COLOR;

	public static readonly int DEF_SCROLL_BAR_BG_COLOR;

	public static readonly int DEF_SCROLL_BAR_KNOB_BORDER_COLOR;

	public static readonly int DEF_SCROLL_BAR_KNOB_BG_COLOR;

	public static readonly int COLOR_COMMAND_BG;

	public static readonly int COLOR_COMMAND_TEXT;

	public static readonly int ColorBlack;

	public static readonly int ColorWhite;

	public static readonly int ColorDarkGray;

	public static readonly int ColorGray;

	public static readonly int ColorLightGray;

	public static readonly int ColorBlue;

	public static readonly int ColorLightBlue;

	public static readonly int ColorRed;

	public static readonly int ColorYellow;

	public static readonly int ColorBrown;

	public static readonly int ColorLightBrown;

	public static readonly int ColorGold;

	public static readonly int ColorSilver;

	public static readonly int ColorLightSilver;

	public static readonly int ColorOrange;

	public static readonly int ColorAqua;

	public static readonly int ColorGreen;

	public const int ERR_NUM = int.MinValue;

	public BootForm frmBoot_;

	public GameForm frmGame_;

	public ExpeditionBattleForm frmExpeditionBattle_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_GAME = 1;

	public const int FORMID_RANK = 2;

	public const int FORMID_SUB = 3;

	public const int FORMID_TALK = 4;

	public const int FORMID_HELP = 5;

	public const int FORMID_PRINT = 6;

	public const int FORMID_DIALOG = 7;

	public const int FORMID_DEBUG = 8;

	public const int FORMID_AIRSHIP = 9;

	public const int FORMID_BATTLE = 10;

	public const int FORMID_EXPEDITION_BATTLE = 11;

	public const int RSSYS_SAVE_NUM_MAX = 10;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SYSSAVE_BACKUP = 2;

	public const int RSSYS_SAVE1_BACKUP = 3;

	public const int RSSYS_SYSSAVE_BROKEN = 6;

	public const int RSRES_XLS = 0;

	public const int RSRES_EVENT = 1;

	public const int RSRES_SOUND = 2;

	public const int RSRES_TITLE = 3;

	public const int RSRES_COM = 4;

	public const int RSRES_COM2 = 5;

	public const int RSRES_GAME = 6;

	public const int RSRES_GAME2 = 7;

	public const int RSRES_FUKIDASHI = 8;

	public const int RSRES_CHIP = 9;

	public const int RSRES_FURNITURE = 10;

	public const int RSRES_CHARA = 11;

	public const int RSRES_BODY = 12;

	public const int RSRES_EYE = 13;

	public const int RSRES_FACE = 14;

	public const int RSRES_FOOT = 15;

	public const int RSRES_HAND = 16;

	public const int RSRES_MOUTH = 17;

	public const int RSRES_SHADOW = 18;

	public const int RSRES_SHOES = 19;

	public const int RSRES_NATURE = 20;

	public const int RSRES_WALL = 21;

	public const int RSRES_MONSTER = 22;

	public const int RSRES_BUILDING = 23;

	public const int RSRES_NUM = 24;

	public const int RSRES_WEAPON = 25;

	public const int RSRES_GAUGE = 26;

	public const int RSRES_MATERIAL = 27;

	public const int RSRES_EFFECT = 28;

	public const int RSRES_VEHICLE = 29;

	public const int RSRES_GADGET = 30;

	public const int RSRES_BODY_EX = 31;

	public const int RSRES_AIRSHIP = 32;

	public const int RSRES_GACHA = 33;

	public const int RSRES_MAP = 34;

	public const int RSRES_BATTLE = 35;

	public const int RSRES_EXPEDITION = 36;

	public const int RSRES_END = 37;

	public static readonly string[][] RSFILENAMESS;

	public ResourceManager resCom_;

	public ResourceManager resCom2_;

	public ResourceManager resGame_;

	public ResourceManager resGame2_;

	public ResourceManager resFukidashi_;

	public ResourceManager resChip_;

	public ResourceManager resFurniture_;

	public ResourceManager resChara_;

	public ResourceManager resBody_;

	public ResourceManager resEye_;

	public ResourceManager resFace_;

	public ResourceManager resFoot_;

	public ResourceManager resHand_;

	public ResourceManager resMouth_;

	public ResourceManager resShadow_;

	public ResourceManager resShoes_;

	public ResourceManager resNature_;

	public ResourceManager resWall_;

	public ResourceManager resMonster_;

	public ResourceManager resBuilding_;

	public ResourceManager resNum_;

	public ResourceManager resWeapon_;

	public ResourceManager resGauge_;

	public ResourceManager resMaterial_;

	public ResourceManager resEffect_;

	public ResourceManager resVehicle_;

	public ResourceManager resGadget_;

	public ResourceManager resBodyEx_;

	public ResourceManager resAirship_;

	public ResourceManager resGacha_;

	public ResourceManager resBattle_;

	public ResourceManager resEvent_;

	public ResourceManager resExpedition_;

	public ResourceManager resSound_;

	public Dictionary<ResourceManager, int[][]> imageAnimationInfos_;

	private static readonly object imageAnimationLock_;

	public const int SOFT_NONE = 0;

	public const int SOFT_KETTEI = 1;

	public const int SOFT_SYURYOU = 2;

	public const int SOFT_MODORU = 3;

	public const int SOFT_HAI = 4;

	public const int SOFT_IIE = 5;

	public const int SOFT_KAKUNIN = 6;

	public const int SOFT_SAVE = 7;

	public const int SOFT_MENU = 8;

	public const int SOFT_MY = 9;

	public const int SOFT_HIGH_RANK = 10;

	public const int SOFT_SITE = 11;

	public const int SOFT_REKIDAI = 12;

	public const int SOFT_WEEK = 13;

	public const int SOFT_FLOOR = 14;

	public const int SOFT_PASSWORD = 15;

	public const int SOFT_RENAME = 16;

	public const int SOFT_ROTATE = 17;

	public const int SOFT_REMOVE = 18;

	public const int SOFT_SWITCH = 19;

	public const int SOFT_CANCEL = 20;

	public const int SOFT_NEXT = 21;

	public const int SOFT_CLOSE = 22;

	public const int SOFT_SUPPORT = 23;

	public const int SOFT_OMAKASE = 24;

	public const int SOFT_ZENBU = 25;

	public const int SOFT_NAKAMI = 26;

	public const int SOFT_RIREKI = 27;

	public const int SOFT_YOSOU = 28;

	public const int SOFT_FOCUS = 29;

	public const int SOFT_ALL_RETURN = 30;

	public const int SOFT_ORDER = 31;

	public const int SOFT_RESTORE = 32;

	public const int SOFT_RESET = 33;

	public const int SOFT_X1 = 34;

	public const int SOFT_X10 = 35;

	public const int SOFT_X50 = 36;

	public const int SOFT_KIYAKU = 37;

	public const int SOFT_SETTING = 38;

	public static readonly string[] softLabels_;

	public const int SYSGAMESAVEP_END = 0;

	public static readonly Property[] defSysGameSaveP_;

	public const int SYSGAMESAVEI_SAVE_DATE = 1;

	public const int SYSGAMESAVEI_SAVE_YEAR = 2;

	public const int SYSGAMESAVEI_SAVE_MONTH = 3;

	public const int SYSGAMESAVEI_HIGHSCORE = 4;

	public const int SYSGAMESAVEI_RANK = 5;

	public const int SYSGAMESAVEI_END = 6;

	public static readonly int[] defSysGameSaveI_;

	public const int SYSGAMESAVEL_END = 1;

	public static readonly long[] defSysGameSaveL_;

	public const int SYSGAMESAVES_SAVE_NAME = 0;

	public const int SYSGAMESAVES_SAVE_MONEY = 1;

	public const int SYSGAMESAVES_END = 2;

	public static readonly string[] defSysGameSaveS_;

	public const int SYSGAMESAVEB_END = 0;

	public static readonly byte[][] defSysGameSaveB_;

	public const int SYSSAVEP_END = 10;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_CURRENT_SAVE = 6;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 7;

	public const int SYSSAVEI_CURRENCY = 8;

	public const int SYSSAVEI_PADMODE = 9;

	public const int SYSSAVEI_FIRST_VERSION = 10;

	public const int SYSSAVEI_FIRST_BOOT = 11;

	public const int SYSSAVEI_BOOT_COUNT = 12;

	public const int SYSSAVEI_SAVE_DATA_VERSION = 13;

	public const int SYSSAVEI_LAST_SAVE_SLOT = 14;

	private const int SYSSAVEI_YEAR = 15;

	public const int SYSSAVEI_GAME_SPEED = 16;

	public const int SYSSAVEI_HIGHSCORE_NEW_RECORD = 17;

	public const int SYSSAVEI_IMAGE_ATLAS_ENABLE = 18;

	public const int SYSSAVEI_HUMAN_DRAW_CUT_RATE = 19;

	public const int SYSSAVEI_INTERSTITIAL_AD_ENABLE_2 = 20;

	public const int SYSSAVEI_DRAW = 21;

	public const int SYSSAVEI_AUTO_SAVE = 22;

	public const int SYSSAVEI_EVENT_CUT = 23;

	public const int SYSSAVEI_SAVE_EXISTS = 24;

	public const int SYSSAVEI_SCREEN = 25;

	public const int SYSSAVEI_ZOOM_OUT = 26;

	public const int SYSSAVEI_DRAW_NIGHT = 27;

	public const int SYSSAVEI_AGREE_KIYAKU = 28;

	public const int SYSSAVEI_BAN_CHECK = 29;

	public const int SYSSAVEI_LAST_PVP_FRIEND_ID = 30;

	public const int SYSSAVEI_RESIDENT_LIST_SORT_ORDER_1 = 31;

	public const int SYSSAVEI_RESIDENT_LIST_SORT_ORDER_2 = 32;

	public const int SYSSAVEI_RESIDENT_LIST_SORT_ORDER_3 = 33;

	public const int SYSSAVEI_RESIDENT_LIST_SORT_CONDITION_1 = 34;

	public const int SYSSAVEI_RESIDENT_LIST_SORT_CONDITION_2 = 35;

	public const int SYSSAVEI_RESIDENT_LIST_SORT_CONDITION_3 = 36;

	public const int SYSSAVEI_EXHIBIT_AUTO_REPLACE = 37;

	public const int SYSSAVEI_END = 38;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_MONEY_NET_HIGHSCORE = 3;

	public const int SYSSAVEL_WEEK_RANK = 4;

	public const int SYSSAVEL_ALL_RANK = 5;

	public const int SYSSAVEL_BEGIN_TIME_MILLIS = 6;

	public const int SYSSAVEL_PLAY_TIME_MILLIS = 7;

	public const int SYSSAVEL_FLAG = 8;

	public const int SYSSAVEL_LAST_LOGIN_DATE = 9;

	public const int SYSSAVEL_LOGIN_DAILY_COUNT = 10;

	public const int SYSSAVEL_FIRST_BOOT_TIME_MILLIS = 11;

	public const int SYSSAVEL_CREATED_ENTITES_NUM = 12;

	public const int SYSSAVEL_TIME_ZONE_SAVE_TIME_MILLIS = 13;

	public const int SYSSAVEL_END = 14;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_ERROR = 2;

	public const int SYSSAVES_TIME_ZONE = 3;

	public const int SYSSAVES_SAVE_ERROR = 4;

	public const int SYSSAVES_END = 5;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_KAIRO_SERVICE = 0;

	public const int SYSSAVEB_EVENT = 1;

	public const int SYSSAVEB_GAME_FRIENDS = 2;

	public const int SYSSAVEB_BAN_LOG = 3;

	public const int SYSSAVEB_END = 4;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int DATA_CHIP = 0;

	public const int DATA_EVENT = 1;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_END = 1;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_INIT = 0;

	public const int SAVEI_CURSOR_X = 1;

	public const int SAVEI_CURSOR_Y = 2;

	public const int SAVEI_QUALITY = 3;

	public const int SAVEI_ENDING = 4;

	public const int SAVEI_SAVEDATA_VERSION = 5;

	public const int SAVEI_FLAG = 6;

	public const int SAVEI_SEASON = 7;

	public const int SAVEI_MONTH = 8;

	public const int SAVEI_WEEK = 9;

	public const int SAVEI_DAY = 10;

	public const int SAVEI_TIME = 11;

	public const int SAVEI_TICKET = 12;

	public const int SAVEI_DRAW_WALL = 13;

	public const int SAVEI_DRAW_FUKIDASHI_HUMAN = 14;

	public const int SAVEI_DRAW_FUKIDASHI_BUILD = 15;

	public const int SAVEI_DRAW_INFO = 16;

	public const int SAVEI_RESOLUTION = 17;

	public const int SAVEI_BEST_TOWN_RANK = 18;

	public const int SAVEI_GENDER = 19;

	public const int SAVEI_MAP = 25;

	public const int SAVEI_CLOUD_REMOVED_NUM = 26;

	public const int SAVEI_DISPATCH_COUNT = 27;

	public const int SAVEI_TREASURE_ANALYSIS_COUNT = 28;

	public const int SAVEI_TOTAL_VISITOR_NUM = 29;

	public const int SAVEI_MANU_FLAG = 30;

	public const int SAVEI_DUNGEON_VICTORY_COUNT = 31;

	public const int SAVEI_DUNGEON_SORTIE_COUNT = 32;

	public const int SAVEI_BOSS_BATTLE_SORTIE_COUNT = 33;

	public const int SAVEI_DUNGEON_LOSE_COUNT = 34;

	public const int SAVEI_BOSS_BATTLE_LOSE_COUNT = 35;

	public const int SAVEI_START_FLAG = 36;

	public const int SAVEI_TOTAL_HELPER_COUNT = 37;

	public const int SAVEI_HELPER_BONUS_COUNT = 38;

	public const int SAVEI_BEST_FRIEND_NUM = 39;

	public const int SAVEI_BATTLE_SCORE_ADD_DAY = 40;

	public const int SAVEI_BATTLE_SCORE_SEND_DAY = 41;

	public const int SAVEI_BATTLE_SCORE_RECIEVE_DAY = 42;

	public const int SAVEI_ENTRY_CAMPAIGN_ID = 43;

	public const int SAVEI_ENTRY_CAMPAIGN_ID_BACKUP = 44;

	public const int SAVEI_SAVEDATA_APPLI_VERSION = 45;

	public const int SAVEI_CHALLENGE_MISSION_ID = 46;

	public const int SAVEI_MISSION_DATE = 47;

	public const int SAVEI_MISSION_TOTAL_CLEAR = 48;

	public const int SAVEI_BEST_PVP_BATTLE_RANK = 49;

	public const int SAVEI_PVP_BATTLE_RANK_STAGE = 50;

	public const int SAVEI_PVP_BATTLE_RANK_POINT = 51;

	public const int SAVEI_PVP_ATK_WIN_COUNT = 52;

	public const int SAVEI_PVP_ATK_LOSE_COUNT = 53;

	public const int SAVEI_PVP_DEF_LOSE_COUNT = 54;

	public const int SAVEI_PVP_DEF_WIN_COUNT = 55;

	public const int SAVEI_PVP_HIGHEST_POWER = 56;

	public const int SAVEI_HATCH_MONSTER_NUM = 57;

	public const int SAVEI_MONSTER_SHOP_RANK = 58;

	public const int SAVEI_MONSTER_SHOP_LEVEL = 59;

	public const int SAVEI_BEST_ENDLESS_DUNGEON = 60;

	public const int SAVEI_SLOT_LOGIN_DAY_COUNT = 61;

	public const int SAVEI_SLOT_STOCK_COUNT = 62;

	public const int SAVEI_RESIDENT_SPEED_UP_EFFECT_FRAMES = 63;

	public const int SAVEI_BEST_BATTLE_SCORE_RANK = 64;

	public const int SAVEI_BOSS_BATTLE_BONUS_CHANCE_EXTRA_RATE = 65;

	public const int SAVEI_SHORTCUT_SHOW = 66;

	public const int SAVEI_FREE_TRIAL_FRIEND_REST_NUM = 67;

	public const int SAVEI_INHERITANCE_COMPENSATED = 68;

	public const int SAVEI_RELOCATION_SHOP_EXPANSION_COUNT = 69;

	public const int SAVEI_RELOCATION_SHOP_EXPANDED_CAPACITY = 70;

	public const int SAVEI_MONSTER_FARM_EXPANSION_COUNT = 71;

	public const int SAVEI_MONSTER_FARM_EXPANDED_CAPACITY = 72;

	public const int SAVEI_MARRIAGES_TOTAL_NUM = 73;

	public const int SAVEI_BIRTHS_TOTAL_NUM = 74;

	public const int SAVEI_BAN_CHECK = 75;

	public const int SAVEI_BEST_PVP_BATTLE_RANK_RECEIVED_REWARD = 76;

	public const int SAVEI_END = 77;

	public static readonly int[] defSaveI_;

	public const int SAVEL_HELPER_ENTITY_ID = 0;

	public const int SAVEL_BATTLE_SCORE = 1;

	public const int SAVEL_SAVEDATA_DATE = 2;

	public const int SAVEL_BATTLE_SCORE_SEND_POINT = 3;

	public const int SAVEL_BEST_BATTLE_SCORE_POINT = 4;

	public const int SAVEL_GUERRILLA_SHARED_LAST_TIME_MILLIS = 5;

	public const int SAVEL_FIRST_BOOT_TIME_MILLIS = 6;

	public const int SAVEL_END = 7;

	public static readonly long[] defSaveL_;

	public static int SAVES_NAME;

	public static int SAVES_NOTIFY_BONUS;

	public static int SAVES_END;

	public static readonly string[] defSaveS_;

	public const int SAVEB_KAIRO_SERVICE = 0;

	public const int SAVEB_WORLD = 1;

	public const int SAVEB_FACILITY = 2;

	public const int SAVEB_JOB = 3;

	public const int SAVEB_EVENT = 4;

	public const int SAVEB_ITEM = 5;

	public const int SAVEB_CHIP = 6;

	public const int SAVEB_RESEARCH = 7;

	public const int SAVEB_VALUABLE = 8;

	public const int SAVEB_TUTORIAL = 9;

	public const int SAVEB_EQUIP = 10;

	public const int SAVEB_SKILL = 11;

	public const int SAVEB_CAMPAIGN = 12;

	public const int SAVEB_MONSTER = 13;

	public const int SAVEB_MISSION = 14;

	public const int SAVEB_MATERIAL_SHOP = 15;

	public const int SAVEB_SPECIAL_BOSS = 16;

	public const int SAVEB_TROPY = 17;

	public const int SAVEB_DELAY_EVENTS = 18;

	public const int SAVEB_EXCHANGE = 19;

	public const int SAVEB_HOUSE = 20;

	public const int SAVEB_SURVEY = 21;

	public const int SAVEB_COLLECTION = 22;

	public const int SAVEB_END = 23;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public string platform_;

	public static readonly string MEDAL_NAME;

	public const int PRIORITY_DRAW = 0;

	public const int PRIORITY_PERFORMANCE = 1;

	public const int RESOLUTION_HIGH = 0;

	public const int RESOLUTION_MIDDLE = 1;

	public const int RESOLUTION_LOW = 2;

	public const int DRAW_FUKIDASHI_ALL = 0;

	public const int DRAW_FUKIDASHI_HUMAN = 1;

	public const int DRAW_FUKIDASHI_BUILD = 2;

	public const int DRAW_FUKIDASHI_NONE = 3;

	private bool autoSave_;

	private bool autoSaveEnable_;

	public bool loadAfterSave_;

	public static int currentSaveSlot_;

	public const int DIR_UP = 0;

	public const int DIR_RIGHT = 1;

	public const int DIR_DOWN = 2;

	public const int DIR_LEFT = 3;

	public const int DIR_END = 4;

	public const int START = 0;

	public const int END = 1;

	public static long updateTime_;

	public static long drawTime_;

	public Vector<DelayEvent> delayEvents_;

	private int eventParam_;

	public const int WINDOW_NONE = 0;

	public const int WINDOW_BASE = 1;

	public const int WINDOW_DIALOG = 2;

	public const int WINDOW_TALK = 3;

	public const int WINDOW_FULL = 4;

	public static readonly int[][] WINDOW_SIZES;

	private static readonly int[] WINDOW_SEBS;

	public const int WINDOW_FLAG_CANCEL_BUTTON = 1;

	public const int WINDOW_FLAG_NO_EFFECT = 2;

	public const int COM_CHARA_SOFKO = 39;

	public const int COM_CHARA_ASSIST = 28;

	public const int COM_CHARA_GURAD = 34;

	public const int COM_CHARA_RESIDENT_F = 37;

	public const int COM_CHARA_FARMER_M = 38;

	public const int COM_CHARA_STAFF_KIOSK = 41;

	public const int CHARA_ASSIST = 0;

	public const int CHARA_KOUJI = 1;

	public const int CHARA_WAIRO = 2;

	public const int CHARA_PUMPKIN = 6;

	public const int DAY_SECOND = 300;

	public const int FRAME_TIME = 14;

	public const int ONE_MONTH_DAY = 2;

	public const int TIME_ZONE_EARLY_MORNING = 0;

	public const int TIME_ZONE_MORNING = 1;

	public const int TIME_ZONE_DAYTIME = 2;

	public const int TIME_ZONE_EVENING = 3;

	public const int TIME_ZONE_NIGHT = 4;

	public const int TIME_ZONE_MIDNIGHT = 5;

	public const int HOUR_EARLY_MORNING = 6;

	public const int HOUR_MORNING = 7;

	public const int HOUR_DAYTIME = 8;

	public const int HOUR_EVENING = 16;

	public const int HOUR_NIGHT = 19;

	public const int HOUR_MIDNIGHT = 21;

	public const int SEASON_SPRING = 0;

	public const int SEASON_SUMMER = 1;

	public const int SEASON_AUTUMN = 2;

	public const int SEASON_WINTER = 3;

	public const int SEASON_END = 4;

	public static readonly string[] SEASON_STRS;

	public Vector<int[]> returnTownPopupBuffer_;

	public const int GAME_SPEED_NORMAL = 0;

	public const int GAME_SPEED_HIGH_SPEED = 1;

	public const int EVERYDAY = 0;

	public const int SUNDAY = 1;

	public const int MONDAY = 2;

	public const int TUESDAY = 3;

	public const int WEDNESDAY = 4;

	public const int THURSDAY = 5;

	public const int FRIDAY = 6;

	public const int SATURDAY = 7;

	public static readonly string[] WEEK_NAME;

	public const int DRAW_HIGH = 0;

	public const int DRAW_LOW = 1;

	public const int AUTO_SAVE_HIGH = 0;

	public const int AUTO_SAVE_LOW = 1;

	public const int EVENT_CUT_OFF = 0;

	public const int EVENT_CUT_ON = 1;

	private const int INITIAL_POINT = 10;

	private const long INITIAL_MONEY = 1000L;

	public const int CURRENCY_POINT = 0;

	public const int CURRENCY_MONEY = 1;

	public const int CURRENCY_COIN = 2;

	public const int CURRENCY_STAMINA = 3;

	public const int CURRENCY_TICKET = 4;

	public const int CURRENCY_GOLD_COIN = 5;

	public const int CURRENCY_SILVER_COIN = 6;

	public const int CURRENCY_COPPER_COIN = 7;

	public static readonly int[][] COST_SUBSTITUTE_RATE_TABLE;

	public bool reservedAllInit_;

	public bool timezoneColorEnable_;

	public int saveLine_;

	public bool showHpCost_;

	public int depthRate_;

	public static readonly string COIN_SALE_BEGINNER_SALE_PRODUCT_ID;

	public static readonly string COIN_SALE_FIRST_OF_MONTH_PRODUCT_ID;

	public static readonly string COIN_SALE_LOGIN_EVERY_5_DAYS_PRODUCT_ID;

	public int debugRealTimeChangeYears;

	public int debugRealTimeChangeDays;

	public int debugRealTimeChangeHours;

	public int debugRealTimeChangeMinutes;

	public bool debugAutoSaveOff;

	public bool openKairoRoom;

	public bool openWairodungeon;

	public bool debugNoBanCheck;

	public static readonly Dictionary<string, int> VariableTagReplacementTable;

	public static readonly Dictionary<string, string> StringTagReplacementTable;

	private bool isRandomPickup_;

	private int randomPickupNum_;

	private static List<EventScript> randomPickupEventScripts_;

	private bool skipSaveBackup_;

	private static readonly object resSoundLock_;

	private int[] keyList;

	private int[] playSeTable_;

	private long[] playSeTime_;

	private int playSeCount_;

	private int[] playSeFinal_table;

	private object SaveSystemLockObj_;

	private static readonly long baseTime;

	private static readonly int daySec;

	public static int COMP_OVER_UP;

	public static int COMP_OVER;

	public static int COMP_UNDER;

	public static int COMP_LESS;

	public static int COMP_EQUAL;

	public static int COMP_NOT_EQUAL;

	private int[] getEvenlyDivisionArea_tmp_;

	public static int FILL_MARGIN_W;

	public static int FILL_MARGIN_H;

	public int windowFrame_;

	private int[] transormTopView_tmp;

	private int[] getIsometricView_tmp;

	private int[] getCellCenter_tmp;

	private int[] getCellLocation_tmp;

	public const int ZSOP_TYPE_DYNAMIC = 0;

	public const int ZSOP_TYPE_STATIC = 1;

	public const int ZSOP_TYPE_END = 2;

	public const int ZSOP_ID = 0;

	public const int ZSOP_RES = 1;

	public const int ZSOP_DEPTH = 2;

	public const int ZSOP_SEB = 3;

	public const int ZSOP_FRAME = 4;

	public const int ZSOP_X = 5;

	public const int ZSOP_Y = 6;

	public const int ZSOP_W = 7;

	public const int ZSOP_H = 8;

	public const int ZSOP_SX = 9;

	public const int ZSOP_SY = 10;

	public const int ZSOP_SW = 11;

	public const int ZSOP_SH = 12;

	public const int ZSOP_LAYER = 13;

	public const int ZSOP_ALPHA = 14;

	public const int ZSOP_COLOR = 15;

	public const int ZSOP_ANGLE = 16;

	public const int ZSOP_IMG_RES = 17;

	public const int ZSOP_END = 18;

	private int[] zsortObjectSizes_;

	private int[][][] zsortObjects_;

	public int depthLayerMax_;

	private int frame_;

	private Matrix matrix_;

	public int maxDepthLayer_;

	private int[] getBRectSeb_tmp;

	private int[] crossPointTmp_;

	private int[] drawCommand_tmp;

	private static int[][] fukidashiSprites_;

	public const int BUTTON_ACCOUNTDELETE_VALUE = 20220808;

	private const int INITIAL_COIN_NUM = 0;

	public const int EVENT_HAVE_NO_EQUIP = 0;

	public const int EVENT_CAN_NOT_EQUIP = 1;

	public const int EVENT_CURRENT_EQUIP = 2;

	public const int EVENT_GRASS_WAREHOUSE_COMPLETE = 3;

	public const int EVENT_WOOD_WAREHOUSE_COMPLETE = 4;

	public const int EVENT_FOOD_WAREHOUSE_COMPLETE = 5;

	public const int EVENT_IRON_WAREHOUSE_COMPLETE = 6;

	public const int EVENT_MAGIC_WAREHOUSE_COMPLETE = 7;

	public const int EVENT_MONEY_NOT_ENOUGH = 8;

	public const int EVENT_GRASS_NOT_ENOUGH = 9;

	public const int EVENT_WOOD_NOT_ENOUGH = 10;

	public const int EVENT_FOOD_NOT_ENOUGH = 11;

	public const int EVENT_IRON_NOT_ENOUGH = 12;

	public const int EVENT_MAGIC_NOT_ENOUGH = 13;

	public const int EVENT_NO_TROPHY_REWARD = 14;

	public const int EVENT_RESIDENT_DISMISS = 15;

	public const int EVENT_RESIDENT_CAN_NOT_DISMISS = 16;

	public const int EVENT_KING_CAN_NOT_DISMISS = 17;

	public const int EVENT_JOB_UNFOUND = 18;

	public const int EVENT_HAVE_NO_FACILITY = 19;

	public const int EVENT_FIRST_TALK = 21;

	public const int EVENT_STAMINA_NOT_ENOUGH = 24;

	public const int EVENT_STAMINA_WAREHOUSE_COMPLETE = 25;

	public const int EVENT_MAX_WAREHOUSES_NUM = 26;

	public const int EVENT_ITEM_NOT_ENOUGH = 27;

	public const int EVENT_NO_RECRUIT_CHANCE = 28;

	public const int EVENT_FIRST_HIGHSPEED_BUTTON_PUSH = 35;

	public const int EVENT_LOGIN_ANNOUNCE = 56;

	public const int EVENT_BATTLE_SCORE_RESULT = 57;

	public const int EVENT_BATTLE_SCORE_LATE = 58;

	public const int EVENT_MISSION_SUCCESS = 59;

	public const int EVENT_MISSION_FAIURE = 60;

	public const int EVENT_INHERIT_BORDER = 75;

	public const int EVENT_FIRST_MONSTER_DROP_EGG = 76;

	public const int EVENT_FIRST_SHARE_BONUS1 = 77;

	public const int EVENT_FIRST_SHARE_BONUS2 = 78;

	public const int EVENT_SHARE_BONUS_FREE = 79;

	public const int EVENT_FIRST_REVIEW_BONUS = 80;

	public const int EVENT_CAN_NOT_USE_GLOBAL_ITEM = 81;

	public const int EVENT_CAN_NOT_SET_SKILL = 82;

	public const int EVENT_TOWN_AREA_EXPANDED = 83;

	public const int EVENT_CAN_NOT_SET_SKILL_BY_JOB = 85;

	public const int EVENT_THE_EQUIPMENT_IS_FOR_WOMEN = 86;

	public const int EVENT_TOWN_AREA_EXPANSION_CHIP_DESTRUCT = 87;

	public const int EVENT_CLEAR_AREA_AND_GET_TOWNHALL = 94;

	public const int EVENT_RESIDENT_GROW_LOCK_EXPLAIN = 95;

	public const int EVENT_BEFORE_GO_TO_REVIEW = 96;

	public const int EVENT_CAN_NOT_REMOVE_SKILL_NOW = 98;

	public const int EVENT_CAMPAIGN_COMPENSATION = 174;

	public const int EVENT_BLACKSMITH_CHANGE_COMPENSATION = 175;

	public const int EVENT_UNRELEASED_JOB_COMPENSATION = 176;

	public static readonly int[] NOT_ENOUGH_EVENTS;

	public const int RESCOM_IMG_TRAIN_ICON = 96;

	public const int RESCOM_IMG_TEST = 111;

	public const int RESCOM_IMG_EVENT_CHARA = 136;

	public const int RESCOM_IMG_ICON_ACCESSORY = 171;

	public const int RESCOM_IMG_ICON_BODY = 172;

	public const int RESCOM_IMG_ICON_HEAD = 173;

	public const int RESCOM_IMG_ICON_ITEM = 174;

	public const int RESCOM_IMG_ICON_SHEILD = 175;

	public const int RESCOM_IMG_ICON_SKILL = 176;

	public const int RESCOM_IMG_ICON_WEAPON = 177;

	public const int RESCOM_IMG_ICON_ITEM_L = 184;

	public const int RESCOM_IMG_ICON_TROPHY = 196;

	public const int RESCOM_IMG_ICON_RESEARCH = 236;

	public const int RESCOM_IMG_ICON_TREASURED_ARTICLE = 255;

	public const int RESCOM_IMG_ICON_FIELD_ATTRIBUTE = 266;

	public const int RESCOM_IMG_BG_CHIP_00 = 283;

	public const int RESCOM_IMG_ICON_MAP_CHIP = 291;

	public const int RESCOM_SEB_CURSOR = 0;

	public const int RESCOM_SEB_CURSOR_NO = 1;

	public const int RESCOM_SEB_FINGER = 2;

	public const int RESCOM_SEB_FINGER_L = 3;

	public const int RESCOM_SEB_FINGER_R = 4;

	public const int RESCOM_SEB_TOP_BAR = 5;

	public const int RESCOM_SEB_NUM_BLUE_X2 = 6;

	public const int RESCOM_SEB_LINE = 7;

	public const int RESCOM_SEB_SCROLL_ARW = 8;

	public const int RESCOM_SEB_FUKIDASHI_BACK = 10;

	public const int RESCOM_SEB_MENU_FRAME = 11;

	public const int RESCOM_SEB_MENU_BUTTON = 12;

	public const int RESCOM_SEB_MENU_MINI = 13;

	public const int RESCOM_SEB_MENU_SIDE = 14;

	public const int RESCOM_SEB_MENU_SIDE_SELECT = 15;

	public const int RESCOM_SEB_WIDNOW_BASE = 16;

	public const int RESCOM_SEB_BUILD_MENU_BUTTON = 17;

	public const int RESCOM_SEB_BUILD_MENU_BACK_00 = 18;

	public const int RESCOM_SEB_TALK_WINDOW_BASE = 19;

	public const int RESCOM_SEB_DIALOG_BASE = 20;

	public const int RESCOM_SEB_ROLLMONEY = 21;

	public const int RESCOM_SEB_NUM_L_00_X2 = 22;

	public const int RESCOM_SEB_NUM_S_02_X2 = 23;

	public const int RESCOM_SEB_DAY = 24;

	public const int RESCOM_SEB_NUM_M_02_X2 = 25;

	public const int RESCOM_SEB_NUM_BLUE = 26;

	public const int RESCOM_SEB_EXPAND_TYPE_SELECT = 27;

	public const int RESCOM_SEB_FUKIDASHI_BACK_01 = 28;

	public const int RESCOM_SEB_NUMBER_CIRCLE = 29;

	public const int RESCOM_SEB_WALLPAPER_00 = 30;

	public const int RESCOM_SEB_WINDOW_BASE_MINI = 31;

	public const int RESCOM_SEB_BUTTON_BASE = 32;

	public const int RESCOM_SEB_CANCEL_BUTTON = 33;

	public const int RESCOM_SEB_ROLLMONEY_MINI = 34;

	public const int RESCOM_SEB_EXPAND_MATERIAL = 35;

	public const int RESCOM_SEB_PLUS_BUTTON = 36;

	public const int RESCOM_SEB_CHARA_WAIT_UP = 37;

	public const int RESCOM_SEB_CHARA_WAIT_DOWN = 39;

	public const int RESCOM_SEB_ARW_L = 40;

	public const int RESCOM_SEB_CHARA_JUMP = 41;

	public const int RESCOM_SEB_CHARA_CLAP_UP = 42;

	public const int RESCOM_SEB_COIN = 46;

	public const int RESCOM_SEB_PUSH = 47;

	public const int RESCOM_SEB_NEWS_TITLE = 48;

	public const int RESCOM_SEB_ARW_UD = 49;

	public const int RESCOM_SEB_LAMP_MINI = 50;

	public const int RESCOM_SEB_COIN_SHOP_STAND = 51;

	public const int RESCOM_SEB_NUM_YELLOW = 52;

	public const int RESCOM_SEB_MAI = 53;

	public const int RESCOM_SEB_COIN_FLASH = 54;

	public const int RESCOM_SEB_COIN_MINI = 55;

	public const int RESCOM_SEB_ICON_ATTRIBUTE = 56;

	public const int RESCOM_SEB_CLOCK_HAND = 57;

	public const int RESCOM_SEB_ICON_GENERATION = 58;

	public const int RESCOM_SEB_GENDER = 59;

	public const int RESCOM_SEB_SATISFACTION_GAUGE = 60;

	public const int RESCOM_SEB_INFO_INPUT_ICON = 61;

	public const int RESCOM_SEB_LOCK = 62;

	public const int RESCOM_SEB_SELECT_BUTTON = 63;

	public const int RESCOM_SEB_MAP_SELECT_BG = 64;

	public const int RESCOM_SEB_NEW = 65;

	public const int RESCOM_SEB_CURRENT = 66;

	public const int RESCOM_SEB_UNDERGROUND = 67;

	public const int RESCOM_SEB_CHANGE_ARROW = 68;

	public const int RESCOM_SEB_HEART = 69;

	public const int RESCOM_SEB_TRAIN_BOX = 70;

	public const int RESCOM_SEB_AFFINITY_BACK = 71;

	public const int RESCOM_SEB_SKEW_ARROW = 72;

	public const int RESCOM_SEB_TRAIN_SET_GROUND = 73;

	public const int RESCOM_SEB_ICON_GENERATION2 = 74;

	public const int RESCOM_SEB_TRAIN_CURSOR_EMPTY = 75;

	public const int RESCOM_SEB_FRAME = 76;

	public const int RESCOM_SEB_NUM_S_02 = 77;

	public const int RESCOM_SEB_NUM_M_02 = 78;

	public const int RESCOM_SEB_STAR = 79;

	public const int RESCOM_SEB_TRAIN_SIDE = 80;

	public const int RESCOM_SEB_GENERATION_FRAME = 81;

	public const int RESCOM_SEB_GENERATION_STR = 82;

	public const int RESCOM_SEB_SPEED_UP_BUTTON = 83;

	public const int RESCOM_SEB_ATO = 84;

	public const int RESCOM_SEB_INVEST_BUTTON = 85;

	public const int RESCOM_SEB_EXP = 86;

	public const int RESCOM_SEB_LEVEL_UP = 87;

	public const int RESCOM_SEB_INVEST_GAUGE = 88;

	public const int RESCOM_SEB_NEWS_MINI_ICON = 89;

	public const int RESCOM_SEB_MAP_BG = 90;

	public const int RESCOM_SEB_CHARA_SAD = 91;

	public const int RESCOM_SEB_MAX = 92;

	public const int RESCOM_SEB_MENU_STATUS_FRAME_00 = 93;

	public const int RESCOM_SEB_HIGHSCORE_BG = 94;

	public const int RESCOM_SEB_NEW_RECORD = 95;

	public const int RESCOM_SEB_RANKING_LIST_FRAME = 96;

	public const int RESCOM_SEB_RANKING_RECORD_FRAME = 97;

	public const int RESCOM_SEB_RECRUIT_BG = 98;

	public const int RESCOM_SEB_NUM_S_01 = 99;

	public const int RESCOM_SEB_ICON_DAY_OF_WEEK = 100;

	public const int RESCOM_SEB_MANUAL_BG = 101;

	public const int RESCOM_SEB_MANUAL_TRAIN = 102;

	public const int RESCOM_SEB_TRAIN_ICON = 104;

	public const int RESCOM_SEB_BG3 = 105;

	public const int RESCOM_SEB_HOUSE_POLICY_BOX = 106;

	public const int RESCOM_SEB_LOSE = 107;

	public const int RESCOM_SEB_WIN = 108;

	public const int RESCOM_SEB_APPLY_FRAME = 109;

	public const int RESCOM_SEB_NUM_S_03 = 110;

	public const int RESCOM_SEB_NUM_M_02_RED = 111;

	public const int RESCOM_SEB_NUM_RED = 112;

	public const int RESCOM_SEB_FUKIDASHI_BACK_2 = 113;

	public const int RESCOM_SEB_HOME = 114;

	public const int RESCOM_SEB_RESEARCH_ICON = 115;

	public const int RESCOM_SEB_NO_TARGET = 116;

	public const int RESCOM_SEB_LV_MINI = 117;

	public const int RESCOM_SEB_ITEM_SLOT_MINI = 118;

	public const int RESCOM_SEB_SEASON_AFFINITY = 119;

	public const int RESCOM_SEB_SEASON_STRS = 120;

	public const int RESCOM_SEB_NUM_RED_X2 = 121;

	public const int RESCOM_SEB_MONEY_HP = 122;

	public const int RESCOM_SEB_BOKAN = 123;

	public const int RESCOM_SEB_GET_L = 124;

	public const int RESCOM_SEB_EFFECT_00 = 125;

	public const int RESCOM_SEB_CHARA_WAIT_LEFT = 126;

	public const int RESCOM_SEB_CHARA_WAIT_FRONT = 127;

	public const int RESCOM_SEB_UPPER_UNDER_AFFINITY = 128;

	public const int RESCOM_SEB_MISSION_BUTTON = 129;

	public const int RESCOM_SEB_MISSION_GAUGE = 130;

	public const int RESCOM_SEB_MISSION_FRAME = 131;

	public const int RESCOM_SEB_MISSION = 132;

	public const int RESCOM_SEB_NUM_M_03 = 133;

	public const int RESCOM_SEB_CANCEL_BUTTON_S = 134;

	public const int RESCOM_SEB_LIMIT_UP = 135;

	public const int RESCOM_SEB_LOCK_MINI = 136;

	public const int RESCOM_SEB_RESEARCHER_MARK = 137;

	public const int RESCOM_SEB_SHORTAGE = 138;

	public const int RESCOM_SEB_COCO = 139;

	public const int RESCOM_SEB_EVENT_CHARAS = 140;

	public const int RESCOM_SEB_BG_NORMAL = 141;

	public const int RESCOM_SEB_HELP_00 = 142;

	public const int RESCOM_SEB_NUM_S_02_BLUE_X2 = 143;

	public const int RESCOM_SEB_CURRENCY_TYPE = 144;

	public const int RESCOM_SEB_INTERVAL_BONUS = 145;

	public const int RESCOM_SEB_MAX_MINI = 146;

	public const int RESCOM_SEB_DIALOG_BUTTON = 147;

	public const int RESCOM_SEB_AFFINITY_HEART = 148;

	public const int RESCOM_SEB_FULL_WINDOW_BASE = 149;

	public const int RESCOM_SEB_BUTTON_00 = 150;

	public const int RESCOM_SEB_TOWN_FLAG = 151;

	public const int RESCOM_SEB_PROFILE_BG = 152;

	public const int RESCOM_SEB_NUM_S_01_LV = 153;

	public const int RESCOM_SEB_NEW_X4 = 154;

	public const int RESCOM_SEB_FRAME_00 = 155;

	public const int RESCOM_SEB_FRAME_01 = 156;

	public const int RESCOM_SEB_BG_00 = 157;

	public const int RESCOM_SEB_FUKIDASHI_BACK_03 = 158;

	public const int RESCOM_SEB_CHECK_CROSS_MINI = 159;

	public const int RESCOM_SEB_BG_01 = 160;

	public const int RESCOM_SEB_CHARA_LIST_BOX = 161;

	public const int RESCOM_SEB_BUTTON_MINI_00 = 162;

	public const int RESCOM_SEB_LIFE_FUKIDASHI = 163;

	public const int RESCOM_SEB_END_OF_LIFE_BG = 164;

	public const int RESCOM_SEB_LAND = 165;

	public const int RESCOM_SEB_MATERIAL_ICON = 166;

	public const int RESCOM_SEB_MISSION_WIND_FRAME = 167;

	public const int RESCOM_SEB_MISSION_WIND_BUTTON = 168;

	public const int RESCOM_SEB_MAX_X4 = 170;

	public const int RESCOM_SEB_EXPLORE_MARK = 171;

	public const int RESCOM_SEB_ICON = 172;

	public const int RESCOM_SEB_BG_02 = 173;

	public const int RESCOM_SEB_BUTTON_01 = 175;

	public const int RESCOM_SEB_KAIRO_CLUB_BANNER = 176;

	public const int RESCOM_SEB_FRAME_02 = 177;

	public const int RESCOM_SEB_EQUIPMENT_FRAME_00 = 178;

	public const int RESCOM_SEB_EQUIPMENT_FRAME_01 = 179;

	public const int RESCOM_SEB_SKILL_SLOT = 180;

	public const int RESCOM_SEB_SKILL_FRAME = 181;

	public const int RESCOM_SEB_FACILITY_INFO_FRAME = 182;

	public const int RESCOM_SEB_BUTTON_LEVEL_UP = 183;

	public const int RESCOM_SEB_SHOP_SELECT_BOX = 184;

	public const int RESCOM_SEB_SHOP_TAB = 185;

	public const int RESCOM_SEB_SHOP_FRAME = 186;

	public const int RESCOM_SEB_SHOP_CATEGORY = 187;

	public const int RESCOM_SEB_SHOP_EXPLAIN_BALLOON = 188;

	public const int RESCOM_SEB_ARW = 189;

	public const int RESCOM_SEB_LEVEL_BOX = 190;

	public const int RESCOM_SEB_PEACE_RATE = 191;

	public const int RESCOM_SEB_BUTTON_HIGHSCORE = 192;

	public const int RESCOM_SEB_CURTAIN = 193;

	public const int RESCOM_SEB_TROPHY_REWARD_ICON = 194;

	public const int RESCOM_SEB_EX_CONTENTS = 214;

	public const int RESCOM_SEB_PLUS_BUTTON_01 = 215;

	public const int RESCOM_SEB_JOB_GACHA_BUTTON = 216;

	public const int RESCOM_SEB_MINI_STAR = 217;

	public const int RESCOM_SEB_RANK_2X = 218;

	public const int RESCOM_SEB_GACHA_EXEC_BUTTON = 219;

	public const int RESCOM_SEB_GACHA_PRIZE_SAMPLE_BOX = 220;

	public const int RESCOM_SEB_GACHA_PRICE_BOX = 221;

	public const int RESCOM_SEB_GACHA_TYPE_BOX = 222;

	public const int RESCOM_SEB_GACHA_S_RANK_FRAME = 223;

	public const int RESCOM_SEB_ICON_ITEM_COIN = 224;

	public const int RESCOM_SEB_USE = 225;

	public const int RESCOM_SEB_FULL = 226;

	public const int RESCOM_SEB_ICON_RESEARCH = 227;

	public const int RESCOM_SEB_RESEARCH_GAUGE = 228;

	public const int RESCOM_SEB_RESEARCH_FRAME = 229;

	public const int RESCOM_SEB_RESEARCH_BUTTON = 230;

	public const int RESCOM_SEB_NUM_S_01_1 = 231;

	public const int RESCOM_SEB_ICON_TOWN_NUMBER = 232;

	public const int RESCOM_SEB_SPEED_UP = 233;

	public const int RESCOM_SEB_FULL_WINDOW_BOTTOM_FRAME = 234;

	public const int RESCOM_SEB_CHAIR = 235;

	public const int RESCOM_SEB_ICON_TREASURE_00 = 236;

	public const int RESCOM_SEB_NUM_M_02_YELLOW = 237;

	public const int RESCOM_SEB_RESEARCH_RECYCLE_BUTTON = 238;

	public const int RESCOM_SEB_RESEARCH_FIND_FRAME = 239;

	public const int RESCOM_SEB_ITEM_WINDOW = 240;

	public const int RESCOM_SEB_FRIEND_FRAME1 = 241;

	public const int RESCOM_SEB_FRIEND_FRAME0 = 242;

	public const int RESCOM_SEB_FRIEND_BUTTON1 = 243;

	public const int RESCOM_SEB_FRIEND_BUTTON0 = 244;

	public const int RESCOM_SEB_TOMMOROW_RANK_FRAME0 = 245;

	public const int RESCOM_SEB_FRIEND_SELECT_BOX = 246;

	public const int RESCOM_SEB_ICON_TREASURED_ARTICLE = 247;

	public const int RESCOM_SEB_DIA = 248;

	public const int RESCOM_SEB_TREASURED_ARTICLE_BASE = 249;

	public const int RESCOM_SEB_TREASURED_ARTICLE_TAB = 250;

	public const int RESCOM_SEB_GLASS = 251;

	public const int RESCOM_SEB_FRIEND_BED_CALL = 252;

	public const int RESCOM_SEB_FRIEND_MARK = 253;

	public const int RESCOM_SEB_NET_RESIST = 254;

	public const int RESCOM_SEB_MINI_WINDOW = 255;

	public const int RESCOM_SEB_REQUEST_BUTTON = 256;

	public const int RESCOM_SEB_GROW_SUB_MENU = 257;

	public const int RESCOM_SEB_NUMBER_CIRCLE_MINI = 258;

	public const int RESCOM_SEB_COFFIN = 259;

	public const int RESCOM_SEB_GACHA_ANNOUNCE = 260;

	public const int RESCOM_SEB_GACHA_ICON = 261;

	public const int RESCOM_SEB_DEFEATE_FRAME = 262;

	public const int RESCOM_SEB_BLACKSMITH_BG = 263;

	public const int RESCOM_SEB_BLACKSMITH_FUKI = 264;

	public const int RESCOM_SEB_BLACKSMITH_BTN = 265;

	public const int RESCOM_SEB_ITEMBOX_BACK = 266;

	public const int RESCOM_SEB_TROPHY_TOP = 267;

	public const int RESCOM_SEB_TROPHY_FRAME = 268;

	public const int RESCOM_SEB_ITEM = 269;

	public const int RESCOM_SEB_CAMPAIGN_FRAME = 270;

	public const int RESCOM_SEB_SYNC_BTN = 271;

	public const int RESCOM_SEB_JOB_SHOP_FRAME = 272;

	public const int RESCOM_SEB_JOB_SHOP_TAB = 273;

	public const int RESCOM_SEB_MISSION_COMPLETE = 274;

	public const int RESCOM_SEB_CAMPAIGN_TIMER = 275;

	public const int RESCOM_SEB_RANKUP_PANEL = 276;

	public const int RESCOM_SEB_POTENTIAL = 277;

	public const int RESCOM_SEB_START_KINGDOM = 278;

	public const int RESCOM_SEB_NUM_M_02_GREEN = 279;

	public const int RESCOM_SEB_COIN_TRADE_SHOP = 280;

	public const int RESCOM_SEB_MASTER_HALL = 281;

	public const int RESCOM_SEB_AUTO_SAVE = 282;

	public const int RESCOM_SEB_MONSTER_GROW_FRAME = 283;

	public const int RESCOM_SEB_ENDLESS_DUNGEON = 284;

	public const int RESCOM_SEB_DUNGEON_ROOM_BG = 285;

	public const int RESCOM_SEB_SP_DUNGEON_BUTTON = 286;

	public const int RESCOM_SEB_SP_DUNGEON_WINDOW = 287;

	public const int RESCOM_SEB_SLOT_HOUSE = 288;

	public const int RESCOM_SEB_SLOT_FRAME = 289;

	public const int RESCOM_SEB_BOSS_BALLOON = 290;

	public const int RESCOM_SEB_GUERRILLA_SHARE_BUTTON = 291;

	public const int RESCOM_SEB_FAVORITE_SETTING_BUTTON = 292;

	public const int RESCOM_SEB_NUM_S_01_RED = 293;

	public const int RESCOM_SEB_ICON_FISH = 294;

	public const int RESCOM_SEB_ICON_INSECT = 295;

	public const int RESCOM_SEB_ICON_ART = 296;

	public const int RESCOM_SEB_ITEM_REVERSE_U = 297;

	public const int RESCOM_SEB_FAQ = 298;

	public const int RESCOM_SEB_ICON_TOWN_NUMBER_2 = 299;

	public const int RESCOM_SEB_FRIENDSHIP_GAUGE = 300;

	public const int RESCOM_SEB_MARRIED_MARK = 301;

	public const int RESCOM_SEB_BABY = 302;

	public const int RESCOM_SEB_JOB_SELECT_BUTTON = 303;

	public const int RESCOM_SEB_CHILD_MARK = 304;

	public const int RESCOM_SEB_NUM18 = 999;

	public const int RESNUM_SEB_NUM_GREEN_M_00_X4 = 0;

	public const int RESNUM_SEB_NUM_RED_M_00_X4 = 1;

	public const int RESNUM_SEB_NUM_GREEN_L_00_X4 = 2;

	public const int RESNUM_SEB_NUM_RED_L_00_X4 = 3;

	public const int RESNUM_SEB_NUM_GREEN_S_00 = 4;

	public const int RESGAME_IMG_BACK = 70;

	public const int RESGAME_IMG_DISPATCH_AREA_EXPLAIN_BOX = 75;

	public const int RESGAME_IMG_DISPATCH_AREA_ICON = 76;

	public const int RESGAME_SEB_SELECT_FRAME = 0;

	public const int RESGAME_SEB_BACK_ALPHA = 1;

	public const int RESGAME_SEB_BUILD_BUTTON = 2;

	public const int RESGAME_SEB_EXPAND_ARROW = 3;

	public const int RESGAME_SEB_POPUP = 4;

	public const int RESGAME_SEB_AREA_CURSOR = 5;

	public const int RESGAME_SEB_EXTEND = 6;

	public const int RESGAME_SEB_CUSTOMER_LVUP_FRAME = 7;

	public const int RESGAME_SEB_PRESENT_BOX = 8;

	public const int RESGAME_SEB_EXCLAMATION_MARK = 9;

	public const int RESGAME_SEB_FLARE = 10;

	public const int RESGAME_SEB_FLOOR_LABEL = 11;

	public const int RESGAME_SEB_FLOOR_BUTTON = 12;

	public const int RESGAME_SEB_BUILD_BUTTON_01 = 13;

	public const int RESGAME_SEB_SELECT_ROUTE_BUTTON = 14;

	public const int RESGAME_SEB_MAIL = 15;

	public const int RESGAME_SEB_MONTHLY_REPORT_BG = 16;

	public const int RESGAME_SEB_SEASON_BG = 17;

	public const int RESGAME_SEB_MINI_BUTTON = 18;

	public const int RESGAME_SEB_PASSENGER_NUM = 19;

	public const int RESGAME_SEB_GAME_SPEED_BUTTON = 20;

	public const int RESGAME_SEB_VISITOR_LIST = 21;

	public const int RESGAME_SEB_LV = 22;

	public const int RESGAME_SEB_LEVEL_UP_MINI = 23;

	public const int RESGAME_SEB_EFFECT_00 = 24;

	public const int RESGAME_SEB_COMPLETE = 25;

	public const int RESGAME_SEB_INFLUENCE_EFFECT = 26;

	public const int RESGAME_SEB_INFLUENCE_UP = 27;

	public const int RESGAME_SEB_INFLUENCE_DOWN = 28;

	public const int RESGAME_SEB_PARAM_STR = 29;

	public const int RESGAME_SEB_SOLD_OUT = 30;

	public const int RESGAME_SEB_DEBUG = 31;

	public const int RESGAME_SEB_MONEY_JUMP = 32;

	public const int RESGAME_SEB_CUSTOMER_STATE = 33;

	public const int RESGAME_SEB_NUM_PLATFORM = 34;

	public const int RESGAME_SEB_REWARD_GAUGE = 35;

	public const int RESGAME_SEB_REWARD_ICON = 36;

	public const int RESGAME_SEB_COLLECT_FUKIDASHI = 37;

	public const int RESGAME_SEB_TIME_GAUGE = 38;

	public const int RESGAME_SEB_POINT_GET_BG = 39;

	public const int RESGAME_SEB_ITEM_GET = 40;

	public const int RESGAME_SEB_ITEM_GET_FRAME = 41;

	public const int RESGAME_SEB_NARROW = 42;

	public const int RESGAME_SEB_RETURN_REASON = 43;

	public const int RESGAME_SEB_FARE_UP = 44;

	public const int RESGAME_SEB_FARE_UP_FRAME = 45;

	public const int RESGAME_SEB_FARE_UP_PLATFORM = 46;

	public const int RESGAME_SEB_FARE_UP_ALL = 47;

	public const int RESGAME_SEB_CLEANING = 48;

	public const int RESGAME_SEB_ITEM_LABEL = 49;

	public const int RESGAME_SEB_POPULATION_GAUGE = 50;

	public const int RESGAME_SEB_UP = 51;

	public const int RESGAME_SEB_WICKET_OPEN = 52;

	public const int RESGAME_SEB_WICKET_CLOSE = 53;

	public const int RESGAME_SEB_FIND_NEW_RESEARCH = 54;

	public const int RESGAME_SEB_DIR_ARROW = 55;

	public const int RESGAME_SEB_LOCATION_AFFINITY = 56;

	public const int RESGAME_SEB_EXPAND_AREA_NUM_FRAME = 57;

	public const int RESGAME_SEB_DEBUG_ARROW = 58;

	public const int RESGAME_SEB_AFFINITY_BALL = 59;

	public const int RESGAME_SEB_FEVER_GAUGE_00 = 60;

	public const int RESGAME_SEB_FEVER_BUTTON = 61;

	public const int RESGAME_SEB_FEVER_METER = 62;

	public const int RESGAME_SEB_FEVER_EFFECT_00 = 63;

	public const int RESGAME_SEB_FEVER_EFFECT_01 = 64;

	public const int RESGAME_SEB_FULL = 65;

	public const int RESGAME_SEB_TUTORIAL_FRAME = 66;

	public const int RESGAME_SEB_VIP = 67;

	public const int RESGAME_SEB_VIP_BUTTON = 68;

	public const int RESGAME_SEB_FRONT_CUT_BUTTON = 69;

	public const int RESGAME_SEB_STATUS_BAR_00_X2 = 70;

	public const int RESGAME_SEB_MENU_BUTTON_X4 = 71;

	public const int RESGAME_SEB_TOWN_AREA_FRAME = 72;

	public const int RESGAME_SEB_DISPATCH_AREA_FRAME = 73;

	public const int RESGAME_SEB_LAND_BOARD = 74;

	public const int RESGAME_SEB_RECOVERY = 78;

	public const int RESGAME_SEB_GET_POINT_ICON = 79;

	public const int RESGAME_SEB_EXP_MINI = 80;

	public const int RESGAME_SEB_SUB_MENU_BUTTON = 81;

	public const int RESGAME_SEB_TOOLTIP_00 = 82;

	public const int RESGAME_SEB_ZZZ = 83;

	public const int RESGAME_SEB_RANK_GAUGE = 84;

	public const int RESGAME_SEB_TENT = 85;

	public const int RESGAME_SEB_POPUP_00 = 86;

	public const int RESGAME_SEB_LEVEL_UP_FRAME = 87;

	public const int RESGAME_SEB_RETURN_TOWN_POPUP = 88;

	public const int RESGAME_SEB_RETURN_BUTTON = 89;

	public const int RESGAME_SEB_ASSIGN_BUTTON = 90;

	public const int RESGAME_SEB_LEVEL_BOX = 91;

	public const int RESGAME_SEB_BOSS = 92;

	public const int RESGAME_SEB_GUEST = 93;

	public const int RESGAME_SEB_RESIDENT_ADD_BUTTON = 94;

	public const int RESGAME_SEB_RECRUIT_BUTTON = 95;

	public const int RESGAME_SEB_TENT_GUEST = 96;

	public const int RESGAME_SEB_BOTTOM_INFO_BAR = 97;

	public const int RESGAME_SEB_BOTTOM_MINI_BUTTON = 98;

	public const int RESGAME_SEB_POPUP_FRAME_00 = 99;

	public const int RESGAME_SEB_WAREHOUSE_BALLOON = 100;

	public const int RESGAME_SEB_SELECT_INFO_BALLOON = 101;

	public const int RESGAME_SEB_TROPHY_GET = 102;

	public const int RESGAME_SEB_HIGH_SPEED_MODE_BUTTON = 103;

	public const int RESGAME_SEB_NOTICE_POPUP = 104;

	public const int RESGAME_SEB_BOTTOM_COMMENT_BAR = 105;

	public const int RESGAME_SEB_GACHA_BUTTON_X4 = 106;

	public const int RESGAME_SEB_STAMINA_BOX = 107;

	public const int RESGAME_SEB_STAMINA_COLLECT_BUTTON = 108;

	public const int RESGAME_SEB_RANKUP_BUTTON = 109;

	public const int RESGAME_SEB_TIME_FRAME = 110;

	public const int RESGAME_SEB_SPEED_UP_ICON = 111;

	public const int RESGAME_SEB_CALL_SHIP_BUTTON = 112;

	public const int RESGAME_SEB_BELONG_BUTTON = 113;

	public const int RESGAME_SEB_UNLOCK_BUTTON = 114;

	public const int RESGAME_SEB_RESCUE_FLAG = 115;

	public const int RESGAME_SEB_UNLOCK_BUTTON_2 = 116;

	public const int RESGAME_SEB_BUILD_SKIP_BUTTON = 117;

	public const int RESGAME_SEB_UNASSIGNED_BALLOON = 118;

	public const int RESGAME_SEB_RESTART_EXPLORATION_BUTTON = 119;

	public const int RESGAME_SEB_FACILITY_LOCK = 120;

	public const int RESGAME_SEB_LAB_FRAME = 121;

	public const int RESGAME_SEB_CONQUEST_BUTTON = 122;

	public const int RESGAME_SEB_CONQUEST_MEMBER_ICON = 123;

	public const int RESGAME_SEB_DUNGEON_FRAME = 124;

	public const int RESGAME_SEB_DUNGEON_BG_00 = 125;

	public const int RESGAME_SEB_ATTACK_STR = 126;

	public const int RESGAME_SEB_TUTORIAL_FRAME_2 = 127;

	public const int RESGAME_SEB_FACILITY_MENU_BUTTON = 128;

	public const int RESGAME_SEB_RESEARCH_EXPLAIN = 129;

	public const int RESGAME_SEB_TREASURE_OPEN_BUTTON = 130;

	public const int RESGAME_SEB_MOON_GAUGE = 131;

	public const int RESGAME_SEB_RANKING_BOARD = 132;

	public const int RESGAME_SEB_BUILD_INFO = 133;

	public const int RESGAME_SEB_ASSIGN_LODGER_BUTTON = 134;

	public const int RESGAME_SEB_HINT_BALLOON = 135;

	public const int RESGAME_SEB_TUTORIAL_BALLOON_0 = 136;

	public const int RESGAME_SEB_TUTORIAL_BALLOON_1 = 137;

	public const int RESGAME_SEB_HITUJI_BANZAI_UP = 138;

	public const int RESGAME_SEB_HITUJI_WAIT_UP = 142;

	public const int RESGAME_SEB_HITUJI_WALK_UP = 146;

	public const int RESGAME_SEB_CAMPAIGN_MONSTER = 151;

	public const int RESGAME_SEB_CAMPAIGN_COMPLATE = 152;

	public const int RESGAME_SEB_CONQUEST_MENU_BUTTON = 153;

	public const int RESGAME_SEB_RANDOM_ARENA = 154;

	public const int RESGAME_SEB_MONSTER_EGG_BUTTON = 155;

	public const int RESGAME_SEB_ADVENTURER_BED_BUTTON = 156;

	public const int RESGAME_SEB_BOSS_CAMERA_EFFECT01 = 157;

	public const int RESGAME_SEB_BOSS_CAMERA_EFFECT02 = 158;

	public const int RESGAME_SEB_RESIDENT_SPEED_UP_ICON = 159;

	public const int RESGAME_SEB_SKILL_BALLOON = 160;

	public const int RESGAME_SEB_SKILL_RATE_UP_ICON = 161;

	public const int RESGAME_SEB_FULL_BALLOON = 162;

	public const int RESGAME_SEB_SHORTCUT_KEY_BUTTON = 163;

	public const int RESGAME_SEB_ATTACK_ENEMY_NUM_BOX = 164;

	public const int RESGAME_SEB_SURVEY_BUTTON = 165;

	public const int RESGAME_SEB_TENT_02 = 166;

	public const int RESGAME_SEB_ASSIGN_TANA_BUTTON = 167;

	public const int RESGAME_SEB_AROUND_EFFECT_BOARD = 168;

	public const int RESGAME_SEB_MARRIAGE_SELECT_BUTTON = 169;

	public const int RESGAME_SEB_MARRIED_SYMBOL = 170;

	public const int RESGAME_SEB_BOTTOM_BAR_00 = 171;

	public const int RESCHIP_IMG_CHIP_WATER_EDGE = 35;

	public const int RESCHIP_SEB_CHIP00 = 0;

	public const int RESCHIP_SEB_CHIP_ANIME_2P = 1;

	public const int RESCHIP_SEB_CHIP_WATER_EDGE = 2;

	public const int RESCHIP_SEB_CHIP_SIDE = 3;

	public const int RESFURNITURE_SEB_FURNITURE00 = 0;

	public const int RESFURNITURE_SEB_FURNITURE01 = 1;

	public const int RESCHARA_SEB_WAIT_UP = 0;

	public const int RESCHARA_SEB_WALK_UP = 4;

	public const int RESCHARA_SEB_EQUIP_WALK_UP = 8;

	public const int RESCHARA_SEB_EQUIP_WAIT_UP = 12;

	public const int RESCHARA_SEB_ATTACK_SWORD_UP = 16;

	public const int RESCHARA_SEB_LIFT_UP = 20;

	public const int RESCHARA_SEB_SLEEP_UP = 24;

	public const int RESCHARA_SEB_DOWN_UP = 28;

	public const int RESCHARA_SEB_PULL_UP = 32;

	public const int RESCHARA_SEB_BANZAI_UP = 36;

	public const int RESCHARA_SEB_HAND_UP = 40;

	public const int RESCHARA_SEB_SIT_UP = 44;

	public const int RESCHARA_SEB_ATTACK_MAGIC_UP = 48;

	public const int RESCHARA_SEB_BATH_WAIT_UP = 52;

	public const int RESCHARA_SEB_ATTACK_GUN_UP = 56;

	public const int RESCHARA_SEB_HORSE_WALK_UP = 60;

	public const int RESCHARA_SEB_SHIP_WALK_UP = 64;

	public const int RESCHARA_SEB_ATTACK_BOW_UP = 68;

	public const int RESCHARA_SEB_ATTACK_SPEAR_UP = 72;

	public const int RESCHARA_SEB_CART_UP = 76;

	public const int RESCHARA_SEB_CART_LOAD_UP = 80;

	public const int RESCHARA_SEB_SWIM_WALK_UP = 84;

	public const int RESCHARA_SEB_MEAL_UP = 88;

	public const int RESCHARA_SEB_EQUIP_TORCH_UP = 92;

	public const int RESCHARA_SEB_ATTACK_SCOOP_UP = 96;

	public const int RESCHARA_SEB_EQUIP_DRINK_UP = 100;

	public const int RESCHARA_SEB_TIRED_WALK_UP = 104;

	public const int RESCHARA_SEB_RESCUE_WALK_UP = 108;

	public const int RESCHARA_SEB_HORSE_LOAD_WALK_UP = 112;

	public const int RESCHARA_SEB_EQUIP_CLIMB_UP = 116;

	public const int RESCHARA_SEB_EQUIP_JUMP_UP = 120;

	public const int RESCHARA_SEB_EQUIP_LOOKOUT_WAIT_UP_00 = 124;

	public const int RESCHARA_SEB_EQUIP_LOOKOUT_WAIT_UP_01 = 128;

	public const int RESCHARA_SEB_EQUIP_LOOKOUT_WAIT_UP_02 = 132;

	public const int RESCHARA_SEB_EQUIP_LOOKOUT_WAIT_UP_03 = 136;

	public const int RESCHARA_SEB_EQUIP_LOOKOUT_SLEEP_UP = 140;

	public const int RESCHARA_SEB_EQUIP_POW_UP = 144;

	public const int RESCHARA_SEB_EQUIP_CHANGE_PAJAMA_UP = 148;

	public const int RESCHARA_SEB_EQUIP_LIFT_PRODUCT_WALK_UP = 152;

	public const int RESCHARA_SEB_EQUIP_GREETING_UP = 156;

	public const int RESCHARA_SEB_EQUIP_CATCH_UP = 160;

	public const int RESCHARA_SEB_EQUIP_DAMAGE_UP = 164;

	public const int RESCHARA_SEB_EQUIP_TUMBLE_UP = 168;

	public const int RESCHARA_SEB_LIFT_ANIMAL_WALK_UP = 172;

	public const int RESCHARA_SEB_WHEELBARROW_UP = 176;

	public const int RESCHARA_SEB_WHEELBARROW_LOAD_UP = 180;

	public const int RESCHARA_SEB_BREEDING_UP = 184;

	public const int RESCHARA_SEB_EQUIP_DAMAGE_2_UP = 188;

	public const int RESCHARA_SEB_TIRED_WAIT_UP = 192;

	public const int RESCHARA_SEB_EQUIP_DASH_UP = 196;

	public const int RESCHARA_SEB_TALK_UP = 200;

	public const int RESCHARA_SEB_COOKING_WAIT_UP_00 = 204;

	public const int RESCHARA_SEB_COOKING_WAIT_UP_01 = 208;

	public const int RESCHARA_SEB_COOKING_WAIT_UP_02 = 212;

	public const int RESCHARA_SEB_DRAGON_WALK_UP = 216;

	public const int RESCHARA_SEB_DRAGON_LOAD_WALK_UP = 220;

	public const int RESCHARA_SEB_EQUIP_ARECHI_RIGHT = 224;

	public const int RESCHARA_SEB_TONAKAI_WALK_UP = 228;

	public const int RESCHARA_SEB_TONAKAI_LOAD_WALK_UP = 232;

	public const int RESCHARA_SEB_MONSKURUMA_WALK_UP = 236;

	public const int RESCHARA_SEB_MONSKURUMA_LOAD_WALK_UP = 240;

	public const int RESCHARA_SEB_FISHING0_RIGHT = 244;

	public const int RESCHARA_SEB_FISHING1_RIGHT = 248;

	public const int RESCHARA_SEB_FISHING2_RIGHT = 252;

	public const int RESCHARA_SEB_FISHING3_RIGHT = 256;

	public const int RESCHARA_SEB_DANCE_UP = 260;

	public const int EVENT_CHARA_PUMPKIN = 0;

	public const int EVENT_CHARA_ASSIST = 8;

	public const int EVENT_CHARA_GUARD = 9;

	public const int EVENT_CHARA_MYSTERY_ROBOT = 10;

	public const int EVENT_CHARA_SOFKO_PRINCESS = 11;

	public const int EVENT_CHARA_CHAIRMAN = 14;

	public const int EVENT_CHARA_NEIGHBORHOOD_KING = 15;

	public const int EVENT_CHARA_KAIROKUN = 17;

	public static readonly int[][] EVENT_CHARA_UV;

	public const int RESNATURE_IMG_SOIL_OBJ02 = 8;

	public const int RESNATURE_SEB_TREE00 = 0;

	public const int RESNATURE_SEB_ORE00 = 1;

	public const int RESNATURE_SEB_ROCK00 = 2;

	public const int RESNATURE_SEB_PLANT00 = 3;

	public const int RESNATURE_SEB_NATURE00 = 4;

	public const int RESWALL_IMG_FENCE01 = 3;

	public const int RESWALL_SEB_FENCE00 = 0;

	public const int RESWALL_SEB_WALL00 = 1;

	public const int RESWALL_SEB_FENCE01 = 2;

	public const int RESWALL_SEB_ENTRANCE_WALL00 = 3;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_UP = 4;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_RIGHT = 5;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_DOWN = 6;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_LEFT = 7;

	public const int RESWALL_SEB_DOOR_00 = 8;

	public const int RESWALL_SEB_BARRIER_00 = 9;

	public const int RESMONSTER_IMG_SHADOW_S = 0;

	public const int RESMONSTER_IMG_SHADOW_M = 1;

	public const int RESMONSTER_IMG_SHADOW_L = 2;

	public const int RESMONSTER_IMG_SHADOW_XL = 3;

	public const int RESMONSTER_IMG_MIZU_SHADOW_S = 4;

	public const int RESMONSTER_IMG_MIZU_SHADOW_XL = 5;

	public const int RESMONSTER_SEB_S_WAIT_UP = 0;

	public const int RESMONSTER_SEB_XL_WAIT_UP = 4;

	public const int RESMONSTER_SEB_MIZU_S_WAIT_UP = 8;

	public const int RESMONSTER_SEB_MIZU_XL_WAIT_UP = 12;

	public const int RESMONSTER_SEB_S_ATTACK_UP = 16;

	public const int RESMONSTER_SEB_XL_ATTACK_UP = 20;

	public const int RESMONSTER_SEB_MIZU_S_ATTACK_UP = 24;

	public const int RESMONSTER_SEB_MIZU_XL_ATTACK_UP = 28;

	public const int RESBODY_EX_IMG_00_TIRED = 0;

	public const int RESBODY_EX_IMG_01_POW = 1;

	public const int RESBODY_EX_IMG_04_BATH = 4;

	public const int RESBODY_SEB_WAIT_UP = 0;

	public const int RESBODY_SEB_WAIT_RIGHT = 1;

	public const int RESBODY_SEB_WAIT_DOWN = 2;

	public const int RESBODY_SEB_WAIT_LEFT = 3;

	public const int RESBODY_SEB_WALK_UP = 4;

	public const int RESBODY_SEB_WALK_RIGHT = 5;

	public const int RESBODY_SEB_WALK_DOWN = 6;

	public const int RESBODY_SEB_WALK_LEFT = 7;

	public const int RESBODY_SEB_SIT_UP = 8;

	public const int RESBODY_SEB_FACE_CLIP_UP = 12;

	public const int RESBODY_SEB_JUMP_UP = 16;

	public const int RESBODY_SEB_CATCH_UP = 20;

	public const int RESBODY_SEB_SMILE_UP = 24;

	public const int RESBODY_SEB_SURPRISE_UP = 28;

	public const int RESBODY_SEB_PASS_TICKET_UP = 32;

	public const int RESBODY_SEB_GET_TICKET_UP = 36;

	public const int RESBODY_SEB_BUY_UP = 40;

	public const int RESBODY_SEB_DANCE_UP = 44;

	public const int RESEYE_IMG_00 = 6;

	public const int RESMOUTH_IMG_00 = 5;

	public const int RESVEHICLE_IMG_VEHICLE_00 = 0;

	public const int RESVEHICLE_IMG_VEHICLE_01 = 18;

	public const int RESVEHICLE_IMG_VEHICLE_02 = 19;

	public const int RESVEHICLE_IMG_VEHICLE_03 = 20;

	public const int RESVEHICLE_SEB_SHIP_00 = 20;

	public const int RESVEHICLE_SEB_AIRSHIP_00 = 21;

	public const int RESFUKIDASHI_SEB_FUKIDASHI = 0;

	public const int RESCHIP_IMG_WALL_00 = 300;

	public const int RESCHIP_SEB_ENTRANCE_WALL = 25;

	public const int RESCHIP_SEB_ENTRANCE_WALL_WOOD = 306;

	public const int RESCHIP_SEB_WALL_00 = 300;

	public const int RESCHIP_SEB_WALL_01 = 301;

	public const int RESCHIP_SEB_FENCE_01 = 302;

	public const int RESCHIP_SEB_BACK_WALL = 303;

	public const int RESCHIP_SEB_FENCE_08 = 304;

	public const int RESCHIP_SEB_ELEVATOR_DOOR_OPEN_UP = 352;

	public const int RESCHIP_SEB_ELEVATOR_DOOR_CLOSE_UP = 353;

	public const int RESCHIP_SEB_CONSTRUCT = 400;

	public const int RESBUILDING_IMG_FLAG_00 = 6;

	public const int RESBUILDING_IMG_FLAG_02 = 59;

	public const int RESBUILDING_SEB_FLAG = 2;

	public const int RESTRAIN_SEB_DOOR_OPEN_LEFT_0 = 3;

	public const int RESTRAIN_SEB_DOOR_CLOSE_LEFT_0 = 6;

	public const int RESTRAIN_SEB_PANTOGRAPH = 9;

	public const int RESTRAIN_SEB_LIGHT = 11;

	public const int RESTRAIN_SEB_LIGHT_OPEN_LEFT_0 = 12;

	public const int RESTRAIN_SEB_LIGHT_CLOSE_LEFT_0 = 15;

	public const int RESGADGET_IMG_FORK = 0;

	public const int RESGADGET_IMG_MEET = 1;

	public const int RESGADGET_IMG_CUP = 2;

	public const int RESGADGET_IMG_BANDAGE = 3;

	public const int RESGADGET_IMG_TELESCOPE = 4;

	public const int RESGADGET_IMG_TALK = 5;

	public const int RESGADGET_IMG_COOKING_00 = 6;

	public const int RESGADGET_IMG_COOKING_01 = 7;

	public const int RESGADGET_IMG_COOKING_02 = 8;

	public const int RESGADGET_IMG_COOKING_03 = 9;

	public const int RESGADGET_IMG_BANDAGE_LARGE = 10;

	public const int RESGADGET_SEB_BANDAGE_LARGE = 0;

	public const int RESMATERIAL_IMG_WAREHOUSE_08 = 32;

	public const int RESMATERIAL_IMG_WAREHOUSE_09 = 78;

	public const int RESMATERIAL_IMG_WAREHOUSE_10 = 79;

	public const int RESMATERIAL_IMG_WAREHOUSE_11 = 80;

	public const int RESMATERIAL_SEB_MATERIAL_00 = 0;

	public const int RESMATERIAL_SEB_TREASURE_ICON = 2;

	public const int RESMATERIAL_SEB_SP_TREASURE = 3;

	public const int RESGAUGE_IMG_RECOVERY = 5;

	public const int RESGAUGE_IMG_EXP = 6;

	public const int RESGAUGE_IMG_STAMINA = 7;

	public const int RESGAUGE_IMG_EGG = 9;

	public const int RESGAUGE_IMG_EGG2 = 10;

	public const int RESGAUGE_IMG_POTENTIAL = 11;

	public const int RESGAUGE_IMG_EGG_MINUS = 12;

	public const int RESGAUGE_IMG_EQIUP_EXP = 13;

	public const int RESGAUGE_IMG_BATTLE = 14;

	public const int RESGAUGE_SEB_STAMINA = 1;

	public const int RESGAUGE_SEB_MINI = 2;

	public const int RESEFFECT_IMG_ARROW_00 = 27;

	public const int RESEFFECT_SEB_EFFECT_00 = 0;

	public const int RESEFFECT_SEB_EFFECT_17 = 17;

	public const int RESEFFECT_SEB_EFFECT_19 = 19;

	public const int RESEFFECT_SEB_EFFECT_24 = 24;

	public const int RESEFFECT_SEB_PROJECTILE = 27;

	public const int RESEFFECT_SEB_EFFECT_35 = 35;

	public const int RESEFFECT_SEB_LEVELUP = 36;

	public const int RESEFFECT_SEB_STAMINA = 37;

	public const int RESEFFECT_SEB_FLASH = 38;

	public const int RESEFFECT_SEB_RANK_POINT_STAR = 39;

	public const int RESEFFECT_SEB_LIGHT = 40;

	public const int RESEFFECT_SEB_FEATHER_STOME = 41;

	public const int RESEFFECT_SEB_AURA = 42;

	public const int RESEFFECT_SEB_AROUND_EFFECT = 43;

	public const int RESAIRSHIP_IMG_AIRSHIP_BASE = 0;

	public const int RESAIRSHIP_IMG_BACK_00 = 1;

	public const int RESGACHA_IMG_CAPSULE_BOX = 7;

	public const int RESGACHA_IMG_CAPSULE_CURTAIN = 8;

	public const int RESGACHA_SEB_BG = 0;

	public const int RESGACHA_SEB_BG_CLOUD = 1;

	public const int RESGACHA_SEB_SHIP = 2;

	public const int RESGACHA_SEB_CAPSULE = 3;

	public const int RESGACHA_SEB_RESULT_WINDOW = 4;

	public const int RESBATTLE_SEB_BG_00 = 0;

	public const int RESBATTLE_SEB_TREASURE_BAR = 1;

	public const int RESBATTLE_SEB_MEMBER_INFO_BAR = 2;

	public const int RESBATTLE_SEB_COMMAND_BUTTON = 3;

	public const int RESBATTLE_SEB_COMMAND_BAR = 4;

	public const int RESBATTLE_SEB_EXP_BUTTON = 5;

	public const int RESBATTLE_SEB_MAGICIAN_KAIROKUN = 6;

	public const int RESEXPEDITION_SEB_BG = 0;

	public const int RESEXPEDITION_SEB_CLOUD = 1;

	public const int RESEXPEDITION_SEB_GRASS = 2;

	public const int RESEXPEDITION_SEB_GROUND = 3;

	public const int RESEXPEDITION_SEB_SKY = 4;

	public const int RESEXPEDITION_SEB_TREE = 5;

	public const int RESEXPEDITION_SEB_BATTLE_BUTTON = 6;

	public const int RESEXPEDITION_SEB_AIRSHIP = 7;

	public const int RESTITLE_SEB_BACK = 0;

	public const int RESTITLE_SEB_BUTTON = 1;

	public const int RESTITLE_SEB_LOGO = 2;

	public const int RESTITLE_SEB_FENCE = 3;

	public const int RESTITLE_SEB_FRONT = 4;

	public const int RESTITLE_SEB_CLOUD_TOP = 5;

	public const int RESTITLE_SEB_CLOUD = 6;

	public const int RESTITLE_SEB_FRONT_CLOUD = 7;

	public const int RESTITLE_SEB_BIRD = 8;

	public const int RESTITLE_SEB_LEAF = 9;

	public const int RESTITLE_SEB_TITLE_CHARA_RIGHT = 10;

	public const int RESTITLE_SEB_TITLE_CHARA_DOWN = 11;

	public const int RESTITLE_SEB_BOTTOM_BAR = 12;

	public const int RESSOUND_SND_BGM_MAIN = 0;

	public const int RESSOUND_SND_BGM_TITLE = 1;

	public const int RESSOUND_SND_BGM_BATTLE = 2;

	public const int RESSOUND_SND_BGM_MELANCHOLIC = 3;

	public const int RESSOUND_SND_JINGLE_FANFARE_USHIRO = 4;

	public const int RESSOUND_SND_JINGLE_SAD = 5;

	public const int RESSOUND_SND_JINGLE_HAPPY = 6;

	public const int RESSOUND_SND_JINGLE_FANFARE_MAE = 7;

	public const int RESSOUND_SND_JINGLE_BATTLEINTRO = 8;

	public const int RESSOUND_SND_SE_BIRD_OH = 9;

	public const int RESSOUND_SND_SE_LVUP = 10;

	public const int RESSOUND_SND_SE_KIRAN2 = 11;

	public const int RESSOUND_SND_SE_CAPSTONE_B_HP = 12;

	public const int RESSOUND_SND_SE_KIRAN1 = 13;

	public const int RESSOUND_SND_SE_TEKKYO = 14;

	public const int RESSOUND_SND_SE_DECIDE = 15;

	public const int RESSOUND_SND_SE_HEAL = 16;

	public const int RESSOUND_SND_SE_1_DO_SP = 17;

	public const int RESSOUND_SND_SE_MISS = 18;

	public const int RESSOUND_SND_SE_SECCHI = 19;

	public const int RESSOUND_SND_SE_BU = 20;

	public const int RESSOUND_SND_SE_WAVE = 21;

	public const int RESSOUND_SND_SE_CLICK_HIGH = 22;

	public const int RESSOUND_SND_SE_CLICK_LOW = 23;

	public const int RESSOUND_SND_SE_BTL_ARROW = 24;

	public const int RESSOUND_SND_SE_BTL_SLASH = 25;

	public const int RESSOUND_SND_SE_BTL_ATTACK_ENEMY = 26;

	public const int RESSOUND_SND_SE_BTL_CRITICAL = 27;

	public const int RESSOUND_SND_SE_BTL_MAGIC = 28;

	public const int RESSOUND_SND_SE_BTL_RUNAWAY = 29;

	public const int RESSOUND_SND_SE_BTL_GUARD = 30;

	public const int RESSOUND_END = 31;

	public const int RESSOUND_SND_SE01 = 13;

	public static readonly int[] BGM;

	public static readonly int[] SE;

	public static readonly string[][] SOUND_FILENAMES;

	public static AppData instance => null;

	public void ResetImageAnimation()
	{
	}

	public void ReloadImageAnimation()
	{
	}

	public void AddImageAnimation(int resId)
	{
	}

	public void RemoveImageAnimation(int resId)
	{
	}

	public void UpdateImageAnimations()
	{
	}

	private AppData()
		: base(existAutoSave: false)
	{
	}

	private void Init()
	{
	}

	public void LoadResource(int rsId)
	{
	}

	private void LoadSoundResource()
	{
	}

	public new static AppData GetInstance()
	{
		return null;
	}

	public void InitImageAtlas(bool clearHint)
	{
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public bool IsTopForm(int formId)
	{
		return false;
	}

	public bool IsTopSubForm(int subFormType)
	{
		return false;
	}

	public bool IsTopFormGame()
	{
		return false;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public void DrawHorizontalMeter(Graphics g, int sebId, int x, int y, int ratio, int frame)
	{
	}

	public void DrawHorizontalMeter(Graphics g, int sebId, int x, int y, int ratio, int frame, int gaugeAnchor)
	{
	}

	public void DrawHorizontalRedZoneMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int redZoneRatio)
	{
	}

	public void DrawHorizontalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio)
	{
	}

	public void DrawHorizontalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int frame)
	{
	}

	public void DrawHorizontalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int frame, int gaugeAnchor)
	{
	}

	public void DrawVerticalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int frame, int layer = 1, int heightPadding = 0)
	{
	}

	public void PlayBgm(int bgm)
	{
	}

	public void StopBgm(int bgm)
	{
	}

	public void StopAllBGM()
	{
	}

	public void CheckLoginBonus()
	{
	}

	public bool CheckLoginDaily()
	{
		return false;
	}

	public void UpdateLoginDaily()
	{
	}

	public void ChackTouchSound()
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlaySe(int se, Entity e)
	{
	}

	public void PlaySeFinal()
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public static void ArrayInit(int[] list, int value)
	{
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public void StopSe(int se)
	{
	}

	public void StopAllSe()
	{
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public bool Push(MyFormBase form, MyFormBase.OnPopMethod onPop = null)
	{
		return false;
	}

	public void InitGameData()
	{
	}

	public void ShareGameData()
	{
	}

	public bool NewGame(int map, string name, int gender, bool firstGame)
	{
		return false;
	}

	public static void DrawShadedBox(Graphics g, int x, int y, int w, int h, int borderColor, int bgColor, int shadeColor)
	{
	}

	public void DrawScreenFilter(Graphics g, int color = -16777216, int alpha = 255)
	{
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public void DrawSebFlip(Graphics g, int x, int y, ResourceManager res, int sebId, int frame, int flipmode)
	{
	}

	public int GetPriority()
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem(byte[] data = null)
	{
		return false;
	}

	public override void OnSaveSystem()
	{
	}

	private object[][] GetDataList()
	{
		return null;
	}

	private object[][] GetShareDataList()
	{
		return null;
	}

	public void LoadShareData()
	{
	}

	public void LoadGame(int slot, byte[] data = null)
	{
	}

	public void LoadGame(byte[] data = null)
	{
	}

	public void OnGameLoaded()
	{
	}

	public override void OnSaveGame(bool auto)
	{
	}

	public new void PreSaveGame()
	{
	}

	public void PostSaveGame(byte[] save)
	{
	}

	public void PrePackSave()
	{
	}

	public byte[] PackSave(int id)
	{
		return null;
	}

	public void PostPackSave(byte[][] bins)
	{
	}

	private void _saveGame(bool auto)
	{
	}

	private void DeserializeData(object[][] dataList, Property property, bool share)
	{
	}

	private void SerializeData(object[][] dataList, Property property, bool share)
	{
	}

	private byte[] SerializeImageAtlas()
	{
		return null;
	}

	public static string LT(string text)
	{
		return null;
	}

	public static string LT(string text, long arg)
	{
		return null;
	}

	public static string LT(string text, string arg)
	{
		return null;
	}

	public static int GetDayNumber()
	{
		return 0;
	}

	public static long GetDateForDayNumber(int daynum)
	{
		return 0L;
	}

	public long GetHighScore()
	{
		return 0L;
	}

	public void SetHighScore(long score)
	{
	}

	public long GetNetHighScore()
	{
		return 0L;
	}

	public void SetNetHighScore(long score)
	{
	}

	public long GetMoneyHighScore()
	{
		return 0L;
	}

	public void SetMoneyHighScore(long score)
	{
	}

	public long GettMoneyNetHighScore()
	{
		return 0L;
	}

	public void SettMoneyNetHighScore(long score)
	{
	}

	public byte[][] PhpDlFile(string dir, string file)
	{
		return null;
	}

	public string CgiRegistScoreURL(string m, string s, string r)
	{
		return null;
	}

	public string CgiRankingURL(string m, string r, string p)
	{
		return null;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public static string YEN(long value)
	{
		return null;
	}

	public static string YEN(long value, bool comma)
	{
		return null;
	}

	public static string YEN(string text, long value, bool comma)
	{
		return null;
	}

	internal static string Comma(long value)
	{
		return null;
	}

	public static string Unit(long value, bool cs)
	{
		return null;
	}

	public byte[] CgiRegist(string cm, string r)
	{
		return null;
	}

	public string CgiRegistURL(string cm, string r)
	{
		return null;
	}

	public void DrawScrollBar(Graphics g, int x, int y, int width, int height, int max, int numView, int pos, int alpha = 255, bool alwaysShow = true)
	{
	}

	public void DrawHorizontalScrollBar(Graphics g, int x, int y, int width, int height, int max, int numView, int pos, int alpha, bool alwaysShow = true)
	{
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h)
	{
		return null;
	}

	public static int[] SetOffsetPos(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h, int anchor)
	{
		return null;
	}

	public static void FillRectWithFinger(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static string GetRightAlingNumString(int num, int columnMax)
	{
		return null;
	}

	public static int GetFig(long value)
	{
		return 0;
	}

	public static int GetFigNumber(int value, int fig)
	{
		return 0;
	}

	public static long GetFigNumber(long value, int fig)
	{
		return 0L;
	}

	public void ResourceReDownload()
	{
	}

	public static float Log10(float value)
	{
		return 0f;
	}

	public static double Pow(int x, int y)
	{
		return 0.0;
	}

	public bool PopForms(int num)
	{
		return false;
	}

	public static void DrawBox3(Graphics g, int x, int y, int width, int height, int[] borderColors, int bgColor)
	{
	}

	public static void DrawTextBox(Graphics g, string str, int textColor, int centerX, int y, int width, int[] borderColors, int bgColor)
	{
	}

	public static void DrawRotateImage(Graphics g, Image image, int dx, int dy, int sx, int sy, int width, int height, int angle, int quality)
	{
	}

	public static bool Comp(long num1, int sign, long num2)
	{
		return false;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public void DrawSebScaleLine(Graphics g, int x, int y, Seb seb, int frame, int layer, int width, int height)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int scale)
	{
	}

	public void DrawSebScaleLine(Graphics g, int x, int y, Seb seb, int frame, int layer, int scale)
	{
	}

	public void ReserveAutoSave()
	{
	}

	public bool IsReservedAutoSave()
	{
		return false;
	}

	public void ResetAutoSaveReservation()
	{
	}

	public void RemoveSubForm(int subFormType)
	{
	}

	public void RemoveSubForm(int subFormType, SubForm notRemoveSubForm)
	{
	}

	public bool PopAllSubForms()
	{
		return false;
	}

	public static bool IsCheatApk()
	{
		return false;
	}

	public bool IsBan()
	{
		return false;
	}

	public static string GetCountry()
	{
		return null;
	}

	public static bool IsJp()
	{
		return false;
	}

	public int[] WindowOffsetPos(Graphics g, int windowType, int ofy = 0)
	{
		return null;
	}

	public void DrawWindow(Graphics g, int type, string title, int ofy = 0, int alpha = 255, int flag = 0)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S, int center)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int head)
	{
	}

	public int[] TransormTopView(int isoX, int isoY)
	{
		return null;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetIsometric(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public int[] GetCellLocation(int x, int y, int stepX, int stepY)
	{
		return null;
	}

	public void ClearZSortObjects()
	{
	}

	public void InsertZSortNum(int id, int res, int depth, int seb, int x, int y, string value, int anchor)
	{
	}

	public void InsertZSortGauge(int id, int res, int depth, int seb, int x, int y, int rate, bool horizontal = true)
	{
	}

	public void InsertZSortObject(int res, int depth, int seb, int x, int y)
	{
	}

	public void InsertZSortObject(int res, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int layer)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int layer, int alpha)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int layer, int alpha, int color)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int w, int h, int sx, int sy, int swidth, int sheight, int layer, int alpha, int color, int angle = 0, int imgRes = -1, int type = 0)
	{
	}

	public void Zsort()
	{
	}

	public void Zsort(int type)
	{
	}

	private void QuickSort(int[][] a, int i, int j)
	{
	}

	private int Pivot(int[][] a, int i, int j)
	{
		return 0;
	}

	private int Partition(int[][] a, int i, int j, int x)
	{
		return 0;
	}

	public void DrawZSortObjects(Graphics g, int type, int baseDepthLayer = 0)
	{
	}

	public void DrawZSortObjectDepths(Graphics g, int type)
	{
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public int TransormTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormIsometricViewX(int topX, int topY)
	{
		return 0;
	}

	public int TransormIsometricViewY(int topX, int topY)
	{
		return 0;
	}

	public float TransormIsometricViewX(float topX, float topY)
	{
		return 0f;
	}

	public float TransormIsometricViewY(float topX, float topY)
	{
		return 0f;
	}

	public Pos ToScreenPos(World world, int xi, int yi, int stepX, int stepZ, bool offsetsByCamera = true)
	{
		return default;
	}

	public Pos ToScreenPos(World world, PositionComponent position, bool offsetsByCamera = true)
	{
		return default;
	}

	public Pos ToScreenPos(Entity e, bool offsetsByCamera = true)
	{
		return default;
	}

	public Pos ToScreenPos(World world, float x, float y, float z, bool offsetsByCamera = true)
	{
		return default;
	}

	public int[] GetCrossPoint(int x1, int y1, int x2, int y2, bool side)
	{
		return null;
	}

	public int DrawNumImage(Graphics g, long value, int seb, int dx, int dy, int anchor = 1, bool sign = false, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, string value, int seb, int dx, int dy, int anchor = 1, bool sign = false, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, ResourceManager res, long value, int seb, int dx, int dy, int padding = 0, int anchor = 17, int lineNo = 0, int addWidth = 0, byte sign = 1, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, ResourceManager res, string value, int seb, int dx, int dy, int padding = 0, int anchor = 17, int lineNo = 0, int addWidth = 0, byte sign = 1, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImageWithHeader(Graphics g, int headerSebId, int headerFrame, long value, int resId, int seb, int dx, int dy, int anchor = 17, int scale = 100, int headerOffsetY = 0, int padding = 0, int numPadding = 0)
	{
		return 0;
	}

	public int GetNumImageWidth(long value, int res, int seb, int scale = 100)
	{
		return 0;
	}

	public int GetNumImageWidth(string value, int res, int seb, int scale = 100)
	{
		return 0;
	}

	public int GetNumImageHeight(int res, int seb, int scale = 100)
	{
		return 0;
	}

	public BaseData[] AdjustDataList(BaseData[] list, int id)
	{
		return null;
	}

	public long GetMoney()
	{
		return 0L;
	}

	public long AddMoney(int add, bool records = true)
	{
		return 0L;
	}

	public long SubMoney(long sub, bool records = true)
	{
		return 0L;
	}

	public bool CheckMoney(long price)
	{
		return false;
	}

	public int GetPoint(int type)
	{
		return 0;
	}

	public int GetPoint(int type, Entity townEntity)
	{
		return 0;
	}

	public int GetMaxPoint(int type, Entity townEntity)
	{
		return 0;
	}

	public bool CheckPoint(int type, int cost, Entity town = null)
	{
		return false;
	}

	public int AddPoint(int paramId, int value, Entity town = null)
	{
		return 0;
	}

	public void SubPoint(int paramId, int value)
	{
	}

	public int AddItem(Entity town, ItemData itemData, int num)
	{
		return 0;
	}

	public bool SubItem(Entity town, ItemData itemData, int num)
	{
		return false;
	}

	public int GetItemStock(Entity town, ItemData itemData)
	{
		return 0;
	}

	public bool CheckItem(Entity town, ItemData itemData, int num)
	{
		return false;
	}

	public bool HasItem(Entity town, ItemData itemData)
	{
		return false;
	}

	public bool CheckCoinDeposit(Entity town, ItemData itemData, int value)
	{
		return false;
	}

	public int GetCoinDeposit(Entity town, ItemData itemData)
	{
		return 0;
	}

	public int AddCoinDeposit(Entity town, ItemData itemData, int value)
	{
		return 0;
	}

	public bool SubCoinDeposit(Entity town, ItemData itemData, int value)
	{
		return false;
	}

	public static ItemData GetTicketData(int gachaType)
	{
		return null;
	}

	public int GetGachaTicketsNum(int gachaType)
	{
		return 0;
	}

	public bool UseGachaTicket(int gachaType, int num)
	{
		return false;
	}

	public int AddGachaTicket(int gachaType, int add)
	{
		return 0;
	}

	public int SubGachaTicket(int gachaType, int sub)
	{
		return 0;
	}

	public bool CheckGachaTicket(int gachaType, int num)
	{
		return false;
	}

	public int GetCoin()
	{
		return 0;
	}

	public int GetMaxCoin()
	{
		return 0;
	}

	public int AddCoin(int add, int logType = 4)
	{
		return 0;
	}

	public int AddCoin(int add, BillingItem item, int logType, params int[] logParams)
	{
		return 0;
	}

	public int SubCoin(int sub, int logType = 4)
	{
		return 0;
	}

	public bool CheckCoin(int coin)
	{
		return false;
	}

	public int DiscountCoinCost(int cost)
	{
		return 0;
	}

	public int GetStamina()
	{
		return 0;
	}

	public int GetMaxStamina()
	{
		return 0;
	}

	public void AddStamina(int add)
	{
	}

	public int SubStamina(int sub)
	{
		return 0;
	}

	public bool CheckStamina(int stamina)
	{
		return false;
	}

	public bool CheckCost(params Cost[] costs)
	{
		return false;
	}

	public bool CheckCost(int cost, int currency, int type = 0)
	{
		return false;
	}

	public void PayCost(int cost, int currency, SubForm.PaidCostMethod paidCostMethod)
	{
	}

	public void PayCost(int cost, int currency, int pointType, SubForm.PaidCostMethod paidCostMethod)
	{
	}

	public void PayCost(int cost1, int currency1, int pointType1, int cost2, int currency2, int pointType2, SubForm.PaidCostMethod paidCostMethod)
	{
	}

	public void PayCost(SubForm.PaidCostMethod paidCostMethod, params Cost[] costs)
	{
	}

	public bool PayCost(int cost, int currency, int pointType = 0)
	{
		return false;
	}

	public bool PayCoin(int cost)
	{
		return false;
	}

	public int CalcCostSubstituteCoin(int cost, int currency, int pointType)
	{
		return 0;
	}

	public int AddTicket(int add)
	{
		return 0;
	}

	public long SubTicket(int sub)
	{
		return 0L;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public void DrawCursorRect(Graphics g, int x, int y, int width, int height, int frame)
	{
	}

	public void DrawFukidashi(Graphics g, int x, int y, int width, int height, int edge, int textAnchor, bool flipEdge = false, int textLeftMargin = 0)
	{
	}

	public void DrawFukidashi(Graphics g, string str, int color, int x, int y, int width, int height, int edge, int textAnchor, bool flipEdge = false, int textLeftMargin = 0)
	{
	}

	private int[][] GetFukidashiSprites()
	{
		return null;
	}

	public void DrawCharaFace(Graphics g, int x, int y, int sebId, int frame, int imgId, int scale = 100)
	{
	}

	public void DrawChara(Graphics g, int x, int y, int sebId, int frame, int imgId, int scale = 100)
	{
	}

	public void DrawHumanImg(Graphics g, int x, int y, int sebId, int frame, int imgId, int scale = 100, int gadgetId = -1)
	{
	}

	public string Replace(string text, string args)
	{
		return null;
	}

	public void DrawNumberCircle(Graphics g, int x, int y, int num, int colorType = 0, int scale = 100)
	{
	}

	public void DrawNumberCircleMini(Graphics g, int x, int y, int num, int scale = 100)
	{
	}

	public bool CheckTerm(int id)
	{
		return false;
	}

	public bool CheckTerm(int[][] script, bool allowNoTerm)
	{
		return false;
	}

	public bool CheckTermProgress(int[][] script, ref long[] progress, bool allowNoTerm)
	{
		return false;
	}

	private bool Compare(long val1, long val2, int comparer, ref long[] progress)
	{
		return false;
	}

	public bool CheckTerm(int[] scr)
	{
		return false;
	}

	public bool CheckTerm(int[] scr, out long[] progress)
	{
		progress = null;
		return false;
	}

	public bool IsFirstExecEvent(int id)
	{
		return false;
	}

	public FormBase ExecEvent()
	{
		return null;
	}

	public FormBase ExecEvent(int id, int[] argi = null, string arg = "", int charaIndex = -1)
	{
		return null;
	}

	public FormBase ExecuteScript(int[][] script, int[] argi = null, int line = 0, string arg = "", int charaIndex = -1)
	{
		return null;
	}

	public FormBase ExecuteScript(int[] scr, string arg = "", int charaIndex = -1)
	{
		return null;
	}

	public void ConsumeScript(int[][] scr)
	{
	}

	public void ConsumeScript(int[] scr)
	{
	}

	public void ExecDelayEvent(int id)
	{
	}

	public void ExecDelayEvent(int[][] script)
	{
	}

	private bool RecoveryResidentParameter(Entity resident, int paramId, int recoveryRate)
	{
		return false;
	}

	private bool RecoveryResidentsParameter(ICollection<Entity> residents, int paramId, int recoveryRate)
	{
		return false;
	}

	public static bool CanRecoveryResidentParameter(Entity resident, int paramId)
	{
		return false;
	}

	public static bool CanRecallResidentToTown(Entity resident)
	{
		return false;
	}

	private bool AddResidentLife(Entity resident, int value)
	{
		return false;
	}

	private bool AddResidentsLife(ICollection<Entity> residents, int value)
	{
		return false;
	}

	private bool ToInfinityResidentLife(Entity resident)
	{
		return false;
	}

	public static bool CanAddResidentLife(Entity resident, int value)
	{
		return false;
	}

	public static bool CanToInfinityResidentLife(Entity resident)
	{
		return false;
	}

	private bool FillPointOfAllTowns(params int[] paramIds)
	{
		return false;
	}

	public ItemUsageResult ExecuteItem(World world, int itemId, int amount = 1, Entity resident = null, ICollection<Entity> targetResidents = null)
	{
		return default;
	}

	private void _Parameterup(Entity e, int param, int value)
	{
	}

	public int GetPvPTotalWin()
	{
		return 0;
	}

	public int GetPvPTotalLose()
	{
		return 0;
	}

	public void AddReturnTownPopup(Entity e)
	{
	}

	public void UpdateReturnTownpPopup()
	{
	}

	public void DrawReturnTownPopup(Graphics g)
	{
	}

	public void AddErrorLog(string log)
	{
	}

	public int GetMonth()
	{
		return 0;
	}

	public int GetHour()
	{
		return 0;
	}

	public int GetMinute()
	{
		return 0;
	}

	public bool IsHourBetween(int from, int to)
	{
		return false;
	}

	public void FetchServerTime(string host)
	{
	}

	public int GetRealYear()
	{
		return 0;
	}

	public int GetRealMonth()
	{
		return 0;
	}

	public int GetRealDay()
	{
		return 0;
	}

	public int GetRealDay(long timeMillis)
	{
		return 0;
	}

	public int GetRealDayOfWeek()
	{
		return 0;
	}

	public int GetRealHour()
	{
		return 0;
	}

	public int GetRealMinute()
	{
		return 0;
	}

	public int GetAddTime()
	{
		return 0;
	}

	private int GetAddTimeRate()
	{
		return 0;
	}

	public int GetTimeZone()
	{
		return 0;
	}

	public bool IsDaylight()
	{
		return false;
	}

	public bool IsNight()
	{
		return false;
	}

	public bool IsFullMoon()
	{
		return false;
	}

	public void AllInit()
	{
	}

	public bool SaveDataExists()
	{
		return false;
	}

	public ResourceManager GetResourceManager(string res)
	{
		return null;
	}

	public ResourceManager GetResourceManager(int rsId)
	{
		return null;
	}

	public void SetRecourceManager(int rsId, ResourceManager res)
	{
	}

	public int CountSubFormNum()
	{
		return 0;
	}

	public void UpdateMapHighscore(int mapDataId, int score)
	{
	}

	public int GetMapHighscore(int mapDataId)
	{
		return 0;
	}

	public int GetMapRank(int mapDataId)
	{
		return 0;
	}

	public void ExecNotEnoughEvent(int currency)
	{
	}

	public static string GetBillingItemName(BillingItem bilItem)
	{
		return null;
	}

	public bool IsSeason(int season)
	{
		return false;
	}

	public Property GetSysGame(int mapDataId)
	{
		return null;
	}

	public int GetSeason()
	{
		return 0;
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public void DeleteNew(BaseData[] data)
	{
	}

	public static long GetTimeSeconds()
	{
		return 0L;
	}

	public static long GetTimeMillis()
	{
		return 0L;
	}

	public string GetFormattedPlayTime()
	{
		return null;
	}

	public string FormatDateTime(long timeVal, int trimZero = 0, bool drawKanji = false, bool appendZero = true, bool removeSec = false)
	{
		return null;
	}

	public long GetPlayTimeMillis()
	{
		return 0L;
	}

	public int GetYear()
	{
		return 0;
	}

	public void AddYear(int year)
	{
	}

	public void SubYear(int year)
	{
	}

	public Image GetImage(Seb seb, int frame)
	{
		return null;
	}

	public void ChangeResolution()
	{
	}

	public void ChangeHumanDrawCut()
	{
	}

	public bool IsEventCut()
	{
		return false;
	}

	public void SetSaveFlag(GameFlag flag, bool value = true)
	{
	}

	public bool CheckSaveFlag(GameFlag flag)
	{
		return false;
	}

	public void SetStartFlag(StartFlag flag, bool value = true)
	{
	}

	public bool CheckStartFlag(StartFlag flag)
	{
		return false;
	}

	public void OpenMenu(World world, int menu, bool reset = true)
	{
	}

	public bool IsMenuOpen(int menu)
	{
		return false;
	}

	public Pos PositionComponentToScreenPos(World world, PositionComponent position, bool offsetsByCamera = true)
	{
		return default;
	}

	public Pos TopViewToScreenPos(World world, float x, float y, float z, bool offsetsByCamera = true)
	{
		return default;
	}

	public bool IsInOffscreen(int x, int y, int width, int height, MyFormBase form = null)
	{
		return false;
	}

	public bool IsInOffscreen(Entity e, int anchor = 17, MyFormBase form = null)
	{
		return false;
	}

	public bool IsPortrait()
	{
		return false;
	}

	public static bool IsAmazon()
	{
		return false;
	}

	public bool IsPriorityDrawing()
	{
		return false;
	}

	public bool IsPriorityPerformance()
	{
		return false;
	}

	public bool IsDrawingHumanBalloon()
	{
		return false;
	}

	public bool ExistsFormInFront(FormBase form, Func<FormBase, bool> predicate)
	{
		return false;
	}

	public bool ExistsFormInBack(FormBase form, Func<FormBase, bool> predicate)
	{
		return false;
	}

	public bool IsFullScreenForm(FormBase form)
	{
		return false;
	}

	public bool IsWindowTypeOf(FormBase form, int windowType)
	{
		return false;
	}

	public static int PackXY(int x, int y)
	{
		return 0;
	}

	public static Pos UnPackXY(int val)
	{
		return default;
	}

	public int GravityMoving(int p1, int p2, float e, int f, float vo = 0f, float g = 9.8f)
	{
		return 0;
	}

	public void DrawButtonSeb(Graphics g, ResourceManager res, int sebIndex, int sebFrame, int buttonX, int buttonY, int buttonW, int buttonH, GameView view, int buttonValue, float scale = 0.5f)
	{
	}
}
