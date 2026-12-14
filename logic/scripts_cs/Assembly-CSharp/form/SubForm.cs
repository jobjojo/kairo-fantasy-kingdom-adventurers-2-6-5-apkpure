using System;
using System.Collections.Generic;
using data;
using ecs;
using ext.lua;
using ext.util;
using game;
using game.friend;
using game.gacha;
using java.lang;
using java.util;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.type;
using kairo.unity.ui;
using model.conquest;
using model.research;
using model.resident;
using model.survey;
using news;
using parameter;
using system.form;

namespace form;

public class SubForm : MyFormBase, JRunnable
{
	private delegate void DialogRenderMethod(Graphics g, int x, int y);

	private delegate void EventInitMethod();

	private delegate bool EventUpdateMethod();

	private delegate void EventRenderMethod(Graphics g, int x, int y);

	public delegate void ScrollListElementRenderMethod(Graphics g, int index, int x, int y);

	public delegate void CameraMovedMethod();

	public delegate void PaidCostMethod(bool paid);

	public delegate void DialogResultMethod(int result);

	private sealed class ChargingEgg
	{
		public Entity Egg;

		public int Frame;

		public bool IsCharged;
	}

	private class BuildingListModel
	{
		public IEnumerable<Entity> Entities { get; private set; }

		public string Name { get; private set; }

		public int Level { get; private set; }

		public int NumberOfBuildingsInTown { get; private set; }

		public BuildingListModel(IEnumerable<Entity> entities, string name, int level, int numberOfBuildingsInTown)
		{
		}
	}

	private struct CartCargo
	{
		public static readonly CartCargo Null;

		public readonly int ParamId = 0;

		public readonly int Option = 0;

		public string Name { get; private set; } = null;

		public bool IsNull { get; private set; } = false;

		public bool IsNotNull => false;

		public CartCargo(int paramId, int option = 0)
		{
		}
	}

	private class ActorEntity
	{
		public Entity Entity;

		public Point Pos;

		public int Frame;

		public ActorEntity(Entity e)
		{
		}
	}

	public class LevelUp
	{
		public int Frame;

		public int ParamId;

		public int NewLevel;
	}

	private delegate void FuncDrawFacilityInfo(Graphics g, int x, int y, Entity entity);

	private enum MonsterFarmElementType
	{
		Monster = 0,
		Expansion = 1
	}

	private struct MonsterFarmElement(MonsterFarmElementType type, Entity monster = null)
	{
		public MonsterFarmElementType Type = MonsterFarmElementType.Monster;

		public Entity Monster = null;
	}

	[Flags]
	private enum ParameterDisplayOption
	{
		None = 0,
		Value = 1,
		MaxValue = 2,
		Level = 4,
		Exp = 8,
		Partner = 0x10,
		Friendship = 0x20,
		Children = 0x40
	}

	private enum RelocationShopElementType
	{
		Vacancy = 0,
		Relocator = 1,
		Expansion = 2
	}

	private struct RelocationShopElement(RelocationShopElementType type, Entity relocator = null)
	{
		public readonly RelocationShopElementType Type = RelocationShopElementType.Vacancy;

		public readonly Entity Relocator = null;
	}

	private struct GrowItems_t(int _type, int _id)
	{
		public int type = 0;

		public int id = 0;

		public bool IsItem => false;

		public bool IsJob => false;
	}

	public class ResidentSortCondition
	{
		public static readonly ResidentSortCondition None;

		public static readonly ResidentSortCondition AveLevel;

		public static readonly ResidentSortCondition Hp;

		public static readonly ResidentSortCondition Attack;

		public static readonly ResidentSortCondition Defence;

		public static readonly ResidentSortCondition Rank;

		public static readonly ResidentSortCondition Dispatch;

		public static readonly ResidentSortCondition Favorite;

		public static readonly ResidentSortCondition Job;

		public static readonly ResidentSortCondition[] All;

		public int Id { get; }

		public string Name { get; }

		public Func<Entity, long> KeySelector { get; }

		private ResidentSortCondition(int id, string name, Func<Entity, long> keySelector)
		{
		}

		public static ResidentSortCondition Get(int id)
		{
			return null;
		}
	}

	private enum TrophyPrizeType
	{
		Dia = 0,
		Item = 1
	}

	private class TrophyPrize
	{
		public TrophyPrizeType Type;

		public int ItemDataId;

		public int Num;

		public TrophyPrize(TrophyPrizeType type, int itemDataId, int num)
		{
		}
	}

	private struct EventResident
	{
		public Entity resident;

		public PointF Pos;

		public PointF Offset;

		public float Vx;

		public int Dir;

		public int Frame;
	}

	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_EVENT = 2;

	public const int TYPE_CONFIG = 3;

	public const int TYPE_MANUAL = 4;

	public const int TYPE_SAVE = 5;

	public const int TYPE_WAIT = 6;

	public const int TYPE_BUILD = 7;

	public const int TYPE_CAMERA_MOVE = 8;

	public const int TYPE_MESSAGE_BOX = 9;

	public const int TYPE_MENU = 10;

	public const int TYPE_RESIDENT_LIST = 11;

	public const int TYPE_NEW_RESIDENT = 12;

	public const int TYPE_SUB_MENU = 13;

	public const int TYPE_SKILL_SLOT = 14;

	public const int TYPE_RESIDENT_PROFILE = 15;

	public const int TYPE_DEPARTURE = 16;

	public const int TYPE_NEW_RESIDENT_SELECT = 17;

	public const int TYPE_END_OF_LIFE = 18;

	public const int TYPE_NEW_GAME = 19;

	public const int TYPE_RANK_UP = 20;

	public const int TYPE_LOOKOUT_SETTING = 21;

	public const int TYPE_CART_SETTING = 22;

	public const int TYPE_CART_SETTING_TARGET = 23;

	public const int TYPE_CART_SETTING_RES = 24;

	public const int TYPE_AREA_OPEN = 25;

	public const int TYPE_LOSE = 26;

	public const int TYPE_HOUSE_POLICY = 27;

	public const int TYPE_LAND_SETTING = 28;

	public const int TYPE_GET_EVENT = 29;

	public const int TYPE_COIN_SHOP = 30;

	public const int TYPE_PURCHASE = 31;

	public const int TYPE_NEW_JOB_FIND = 32;

	public const int TYPE_EQUIPMENT = 33;

	public const int TYPE_SKILL_SELECT = 34;

	public const int TYPE_EVENT_NEW_RESIDENT = 35;

	public const int TYPE_RESIDENT_MENU = 36;

	public const int TYPE_ITEM_BOX = 37;

	public const int TYPE_BUILD_COMPLETE = 38;

	public const int TYPE_FACILITY_INFO = 39;

	public const int TYPE_SHOP_SELECT = 40;

	public const int TYPE_TOWN_SHOP = 41;

	public const int TYPE_RESIDENT_GROW = 42;

	public const int TYPE_KINGDOM_INFO = 43;

	public const int TYPE_HIGHSCORE = 44;

	public const int TYPE_PEACE_RATE = 45;

	public const int TYPE_HIGHSCORE_RESIGSTER = 46;

	public const int TYPE_CAPTURE = 47;

	public const int TYPE_TROPHY = 48;

	public const int TYPE_MISSION_SELECT = 49;

	public const int TYPE_FACILITY_LEVELUP = 50;

	public const int TYPE_PAY_COST = 51;

	public const int TYPE_BELONG_TOWN_SELECT = 52;

	public const int TYPE_FACILITY_LVUP_CONFIRM = 53;

	public const int TYPE_GACHA = 54;

	public const int TYPE_GACHA_RESULT = 55;

	public const int TYPE_GACHA_COUNT_SELECT = 56;

	public const int TYPE_GACHA_TYPE_SELECT = 57;

	public const int TYPE_GACHA_PRIZE_LIST = 58;

	public const int TYPE_MINER_SETTING = 59;

	public const int TYPE_RESEARCH_SELECT = 60;

	public const int TYPE_RESEARCHER_SELECT = 61;

	public const int TYPE_RESEARCHER_SETTING = 62;

	public const int TYPE_JOB_RECRUIT_CHANCE_LIST = 63;

	public const int TYPE_RESEARCH_NOTICE = 64;

	public const int TYPE_CONQUEST_MEMBER_SELECT = 65;

	public const int TYPE_RESEARCH_FIND = 66;

	public const int TYPE_OPEN_PRODUCTION = 67;

	public const int TYPE_NEW_TOWN_HALL = 68;

	public const int TYPE_TAPJOY = 69;

	public const int TYPE_TOWNHALL_LEVELUP = 70;

	public const int TYPE_VALUABLE_LIST = 71;

	public const int TYPE_VALUABLE_CONFIRM = 72;

	public const int TYPE_CHAT = 73;

	public const int TYPE_FRIEND = 74;

	public const int TYPE_SITE = 75;

	public const int TYPE_EXIT = 76;

	public const int TYPE_FRIEND_THANK = 77;

	public const int TYPE_FRIEND_PRESENT = 78;

	public const int TYPE_FRIEND_CALL_SELECT = 79;

	public const int TYPE_FRIEND_BYE = 80;

	public const int TYPE_BATTLE_SCORE_RESULT = 81;

	public const int TYPE_TREASURE_BOX_OPEN = 82;

	public const int TYPE_BATTLE_SCORE_SEND = 83;

	public const int TYPE_REVIVAL = 84;

	public const int TYPE_EQUIP_GROW = 85;

	public const int TYPE_CAMPAIGN = 86;

	public const int TYPE_CAMPAIGN_REWARD = 87;

	public const int TYPE_CAMPAIGN_DEFEAT_LIST = 88;

	public const int TYPE_ITEM_ADD_TO_TOWN_SELECT = 89;

	public const int TYPE_JOB_SHOP_LIST = 90;

	public const int TYPE_MATERIAL_SHOP_LIST = 91;

	public const int TYPE_TRIAL_SHOP_LIST = 92;

	public const int TYPE_TRIAL_SHOP_SELECT = 93;

	public const int TYPE_MATERIAL_BUY = 94;

	public const int TYPE_POTENTIAL_UP = 95;

	public const int TYPE_START_KINGDOM = 96;

	public const int TYPE_ARENA_SELECT = 97;

	public const int TYPE_ARENA_RESULT_REWARD = 98;

	public const int TYPE_ARENA_RESULT_POINT = 99;

	public const int TYPE_ARENA_RESULT_REQUEST = 100;

	public const int TYPE_NAME_CHANGE = 101;

	public const int TYPE_ARENA_HISTORY = 102;

	public const int TYPE_INHERIT_SELECT = 103;

	public const int TYPE_INHERIT_PRODUCTION = 104;

	public const int TYPE_MONSTER_FRAM_LIST = 105;

	public const int TYPE_EGG_HATCHING = 106;

	public const int TYPE_MONSTER_EXPECTATION = 107;

	public const int TYPE_SELECT_FORM = 108;

	public const int TYPE_MONSTER_BORN = 109;

	public const int TYPE_COIN_TRADE_SHOP = 110;

	public const int TYPE_EGG_LIST = 111;

	public const int TYPE_TROPY_BONUS = 112;

	public const int TYPE_COIN_SALE = 113;

	public const int TYPE_COIN_HISTORY = 114;

	public const int TYPE_ALLY_MONSTER_PROFILE = 115;

	public const int TYPE_ALLY_MONSTER_GROW = 116;

	public const int TYPE_MONSTER_GROW = 117;

	public const int TYPE_MONSTER_SHOP = 118;

	public const int TYPE_GUERRILLA_DUNGEON = 119;

	public const int TYPE_SLOT_HOUSE = 120;

	public const int TYPE_BOSS_BATTLE_START = 121;

	public const int TYPE_EXP_GET = 122;

	public const int TYPE_BATTLE_SCORE_HISTORY = 123;

	public const int TYPE_KING_RANK_UP = 124;

	public const int TYPE_RELOCATION_SHOP = 125;

	public const int TYPE_NEW_RESIDENT_FINDING_WAY_SELECT = 126;

	public const int TYPE_REVIEW = 127;

	public const int TYPE_WEB = 128;

	public const int TYPE_EQUIP_EXCHANGE = 129;

	public const int TYPE_MESSAGE_BELT = 130;

	public const int TYPE_MONSTER_LIST = 131;

	public const int TYPE_BUYER_SHOP = 132;

	public const int TYPE_SURVEY_SELECT = 133;

	public const int TYPE_SURVEY_RESULT = 134;

	public const int TYPE_RETURN_FROM_SURVEY = 135;

	public const int TYPE_COLLECTION_LIST = 136;

	public const int TYPE_WORLD_DOMINATION = 137;

	public const int TYPE_BUILDING_LIST = 138;

	public const int TYPE_RESIDENT_LIST_SORT_CONFIG = 139;

	public const int TYPE_RESIDENT_LIST_SORT_CONDITION_SELECT = 140;

	public const int TYPE_MARRIAGE_SELECT = 141;

	public const int TYPE_MARRIAGE = 142;

	public const int TYPE_HUMAN_BORN = 143;

	public const int TYPE_DAY_CARE_CENTER = 144;

	public const int TYPE_CHILD_GROWN = 145;

	public const int TYPE_CHILD_JOB_SELECT = 146;

	public const int TYPE_DATE_SPOT = 147;

	public const int TYPE_DATE_RESULT = 148;

	public const int TYPE_END = 149;

	public int type_;

	private const int CONFIG_SOFT_L = 0;

	private const int CONFIG_SOFT_R = 1;

	private const int CONFIG_OFFSET = 2;

	private const int CONFIG_WINDOW_TYPE = 3;

	private static readonly int[][] configData_;

	private static int frameCounter_;

	private bool untilActiveHide_;

	private int select_;

	private int select2_;

	private int select3_;

	private int oldSelect_;

	private int x_;

	private int y_;

	public int loopCounter_;

	private int loopCounter2_;

	public int frame_;

	private int frame2_;

	private int frame3_;

	private int frame4_;

	private int frame5_;

	private int focus_;

	private int[] menus_;

	private int[] subMenus_;

	private int scrollValue_;

	public int value1_;

	public int value2_;

	private int value3_;

	private int value4_;

	private int value5_;

	private int value6_;

	private long longValue1_;

	public int processStep_;

	private int mode_;

	private int[] array1_;

	private int[] array2_;

	private int[][] doubleArray_;

	private int[][][] tripleArray_;

	private long[] longArray1_;

	private long[][][] longTripleArray_;

	private object[] objects_;

	private bool bool1_;

	private bool bool2_;

	private bool bool3_;

	private bool[] boolArray_;

	private bool save_;

	private bool blur_;

	private int winFlag_;

	private int humanCharaIndex_;

