using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace data;

public class SkillData : BaseData, IName, IStock, IPrice, ICraft, ICopperCoinExchange
{
	private static int uniqueId_;

	public const int CATEGORY_ATTACK = 0;

	public const int CATEGORY_CURE = 1;

	public const int CATEGORY_ACTIVITY = 2;

	public const int TYPE_NONE = 0;

	public const int TYPE_MAGIC = 1;

	public const int TYPE_RECOVERY = 2;

	public const int TYPE_STEAL = 3;

	public const int TYPE_COOK = 4;

	public const int TYPE_FARM = 5;

	public const int TYPE_BUILD = 6;

	public const int TYPE_LIFT = 7;

	public const int TYPE_SMITH = 8;

	public const int TYPE_LAND_SPEED_UP = 9;

	public const int TYPE_WATER_SPEED_UP = 10;

	public const int TYPE_LONG_RANGE_ATTACK = 11;

	public const int TYPE_RESEARCH = 12;

	public const int TYPE_DAIRY_FARM = 13;

	public const int TYPE_TREASURE_ANALYSIS = 14;

	public const int TYPE_RESURRECTION = 15;

	public const int TYPE_CRAFT = 16;

	public const int TYPE_POISON_ATTACK = 17;

	public const int TYPE_REFLECTION = 18;

	public const int TYPE_CONTINUITY_ATTACK = 19;

	public const int TYPE_COUNTER = 20;

	public const int TYPE_HALF_DAMAGE = 21;

	public const int TYPE_EVATION_UP = 22;

	public const int TYPE_CRITICAL_UP = 23;

	public const int TYPE_PERFECT_DEFENCE = 24;

	public const int TYPE_ALL_ATTACK = 25;

	public const int TYPE_LINE_ATTACK = 26;

	public const int TYPE_RANGE_ATTACK = 27;

	public const int TYPE_BUILD_SKIP = 28;

	public const int TYPE_CRAFT_SKIP = 29;

	public const int TYPE_TELEPORT = 30;

	public const int TYPE_GATHER_SKIP = 31;

	public const int TYPE_TREASURE_ANALYSIS_SKIP = 32;

	public const int TYPE_DASH = 33;

	public const int TYPE_MINING = 34;

	public const int TYPE_DISPATCH_RANGE_EXPAND = 35;

	public const int TYPE_CLOUD_DISPEL_RANGE_EXPAND = 36;

	public const int TYPE_EXP_UP = 37;

	public const int TYPE_DISPATCH_COST_DOWN = 38;

	public const int TYPE_HP_AUTO_RECOVERY = 39;

	public const int TYPE_MP_AUTO_RECOVERY = 40;

	public const int TYPE_ENERGY_AUTO_RECOVERY = 41;

	public const int TYPE_FACILITY_HP_RECOVERY_UP = 42;

	public const int TYPE_FACILITY_ENERGY_RECOVERY_UP = 43;

	public const int TYPE_FACILITY_MP_RECOVERY_UP = 44;

	public const int TYPE_GUTS = 45;

	public const int TYPE_STEALTH = 46;

	public const int TYPE_SIXTH_SENSE = 47;

	public const int TYPE_EQUIP_MASTER = 48;

	public const int TYPE_NON_BATTLE_WHEN_GATHER = 49;

	public const int TYPE_NON_GATHER = 50;

	public const int TYPE_INDOOR_ACTIVITY_PRIORITY = 51;

	public const int TYPE_DISPATCH_ONE_LAP = 52;

	public const int TYPE_USE_OUTDOOR_FACILITY_PRIORITY = 53;

	public const int TYPE_WASTELAND_RESTORE_PRIORITY = 54;

	public const int TYPE_SCOUT_PRIORITY = 55;

	public const int TYPE_NON_BATTLE_WHEN_DEFEND = 56;

	public const int TYPE_TOWN_MAINTENANCE_PRIORITY = 57;

	public const int TYPE_FARM_PRIORITY = 58;

