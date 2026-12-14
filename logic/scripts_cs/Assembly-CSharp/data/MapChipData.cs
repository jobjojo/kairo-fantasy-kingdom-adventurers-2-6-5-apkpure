using System;
using java.io;

namespace data;

public class MapChipData : BaseData, IName, IStock, IPrice, IGroup, IRank, ICraft
{
	private static int uniqueId_;

	public const int TYPE_SIDE = 1;

	public const int TYPE_PLANT = 2;

	public const int TYPE_ORE = 3;

	public const int TYPE_LAND = 4;

	public const int TYPE_ENTRANCE = 5;

	public const int TYPE_FLOOR = 6;

	public const int TYPE_FURNITURE = 7;

	public const int TYPE_MATERIAL = 8;

	public const int TYPE_BRIDGE = 9;

	public const int TYPE_TERRAIN = 10;

	public const int TYPE_COMMAND = 11;

	public const int TYPE_TERRAIN_BOUNDARY = 12;

	public const int TYPE_TOWNHALL_BOUNDARY = 13;

	public const int TYPE_LAND_BOUNDARY = 16;

	public const int TYPE_BUILDING = 17;

	public const int TYPE_FARMING = 18;

	[Obsolete("倉庫の判定には、CATEGORY_WAREHOUSE を使用して下さい。")]
	public const int TYPE_WAREHOUSE = 19;

	public const int TYPE_ROAD = 20;

	public const int TYPE_DOOR = 21;

	public const int TYPE_BARRIER = 22;

	public const int TYPE_RESERVOIR = 23;

	public const int TYPE_DANGEON = 24;

	public const int TYPE_FLAG = 25;

	public const int TYPE_PASTURE = 27;

	public const int TYPE_BARRIER_ENTRANCE = 28;

	public const int TYPE_CONSTRUCTION = 30;

	public const int TYPE_HIDE = 31;

	public const int TYPE_BURNMARK = 32;

	public const int TYPE_HOUSE = 100;

	public const int TYPE_ROAD_WAY = 101;

	public const int CATEGORY_GROUND = 0;

	public const int CATEGORY_LAND = 1;

	public const int CATEGORY_ENTRANCE = 2;

	public const int CATEGORY_HOME_FLOOR = 3;

	public const int CATEGORY_FURNITURE = 4;

	public const int CATEGORY_CARPET = 5;

	public const int CATEGORY_BRIDGE = 6;

	public const int CATEGORY_WATER = 7;

	public const int CATEGORY_GRASS = 8;

	public const int CATEGORY_SAND = 9;

	public const int CATEGORY_ROCK = 10;

	public const int CATEGORY_SNOW = 11;

	public const int CATEGORY_SWAMP = 12;

	public const int CATEGORY_VOLCANO = 13;

	public const int CATEGORY_DUNGEON_FLOOR = 14;

	public const int CATEGORY_LAND_BOUNDARY = 15;

	public const int CATEGORY_TOWER = 16;

	public const int CATEGORY_WAREHOUSE = 17;

	public const int CATEGORY_FARM = 18;

	public const int CATEGORY_ROAD = 19;

	public const int CATEGORY_DOOR = 20;

	public const int CATEGORY_BARRIER = 21;

	public const int CATEGORY_RESERVOIR = 22;

	public const int CATEGORY_CONSTRUCTION = 23;

	public const int CATEGORY_HIDE = 24;

	public const int CATEGORY_PASTURE = 25;

	public const int CATEGORY_MATERIAL = 26;

	public const int CATEGORY_DESTRUCT = 27;

	public const int CATEGORY_REPLACE = 28;

	public const int CATEGORY_BED = 29;

	public const int CATEGORY_RARE_THING = 30;

	public const int CATEGORY_STORE_SHELF = 31;

	public const int CATEGORY_MONSTER_AWAY = 32;

	public const int CATEGORY_GATE = 33;

	public const int CATEGORY_DUNGEON = 34;

	public const int CATEGORY_TOWN_HALL = 35;

	public const int CATEGORY_ENEMY_BASE = 36;

	public const int CATEGORY_BRIDGE_SIDE = 37;

	public const int CATEGORY_FACILITY = 38;

	public const int CATEGORY_IN_DANGEON = 39;

	public const int CATEGORY_FLAG = 40;

	public const int CATEGORY_BARRIER_ENTRANCE = 41;

	public const int CATEGORY_TOWN_HALL_TOWER = 42;

	public const int CATEGORY_ENEMY_BASE_TOWER = 43;

	public const int CATEGORY_BURNMARK = 44;

	public const int CATEGORY_STABLE = 45;

	public const int CATEGORY_CART_PARK = 46;

	public const int CATEGORY_TRAINING = 47;

	public const int CATEGORY_PORT = 48;