	private int textIdx_;

	public string text_;

	private string[] textAry_;

	private string[] textAry2_;

	private string[] selectButtons_;

	private string[][] textTable_;

	private string[][] textTable2_;

	private string[][][] textTables_;

	private TextLayout textLay_;

	private TextLayout[] textLays_;

	public Entity entity1_;

	private Entity entity2_;

	private Entity entity3_;

	private List<Entity> entities_;

	private List<Entity> entities2_;

	private List<Entity> entities3_;

	private List<List<Entity>> entitiesList_;

	private List<ActorEntity> actorEntities1_;

	private List<ActorEntity> actorEntities2_;

	public Vector ary1_;

	private Vector ary2_;

	private Vector ary3_;

	private Vector ary4_;

	private Vector[] aryList_;

	private BillingForm billingForm_;

	private World world_;

	private game.GameObject[] gameObjects_;

	private List<int> intList_;

	private List<int>[] intListArray_;

	private List<int[]> intArrayList_;

	private List<int[]> intArrayList2_;

	private List<int[]> intArrayList3_;

	private Pos pos_;

	private kairo.unity.math.Location location_;

	private Queue<int[]> intArrayQueue_;

	private Research research_;

	private Conquest conquest_;

	private Queue<TreasureData.TreasureResult> resultQueue_;

	private ext.util.Rect rect_;

	private Survey survey_;

	private SurveyResult surveyResult_;

	private Action<Graphics, int, int> drawFunc_GXY;

	private Action<Graphics, int, int, int> drawFunc_GXYF;

	private GachaType gachaType_;

	private Dictionary<int, int> intTable_;

	private Dictionary<int, Vector> vectorTable_;

	private BuildingListModel buildingListModel_;

	private Couple couple_;

	private Couple[] couples_;

	private Family family_;

	private Child child_;

	private Child[] children_;

	private Date date_;

	private DispatchSystem.Dispatch dispatch_;

	private ItemData itemData_;

	private int dataType_;

	private int dataId_;

	private GachaSystem gachaSystem_;

	private ResearchSystem researchSystem_;

	public const int DIALOG_NORMAL = 0;

	public const int DIALOG_GET_COIN = 1;

	public const int DIALOG_STAMINA_RECOVER = 2;

	public const int DIALOG_ITEM_USE = 3;

	public const int DIALOG_GACHA_ANNOUNCE = 4;

	public const int DIALOG_COIN_NOT_ENOUGH = 5;

	public const int DIALOG_FORCE_VERSION_UP = 6;

	public const int DIALOG_BUY_NUM_SELECT = 7;

	public const int DIALOG_END = 8;

	public const int DLGID_EXIT = 99;

	public const int DLGID_EXPLORE_CANCEL = 98;

	public const int DLGID_RESIDENT_DISMISS = 97;

	public const int DLGID_RESEARCH_SKIP = 96;

	public const int DLGID_UPGRADE_SKIP = 95;

	public const int DLGID_REBIRTH_SKIP = 94;

	public const int DLGID_BOSS_BATTLE_GIVE_UP = 93;

	private DialogRenderMethod DialogRender;

	public const string ButtonHaiIIe = "いいえ\tはい";

	private const int DialogBoxWidth = 214;

	private const int DialogBoxHeight = 75;

	private const int DialogButtonW = 94;

	private const int DialogButtonH = 24;

	public int dialogId_;

	public int charaId_;

	private int dialogType_;

	private string title_;

	private bool touchAnywhere_;

	private int fontSize_;

	private int saveState_;

	public const int EVENT_HAPPY = 0;

	public const int EVENT_FIND = 1;

	public const int EVENT_GET = 2;

	public const int EVENT_NEW_RESIDENT = 3;

	public const int EVENT_UNHAPPY = 4;

	public const int EVENT_NO_HIGHSCORE = 5;

	public const int EVENT_END = 6;

	private const int EventBgWidth = 230;

	private const int EventBgHeight = 116;

	private const int EventTextWipeLength = 40;

	private bool eventIsFullScreen_;

	private int eventType_;

	private string eventTitle_;

	private string eventText_;

	private int jingle_;

	private EventInitMethod EventInitializer;

	private EventUpdateMethod EventUpdater;

	private EventRenderMethod EventRender;

	private const int RESEVENT_SEB_CHARA_00 = 0;

	private const int RESEVENT_SEB_BG_HAPPY_00 = 1;

	private const int RESEVENT_SEB_BG_NORMAL_00 = 2;

	private const int RESEVENT_SEB_PAPER_STORM = 3;

	private const int RESEVENT_SEB_FRAME = 4;

	private const int RESEVENT_SEB_GET_L = 6;

	private const int RESEVENT_SEB_OPENING_EVENT_TAPE_CUT = 9;

	private const int RESEVENT_SEB_OPENING_EVENT_TEXT_BOX = 10;

	private const int RESEVENT_SEB_BG_OPENING_00 = 11;

	private const int RESEVENT_SEB_RANK_UP_1 = 12;

	private const int RESEVENT_SEB_RANK_UP_2 = 13;

	private const int RESEVENT_SEB_RANK_UP_3 = 14;

	private const int RESEVENT_SEB_BG_AREA_OPEN = 15;

	private const int RESEVENT_SEB_WELCOME_BG_00 = 16;

	private const int RESEVENT_SEB_WELCOME_BG_01 = 17;

	private const int RESEVENT_SEB_BG_NORMAL_01 = 18;

	private const int RESEVENT_SEB_BG_NORMAL_02 = 19;

	private const int RESEVENT_SEB_VALUABLE_GET = 20;

	private const int RESEVENT_SEB_TOWNHALL_RANKUP_BG = 21;

	private const int RESEVENT_SEB_WORLD_DOMINATION_BG = 22;

	private const int RESEVENT_SEB_MARRIAGE_TITLE_BAR = 23;

	public int arg1_;

	public int arg2_;

	public int wait_;

	public object arg_;

	private Image offscreen_;

	public long touchInvalidTime_;

	public long touchInvalidTime2_;

	public long touchInvalidLength_;

	private ScrollList scrollList_;

	private ScrollListElementRenderMethod ScrollListElementRender;

	private ScrollListElementRenderMethod ScrollListBgRedner;

	public int winType_;

	private int winW_;

	private int winH_;

	public const int BUILD_TAB_WIDTH = 57;

	public const int BUILD_TAB_HEIGHT = 22;

	private const int BUILD_BUTTON_WIDTH = 102;

	private const int BUILD_BUTTON_HEIGHT = 75;

	private const int CONFIG_QUALITY = 0;

	private const int CONFIG_RESOLUTION = 1;

	private const int CONFIG_DRAW_FUKIDASHI_HUMAN = 2;

	private const int CONFIG_DRAW_NIGHT = 3;

	private const int CONFIG_DRAW = 4;

	private const int CONFIG_AUTO_SAVE = 5;

	private const int CONFIG_SCREEN = 6;

	private const int CONFIG_ZOOM = 7;

	private const int CONFIG_BGM = 8;

	private const int CONFIG_SE = 9;

	private const int CONFIG_END = 10;

	private const int CONFIG_ORIENTATION = -99;

	private static readonly string[] CONFIG_NAMES;

	private static readonly string[][] CONFIG_VALUE_NAMES;

	private static readonly int[] CONFIG_VALUES;

	private static readonly bool[] CONFIG_VALUE_REVERSE;

	private static readonly int[] CONFIG_VALUE_MAX;

	private CameraMovedMethod OnCameraMoved;

	private const int MESSAGE_BOX_STEP_FADE_IN = 0;

	private const int MESSAGE_BOX_STEP_WAITING = 1;

	private const int MESSAGE_BOX_STEP_FADE_OUT = 2;

	private PaidCostMethod OnPaidCost;

	private const int THTYPE_GIFT = 0;

	private const int THSTATE_NONE = 0;

	private const int THSTATE_RUN = 1;

	private const int THSTATE_SUCCESS = 2;

	private const int THSTATE_FAILURE = 3;

	private int threadState_;

	private int threadType_;

	private int threadFrame_;

	private long threadBeginTime_;

	private string error_;

	private string[] gift_;

	private JThread th_;

	private const int WAIT = 0;

	private int page_;

	private int pagesNum_;

	private int blurFrame_;

	private string password_;

	private DialogResultMethod OnDialogResult;

	private Action OnSoftLabelLeft;

	private int softLabelLeft_;

	private BattleSystem.Prize[] prizes_;

	private ResourceManager resTitle_;

	private int rightButtonFontSize_;

	private int rightButtonPaddingW_;

	private NewsBanner newsBanner_;

	private const int PAY_COST_STEP_CHECK = 0;

	private const int PAY_COST_STEP_PAY = 1;

	private const int HUMAN_LIST_BOX_CHIP_W = 208;

	private const int HUMAN_LIST_BOX_CHIP_H = 42;

	private const int ALLY_MONSTER_GROW_STEP_EGG_SELECTING = 0;

	private const int ALLY_MONSTER_GROW_STEP_EGG_CHARGING = 1;

	private const int ALLY_MONSTER_GROW_ADD_EXP_TOAST_DURATION = 30;

	private const int ALLY_MONSTER_PROFILE_MODE_STATUS = 0;

	private const int ALLY_MONSTER_PROFILE_MODE_SKILL = 1;

	private const int ALLY_MONSTER_PROFILE_SKILL_BOX_WIDTH = 114;

	private const int ALLY_MONSTER_PROFILE_SKILL_BOX_HEIGHT = 16;

	public const int MODE_PVP_RESULT = 0;

	public const int MODE_SERVER_CONNECT = 1;

	private const int MODE_AREANA_SELECT = 0;

	private const int MODE_AREANA_RANDOM = 1;

	private const int MODE_AREANA_TARGET = 2;

	private PvPBattleSystem.PvPUserData PvPData_;

	private int selectPvp_;

	private static readonly int[] STEP_FRAME;

	private const int BUILDING_LIST_MODE_ALL = 0;

	private const int BUILDING_LIST_MODE_PART = 1;

	private const int TOWNS_COPPER_COIN_BOX_WIDTH = 90;

	private const int TOWNS_COPPER_COIN_BOX_HEIGHT = 43;

	private static readonly BaseData[][] BUYER_SHOP_DATA_ARRAYS;

	private const int CAMPAIGN_WIDTH = 72;

	private const int CAMPAIGN_HEIGHT = 98;

	private long syncWaitTime_;

	private const int WAIT_SYNC_TIME = 60;

	private CartCargo[] cargos_;

	private CartCargo selectedCargo_;

	private static readonly string[] CHILD_JOB_SELECT_BUTTON_NAMES;

	public const int COIN_HISTORY_PAGE_PURCHASE = 0;

	public const int COIN_HISTORY_PAGE_GET_AND_USE = 1;

	private const int COIN_HISTORY_DATE = 0;

	private const int COIN_HISTORY_TYPE = 1;

	private const int COIN_HISTORY_OLD_NUM = 2;

	private const int COIN_HISTORY_NEW_NUM = 3;

	private static readonly string[][] COIN_HISTORY_TEXTS;

	public const int COIN_SALE_MODE_BEGINNER = 0;

	public const int COIN_SALE_MODE_FIRST_OF_MONTH = 1;

	public const int COIN_SALE_MODE_LOGIN_EVERY_5_DAYS = 2;

	private const int COIN_SHOP_BUTTON_WIDTH = 54;

	private const int COIN_SHOP_BUTTON_HEIGHT = 49;

	private List<ItemData> tmpShareData;

	private const int GOLD_COIN_EXCHANGE_UNIT = 1;

	public const int COLLECTION_LIST_MODE_READONLY = 0;

	public const int COLLECTION_LIST_MODE_EXHIBITION_SELECT = 1;

	private const int COLLECTION_LIST_TAB_ANIMAL = 0;

	private const int COLLECTION_LIST_TAB_FISH = 1;

	private const int COLLECTION_LIST_TAB_ART = 2;

	private const int COLLECTION_LIST_TAB_INSECT = 3;

	private const int COLLECTION_LIST_TAB_END = 4;

	private static readonly string[] COLLECTION_LIST_TAB_NAMES;

	public const int COLLECTION_LIST_TAB_WIDTH = 55;

	public const int COLLECTION_LIST_TAB_HEIGHT = 18;

	private static readonly BaseData[][] COLLECTION_LIST_DATA_TABLE;

	private static readonly int[] COLLECTION_TAB_CATEGORY_TABLE;

	private const int COLLECTION_LIST_BOX_WIDTH = 54;

	private const int COLLECTION_LIST_BOX_HEIGHT = 49;

	private static readonly int[] DATE_RESULT_CHARA_SEB_IDS;

	private const int DAY_CARE_CENTER_CAPACITY = 999;

	public const int DAY_CARE_CENTER_MODE_NORMAL = 0;

	public const int DAY_CARE_CENTER_MODE_SELECT_CHILD_ASSIGN_TO_TOWN = 1;

	public const int DEPARTURE_MODE_DISPATCH = 0;

	public const int DEPARTURE_MODE_SURVEY = 1;

	public const int DEPARTURE_MODE_CONQUEST = 2;

	public static readonly string[] DEPARTURE_MODE_NAMES;

	private static readonly string[] DEPARTURE_TITLES;

	private const int MODE_EGG_HATCH_NORMAL = 0;

	private const int MODE_EGG_HATCH_GROW = 1;

	private const int INSERT_ITEM_MAX = 11;

	private const int KEY_EGG_STATE_EXP = 0;

	private const int KEY_EGG_STATE_TIME = 1;

	private const int KEY_EGG_STATE_ATK = 2;

	private const int KEY_EGG_STATE_DEF = 3;

	private const int KEY_EGG_STATE_AVR = 4;

	private const int KEY_EGG_STATE_SP = 5;

	private const int KEY_EGG_STATE_END = 6;

	private const int END_OF_LIFE_STEP_1_FADE_IN = 0;

	private const int END_OF_LIFE_STEP_1_1 = 1;

	private const int END_OF_LIFE_STEP_1_2 = 2;

	private const int END_OF_LIFE_STEP_1_FADE_OUT = 3;

	private const int END_OF_LIFE_STEP_2_FADE_IN = 4;

	private const int END_OF_LIFE_STEP_2 = 5;

	private const int END_OF_LIFE_STEP_2_FADE_OUT = 6;

	private const int EXCHANGE_CATEGORY_ALL = 0;

	private const int EXCHANGE_CATEGORY_WEAPON = 1;

	private const int EXCHANGE_CATEGORY_SHIELD = 2;

	private const int EXCHANGE_CATEGORY_END = 3;

	private static readonly string[] EXCHANGE_CATEGORY_NAMES;