	public const int TYPE_FULL_RECOVERY_BEFORE_DISPATCH = 59;

	public const int TYPE_BOSS_BATTLE_ORDER = 60;

	public const int TYPE_RAID = 61;

	public const int TYPE_CRAFT_TIME_EXTENSION = 62;

	public const int TYPE_ART = 63;

	public const int TYPE_TAMING = 64;

	public const int TYPE_FRIENDLY_RATE_UP = 65;

	public const int TYPE_DEFENSE_DOWN = 66;

	public const int TYPE_SLEEP = 67;

	public static readonly int[] AUTO_RECOVERY_SKILL_TYPES;

	public const int FLAG_MULTI = 1;

	public const int FLAG_CRAFTABLE = 2;

	public const int FLAG_INIT_FIND = 4;

	public const int FLAG_FOR_BATTLE = 8;

	public const int FLAG_OPPONENT_APPOINT = 16;

	public const int FLAG_INVOKE_WHEN_DEFENCE = 32;

	public const int FLAG_INVOKE_WHEN_ATTACK = 64;

	public const int FLAG_KEEP_FIXED_TURNS = 128;

	public const int FLAG_INVOCATION_RATE_SETTABLE = 256;

	public const int FLAG_ATTACK = 512;

	public const int FLAG_ATTACK_MAGIC = 1024;

	public const int FLAG_RECOVERY_MAGIC = 2048;

	public const int FLAG_TYPE_DUPLICATE_OK = 4096;

	public const int FLAG_FORCE_INVOCATION = 8192;

	public const int FLAG_FOR_BOW_NORMAL_ATTACK = 16384;

	public const int FLAG_FOR_GUN_NORMAL_ATTACK = 32768;

	public const int FLAG_MONSTER_EQUIPPABLE = 65536;

	public const int FLAG_INVALID_FOR_ALLY = 131072;

	public const int FLAG_BUFF = 262144;

	public static readonly int STR_MISS;

	public static readonly int STR_GUARD;

	public static readonly int STR_RECOVERY;

	public static readonly int STR_WEAKNESS;

	public static readonly int STR_CRITICAL;

	public static readonly int STR_DEFENSE_DOWN;

	public static readonly int STR_SLEEP;

	private int stock_;

	private int craftCount_;

	[NotSerialized]
	private string name_;

	[NotSerialized]
	private string explain_;

	public string _ { get; private set; }

	public int category { get; private set; }

	public int type { get; private set; }

	public int value { get; private set; }

	public int count { get; private set; }

	public int shootingRange { get; private set; }

	public int searchingRange { get; private set; }

	public int range { get; private set; }

	public int minMp { get; private set; }

	public int maxMp { get; private set; }

	public int motion { get; private set; }

	public int requiredEquipType { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int seb { get; private set; }

	public int impactImg { get; private set; }

	public int impactSeb { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int currency { get; private set; }

	public int[] prices { get; private set; }

	public int copperCoinExchangeRateNum { get; private set; }

	public int craftTermStudioLevel { get; private set; }

	public int craftTermIntelligence { get; private set; }

	public int craftTimeSeconds { get; private set; }

	public string __ { get; private set; }

	public string nameText { get; private set; }

	public string nameArg { get; private set; }

	public string explainText { get; private set; }

	public string explainArg { get; private set; }

	public int stock => 0;

	public int maxStock => 0;

	public int CraftTimeSec => 0;

	public int CraftTermStudioLevel => 0;

	public int CraftTermIntelligence => 0;

	public bool IsCraftable => false;

	public bool IsCrafted => false;

	public bool IsForBattle => false;

	public bool canExchange => false;

	public string name => null;

	public string explain => null;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void AddStock(int num)
	{
	}

	public void SubStock(int num)
	{
	}

	public int GetPrice(SellTarget target)
	{
		return 0;
	}

	public void AddCraftCount(int value)
	{
	}

	public int GetEvaluation(Entity user)
	{
		return 0;
	}

	public override void Deserialized()
	{
	}

	public int CalcUseMP(Entity user)
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
