using game;
using java.io;

namespace data;

public class HouseData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_HOUSE = 0;

	public const int TYPE_STORE = 1;

	public const int CATEGORY_PRIVATE_HOUSE = 0;

	public const int CATEGORY_KING_HOUSE = 1;

	public const int CATEGORY_WEAPON = 2;

	public const int CATEGORY_ARMOR = 3;

	public const int CATEGORY_ITEM = 4;

	public const int CATEGORY_FURNITURE = 5;

	public const int CATEGORY_SKILL = 6;

	public const int CATEGORY_INN = 7;

	public const int CATEGORY_RESTAURANT = 8;

	public const int CATEGORY_ACCESSORY = 9;

	public const int CATEGORY_RECOVERY = 10;

	public const int CATEGORY_ANALYSIS = 11;

	public const int CATEGORY_RESEARCH = 12;

	public const int CATEGORY_CHURCH = 13;

	public const int CATEGORY_SURVEY = 14;

	public const int CATEGORY_INSECTARIUM = 15;

	public const int CATEGORY_AQUARIUM = 16;

	public const int CATEGORY_ZOO = 17;

	public const int CATEGORY_MUSEUM = 18;

	public const int CRAFT_CATEGORY_EQUIP = 0;

	public const int CRAFT_CATEGORY_ITEM = 1;

	public const int CRAFT_CATEGORY_SKILL = 2;

	public const int CRAFT_CATEGORY_FURNITURE = 3;

	public const int CRAFT_CATEGORY_COLLECTION = 4;

	public const int CRAFT_TYPE_WEAPON = 0;

	public const int CRAFT_TYPE_ARMOR = 1;

	public const int CRAFT_TYPE_ACCESSORY = 2;

	public const int CRAFT_TYPE_ITEM = 3;

	public const int CRAFT_TYPE_SKILL = 4;

	public const int CRAFT_TYPE_FURNITURE = 5;

	public const int CRAFT_TYPE_FOOD = 6;

	public const int CRAFT_TYPE_ART = 7;

	public const int EQUIP_EXP_TYPE_NONE = 0;

	public const int EQUIP_EXP_TYPE_WEAPON = 1;

	public const int EQUIP_EXP_TYPE_SHIELD = 2;

	public const int EQUIP_EXP_TYPE_HEAD = 3;

	public const int EQUIP_EXP_TYPE_ACCESSORY = 4;

	public const int FLAG_CRAFTABLE = 1;

	public const int FLAG_FIX_BUILD = 2;

	public const int FLAG_HIDE = 4;

	public const int FLAG_SILVER_PAYMENT = 8;

	public const int FLAG_ADVANCE_PAYMENT = 16;

	public const int FLAG_COLLECTABLE = 32;

	public const int FLAG_ADDITION_SHELF_FIXED = 64;

	public static readonly int[] MAX_BABYBED_PLACEMENT_NUMS;

	public int type { get; private set; }

	public int category { get; private set; }

	public string name { get; private set; }

	public int[] costs { get; private set; }

	public int jobGroup { get; private set; }

	public int jobCategory { get; private set; }

	public int[] capacity { get; private set; }

	public int[] maxExtraBedPlacementNums { get; private set; }

	public int[] maxStoreShelfPlacementNums { get; private set; }

	public int[] maxMonsterRoomPlacementNums { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int bedId { get; private set; }

	public int studioId { get; private set; }

	public int regiId { get; private set; }

	public int shelfId { get; private set; }

	public int storageId { get; private set; }

	public int floorId { get; private set; }

	public int fenceId { get; private set; }

	public int craftCategory { get; private set; }

	public int craftType { get; private set; }

	public int materialType { get; private set; }

	public int materialPoint { get; private set; }

	public int openingHour { get; private set; }

	public int closingHour { get; private set; }

	public int equipExpType { get; private set; }

	public int jobRank { get; private set; }

	public Cost[] Costs { get; private set; }

	public bool isClosed => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public bool CheckJob(JobData job)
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