	private static readonly int[][] EXCHANGE_CATEGORIES;

	private const int EXCHANGE_LIST_BOX_WIDTH = 208;

	private const int EXCHANGE_LIST_BOX_HEIGHT = 50;

	private static readonly int[] EQUIP_SLOTS;

	private static readonly string[] EQUIP_SLOT_NAMES;

	private static readonly string[] EQUIP_SLOT_OMIT_NAMES;

	private const int EVENT_NEW_RESIDENT_MODE_NORMAL = 0;

	private const int EVENT_NEW_RESIDENT_MODE_RELOCATION = 1;

	private const int EXP_GET_STEP_PREPARING_GETTING_EXP = 0;

	private const int EXP_GET_STEP_GETTING_EXP = 1;

	private const int EXP_GET_STEP_WAITING = 2;

	private const int FACILITY_INFO_MODE_OUTDOOR_USE = 0;

	private const int FACILITY_INFO_MODE_OUTDOOR_UNUSE = 1;

	private const int FACILITY_INFO_MODE_INDOOR_USE = 2;

	private const int FACILITY_INFO_MODE_INDOOR_UNUSE = 3;

	private const int FACILITY_INFO_MODE_WAREHOUSE = 4;

	private const int FACILITY_INFO_MODE_STORE = 5;

	private const int FACILITY_INFO_MODE_TOWNHALL = 6;

	private const int FACILITY_INFO_MODE_EXHIBITION = 7;

	private const int FACILITY_BONUS_PARAM_EXP = 0;

	private const int FACILITY_BONUS_PARAM_MOENY = 1;

	private const int FACILITY_BONUS_PARAM_RECOVERY = 2;

	private static readonly string[] FACILITY_BONUS_PARAM_NAMES;

	private static readonly int[] FACILITY_BONUS_PARAM_TYPES;

	private FuncDrawFacilityInfo drawHeader_;

	private FuncDrawFacilityInfo drawBody_;

	private FuncDrawFacilityInfo[] FACILITY_INFO_DRAW_HEADERS;

	private FuncDrawFacilityInfo[] FACILITY_INFO_DRAW_BODIES;

	private const int PRODUCT_STEP_FRMAE1 = 25;

	private static readonly int[] TOWN_PARAMS;

	public const int GACHA_STEP_SHIP_ARRIVAL = 0;

	public const int GACHA_STEP_DARK_CHANGE = 1;

	public const int GACHA_STEP_CAPSULE_LIST = 2;

	public const int GACHA_STEP_CAPSULE_OPEN = 3;

	public const int GACHA_STEP_RESULT = 4;

	public const int GACHA_RESULT_WINDOW_WIDTH = 186;

	public const int GACHA_RESULT_WINDOW_HEIGHT = 222;

	private const int CAPSULE_PERFORM_FRAME_LENGTH = 40;

	public static readonly int[][][] CAPSULE_POSITIONS;

	private LuaScript script_;

	private const int GACHA_TYPE_SELECT_BOX_WIDTH = 200;

	private const int GACHA_TYPE_SELECT_BOX_HEIGHT = 60;

	public static readonly GachaType[] GACHA_TYPES;

	private const int GUERRILLA_DUNGEON_STEP_MAIN = 0;

	private const int GUERRILLA_DUNGEON_STEP_SHARE = 1;

	private const int HISCORE_TITLE = 0;

	private const int HISCORE_VALUE = 1;

	private const int HISCORE_POINT = 2;

	private const int INHERIT_PRODCT_KEY_TEXT = 0;

	private const int INHERIT_PRODCT_KEY_TYPE = 1;

	private const int INHERIT_PRODCT_KEY_FRAME = 2;

	private const int INHERIT_POP_TIME = 20;

	private BalloonData masterComment_;

	private BalloonData pupilComment_;

	public const int ITEM_BOX_TAB_GENERAL_ITEM = 0;

	public const int ITEM_BOX_TAB_ITEM = 1;

	public const int ITEM_BOX_TAB_EQUIP = 2;

	public const int ITEM_BOX_TAB_SKILL = 3;

	public const int ITEM_BOX_TAB_END = 4;

	private static readonly string[] ITEM_BOX_TAB_NAMES;

	public const int ITEM_BOX_MODE_NORMAL = 0;

	public const int ITEM_BOX_MODE_EQUIP = 1;

	public const int ITEM_BOX_MODE_BLACK_SMITH = 2;

	public const int ITEM_BOX_MODE_EGG_HATCH = 3;

	private const int ITEM_BUTTON_WIDTH = 54;

	private const int ITEM_BUTTON_HEIGHT = 49;

	private const int ITEM_TAB_WIDTH = 58;

	private const int ITEM_TAB_HEIGHT = 22;

	private static readonly int[] ITEM_BOX_MODE_EGG_ITEM_ADDITIONAL_NUMS_PER_TAP;

	private static readonly int[] TAB_JOB_RANK_LIST;

	private const int JOB_SHOP_LIST_BOX_WIDTH = 222;

	private const int JOB_SHOP_LIST_BOX_HEIGHT = 37;

	private const int KING_RANK_UP_STEP_BEFORE_RANK_UP = 0;

	private const int KING_RANK_UP_STEP_RANK_UP = 1;

	private const int KING_RANK_UP_STEP_AFTER_RANK_UP = 2;

	private const int MARRIAGE_SELECT_BOX_WIDTH = 209;

	private const int MARRIAGE_SELECT_BOX_HEIGHT = 49;

	private const int MATERIAL_SHOP_LIST_MODE_COPPER = 0;

	private const int MATERIAL_SHOP_LIST_MODE_SILVER = 1;

	private const int MATERIAL_SHOP_LIST_MODE_GOLD = 2;

	private ItemData.CoinType[] coinList;

	private const int MATERIAL_SHOP_LIST_BOX_WIDTH = 208;

	private const int MATERIAL_SHOP_LIST_BOX_HEIGHT = 50;

	public const int PRODUCTION_MODE_MENU = 1;

	public const int PRODUCTION_MODE_GACHA = 2;

	public const int PRODUCTION_MODE_HIGH_SPEED = 3;

	public const int MODE_FARM_READ_LIST = 0;

	public const int MODE_FARM_TAKE_MONSTER = 1;

	public const int MODE_FARM_MIX_SELECT = 2;

	public const int MODE_FARM_GROW_BASE = 3;

	private static readonly string[] MONSTER_FARM_FOOTER_TEXTS;

	private List<MonsterFarmElement> monsterFarmElements_;

	private const int PROC_VEC_KEY_MONSTER_DATA = 0;

	private const int PROC_VEC_KEY_GET_EXP = 1;

	private const int PROC_VEC_KEY_FRAME = 2;

	private const int MONSTER_MIX_MAX = 10;

	private const int RANK_UP_COST_ITEM_ID = 9;

	private const int LEVEL_UP_COST_ITEM_ID = 10;

	private string[] kingNames_;

	private const int NEW_RESIDENT_MODE_NORMAL = 0;

	private const int NEW_RESIDENT_MODE_CHILD = 1;

	private static readonly string[] NEW_RESIDENT_FINDING_WAY_SELECT_BUTTON_NAMES;

	private static readonly int[] NEW_RESIDENT_FINDING_WAY_SELECT_BUTTON_KEYS;

	private const int PEACE_RATE_STEP_FADE_IN = 0;

	private const int PEACE_RATE_STEP_WAIT = 1;

	private const int PEACE_RATE_STEP_KING_ENTER = 2;

	private const int PEACE_RATE_STEP_KING_WALK = 3;

	private const int PEACE_RATE_STEP_KING_EXIT = 4;

	private const int PEACE_RATE_STEP_FADE_OUT = 5;

	public const int RELOCATION_SELECT_MODE_NORMAL = 0;

	public const int RELOCATION_SELECT_MODE_CHOOSE_RELOCATOR = 1;

	private List<RelocationShopElement> relocationElements_;

	private const int RESEARCHER_SELECT_LIST_BOX_WIDTH = 209;

	private const int RESEARCHER_SELECT_LIST_BOX_HEIGHT = 40;

	private const int RESEARCH_FIND_FRAME_WIDTH = 220;

	private const int RESEARCH_FIND_FRAME_HEIGHT = 100;

	private const int RESEARCH_FIND_FRAME_ROTATION_LENGTH = 32;

	private const int RESEARCH_FIND_FRAME_HOWAN_LENGTH = 30;

	private const int RESEARCH_FIND_FRAME_LENGTH = 62;

	private const int RESEARCH_NOTICE_SLIDE_FRAME_LENGTH = 10;

	private const int RESEARCH_CATEGORY_ALL = 0;

	private const int RESEARCH_CATEGORY_FACILITY = 1;

	private const int RESEARCH_CATEGORY_EQUIP = 2;

	private const int RESEARCH_CATEGORY_ITEM = 3;

	private const int RESEARCH_CATEGORY_END = 4;

	private static readonly string[] RESEARCH_CATEGORY_NAMES;

	private static readonly int[][] RESEARCH_CATEGORIES;

	private const int RESEARCH_SELECT_LIST_BOX_WIDTH = 210;

	private const int RESEARCH_SELECT_LIST_BOX_HEIGHT = 46;

	public const int RESEARCH_ORDER_MODE_NOMAL = 0;

	public const int RESEARCH_ORDER_MODE_SKIP = 1;

	public static long residentGrowCache_;

	public static int dropItemCache_;

	private static readonly int[] RESIDENT_GROW_ITEM_NUMS;

	public const int GROW_TYPE_ITEM = 0;

	public const int GROW_TYPE_JOB = 1;

	public const int RESIDENT_LIST_MODE_NORMAL = 0;

	public const int RESIDENT_LIST_MODE_LAND_GIVE = 1;

	public const int RESIDENT_LIST_MODE_RESIDENTS_SWAP = 2;

	public const int RESIDENT_LIST_MODE_EXPLORER_SELECT = 3;

	public const int RESIDENT_LIST_MODE_STAFF_SELECT = 4;

	public const int RESIDENT_LIST_MODE_CONQUEST_MEMBER_SELECT = 5;

	public const int RESIDENT_LIST_MODE_CONQUEST_MEMBER_FRIEND = 6;

	public const int RESIDENT_LIST_MODE_LODGER_SELECT = 7;

	public const int RESIDENT_LIST_MODE_PVP_SELECT = 8;

	public const int RESIDENT_LIST_MODE_INHERRIT_SELECT = 9;

	public const int RESIDENT_LIST_MODE_MASTER_CREATE = 10;

	public const int RESIDENT_LIST_MODE_RELOCATION_SELECT = 11;

	public const int RESIDENT_LIST_MODE_ITEM_USE = 12;

	public const int RESIDENT_LIST_MODE_EQUIP = 13;

	private const int RESIDENT_LIST_INFO_TYPE_NAME_JOB = 0;

	private const int RESIDENT_LIST_INFO_TYPE_LIFE_EQUIP = 1;

	private const int RESIDENT_LIST_INFO_TYPE_PARAMETER_1 = 2;

	private const int RESIDENT_LIST_INFO_TYPE_PARAMETER_2 = 3;

	private const int RESIDENT_LIST_INFO_TYPE_PARAMETER_3 = 4;

	private const int RESIDENT_LIST_INFO_TYPE_SKILL = 5;

	private const int RESIDENT_LIST_INFO_TYPE_END = 6;

	private static readonly string[] RESIDENT_LIST_TITLES;

	private const int RESIDENT_LIST_BOX_WIDTH = 222;

	private const int RESIDENT_LIST_BOX_HEIGHT = 36;

	private static readonly int[] RESIDENT_LIST_SORT_ORDER_VALUES;

	private static readonly string[] SortOrderNames;

	private ResidentSortCondition[] conditions_;

	private const int RESIDENT_MENU_RENAME = 0;

	private const int RESIDENT_MENU_DISMISS = 1;

	private const int RESIDENT_MENU_TRACE = 2;

	private const int RESIDENT_MENU_END = 3;

	private static readonly string[] RESIDENT_MENU_NAMES;

	private const int RESIDENT_PROFILE_PARAM_MODE_VALUE = 0;

	private const int RESIDENT_PROFILE_PARAM_MODE_EXP = 1;

	private const int RESIDENT_PROFILE_PARAM_MODE_MARRIAGE = 2;

	private const int RESIDENT_PROFILE_PARAM_MODE_END = 3;

	public const int RESIDENT_CTRL_NORMAL = 0;

	public const int RESIDENT_CTRL_ITEM_SELECT = 1;

	public const int RESIDENT_CTRL_FRIEND_DECIDE = 2;

	public const int RESIDENT_CTRL_FRIEND_CHECK = 3;

	public const int RESIDENT_CTRL_APPLAY = 4;

	public const int RESIDENT_CTRL_INHERIT = 5;

	public const int RESIDENT_CTRL_MASTER = 6;

	public const int RESIDENT_CTRL_RELOCATION = 7;

	public const int RESIDENT_CTRL_RELOCATOR_DETAIL = 8;

	public const int RESIDENT_CTRL_DECIDE_RELOCATION = 9;

	public const int RESIDENT_CTRL_DECIDE_ASSIGN_CHILD_TO_TOWN = 10;

	private static readonly string[] RESIDENT_CTRL_TEXTS;

	public const int MODE_SELECT_NORMAL = 0;

	public const int MODE_SELECT_MONSTER_BED = 1;

	public const int MODE_SELECT_MONSTER_RECOVER = 2;

	public const int MODE_SELECT_MONSTER_SHOP = 3;

	public const int MODE_SELECT_EGG_ROOM = 4;

	private const int SELECT_FORM_RESULT_RELEASE = 1;

	private const int SELECT_FORM_RESULT_ADD_TO_FARM = 2;

	private static int[] SELECT_COUNT_LIST;

	private const int SEL_PANEL_STEP = 58;

	private const int SEL_PANEL_W = 176;

	private const int SEL_PANEL_H = 60;

	private const int SHOP_TYPE_COIN = 0;

	private const int SHOP_TYPE_TOWN = 1;

	private const int SHOP_SELECT_STEP_FADE_IN = 0;

	private const int SHOP_SELECT_STEP_WAITING = 1;

	private const int SHOP_SELECT_STEP_FADE_OUT = 2;

	private const int TAPJOY_SHOW_OFFERWALL = 0;

	private const int TAPJOY_SELECT_MOVIE = 0;

	private const int TAPJOY_SHOW_MOVIE = 1;

	private const int TOWN_SHOP_TAB_ITEM = 0;

	private const int TOWN_SHOP_TAB_EQUIP = 1;

	private const int TOWN_SHOP_TAB_FURNITURE = 2;

	private const int TOWN_SHOP_TAB_SKILL = 3;