	public const int CATEGORY_WASTELAND = 49;

	public const int CATEGORY_SIDE = 50;

	public const int CATEGORY_GATEWAY = 51;

	public const int CATEGORY_TOWNHALL_BOUNDARY = 52;

	public const int CATEGORY_TORCH = 53;

	public const int CATEGORY_SIGNBOARD = 54;

	public const int CATEGORY_REGISTER = 55;

	public const int CATEGORY_STUDIO = 56;

	public const int CATEGORY_MATERIAL_PLACE = 57;

	public const int CATEGORY_ENEMY_BARRIER = 58;

	public const int CATEGORY_NIGHT_RENDEZVOUS = 59;

	public const int CATEGORY_STAMINA_PUMP = 60;

	public const int CATEGORY_FEED = 61;

	public const int CATEGORY_MINE = 62;

	public const int CATEGORY_TREASURE_LAB = 63;

	public const int CATEGORY_CONSTRUCTION_RESERVED = 64;

	public const int CATEGORY_PLAZA = 65;

	public const int CATEGORY_LAB = 66;

	public const int CATEGORY_VALUABLESHOP = 67;

	public const int CATEGORY_FRIEND_CENTER = 68;

	public const int CATEGORY_FRIEND_CALL = 69;

	public const int CATEGORY_RANKING = 70;

	public const int CATEGORY_TROPHY = 71;

	public const int CATEGORY_MISSION = 72;

	public const int CATEGORY_BLACKSMITH = 73;

	public const int CATEGORY_CAMPAIGN = 74;

	public const int CATEGORY_JOB = 75;

	public const int CATEGORY_MATRIAL_SHOP = 76;

	public const int CATEGORY_TRIAL_SHOP = 77;

	public const int CATEGORY_LOG_BRIDGE = 78;

	public const int CATEGORY_COIN_BOX = 79;

	public const int CATEGORY_COLOSSEUM = 80;

	public const int CATEGORY_INHERIT = 81;

	public const int CATEGORY_MONSTER_FARM = 82;

	public const int CATEGORY_MONSTER_ROOM = 83;

	public const int CATEGORY_MONSTER_HUT = 84;

	public const int CATEGORY_COIN_TRADE = 85;

	public const int CATEGORY_MONSTER_MIX = 86;

	public const int CATEGORY_MONSTER_SHOP = 87;

	public const int CATEGORY_COOKING = 88;

	public const int CATEGORY_DUNGEON_WAIRO = 89;

	public const int CATEGORY_DUNGEON_KAIRO = 90;

	public const int CATEGORY_DUNGEON_ENDLESS = 91;

	public const int CATEGORY_SLOT_HOUSE = 92;

	public const int CATEGORY_WASTELAND_GUIDE = 93;

	public const int CATEGORY_EXPEDITION_HUT = 94;

	public const int CATEGORY_RELOCATION_SHOP = 95;

	public const int CATEGORY_EQUIP_EXCHANGE = 96;

	public const int CATEGORY_BUYER_SHOP = 97;

	public const int CATEGORY_RECLAIM = 98;

	public const int CATEGORY_ENEMY_GENERATOR = 99;

	public const int CATEGORY_AIR_DEPOT = 100;

	public const int CATEGORY_COLLECTOR_HALL = 101;

	public const int CATEGORY_INSECT_SPOT = 102;

	public const int CATEGORY_FISHING_SPOT = 103;

	public const int CATEGORY_EXHIBITION_SHELF = 104;

	public const int CATEGORY_DAY_CARE_CENTER = 105;

	public const int CATEGORY_BABY_BED = 106;

	public const int CATEGORY_DATE_SPOT = 107;

	public const int CATEGORY_END = 108;

	public const int RELATED_DATA_NONE = 0;

	public const int RELATED_DATA_FACILITY = 1;

	public const int RELATED_DATA_TERRAIN = 2;

	public const int TAB_1 = 0;

	public const int TAB_2 = 1;

	public const int TAB_3 = 2;

	public const int TAB_4 = 3;

	public const int TAB_END = 4;

	public static readonly string[] TAB_NAMES;

	public const int LAYER_BOTTOM = 0;

	public const int LAYER_MIDDLE = 1;

	public const int LAYER_TOP = 2;

	public const int ROTATION_NONE = 0;

	public const int ROTATION_2_WAY = 1;

	public const int ROTATION_4_WAY = 2;

	public const int FLAG_PLACABLE = 1;

	public const int FLAG_LAND_ONLY = 2;

	public const int FLAG_WATER_ONLY = 4;

	public const int FLAG_FLOOR_ONLY = 8;

	public const int FLAG_OVERRIDABLE = 16;

	public const int FLAG_STRAIGHT_SELECT = 32;

