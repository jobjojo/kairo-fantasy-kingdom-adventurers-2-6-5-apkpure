using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace data;

public class JobData : BaseData, IName, IStock, IGroup, IRank
{
	private static int uniqueId_;

	public const int TYPE_RESIDENT = 0;

	public const int TYPE_ENEMY = 1;

	public const int TYPE_SPECIAL = 2;

	public const int TYPE_TOURIST = 3;

	public const int CATEGORY_WORKER = 0;

	public const int CATEGORY_FIGHTER = 1;

	public const int CATEGORY_TRADER = 2;

	public static readonly string[] CATEGORY_NAMES;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_KING = 2;

	public const int FLAG_RESCUABLE = 4;

	public const int FLAG_RECOVERABLE = 8;

	public const int FLAG_WANDERER = 16;

	public const int FLAG_RECRUIT = 32;

	public const int FLAG_GACHA = 64;

	public const int FLAG_ALL_JOB_AWAKABLE = 128;

	public const int FLAG_AIRSHIP_ONLY = 256;

	public const int FLAG_HAS_SILVER_COIN = 512;

	public const int FLAG_UNRELEASED = 1024;

	public const int Man = 0;

	public const int Woman = 1;

	public static readonly int[] PARAM_IDS;

	public const int PARAMETER_MAX_LEVEL = 999;

	private static readonly int[] JOB_PRICE_LIST;

	private int[] paramHighestLevels_;

	private int recruitChancesNum_;

	private int purchaseCount_;

	private bool isThrowingLocked_;

	[NotSerialized]
	private bool isUnreleased_;

	public string name { get; private set; }

	public int type { get; private set; }

	public int category { get; private set; }

	public int group { get; private set; }

	public int recruitCost { get; private set; }

	public int saleCount { get; private set; }

	public int restockCopperCoinCost { get; private set; }

	public int[][] saleCond { get; private set; }

	public int jobRank { get; private set; }

	public int initRecruitChancesNum { get; private set; }

	public int resHead { get; private set; }

	public int[] imgHeads { get; private set; }

	public int resBody { get; private set; }

	public int[] imgBodys { get; private set; }

	public int resHand { get; private set; }

	public int[] imgHands { get; private set; }

	public int resFoot { get; private set; }

	public int[] imgFoots { get; private set; }

	public int weapon { get; private set; }

	public int shield { get; private set; }

	public int life { get; private set; }

	public int slotsNum { get; private set; }

	public int searchingRange { get; private set; }

	public int dispatchExploreRange { get; private set; }

	public int cloudDispelRange { get; private set; }

	public int conquestExtraCost { get; private set; }

	public int dispatchExtraCost { get; private set; }

	public int[][] parameters { get; private set; }

	public int[] skills { get; private set; }

	public string explain { get; private set; }

	public bool isKing => false;

	public bool isWanderer => false;

	public int recruitChancesNum => 0;

	public int rank => 0;

	public int stock => 0;

	public int maxStock => 0;

	public bool IsBuyLimit => false;

	public int RestBuyCount => 0;

	public bool isThrowingLocked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool canRestock => false;

	public bool isUnreleased => false;

	public JobGroupData jobGroup => null;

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

	public void AddRecruitChance(int num)
	{
	}

	public void SubRecruitChance(int num)
	{
	}

	private int GetParamIndex(int paramId)
	{
		return 0;
	}

	private int[] GetParam(int paramId)
	{
		return null;
	}

	public int GetParamMaxLevel(int paramId)
	{
		return 0;
	}

	public int GetParamNeedExp(int paramId, int level)
	{
		return 0;
	}

	public int GetParamNeedExpTotal(int paramId, int fromLevel, int toLevel)
	{
		return 0;
	}

	public int GetParamInitValue(int paramId)
	{
		return 0;
	}

	public int GetParamRaiseValue(int paramId)
	{
		return 0;
	}

	public bool ParamHasMaxValue(int paramId)
	{
		return false;
	}

	public int GetParamHighestLevel(int paramId)
	{
		return 0;
	}

	public void SetParamHighestLevel(int paramId, int level)
	{
	}

	public bool UpdateParamHighestLevel(int paramId, int level)
	{
		return false;
	}

	public int GetRecruitCost(int numInTown)
	{
		return 0;
	}

	public int GetAffinity(Entity e, EquipData equip)
	{
		return 0;
	}

	public JobGroupData GetJobGroup()
	{
		return null;
	}

	public void AddPurchaseCount()
	{
	}

	public void Restock(int num)
	{
	}

	public static int CalcJobPurchaseCost(int rank, bool discounts = true)
	{
		return 0;
	}

	public void DisableUnreleased()
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