	private const int TOWN_SHOP_TAB_END = 4;

	private static readonly string[] TOWN_SHOP_TAB_NAMES;

	private static readonly int[][] TOWN_SHOP_HOUSE_CATEGORIES;

	private const int TOWN_SHOP_TAB_WIDTH = 58;

	private const int TOWN_SHOP_TAB_HEIGHT = 23;

	private const int TOWN_SHOP_BUTTON_WIDTH = 54;

	private const int TOWN_SHOP_BUTTON_HEIGHT = 49;

	private const int MODE_NORMAL_ITEM_GET = 0;

	private const int MODE_VALUABLE_ITEM_GET = 1;

	private const int MODE_JOB_GET = 2;

	private static List<GameFriend> cacheCharaData_;

	private const int TRIAL_SHOP_LIST_BOX_WIDTH = 222;

	private const int TRIAL_SHOP_LIST_BOX_HEIGHT = 50;

	private const int VALUABLE_LIST_TAB_SHOP = 0;

	private const int VALUABLE_LIST_TAB_LIST = 1;

	private const int VALUABLE_MODE_MENU = 0;

	private const int VALUABLE_MODE_SHOP = 1;

	private static readonly string[] VALUABLE_LIST;

	private const int VALUABLE_LIST_BOX_WIDTH = 222;

	private const int VALUABLE_LIST_BOX_HEIGHT = 50;

	private PvPBattleSystem.PvPCache cacheType => PvPBattleSystem.PvPCache.Select;

	private int expecAlpha => 0;

	private bool isConquestMode => false;

	private bool isPvPMode => false;

	private bool isExplorerMode => false;

	private bool isFriend => false;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	public static SubForm MakeStaminaRecoverDialog(string text, int cost)
	{
		return null;
	}

	public static SubForm MakeDialog(string text, string buttons = "了解", int defaultSelect = 0, string title = "メッセージ", object arg = null, DialogResultMethod method = null, int softLabelLeft = -1, Action onSoftLabelLeft = null, int rightButtonFontSize = 12, int rightButtonPaddingW = 10)
	{
		return null;
	}

	public static SubForm MakeDialog(int type, string text, string buttons = "了解", int defaultSelect = 0, string title = "メッセージ", object arg = null, DialogResultMethod method = null, int softLabelLeft = -1, Action onSoftLabelLeft = null, int rightButtonFontSize = 12, int rightButtonPaddingW = 10)
	{
		return null;
	}

	public void InitDialog()
	{
	}

	public bool UpdateDialog()
	{
		return false;
	}

	public void DrawDialog(Graphics g)
	{
	}

	public static SubForm MakeTalkForm(int talkId, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int talkId, int charaIndex, string arg = "")
	{
		return null;
	}

	public static SubForm MakeTalkForm(int charaIndex, string text, string arg, int charaType = 2)
	{
		return null;
	}

	private void InitTalk()
	{
	}

	private bool UpdateTalk()
	{
		return false;
	}

	private void DrawTalk(Graphics g)
	{
	}