	public const int FLAG_RANGE_SELECT = 64;

	public const int FLAG_SOIL_ONLY = 128;

	public const int FLAG_SYNC_ANIMATION = 256;

	public const int FLAG_AMBIENT_NO_EFFECT = 512;

	public const int FLAG_NO_CONSTRUCTION = 1024;

	public const int FLAG_AREA_MERGE = 2048;

	public const int FLAG_INIT_FLOOR = 4096;

	public const int FLAG_NO_TRAFFIC = 8192;

	public const int FLAG_WALL_PLACE = 16384;

	public const int FLAG_INIT_BARRIER = 32768;

	public const int FLAG_OUT_TERRITORY_OK = 65536;

	public const int FLAG_ATTACK_TARGET = 131072;

	public const int FLAG_INVISIBLE_WHEN_BUILD = 262144;

	public const int FLAG_WANDER_TARGET = 524288;

	public const int FLAG_TERRAIN_ONLY = 1048576;

	public const int FLAG_PARAMETER = 2097152;

	public const int FLAG_SELECTABLE = 4194304;

	public const int FLAG_INIT_FIND = 8388608;

	public const int FLAG_MINING = 16777216;

	public const int FLAG_NO_DESTRUCT = 33554432;

	public const int FLAG_WALKING_HEIGHT_IGNORE = 67108864;

	public const int FLAG_AVAILABLE = 134217728;

	public const int FLAG_TOWN_HALL_WAREHOUSE = 268435456;

	public const int FLAG_REPLACE_ONLY = 536870912;

	private int craftCount_;

	public int type { get; private set; }

	public int category { get; private set; }

	public int tab { get; private set; }

	public int sortId { get; private set; }

	public int group { get; private set; }

	public int rank { get; private set; }

	public int gachaEarnNum { get; private set; }

	public string name { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int seb { get; private set; }

	public int frame { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int relatedDataType { get; private set; }

	public int relatedDataId { get; private set; }

	public int height { get; private set; }

	public int movementCost { get; private set; }

	public int targetCost { get; private set; }

	public int layer { get; private set; }

	public int rotation { get; private set; }

	public int sizeWidth { get; private set; }

	public int sizeHeight { get; private set; }

	public int unitWidth { get; private set; }

	public int unitHeight { get; private set; }

	public int moveSpeedRate { get; private set; }

	public int stock => 0;

	public int maxStock => 0;

	public FacilityData facilityData => null;

	public TerrainData terrainData => null;

	public WallData wallData => null;

	public int harvestHpMax => 0;

	public bool needsConstruction => false;

	public bool IsValuableShop => false;

	public bool IsFriendCenter => false;

	public bool IsRankBoard => false;

	public bool IsTrophy => false;

	public bool IsMissoin => false;

	public bool IsBlacksmith => false;

	public bool IsCampaign => false;

	public bool IsJobShop => false;

	public bool IsMaterialShop => false;

	public bool IsTrialShop => false;

	public bool IsColosseum => false;

	public bool IsInherrit => false;

	public bool IsMonterFarm => false;

	public bool IsCoinTrade => false;

	public bool IsMonterMix => false;

	public bool IsMonterShop => false;

	public bool IsKairoDungeon => false;

	public bool IsDungeonEndless => false;

	public bool IsWairoDungeon => false;

	public bool IsSlotHouse => false;

	public bool IsRelocationShop => false;

	public bool IsEquipExchange => false;

	public bool IsBuyerShop => false;

	public bool IsCollectorHall => false;

	public bool IsDayCareCenter => false;

	public bool IsDateSpot => false;

	public int CraftTimeSec => 0;

	public int CraftTermStudioLevel => 0;

	public int CraftTermIntelligence => 0;

	public bool IsCraftable => false;

	public bool IsCrafted => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void AddStock(int value)
	{
	}

	public void SubStock(int value)
	{
	}

	public new bool Check(int bit)
	{
		return false;
	}

	public int IsFull()
	{
		return 0;
	}

	public int GetMaxDir()
	{
		return 0;
	}

	public int GetPrice(SellTarget target)
	{
		return 0;
	}

	public static int FirstIdTypeOf(int type)
	{
		return 0;
	}

	public static MapChipData FirstDataTypeOf(int type)
	{
		return null;
	}

	public static MapChipData FirstDataCategoryOf(int category)
	{
		return null;
	}

	public static int FirstIdOf(int type, int category)
	{
		return 0;
	}

	public static MapChipData FirstDataFlagOf(int flag)
	{
		return null;
	}

	public string GetExplain()
	{
		return null;
	}

	public void AddCraftCount(int value)
	{
	}

	public int GetMaxHp(int limitLevel)
	{
		return 0;
	}

	public static bool IsShelfForStore(int category)
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