	public static SubForm MakeEvent(int id, string arg = "", int[] scr = null, List<Entity> entity = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeEvent(int id, string title, string text, bool isFullScreen = false, string arg = "", int[] scr = null, List<Entity> entity = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeEvent(string eventData, string arg, int[] scr = null, List<Entity> entity = null, bool save = false)
	{
		return null;
	}

	private void InitEvent()
	{
	}

	private bool UpdateEvent()
	{
		return false;
	}

	private void DrawEvent(Graphics g)
	{
	}

	private void InitConfig()
	{
	}

	private bool UpdateConfig()
	{
		return false;
	}

	private void DrawConfig(Graphics g)
	{
	}

	private void InitManual()
	{
	}

	private bool UpdateManual()
	{
		return false;
	}

	private void DrawManual(Graphics g)
	{
	}

	private void InitSave()
	{
	}

	private bool UpdateSave()
	{
		return false;
	}

	private void DrawSave(Graphics g)
	{
	}

	public static SubForm CreateWait(int wait)
	{
		return null;
	}

	private void InitWait()
	{
	}

	private bool UpdateWait()
	{
		return false;
	}

	private void DrawWait(Graphics g)
	{
	}

	private void InitBuild()
	{
	}

	private bool UpdateBuild()
	{
		return false;
	}

	private void DrawBuild(Graphics g)
	{
	}

	public static SubForm CreateCameraMove(int[] cursorTargetPos, CameraMovedMethod cameraMovedMethod = null, int frameLength = 20)
	{
		return null;
	}

	public static SubForm CreateCameraMove(int cursorTargetX, int cursorTargetY, CameraMovedMethod cameraMovedMethod = null, int frameLength = 20)
	{
		return null;
	}

	private void InitCameraMove()
	{
	}

	private bool UpdateCameraMove()
	{
		return false;
	}

	private void DrawCameraMove(Graphics g)
	{
	}

	public static SubForm CreateMessageBox(string text, int se = 11)
	{
		return null;
	}

	private void InitMessageBox()
	{
	}

	private bool UpdateMessageBox()
	{
		return false;
	}

	private void DrawMessageBox(Graphics g)
	{
	}

	private void InitMenu()
	{
	}

	private bool UpdateMenu()
	{
		return false;
	}

	private void DrawMenu(Graphics g)
	{
	}

	public static SubForm CreateSubMenu(int x, int y, bool blur, bool showNewsBanner = false, Action<Graphics, int, int> popupDrawFunc = null, params int[] subMenuIds)
	{
		return null;
	}

	private void InitSubMenu()
	{
	}

	private bool UpdateSubMenu()
	{
		return false;
	}

	private void DrawSubMenu(Graphics g)
	{
	}

	public static SubForm CreatePayCost(PaidCostMethod paidCostMethod, params Cost[] costs)
	{
		return null;
	}

	private void InitPayCost()
	{
	}

	private bool UpdatePayCost()
	{
		return false;
	}

	private void DrawPayCost(Graphics g)
	{
	}

	private void InitChat()
	{
	}

	private bool UpdateChat()
	{
		return false;
	}

	public void DrawChat(Graphics g)
	{
	}

	private void InitFriend()
	{
	}

	private bool UpdateFriend()
	{
		return false;
	}

	public void DrawFriend(Graphics g)
	{
	}

	private void InitSite()
	{
	}

	private bool UpdateSite()
	{
		return false;
	}

	public void DrawSite(Graphics g)
	{
	}

	private void InitExit()
	{
	}

	private bool UpdateExit()
	{
		return false;
	}

	private void DrawExit(Graphics g)
	{
	}

	private void InitNameChange()
	{
	}

	private bool UpdateNameChange()
	{
		return false;
	}

	private void DrawNameChange(Graphics g)
	{
	}

	private static SubForm CreateReview()
	{
		return null;
	}

	private void InitReview()
	{
	}

	private bool UpdateReview()
	{
		return false;
	}

	private void DrawReview(Graphics g)
	{
	}

	public static SubForm CreateWeb(string url)
	{
		return null;
	}

	private void InitWeb()
	{
	}

	private bool UpdateWeb()
	{
		return false;
	}

	private void DrawWeb(Graphics g)
	{
	}

	public static SubForm CreateMessageBelt(Action<Graphics, int, int> drawContent)
	{
		return null;
	}

	public static SubForm CreateMessageBelt(Action<Graphics, int, int, int> drawContent)
	{
		return null;
	}

	private void InitMessageBelt()
	{
	}

	private bool UpdateMessageBelt()
	{
		return false;
	}

	private void DrawMessageBelt(Graphics g)
	{
	}

	public bool IsMenu()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	protected new bool Pop()
	{
		return false;
	}

	private void BackTo(int subformType)
	{
	}

	private void UpdateSoftLabel()
	{
	}

	public void ThreadStart(int type)
	{
	}

	public void Run()
	{
	}

	private bool UpdateGiftThread()
	{
		return false;
	}

	private bool ShowSupport()
	{
		return false;
	}

	private void DialogTextRender(Graphics g, int x, int y)
	{
	}

	private void DialogGetCoinRender(Graphics g, int x, int y)
	{
	}

	private void DialogStaminaRender(Graphics g, int x, int y)
	{
	}

	private void DialogBuyNumSelectRender(Graphics g, int x, int y)
	{
	}

	private void DialogItemUseRender(Graphics g, int x, int y)
	{
	}

	private void DialogGachaAnnounceRender(Graphics g, int x, int y)
	{
	}

	private void DialogBuildInvestRender(Graphics g, int x, int y)
	{
	}

	public void DialogCoinNotEnoughRender(Graphics g, int x, int y)
	{
	}

	private void DialogButtonsRender(Graphics g, int x, int y)
	{
	}

	private void DialogBuyNumSelectButtonsRender(Graphics g, int x, int y)
	{
	}

	private void DialogItemWndBtnRender(Graphics g, int x, int y)
	{
	}

	private void DialogGachaAnnounceBtnRender(Graphics g, int x, int y)
	{
	}

	private void DialogCoinNotEnoughBtnRender(Graphics g, int x, int y)
	{
	}

	private void InitEventNormal()
	{
	}

	private void InitEventUseItem()
	{
	}

	private bool UpdateEventNormal()
	{
		return false;
	}

	private bool UpdateEventItemUse()
	{
		return false;
	}

	private void DrawEventText(Graphics g, int x, int y)
	{
	}

	private void DrawEventHappy(Graphics g, int x, int y)
	{
	}

	private void DrawEventSad(Graphics g, int x, int y)
	{
	}

	private void DrawEventUseItem(Graphics g, int x, int y)
	{
	}

	private void DrawConfigListRender(Graphics g, int i, int x, int y)
	{
	}

	private void DrawBuildTabs(Graphics g, int dx, int dy)
	{
	}

	private void DrawBuildListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawBuildBox(Graphics g, int index, int x, int y)
	{
	}

	public static void DrawChipCost(Graphics g, int x, int y, int num, MapChipData chipData, int anchor = 66)
	{
	}

	public static void DrawPointCost(Graphics g, int x, int y, Cost[] costs, int anchor = 17)
	{
	}

	public static int DrawPointCost(Graphics g, int x, int y, int type, int cost, int anchor = 17, int padding = 0, Entity town = null)
	{
		return 0;
	}

	private void DrawMenuListBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawSkillSlot(Graphics g, int x, int y, int index, SkillData skill, int invocationLevel, Entity user, bool addsTouch = true)
	{
	}

	private static void DrawButtonBase(Graphics g, int x, int y, int w)
	{
	}

	public static void DrawButton(Graphics g, string str, int x, int y, int w, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	public static void DrawParameterIcon(Graphics g, int x, int y, int paramId, bool dark = false, int scale = 100)
	{
	}

	private void DrawCoinButton(Graphics g, string str, int coinNum, int x, int y, int touchId = 0, int touchValue = 0)
	{
	}

	private void DrawCancelButton(Graphics g, int x, int y, int key = 22)
	{
	}

	public static void DrawScaledChipModel(Graphics g, MapChipData model, int x, int y, int scale, int dir = 0, bool drawsDetail = true)
	{
	}

	private void DrawScrollList(Graphics g, int x, int y)
	{
	}

	public static void DrawScrollList(Graphics g, int x, int y, ScrollList scrollList, ScrollListElementRenderMethod renderMethod)
	{
	}

	private void DrawArrow(Graphics g, int x, int y, int layer, bool touch = true, int key = 18, TouchOption option = null)
	{
	}

	private void DrawArrowLR(Graphics g, int y, int w, int h, int touchAnchor, int leftKey = 16, int rightKey = 18, int touchFlag = 0, int offsetX = 0, bool touch = true)
	{
	}

	private void DrawWindow(Graphics g, string title = "", int flag = 0, int bgType = 0)
	{
	}

	private void DrawSeb(Graphics g, int x, int y, int res, int seb)
	{
	}

	private void DrawAssistFukidashi(Graphics g, string text, int x, int y, int w, int h, int anchor, int assistOfy = 0)
	{
	}

	private void DrawTownStatusBar(Graphics g, bool arrows = true)
	{
	}

	private static void DrawFukidashiMini(Graphics g, string text, int x, int y, int color = -1)
	{
	}

	private int GetMaxListHeight()
	{
		return 0;
	}

	private void DrawStringBold2(Graphics g, string str, int x, int y, int color, int lineSpace, int anchor)
	{
	}

	private bool SwitchTown(int keys)
	{
		return false;
	}

	public static void DrawEquipIcon(Graphics g, int x, int y, EquipData equip, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawItemIcon(Graphics g, int x, int y, ItemData item, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawValuable(Graphics g, int x, int y, ValuableData valua, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawSkillIcon(Graphics g, int x, int y, SkillData skill, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawTrophyIcon(Graphics g, int x, int y, TrophyData trophy, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawResearchIcon(Graphics g, int x, int y, ResearchData research, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawFurnitureIcon(Graphics g, int x, int y, MapChipData chip, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawMapChipIcon(Graphics g, int x, int y, MapChipData chip, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawCollectionIcon(Graphics g, int x, int y, CollectionData collection, int anchor = 17, int scale = 100)
	{
	}

	private static void DrawIcon(Graphics g, int x, int y, int u, int v, int w, int h, int res, int img, int anchor = 17, int scale = 100)
	{
	}

	private static Pos AnchorPos(int x, int y, int w, int h, int anchor)
	{
		return default;
	}

	public static void DrawAttributeIcon(Graphics g, int x, int y, int attribute, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawAttributeIconTile(Graphics g, int x, int y, int attribute, int anchor = 17, int scale = 100)
	{
	}

	public static void DrawAssistPopup(Graphics g, int frame, string text, Action<int, int> customDraw = null)
	{
	}

	public static void DrawAssistPopup(Graphics g, int frame, Action<Graphics, int, int> draw)
	{
	}

	public static void DrawEventChara(Graphics g, int x, int y, int eventCharaId, bool flipHorizontal = false)
	{
	}

	public static void DrawEventChara(Graphics g, int x, int y, int u, int v, bool flipHorizontal = false)
	{
	}

	public static void DrawMonsterEx(Graphics g, MonsterData monster, int x, int y, int S_SizeSebId, int dir, int frame, int S_SizeScale = 100, int M_SizeScale = 100, int L_SizeScale = 100, int XL_SizeScale = 50)
	{
	}

	public static void DrawMonster(Graphics g, MonsterData monster, int x, int y, int sebId, int dir, int frame, int scale = 100, int dispLayer = -1)
	{
	}

	private void CreateBgOffscreen()
	{
	}

	private void DrawLines(Graphics g, int numLines, int x, int y, int width, int step, int color)
	{
	}

	private void DrawStringArray(Graphics g, string[] strs, int x, int y, int step, int color, int anchor, int fontSize = 12)
	{
	}

	private void DrawStringArray(Graphics g, string[] strs, int x, int y, int step, int[] colors, int anchor, int fontSize = 12)
	{
	}

	public static void DrawHighscoreBox(Graphics g, int x, int y)
	{
	}

	private void DrawCurtain(Graphics g)
	{
	}

	private void DrawBgPanel(Graphics g, int type = 0)
	{
	}

	private void DrawHumanListBoxEmpty(Graphics g, int x, int y, string name = null)
	{
	}

	private void DrawHumanListBox(Graphics g, int x, int y, Entity human, int rank, string name)
	{
	}

	private void DrawHumanListBox(Graphics g, int x, int y, int jobId, int gender, int rank, string name, int werapon = -1, int shield = -1, bool empty = false)
	{
	}

	public void ShowResidentNameInputPanel(Entity resident)
	{
	}

	public void ShowChildNameInputPanel(Child child)
	{
	}

	private void DrawEquipSlotMini(Graphics g, int x, int y, Entity resident)
	{
	}

	private void DrawStringShadow(Graphics g, string str, int x, int y, int color, int anchor)
	{
	}

	private void DrawGachaRankSFukidashi(Graphics g, int x, int y)
	{
	}

	public static SubForm CreateStaffAssignForm(Entity e)
	{
		return null;
	}

	public static void DrawFlash(Graphics g, int x, int y, int loopCounter, int scale = 100, int alpha = 128)
	{
	}

	private void DrawAssistCaption(Graphics g, string text, int x, int y)
	{
	}

	private void DrawUnderCaption(Graphics g, string text)
	{
	}

	private void DrawEggMaterial(Graphics g, int x, int y, int frame, EggData eggData, int eggOffsetX = 0, int eggOffsetY = 0, bool grass = true, int scale = 100)
	{
	}

	private void DrawStaminaBox(Graphics g, int stamina, int x, int y, int w, int h, int borderColor = -6788038, int bgColor = -10665695)
	{
	}

	private void DrawStaminaBox(Graphics g, string stamina, int x, int y, int w, int h, int borderColor = -6788038, int bgColor = -10665695)
	{
	}

	private void DrawStamina(Graphics g, int stamina, int x, int y, int anchor = 17)
	{
	}

	private void DrawStamina(Graphics g, string stamina, int x, int y, int anchor = 17)
	{
	}

	public void DrawTresureItem(Graphics g, int dataType, int dataId, int x, int y, int scale = 100)
	{
	}

	public string GetTresureName(int dataType, int dataId)
	{
		return null;
	}

	private void DrawMonsterStarRank(Graphics g, int x, int y, int rank, int scale = 100)
	{
	}

	private void DrawFlowString(Graphics g, string text, int x, int y, int frame, int color, int border = -16777216)
	{
	}

	private void InitPaperStorm(ext.util.Rect area = null)
	{
	}

	private void _SetPaper(game.GameObject paper)
	{
	}

	private void UpdatePaperStorm(bool loop = true)
	{
	}

	private void DrawPaperStorm(Graphics g, bool origin = true)
	{
	}

	private void InitFeatherStorm(ext.util.Rect area = null, int volue = 64)
	{
	}

	private void _SetFeather(game.GameObject paper)
	{
	}

	private void UpdateFeatherStorm(bool loop = true)
	{
	}

	private void DrawFeatherStorm(Graphics g, bool origin = true)
	{
	}

	public void DrawLevelUp(Graphics g, int frame, int x, int y, bool fireWorks = true)
	{
	}

	public void DrawFireWorks(Graphics g, int frame, int x, int y)
	{
	}

	public void DrawEffectSeb(Graphics g, int frame, int x, int y, int seb, int img)
	{
	}

	private void DrawRequestButton(Graphics g, string text, int x, int y, int keyId)
	{
	}

	private void DrawTownIcon(Graphics g, int townId, int x, int y, int anchor = 17)
	{
	}

	public static SubForm MakeTimeShorteningDialog(string text, int cost, Func<long> getRemainingTimeSeconds, Action execute, bool isReconfirmation = false)
	{
		return null;
	}

	private static void DrawFindingJob(Graphics g, JobData job, int x, int y, int frame)
	{
	}

	private static int DrawItemStockAndNum(Graphics g, Entity town, ItemData item, int num, int x, int y, int anchor)
	{
		return 0;
	}

	public static bool PushSubFormWithCheckVersionUp(Func<SubForm> createSubForm)
	{
		return false;
	}

	private static void DrawCoinDepositBox(Graphics g, int x, int y, ItemData item)
	{
	}

	private static void DrawFriendshipGauge(Graphics g, int x, int y, int rate)
	{
	}

	public static void DrawMarriedMark(Graphics g, int x, int y, Family family, int anchor = 17)
	{
	}

	private void DrawChildMark(Graphics g, int x, int y, int anchor = 17)
	{
	}

	public static SubForm CreateAllyMonsterGrow(Entity monster)
	{
		return null;
	}

	public void InitAllyMonsterGrow()
	{
	}

	public bool UpdateAllyMonsterGrow()
	{
		return false;
	}

	private void AllyMonsterGrowRefreshEggList()
	{
	}

	public void DrawAllyMonsterGrow(Graphics g)
	{
	}

	private void DrawAllyMonsterGrowEggListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateAllyMonsterProfile(Entity monster)
	{
		return null;
	}

	public void InitAllyMonsterProfile()
	{
	}

	public bool UpdateAllyMonsterProfile()
	{
		return false;
	}

	public void DrawAllyMonsterProfile(Graphics g)
	{
	}

	private static void DrawAllyMonsterExplain(Graphics g, string text, int x, int y, int w, int h)
	{
	}

	private static void DrawAllyMonsterButton(Graphics g, string text, int x, int y, int key)
	{
	}

	private void DrawMonsterBox(Graphics g, int x, int y, Entity monster)
	{
	}

	private void DrawMonsterLvAndExpGauge(Graphics g, int x, int y, Entity monster, int anchor)
	{
	}

	private void DrawAllyMonsterSkillListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateAreaOpen()
	{
		return null;
	}

	private void InitAreaOpen()
	{
	}

	private bool UpdateAreaOpen()
	{
		return false;
	}

	private void DrawAreaOpen(Graphics g)
	{
	}

	public static SubForm CreateArenaHistory(int page = 0)
	{
		return null;
	}

	private void InitArenaHistory()
	{
	}

	private void RefreshArenaHistoryList()
	{
	}

	private bool UpdateArenaHistory()
	{
		return false;
	}

	private void DrawArenaHistory(Graphics g)
	{
	}

	private void DrawArenaHistoryListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateArenaResultPoint(int win)
	{
		return null;
	}

	public static SubForm CreateArenaResultPointSrever(int winCount, int loseCount)
	{
		return null;
	}

	private void InitArenaResultPoint()
	{
	}

	private bool UpdateArenaResultPoint()
	{
		return false;
	}

	private void DrawArenaResultPoint(Graphics g)
	{
	}

	private void DialogArenaHistoryButtonsRender(Graphics g)
	{
	}

	public static SubForm CreateArenaResultRequest()
	{
		return null;
	}

	private void InitArenaResultRequest()
	{
	}

	private bool UpdateArenaResultRequest()
	{
		return false;
	}

	private void DrawArenaResultRequest(Graphics g)
	{
	}

	public static SubForm CreateArenaResultReward(int win)
	{
		return null;
	}

	private void InitArenaResultReward()
	{
	}

	private bool UpdateArenaResultReward()
	{
		return false;
	}

	private void DrawArenaResultReward(Graphics g)
	{
	}

	public static SubForm CreateArenaSelect()
	{
		return null;
	}

	public static SubForm CreateRandomArena()
	{
		return null;
	}

	public static SubForm CreateTargetArena(int friendId)
	{
		return null;
	}

	private void InitArenaSelect()
	{
	}

	private void ReflashArenaSelect(PvPBattleSystem.PvPCache type, bool first = false)
	{
	}

	private void SetArenaTeamAndTresure()
	{
	}

	private long ArenaSelectGetTownId()
	{
		return 0L;
	}

	private bool UpdateArenaSelect()
	{
		return false;
	}

	private void DrawArenaSelect(Graphics g)
	{
	}

	public static SubForm CreateBattleScoreHistory()
	{
		return null;
	}

	private void InitBattleScoreHistory()
	{
	}

	private bool UpdateBattleScoreHistory()
	{
		return false;
	}

	private void DrawBattleScoreHistory(Graphics g)
	{
	}

	private void DrawBattleScoreHistoryBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateBattleScoreRankingResult()
	{
		return null;
	}

	private void InitBattleScoreRankingReslut()
	{
	}

	private bool UpdateBattleScoreRankingReslut()
	{
		return false;
	}

	private int GetTreasureRank(int currentRank, int allNum)
	{
		return 0;
	}

	private void DrawBattleScoreRankingReslut(Graphics g)
	{
	}

	public static SubForm CreateBattleScoreRankingSend()
	{
		return null;
	}

	private void InitBattleScoreRankingSend()
	{
	}

	private bool UpdateBattleScoreRankingSend()
	{
		return false;
	}

	private void DrawBattleScoreRankingSend(Graphics g)
	{
	}

	public static SubForm CreateBelongTownSelect(Entity facility)
	{
		return null;
	}

	private void InitBelongTownSelect()
	{
	}

	private bool UpdateBelongTownSelect()
	{
		return false;
	}

	private void DrawBelongTownSelect(Graphics g)
	{
	}

	public static SubForm CreateBossBattleStart(Entity monster)
	{
		return null;
	}

	public static SubForm CreateBossBattleStart(int monsterId)
	{
		return null;
	}

	private void InitBossBattleStart()
	{
	}

	private bool UpdateBossBattleStart()
	{
		return false;
	}

	private void DrawBossBattleStart(Graphics g)
	{
	}

	private int PopOut(int frame)
	{
		return 0;
	}

	private int SwingUpDown(int frame)
	{
		return 0;
	}

	public static SubForm CreateBuildComplete(int chipId)
	{
		return null;
	}

	private void InitBuildComplete()
	{
	}

	private bool UpdateBuildComplete()
	{
		return false;
	}

	private void DrawBuildComplete(Graphics g)
	{
	}

	public static SubForm CreateBuildingList()
	{
		return null;
	}

	private static SubForm CreateBuildingList(BuildingListModel model)
	{
		return null;
	}

	private void InitBuildingList()
	{
	}

	private bool UpdateBuildingList()
	{
		return false;
	}

	private void DrawBuildingList(Graphics g)
	{
	}

	private void BuildingList_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateBuyerShop()
	{
		return null;
	}

	private void InitBuyerShop()
	{
	}

	private void RefreshBuyerShopDataIdArray()
	{
	}

	private void ResetBuyerShopScrollList()
	{
	}

	private bool UpdateBuyerShop()
	{
		return false;
	}

	private void DrawBuyerShop(Graphics g)
	{
	}

	private void DrawTownsCopperCoinBox(Graphics g, Entity town, int x, int y)
	{
	}

	private void DrawBuyerShopListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private bool IsEnoughStockToExchangeCopperCoin(BaseData data)
	{
		return false;
	}

	private int BuyerShop_GetStock(BaseData data)
	{
		return 0;
	}

	public static SubForm CreateCampaign()
	{
		return null;
	}

	private void InitCampaign()
	{
	}

	private bool UpdateCampaign()
	{
		return false;
	}

	private void DrawCampaign(Graphics g)
	{
	}

	private void DrawCampaignListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void ReflashCampaignData(int campaignId, bool syncBtn)
	{
	}

	private void CampaignRewardCheck(int campaignId)
	{
	}

	public static SubForm CreateCampaignDefeatList(int campaignId, int number)
	{
		return null;
	}

	private void InitCampaignDefeatList()
	{
	}

	private void CreateScrollDefeatList()
	{
	}

	private bool UpdateCampaignDefeatList()
	{
		return false;
	}

	private void DrawCampaignDefeatList(Graphics g)
	{
	}

	private void CampaignDefeatList_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateCampaignReward(int campaignId)
	{
		return null;
	}

	private void InitCampaignReward()
	{
	}

	private bool UpdateCampaignReward()
	{
		return false;
	}

	private void DrawCampaignReward(Graphics g)
	{
	}

	public static SubForm CreateCapture(ItemData itemData)
	{
		return null;
	}

	private void InitCapture()
	{
	}

	private bool UpdateCapture()
	{
		return false;
	}

	private void DrawCapture(Graphics g)
	{
	}

	public static SubForm CreateCartSetting(Entity cartPark)
	{
		return null;
	}

	private void InitCartSetting()
	{
	}

	private bool UpdateCartSetting()
	{
		return false;
	}

	private void DrawCartSetting(Graphics g)
	{
	}

	public static SubForm CreateCartSettingRes()
	{
		return null;
	}

	private void InitCartSettingRes()
	{
	}

	private bool UpdateCartSettingRes()
	{
		return false;
	}

	private void DrawCartSettingRes(Graphics g)
	{
	}

	private void CartSettingRes_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateCartSettingTarget(Entity fromTown)
	{
		return null;
	}

	private void InitCartSettingTarget()
	{
	}

	private bool UpdateCartSettingTarget()
	{
		return false;
	}

	private void DrawCartSettingTarget(Graphics g)
	{
	}

	private void CartSettingTarget_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateChildGrown(Child child)
	{
		return null;
	}

	private void InitChildGrown()
	{
	}

	private bool UpdateChildGrown()
	{
		return false;
	}

	private void DrawChildGrown(Graphics g)
	{
	}

	public static SubForm CreateChildJobSelect(Child child)
	{
		return null;
	}

	private void InitChildJobSelect()
	{
	}

	private bool UpdateChildJobSelect()
	{
		return false;
	}

	private void DrawChildJobSelect(Graphics g)
	{
	}

	private void DrawJobSelectButton(Graphics g, string text, JobGroupData jobGroup, int rank, int x, int y, int index, bool selectable)
	{
	}

	public static SubForm CreateCoinHistory(int page)
	{
		return null;
	}

	private void InitCoinHistory()
	{
	}

	private bool UpdateCoinHistory()
	{
		return false;
	}

	private void DrawCoinHistory(Graphics g)
	{
	}

	private void DrawCoinHistoryBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateCoinSale(int mode)
	{
		return null;
	}

	private void InitCoinSale()
	{
	}

	private bool UpdateCoinSale()
	{
		return false;
	}

	private void DrawCoinSale(Graphics g)
	{
	}

	private string GetCoinSaleProductId()
	{
		return null;
	}

	public static string GetCoinSaleProductId(int mode)
	{
		return null;
	}

	public static SubForm CreateCoinShop()
	{
		return null;
	}

	private void InitCoinShop()
	{
	}

	private bool UpdateCoinShop()
	{
		return false;
	}

	private int CalcCoinShopItemPrice(ItemData itemData)
	{
		return 0;
	}

	private void DrawCoinShop(Graphics g)
	{
	}

	private void DrawCoinShopListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	public bool CanSaleItem(ItemData data)
	{
		return false;
	}

	public static SubForm CreateCoinTradeShop()
	{
		return null;
	}

	public void InitCoinTradeShop()
	{
	}

	public bool UpdateCoinTradeShop()
	{
		return false;
	}

	public void DrawCoinTradeShop(Graphics g)
	{
	}

	private void DrawCoinTradeShopBox(Graphics g, int x, int y, ItemData tradeItem, int keyVal)
	{
	}

	private static int GetPriceToExchangeForGoldCoin(ItemData tradeItem)
	{
		return 0;
	}

	public static SubForm CreateCollectionList(int mode, Entity shelf = null, Entity land = null)
	{
		return null;
	}

	private void InitCollectionList()
	{
	}

	private bool UpdateCollectionList()
	{
		return false;
	}

	private void DrawCollectionList(Graphics g)
	{
	}

	public static void DrawCollectionListTab(Graphics g, int x, int y, int w, int h, bool focus)
	{
	}

	private void DrawCollectionListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private bool OnCollectionListTouchEvent(TouchEvent e)
	{
		return false;
	}

	public static SubForm CreateConquestMemberSelect(Conquest conquest)
	{
		return null;
	}

	private void InitConquestMemberSelect()
	{
	}

	private bool UpdateConquestMemberSelect()
	{
		return false;
	}

	private SubForm CreateBossConquestDeparture(Conquest conquest)
	{
		return null;
	}

	private void DrawConquestMemberSelect(Graphics g)
	{
	}

	private int CalcTotalConquestCost(bool isEndless)
	{
		return 0;
	}

	public static SubForm CreateDateResult(Date date)
	{
		return null;
	}

	private void InitDateResult()
	{
	}

	private bool UpdateDateResult()
	{
		return false;
	}

	private void DrawDateResult(Graphics g)
	{
	}

	public static SubForm CreateDateSpot()
	{
		return null;
	}

	private void InitDateSpot()
	{
	}

	private bool UpdateDateSpot()
	{
		return false;
	}

	private void DrawDateSpot(Graphics g)
	{
	}

	private void DateSpot_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateDayCareCenter(int mode, Entity town = null)
	{
		return null;
	}

	private void InitDayCareCenter()
	{
	}

	private bool UpdateDayCareCenter()
	{
		return false;
	}

	private void DrawDayCareCenter(Graphics g)
	{
	}

	private void DrawDayCareCenterListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateDeparture(int mode, IEnumerable<Entity> residents, IEnumerable<Entity> supporters)
	{
		return null;
	}

	private void InitDeparture()
	{
	}

	private bool UpdateDeparture()
	{
		return false;
	}

	private void DrawDeparture(Graphics g)
	{
	}

	private void DepartureDrawActorEntity(Graphics g, ActorEntity actor)
	{
	}

	private static void DepartureDrawBalloon(Graphics g, string text, ActorEntity actor)
	{
	}

	public static SubForm CreateEggHatching(Entity egg)
	{
		return null;
	}

	private void InitEggHatching()
	{
	}

	private bool UpdateEggHatching()
	{
		return false;
	}

	private void DrawEggHatching(Graphics g)
	{
	}

	private bool IsEggGrowBusy()
	{
		return false;
	}

	private void EggHatching_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	private void DrawEggHatchingParameter(Graphics g, int x, int y)
	{
	}

	private void SetGrowEggParameter(int itemid, int amount)
	{
	}

	private void ProgressGrowEggParameter()
	{
	}

	public static SubForm CreateEggList(Entity setPlace)
	{
		return null;
	}

	private void InitEggList()
	{
	}

	private bool UpdateEggList()
	{
		return false;
	}

	private void DrawEggList(Graphics g)
	{
	}

	private void EggList_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateEndOfLife(Entity entity)
	{
		return null;
	}

	public void InitEndOfLife()
	{
	}

	public bool UpdateEndOfLife()
	{
		return false;
	}

	public void DrawEndOfLife(Graphics g)
	{
	}

	public static SubForm CreateEquipExchange()
	{
		return null;
	}

	private void InitEquipExchange()
	{
	}

	private void RefreshEquipExchangeLists()
	{
	}

	private void ResetEquipExchangeScrollList()
	{
	}

	private int[] CreateExchangeDataArray(int category)
	{
		return null;
	}

	private bool UpdateEquipExchange()
	{
		return false;
	}

	private void DrawEquipExchange(Graphics g)
	{
	}

	private void DrawExchangeListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateEquipGrow(int equipId)
	{
		return null;
	}

	private void InitEquipGrow()
	{
	}

	private bool UpdateEquipGrow()
	{
		return false;
	}

	private void DrawEquipGrow(Graphics g)
	{
	}

	private void DrawEquipGrowSubMenu(Graphics g)
	{
	}

	private void _LockDraw(Graphics g)
	{
	}

	private void _GrowDraw(Graphics g)
	{
	}

	private void DrawEquipGrowEquipsNumBox(Graphics g, int index, int x, int y)
	{
	}

	private void EquipGrow_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	private void DrawEquipGrowEquipBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawEquipGrowThrowingEquip(Graphics g)
	{
	}

	private bool IsEquipGrowBusy()
	{
		return false;
	}

	private bool OnEquipGrowTouchEvent(TouchEvent e)
	{
		return false;
	}

	private void EquipGrowThrowEquip(int touchX, int touchY, int equipId, int num)
	{
	}

	private int CalcEquipExp(EquipData baseEquip, EquipData equip, int amount)
	{
		return 0;
	}

	public static SubForm CreateEquipment(Entity resident, List<Entity> residents)
	{
		return null;
	}

	private void InitEquipment()
	{
	}

	private void SetEquipmentNum()
	{
	}

	private bool UpdateEquipment()
	{
		return false;
	}

	private void DrawEquipment(Graphics g)
	{
	}

	private void DrawEquipmentSubMenu(Graphics g)
	{
	}

	private void ChangeEquipment(Entity resdent, int slot, int dataId)
	{
	}

	private void RandomChoiceEquipment()
	{
	}

	private List<EquipData> GetEnableEquipList(int compType, int currentEquipId, int gender, bool inCurrentEquip = false)
	{
		return null;
	}

	private void EquipmentRefreshResidentList(bool isInit)
	{
	}

	private bool OnEquipmentTouchEvent(TouchEvent e)
	{
		return false;
	}

	public static SubForm CreateEventNewResident(Entity resident, int mode = 0)
	{
		return null;
	}

	public void InitEventNewResident()
	{
	}

	public bool UpdateEventNewResident()
	{
		return false;
	}

	public void DrawEventNewResident(Graphics g)
	{
	}

	public static SubForm CreateExpGet(List<Entity> members, BattleSystem.Prize[] exps, bool allowWounded)
	{
		return null;
	}

	private void InitExpGet()
	{
	}

	private bool UpdateExpGet()
	{
		return false;
	}

	private void DrawExpGet(Graphics g)
	{
	}

	private void ExpGet_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateFacilityInfo(Entity facility)
	{
		return null;
	}

	private void InitFacilityInfo()
	{
	}

	private bool UpdateFacilityInfo()
	{
		return false;
	}

	private void DrawFacilityInfo(Graphics g)
	{
	}

	private static void DrawFacilityInfoHeaderOutdoor(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityInfoHeaderIndoor(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityInfoHeaderTownhall(Graphics g, int x, int y, Entity entity)
	{
	}

	public static void DrawFacilityNameAndLevel(Graphics g, int x, int y, Entity facilityEntity, int anchor = 1)
	{
	}

	private static void DrawFacilityTownName(Graphics g, int x, int y, Entity facility)
	{
	}

	private static void DrawFacilityHouseName(Graphics g, int x, int y, Entity facility)
	{
	}

	private static void DrawFacilityInfoBodyUse(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityInfoBodyUnuse(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityInfoBodyWarehouse(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityInfoBodyStore(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityInfoBodyTownhall(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityInfoBodyExhibition(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityBox(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityParamterList(Graphics g, int x, int y, Entity entity, params int[] paramIds)
	{
	}

	private static void DrawFacilityParameterBox(Graphics g, int x, int y, int w, int h, Entity entity, int paramId)
	{
	}

	private static void DrawFacilityAroundEffectList(Graphics g, int x, int y, Entity entity)
	{
	}

	private static void DrawFacilityAroundEffectBox(Graphics g, int x, int y, int w, int h, Entity entity, int index)
	{
	}

	private static void DrawFacilitySpecBox(Graphics g, string name, string value, int x, int y, int w, int h)
	{
	}

	private static void DrawFacilityLevelupItemBox(Graphics g, int x, int y, int index, int[] items, Entity facility)
	{
	}

	public static SubForm CreateFacilityLevelup(Entity facility, bool unlock)
	{
		return null;
	}

	private void InitFacilityLevelup()
	{
	}

	private bool UpdateFacilityLevelup()
	{
		return false;
	}

	private void DrawFacilityLevelup(Graphics g)
	{
	}

	private void DrawReslutText(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateFacilityLvupConfirm(Entity facility)
	{
		return null;
	}

	private void InitFacilityLvupConfirm()
	{
	}

	private bool UpdateFacilityLvupConfirm()
	{
		return false;
	}

	private void DrawFacilityLvupConfirm(Graphics g)
	{
	}

	public static SubForm CreateFriendBye(int friendid)
	{
		return null;
	}

	private void InitFriendBye()
	{
	}

	private bool UpdateFriendBye()
	{
		return false;
	}

	private void DrawFriendBye(Graphics g)
	{
	}

	public static SubForm CreateFriendCallSelect(List<int> friends, Conquest conquest)
	{
		return null;
	}

	private void InitFriendCallSelect()
	{
	}

	private void CreateScrollList()
	{
	}

	private bool UpdateFriendCallSelect()
	{
		return false;
	}

	private void DrawFriendCallSelect(Graphics g)
	{
	}

	private void CallFriend_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static int CalcFriendCost(GameFriend gameFriend)
	{
		return 0;
	}

	public static void CheckCreateFriendPresent()
	{
	}

	private static SubForm CreateFriendPresent()
	{
		return null;
	}

	private void InitFriendPresent()
	{
	}

	private bool UpdateFriendPresent()
	{
		return false;
	}

	private void DrawFriendPresent(Graphics g)
	{
	}

	public static SubForm CreateFriendThank(int friendId, Entity town)
	{
		return null;
	}

	private void InitFriendThank()
	{
	}

	private bool UpdateFriendThank()
	{
		return false;
	}

	private void SendThankYou()
	{
	}

	private void DrawFriendThank(Graphics g)
	{
	}

	public static SubForm CreateGacha(GachaType gachaType, GachaSystem.LotCount count)
	{
		return null;
	}

	private void InitGacha()
	{
	}

	private bool UpdateGacha()
	{
		return false;
	}

	private void DrawGacha(Graphics g)
	{
	}

	public void DrawGachaCapsules(Graphics g, int x, int y, GachaPrize prize, bool isOpen)
	{
	}

	public static SubForm CreateGachaCountSelect(GachaType gachaType)
	{
		return null;
	}

	private void InitGachaCountSelect()
	{
	}

	private bool UpdateGachaCountSelect()
	{
		return false;
	}

	private void DrawGachaCountSelect(Graphics g)
	{
	}

	private void DrawGachaExecButton(Graphics g, int x, int y, string text, GachaType gachaType, GachaSystem.LotCount count, int index)
	{
	}

	private string GetGahcaCountSelectTitle(GachaType gachaType)
	{
		return null;
	}

	public static SubForm CreateGachaPrizeList(GachaType gachaType)
	{
		return null;
	}

	private void InitGachaPrizeList()
	{
	}

	private bool UpdateGachaPrizeList()
	{
		return false;
	}

	private void DrawGachaPrizeList(Graphics g)
	{
	}

	private void DrawGachaPrizeScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateGachaResult()
	{
		return null;
	}

	private void InitGachaResult()
	{
	}

	private bool UpdateGachaResult()
	{
		return false;
	}

	private void DrawGachaResult(Graphics g)
	{
	}

	public static SubForm CreateGachaTypeSelect()
	{
		return null;
	}

	private void InitGachaTypeSelect()
	{
	}

	private bool UpdateGachaTypeSelect()
	{
		return false;
	}

	private void DrawGachaTypeSelect(Graphics g)
	{
	}

	private void DrawGachaTypeSelectPrize(Graphics g, GachaPrize prize, int x, int y, int index)
	{
	}

	private void DrawGachaTypeSelectListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawGachaPriceBox(Graphics g, int x, int y, GachaType gachaType, int currency)
	{
	}

	public static SubForm CreateGetEvent(GetEventType type, int dataId, int num, int eventMsgId)
	{
		return null;
	}

	private void InitGetEvent()
	{
	}

	private bool UpdateGetEvent()
	{
		return false;
	}

	private void DrawGetEvent(Graphics g)
	{
	}

	public static SubForm CreateGuerrillaDungeon(Entity entity, Conquest conquest)
	{
		return null;
	}

	private void InitGuerrillaDungeon()
	{
	}

	private bool UpdateGuerrillaDungeon()
	{
		return false;
	}

	private void DrawGuerrillaDungeon(Graphics g)
	{
	}

	private int GetStaminaCost(SpecialBossData spBoss)
	{
		return 0;
	}

	private bool CanShareGuerrilla()
	{
		return false;
	}

	public static SubForm CreateHighscore(int[] values)
	{
		return null;
	}

	private void InitHighscore()
	{
	}

	private bool UpdateHighscore()
	{
		return false;
	}

	private void DrawHighscore(Graphics g)
	{
	}

	public static SubForm CreateHighscoreRegister()
	{
		return null;
	}

	private void InitHighscoreRegister()
	{
	}

	private bool UpdateHighscoreRegister()
	{
		return false;
	}

	private void DrawHighscoreRegister(Graphics g)
	{
	}

	public static SubForm CreateHousePolicy(Entity residentEntity, Entity landEntity)
	{
		return null;
	}

	private void InitHousePolicy()
	{
	}

	private bool UpdateHousePolicy()
	{
		return false;
	}

	private void DrawHousePolicy(Graphics g)
	{
	}

	private void HousePolicy_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateHumanBorn(Family family, Child child)
	{
		return null;
	}

	private void InitHumanBorn()
	{
	}

	private bool UpdateHumanBorn()
	{
		return false;
	}

	private void DrawHumanBorn(Graphics g)
	{
	}

	public static SubForm CreateInheritProdction(Entity master, Entity pupil)
	{
		return null;
	}

	private void InitInheritProdction()
	{
	}

	private bool UpdateInheritProdction()
	{
		return false;
	}

	private bool _UpdateInheritProdction()
	{
		return false;
	}

	private void DrawInheritProdction(Graphics g)
	{
	}

	public static SubForm CreateInheritSelect()
	{
		return null;
	}

	private void InitInheritSelect()
	{
	}

	private bool UpdateInheritSelect()
	{
		return false;
	}

	private void DrawInheritSelect(Graphics g)
	{
	}

	private void DrawInheritSelectListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateItemAddToTownSelect(ItemData itemData, int num)
	{
		return null;
	}

	private void InitItemAddToTownSelect()
	{
	}

	private bool UpdateItemAddToTownSelect()
	{
		return false;
	}

	private void DrawItemAddToTownSelect(Graphics g)
	{
	}

	private void ItemAddToTownSelect_RefreshTownInfo()
	{
	}

	public static SubForm CreateItemBox(int tab = 0, int mode = 0, Entity entity = null, int currentEquipSlot = -1, Dictionary<int, int> intTable = null, bool townSwitch = true)
	{
		return null;
	}

	private void InitItemBox()
	{
	}

	private bool UpdateItemBox()
	{
		return false;
	}

	private void DrawItemBox(Graphics g)
	{
	}

	private void DrawItemBoxTabs(Graphics g, int dx, int dy)
	{
	}

	private void DrawItemBoxListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawEquipNotes(Graphics g, string text, int x, int y, int color)
	{
	}

	private void DrawParameterDiffPopup(Graphics g, EquipData src, EquipData dst)
	{
	}

	private void DrawParameterDiff(Graphics g, int x, int y, int paramId, int diff)
	{
	}

	private bool IsSelectableItem(int tab, int dataId)
	{
		return false;
	}

	public static SubForm CreateJobRecruitChanceList()
	{
		return null;
	}

	private void InitJobRecruitChanceList()
	{
	}

	private bool UpdateJobRecruitChanceList()
	{
		return false;
	}

	private void DrawJobRecruitChanceList(Graphics g)
	{
	}

	private void DrawJobRecruitChanceListScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateJobShopList()
	{
		return null;
	}

	private void InitJobShopList()
	{
	}

	private bool UpdateJobShopList()
	{
		return false;
	}

	private void DrawJobShopList(Graphics g)
	{
	}

	private void RefreshJobShopList()
	{
	}

	private void DrawJobShopListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateKingdomInfo()
	{
		return null;
	}

	private void InitKingdomInfo()
	{
	}

	private bool UpdateKingdomInfo()
	{
		return false;
	}

	private void DrawKingdomInfo(Graphics g)
	{
	}

	private void KingdomInfo_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateKingRankUp(Entity king)
	{
		return null;
	}

	private void InitKingRankUp()
	{
	}

	private bool UpdateKingRankUp()
	{
		return false;
	}

	private void DrawKingRankUp(Graphics g)
	{
	}

	public static SubForm CreateLandSetting(Entity residentEntity, Entity landEntity)
	{
		return null;
	}

	public void InitLandSetting()
	{
	}

	public bool UpdateLandSetting()
	{
		return false;
	}

	public void DrawLandSetting(Graphics g)
	{
	}

	public static SubForm CreateLookoutSetting(Entity tower)
	{
		return null;
	}

	private void InitLookoutSetting()
	{
	}

	private bool UpdateLookoutSetting()
	{
		return false;
	}

	private void DrawLookoutSetting(Graphics g)
	{
	}

	public static SubForm CreateLose(string townName)
	{
		return null;
	}

	private void InitLose()
	{
	}

	private bool UpdateLose()
	{
		return false;
	}

	private void DrawLose(Graphics g)
	{
	}

	public static SubForm CreateMarriage(Couple couple)
	{
		return null;
	}

	private void InitMarriage()
	{
	}

	private bool UpdateMarriage()
	{
		return false;
	}

	private void DrawMarriage(Graphics g)
	{
	}

	public static SubForm CreateMarriageSelect(Entity town, Entity priest)
	{
		return null;
	}

	private void InitMarriageSelect()
	{
	}

	private bool UpdateMarriageSelect()
	{
		return false;
	}

	private void DrawMarriageSelect(Graphics g)
	{
	}

	private void MarriageSelect_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	private void DrawCoupleBox(Graphics g, Couple couple, int x, int y, int color)
	{
	}

	private void DrawCoupleResidentBox(Graphics g, Entity human, int x, int y, bool isOwner, int color)
	{
	}

	public static SubForm CreateMaterialBuy(int itemid, int num)
	{
		return null;
	}

	private void InitMaterialBuy()
	{
	}

	private bool UpdateMaterialBuy()
	{
		return false;
	}

	private void DrawMaterialBuy(Graphics g)
	{
	}

	public static SubForm CreateMaterialShopList()
	{
		return null;
	}

	public void InitMaterialShopList()
	{
	}

	public bool UpdateMaterialShopList()
	{
		return false;
	}

	public void DrawMaterialShopList(Graphics g)
	{
	}

	private void RefreshMaterialShopList()
	{
	}

	private void DrawMaterialShopListBox(Graphics g, int index, int x, int y)
	{
	}

	private ItemData CurrencyItem(int mode)
	{
		return null;
	}

	public static SubForm CreateOpenProduction(int mode, int menu = -1)
	{
		return null;
	}

	private void InitOpenProduction()
	{
	}

	private bool UpdateOpenProduction()
	{
		return false;
	}

	private void DrawOpenProduction(Graphics g)
	{
	}

	private bool _UpdateOpenProductionBase()
	{
		return false;
	}

	private void _DrawOpenProductionBase(Graphics g, int x, int y, int w, int h, int resId, int sebId, int sebFrame, int scale, int layler = -1)
	{
	}

	public static SubForm CreateMinerSetting(Entity mine)
	{
		return null;
	}

	private void InitMinerSetting()
	{
	}

	private bool UpdateMinerSetting()
	{
		return false;
	}

	private void DrawMinerSetting(Graphics g)
	{
	}

	private void DrawMinerSettingScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateMissionSelect()
	{
		return null;
	}

	private void InitMissionSelect()
	{
	}

	private bool UpdateMissionSelect()
	{
		return false;
	}

	private void DrawMissionSelect(Graphics g)
	{
	}

	private void MissionSelect_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateMonsterBorn(Entity egg)
	{
		return null;
	}

	private void InitMonsterBorn()
	{
	}

	private bool UpdateMonsterBorn()
	{
		return false;
	}

	private void DrawMonsterBorn(Graphics g)
	{
	}

	public static SubForm CreateMonsterExpectation(Entity egg)
	{
		return null;
	}

	private void InitMonsterExpectation()
	{
	}

	private bool UpdateMonsterExpectation()
	{
		return false;
	}

	private void DrawMonsterExpectation(Graphics g)
	{
	}

	private void MonsterExpectation_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateMonsterFarmList(int mode, Entity entity1 = null, List<Entity> entities = null)
	{
		return null;
	}

	private void InitMonsterFarmList()
	{
	}

	private void ReflashMonsterFarmList()
	{
	}

	private bool UpdateMonsterFarmList()
	{
		return false;
	}

	private void DrawMonsterFarmList(Graphics g)
	{
	}

	private void MonsterFarmList_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	private bool CanSelectMonster(Entity monster)
	{
		return false;
	}

	public static SubForm CreateMonsterGrow(Entity baseMonster)
	{
		return null;
	}

	private void InitMonsterGrow()
	{
	}

	private bool UpdateMonsterGrow()
	{
		return false;
	}

	private void DrawMonsterGrow(Graphics g)
	{
	}

	private int CalcMonsterGrowExp(Entity e)
	{
		return 0;
	}

	public static SubForm CreateMonsterList()
	{
		return null;
	}

	private void InitMonsterList()
	{
	}

	private bool UpdateMonsterList()
	{
		return false;
	}

	private void DrawMonsterList(Graphics g)
	{
	}

	private void MonsterList_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateMonsterShop()
	{
		return null;
	}

	private void InitMonsterShop()
	{
	}

	private bool UpdateMonsterShop()
	{
		return false;
	}

	private void DrawMonsterShop(Graphics g)
	{
	}

	private void MonsterShop_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	private void RefreshMonsterShopList()
	{
	}

	private ItemData GetMonsterShopCurrencyItem()
	{
		return null;
	}

	private int GetMonsterShopCurrency()
	{
		return 0;
	}

	private int GetMonsterShopPrice()
	{
		return 0;
	}

	public static SubForm CreateNewgame()
	{
		return null;
	}

	private void InitNewgame()
	{
	}

	private bool UpdateNewgame()
	{
		return false;
	}

	private void DrawNewgame(Graphics g)
	{
	}

	public static SubForm CreateNewJobFind(int jobId, int extraRecruitChance)
	{
		return null;
	}

	private void InitNewJobFind()
	{
	}

	private bool UpdateNewJobFind()
	{
		return false;
	}

	private void DrawNewJobFind(Graphics g)
	{
	}

	public static SubForm CreateNewResident(Entity human, Entity town, int mode)
	{
		return null;
	}

	public void InitNewResident()
	{
	}

	public bool UpdateNewResident()
	{
		return false;
	}

	public void DrawNewResident(Graphics g)
	{
	}

	public static SubForm CreateNewResidentFindingWaySelect(Entity town)
	{
		return null;
	}

	public void InitNewResidentFindingWaySelect()
	{
	}

	public bool UpdateNewResidentFindingWaySelect()
	{
		return false;
	}

	public void DrawNewResidentFindingWaySelect(Graphics g)
	{
	}

	public static SubForm CreateNewResidentSelect(Entity town)
	{
		return null;
	}

	private void InitNewResidentSelect()
	{
	}

	private bool UpdateNewResidentSelect()
	{
		return false;
	}

	private void DrawNewResidentSelect(Graphics g)
	{
	}

	private void DrawNewResidentSelectChara(Graphics g, Entity entity, int x, int y, int gender, bool selected)
	{
	}

	private void DrawNewResidentSelectChara(Graphics g, int x, int y, int gender, bool selected, Action<int, int> drawChara)
	{
	}

	private void DrawNewResidentSelectChara(Graphics g, JobData job, int x, int y, int gender, bool selected)
	{
	}

	private void NewResidentSelect_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateNewTownhall(Entity entity)
	{
		return null;
	}

	private void InitNewTownhall()
	{
	}

	private bool UpdateNewTownhall()
	{
		return false;
	}

	public void ShowTownNameInputPanel(Entity town, Action<string> onNameChanged = null)
	{
	}

	private void DrawNewTownhall(Graphics g)
	{
	}

	public static void DrawButton2(Graphics g, string text, int x, int y, int key = -1, int fontColor = 0, bool enabled = true, int anchorX = 2, int seb = 150, int fontSize = 12, bool bold = true, int id = 5, int value = -1, int boldColor = 0, int textOffsetY = 0, int paddingWidth = 10)
	{
	}

	private void DrawButton2WithCoin(Graphics g, int coin, string text, int x, int y, int key = -1, int fontColor = 0, bool enabled = true, int id = 5, int value = -1, int fontSize = 12, int paddingWidth = 10)
	{
	}

	private void DrawButtonEx(Graphics g, int button, string text, int x, int y, int resId, int sebId, int[] margin = null)
	{
	}

	private void DrawResidentBox(Graphics g, Entity entity, int x, int y, bool dispNew = true, bool regist = false)
	{
	}

	private void DrawResidentStatusBox(Graphics g, Entity entity, int x, int y, ParameterDisplayOption option)
	{
	}

	private void DrawResidentParamBox(Graphics g, Entity entity, int x, int y, ParameterDisplayOption option)
	{
	}

	private void DrawPartnerInfo(Graphics g, Entity partner, int friendshipRate, int x, int y)
	{
	}

	private void DrawResidentParam(Graphics g, Entity entity, int paramId, int x, int y, ParameterDisplayOption option)
	{
	}

	private void DrawParameterExpGauge(Graphics g, Parameter param, int x, int y)
	{
	}

	private void DrawResidentExplainBox(Graphics g, Entity entity, int x, int y)
	{
	}

	public static void DrawHumanFace(Graphics g, Entity entity, int x, int y, int dir, int frame, int scale = 100, bool equipped = true)
	{
	}

	public static void DrawHuman(Graphics g, Entity entity, int x, int y, int animType, int sebId, int dir, int frame, int scale = 100)
	{
	}

	public static void DrawHuman(Graphics g, JobData job, int gender, int x, int y, int animType, int sebId, int dir, int frame, int scale = 100, int weaponId = -1, int shieldId = -1)
	{
	}

	private void DrawLife(Graphics g, Entity entity, int x, int y)
	{
	}

	private void DrawMiniStars(Graphics g, int x, int y, int num, int anchor = 17)
	{
	}

	public static SubForm CreatePeaceRate(int raiseRate)
	{
		return null;
	}

	private void InitPeaceRate()
	{
	}

	private bool UpdatePeaceRate()
	{
		return false;
	}

	private void DrawPeaceRate(Graphics g)
	{
	}

	public static SubForm CreatePotentialUp(Entity entity, int jobId, int gender)
	{
		return null;
	}

	private void InitPotentialUp()
	{
	}

	private bool UpdatePotentialUp()
	{
		return false;
	}

	private void DrawPotentialUp(Graphics g)
	{
	}

	public static SubForm CreateRankUp(int bonusCoins, int residentExtraNum)
	{
		return null;
	}

	private void InitRankUp()
	{
	}

	private bool UpdateRankUp()
	{
		return false;
	}

	private void DrawRankUp(Graphics g)
	{
	}

	public static SubForm CreateRelocationSelect(int mode, Entity town = null)
	{
		return null;
	}

	private void InitRelocationSelect()
	{
	}

	private bool UpdateRelocationSelect()
	{
		return false;
	}

	private void DrawRelocationSelect(Graphics g)
	{
	}

	private void DrawRelocationSelectListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateResearcherSelect()
	{
		return null;
	}

	private void InitResearcherSelect()
	{
	}

	private List<Entity> GetResearcherList(bool inRunning)
	{
		return null;
	}

	private bool UpdateResearcherSelect()
	{
		return false;
	}

	private void DrawResearcherSelect(Graphics g)
	{
	}

	private void DrawResearcherSelectListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateResearcherSetting(Entity lab)
	{
		return null;
	}

	private void InitResearcherSetting()
	{
	}

	private bool UpdateResearcherSetting()
	{
		return false;
	}

	private void DrawResearcherSetting(Graphics g)
	{
	}

	public static SubForm CreateResearchFind(Research research)
	{
		return null;
	}

	private void InitResearchFind()
	{
	}

	private bool UpdateResearchFind()
	{
		return false;
	}

	private void DrawResearchFind(Graphics g)
	{
	}

	public static SubForm CreateResearchNotice(Research research)
	{
		return null;
	}

	private void InitResearchNotice()
	{
	}

	private bool UpdateResearchNotice()
	{
		return false;
	}

	private void DrawResearchNotice(Graphics g)
	{
	}

	public static SubForm CreateResearchSelect(int orderMode = 0)
	{
		return null;
	}

	private void InitResearchSelect()
	{
	}

	private void CreateResearchScrollList()
	{
	}

	private void ResetResearchSelectScrollList()
	{
	}

	private Vector CreateResearchVector(int category, bool levelAscendingOrder = true)
	{
		return null;
	}

	private bool UpdateResearchSelect()
	{
		return false;
	}

	private int AddResearchPoint(Research research, int index)
	{
		return 0;
	}

	private void DrawResearchSelect(Graphics g)
	{
	}

	private void DrawResearchSelectListBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawResearchPointGauge(Graphics g, int index, int x, int y, int costIndex)
	{
	}

	private void DrawResearchCost(Graphics g, int index, int x, int y, int costIndex)
	{
	}

	public static SubForm CreateResidentGrow(Entity resident, List<Entity> residents, bool cacheTry = false)
	{
		return null;
	}

	private void InitResidentGrow()
	{
	}

	private void ResetGrowItemScrollList()
	{
	}

	private void ResidentGrowRefreshResidentList(bool isInit)
	{
	}

	private bool UpdateResidentGrow()
	{
		return false;
	}

	private void DrawResidentGrow(Graphics g)
	{
	}

	private void DrawResidentGrowItemsNumBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawParameterLevelList(Graphics g, int x, int y, Entity entity, params int[] paramIds)
	{
	}

	private void DrawParameterLevelBox(Graphics g, int x, int y, Parameter param, bool isSelected)
	{
	}

	private void DrawParameterLevelList(Graphics g, int x, int y, params int[][] data)
	{
	}

	private void DrawParameterLevelBox(Graphics g, int x, int y, int paramId, int level, int maxLevel)
	{
	}

	private void ResidentGrow_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	private void DrawResidentGrowItemBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawResidentGrowThrowingItem(Graphics g)
	{
	}

	private bool IsResidentGrowBusy()
	{
		return false;
	}

	private bool OnResidentGrowTouchEvent(TouchEvent e)
	{
		return false;
	}

	private void DrawFavoriteSettingButton(Graphics g, int x, int y, bool favorite, int keyId)
	{
	}

	private void DrawGrowSubMenuButton(Graphics g, string text, int x, int y, int keyId, Action draw = null)
	{
	}

	private void DrawGrowSubMenu(Graphics g)
	{
	}

	private bool CheckGrowEnable(GrowItems_t grow)
	{
		return false;
	}

	public static int GetMaxPotentialUpCount()
	{
		return 0;
	}

	public static bool IsParamMax(int paramId, Entity e)
	{
		return false;
	}

	private bool IsParamMax(int paramId)
	{
		return false;
	}

	public static void ResidentGrowLevelLimit(Entity resident)
	{
	}

	public static SubForm CreateResidentList(int mode, Entity land = null, Entity facility = null, List<Entity> members = null, Conquest conquest = null, DispatchSystem.Dispatch dispatch = null, bool townSwitch = true, int dataId = 0, int amount = 0)
	{
		return null;
	}

	public void InitResidentList()
	{
	}

	public bool UpdateResidentList()
	{
		return false;
	}

	public void DrawResidentList(Graphics g)
	{
	}

	private string GetResidentListTitle()
	{
		return null;
	}

	private void RefreshResidentList()
	{
	}

	private void DrawResidentListBox(Graphics g, int index, int x, int y)
	{
	}

	private int RandomChoiceResident()
	{
		return 0;
	}

	private int ResidentEvaluation(Entity e)
	{
		return 0;
	}

	private bool CanSelectResident(Entity human, Entity land, Entity facility, bool selectTap = false)
	{
		return false;
	}

	public static SubForm CreateResidentListSortConditionSelect(int currentConditionId, List<int> selectedConditionIds)
	{
		return null;
	}

	private void InitResidentListSortConditionSelect()
	{
	}

	private bool UpdateResidentListSortConditionSelect()
	{
		return false;
	}

	private void DrawResidentListSortConditionSelect(Graphics g)
	{
	}

	private void DrawResidentSortConditionSelectListBox(Graphics g, int index, int x, int y)
	{
	}

	private bool CanSelectResidentListSortCondition(int conditionId)
	{
		return false;
	}

	public static SubForm CreateResidentListSortConfig()
	{
		return null;
	}

	private void InitResidentListSortConfig()
	{
	}

	private bool UpdateResidentListSortConfig()
	{
		return false;
	}

	private void DrawResidentListSortConfig(Graphics g)
	{
	}

	public static SubForm CreateResidentMenu(Entity resident)
	{
		return null;
	}

	private void InitResidentMenu()
	{
	}

	private bool UpdateResidentMenu()
	{
		return false;
	}

	private void DrawResidentMenu(Graphics g)
	{
	}

	public static SubForm CreateResidentProfile(Entity resident = null, int ctrl = 0, int itemid = 0, int amount = 1, Entity town = null, List<Entity> residents = null, Child child = null)
	{
		return null;
	}

	private void InitResidentProfile()
	{
	}

	private void ResidentProfileRefreshSkillScrollList()
	{
	}

	private bool UpdateResidentProfile()
	{
		return false;
	}

	private void DrawResidentProfile(Graphics g)
	{
	}

	private void ResidentProfile_DrawSkillSlotScrollListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateReturnFromSurvey(Entity surveyor)
	{
		return null;
	}

	private void InitReturnFromSurvey()
	{
	}

	private bool UpdateReturnFromSurvey()
	{
		return false;
	}

	private void DrawReturnFromSurvey(Graphics g)
	{
	}

	public static SubForm CreateRevival(Entity daiResident, Entity monk)
	{
		return null;
	}

	private void InitRevival()
	{
	}

	private bool UpdateRevival()
	{
		return false;
	}

	private void DrawRevival(Graphics g)
	{
	}

	private int CalcRevivalCost(Entity ent)
	{
		return 0;
	}

	private static SubForm CreateSelectForm(int mode, Entity entity1, Entity entity2)
	{
		return null;
	}

	public static SubForm CreateSelectMonsterFarm(Entity moster, Entity room)
	{
		return null;
	}

	public static SubForm CreateSelectMonsterRecover(Entity moster)
	{
		return null;
	}

	public static SubForm CreateSelectMonsterShop()
	{
		return null;
	}

	public static SubForm CreateSelectEggRoom(Entity room)
	{
		return null;
	}

	private void InitSelectForm()
	{
	}

	private bool UpdateSelectForm()
	{
		return false;
	}

	private void DrawSelectForm(Graphics g)
	{
	}

	private void _UpdateSelectMonsterRecover()
	{
	}

	private void _DrawSelectMonsterRecover(Graphics g, int x, int y)
	{
	}

	private void _UpdateSelectMonsterFarm()
	{
	}

	private void _DrawSelectMonsterFarm(Graphics g, int x, int y)
	{
	}

	private void _UpdateSelectMonsterShop()
	{
	}

	private void _DrawSelectMonsterShop(Graphics g, int x, int y)
	{
	}

	private void _UpdateSelectEggRoom()
	{
	}

	private void _DrawSelectEggRoom(Graphics g, int x, int y)
	{
	}

	private void PopSelectForm()
	{
	}

	private void DrawSelectFarmBox(Graphics g, int x, int y, int index, string caption, int TextOffsetX = 0, Action<int, int> drawFanc = null)
	{
	}

	public int CalcMonsterRecover(Entity monster)
	{
		return 0;
	}

	public static SubForm CreateShopSelect()
	{
		return null;
	}

	private void InitShopSelect()
	{
	}

	private bool UpdateShopSelect()
	{
		return false;
	}

	private void DrawShopSelect(Graphics g)
	{
	}

	private void DrawShopSelectBox(Graphics g, int x, int y, int index, string caption, Action<int, int> drawChara)
	{
	}

	public static SubForm CreateSkillSelect(Entity e, int slot)
	{
		return null;
	}

	private void InitSkillSelect()
	{
	}

	private bool UpdateSkillSelect()
	{
		return false;
	}

	private void DrawSkillSelect(Graphics g)
	{
	}

	private void SkillSelect_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateSkillSlot(Entity resident, List<Entity> residents)
	{
		return null;
	}

	private void InitSkillSlot()
	{
	}

	private void SetSkillNum()
	{
	}

	private void RefreshSkillSclotScrollList()
	{
	}

	private bool UpdateSkillSlot()
	{
		return false;
	}

	private void DrawSkillSlot(Graphics g)
	{
	}

	private void DrawSkillSlotSubMenu(Graphics g)
	{
	}

	private void DrawSkillSlotScrollListBox(Graphics g, int index, int x, int y)
	{
	}

	private void RandomChoiceSkill()
	{
	}

	private List<SkillData> GetEnableSkillList()
	{
		return null;
	}

	private SkillComponent.ResultOfSetSkill ChangeSkill(Entity e, int index, int skillId)
	{
		return default;
	}

	private void SkillSlotRefreshResidentList(bool isInit)
	{
	}

	private bool OnSkillSlotTouchEvent(TouchEvent e)
	{
		return false;
	}

	public static SubForm CreateSlotHouse()
	{
		return null;
	}

	private void InitSlotHouse()
	{
	}

	private void ResetSlot()
	{
	}

	private bool UpdateSlotHouse()
	{
		return false;
	}

	private void DrawSlotHouse(Graphics g)
	{
	}

	public static SubForm CreateStartKingdom()
	{
		return null;
	}

	private void InitStartKingdom()
	{
	}

	private bool UpdateStartKingdom()
	{
		return false;
	}

	private void DrawStartKingdom(Graphics g)
	{
	}

	public static SubForm CreateSurveyResult(SurveyResult result)
	{
		return null;
	}

	private void InitSurveyResult()
	{
	}

	private bool UpdateSurveyResult()
	{
		return false;
	}

	private void DrawSurveyResult(Graphics g)
	{
	}

	private void SurveyResult_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateSurveySelect(Entity surveyor, int xi, int yi)
	{
		return null;
	}

	private void InitSurveySelect()
	{
	}

	private bool UpdateSurveySelect()
	{
		return false;
	}

	private void DrawSurveySelect(Graphics g)
	{
	}

	private void SurveySelect_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static void DrawSurveyScrollListElement(Graphics g, SurveyData survey, int x, int y)
	{
	}

	public static SubForm CreateTapjoy(int contentType)
	{
		return null;
	}

	private void InitTapJoy()
	{
	}

	private bool UpdateTapJoy()
	{
		return false;
	}

	public void DrawTapJoy(Graphics g)
	{
	}

	public static SubForm CreateTownShop()
	{
		return null;
	}

	private void InitTownShop()
	{
	}

	private bool UpdateTownShop()
	{
		return false;
	}

	private void DrawTownShop(Graphics g)
	{
	}

	private void DrawTownShopListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTownShopTabs(Graphics g, int dx, int dy)
	{
	}

	private BaseData GetTownShopSelectedData(int tab, int index)
	{
		return null;
	}

	public static SubForm CreateTreasureBoxOpen(string title, Queue<TreasureData.TreasureResult> data)
	{
		return null;
	}

	private void InitTreasureBoxOpen()
	{
	}

	private bool UpdateTreasureBoxOpen()
	{
		return false;
	}

	private void NextTreasure()
	{
	}

	private void DrawTreasureBoxOpen(Graphics g)
	{
	}

	private void DrawTreasureBoxOpenValuable(Graphics g, int valuableId)
	{
	}

	public static SubForm CreateTrialShopSelect()
	{
		return null;
	}

	private void InitTrialShopSelect()
	{
	}

	private bool UpdateTrialShopSelect()
	{
		return false;
	}

	private void DrawTrialShopSelect(Graphics g)
	{
	}

	private void DrawTrialShopSelectBox(Graphics g, int x, int y, int index, string caption, Action<int, int> drawChara)
	{
	}

	public static SubForm CreateTrialShopList(int count, int cost)
	{
		return null;
	}

	public void InitTrialShopList()
	{
	}

	private void RefreshTrialShopList()
	{
	}

	public bool UpdateTrialShopList()
	{
		return false;
	}

	public void DrawTrialShopList(Graphics g)
	{
	}

	private void DrawTrialShopListBox(Graphics g, int index, int x, int y)
	{
	}

	public GameFriend GetTmpFriendData(int friendid)
	{
		return null;
	}

	public static SubForm CreateTrophy()
	{
		return null;
	}

	private void InitTrophy()
	{
	}

	private bool UpdateTrophy()
	{
		return false;
	}

	private void DrawTrophy(Graphics g)
	{
	}

	private void DrawTrophyListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateTrophyBonus(params TrophyData[] trophies)
	{
		return null;
	}

	private void InitTrophyBonus()
	{
	}

	private bool UpdateTrophyBonus()
	{
		return false;
	}

	private void DrawTrophyBonus(Graphics g)
	{
	}

	private void DrawTrophyPrizeBox(Graphics g, int x, int y, int w, int h, TrophyPrize prize)
	{
	}

	private void TrophyBonus_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateValuableConfirm(int id)
	{
		return null;
	}

	private void InitValuableConfirm()
	{
	}

	private bool UpdateValuableConfirm()
	{
		return false;
	}

	private void DrawValuableConfirm(Graphics g)
	{
	}

	private void ValuableConfirm_DrawScrollListElement(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateValuableListMenu()
	{
		return null;
	}

	public static SubForm CreateValuableListShop()
	{
		return null;
	}

	public void InitValuableList()
	{
	}

	public bool UpdateValuableList()
	{
		return false;
	}

	public void DrawValuableList(Graphics g)
	{
	}

	private void RefreshValuableList()
	{
	}

	private void DrawValuableListBox(Graphics g, int index, int x, int y)
	{
	}

	public static SubForm CreateWorldDomination()
	{
		return null;
	}

	private void InitWorldDomination()
	{
	}

	private bool UpdateWorldDomination()
	{
		return false;
	}

	private void DrawWorldDomination(Graphics g)
	{
	}
}
