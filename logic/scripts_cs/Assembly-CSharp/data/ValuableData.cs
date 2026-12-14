using java.io;
using kairo.unity.attribute;

namespace data;

public class ValuableData : BaseData, IName, IStock
{
	private static int uniqueId_;

	public const int VALUABLE_CATEGORY_LIMIT = 1;

	public const int VALUABLE_COST_DOWN = 2;

	public const int VALUABLE_TIME_CUT_DOWN = 3;

	public const int VALUABLE_TYPE_TOWN_RANK = 1;

	public const int VALUABLE_TYPE_ITEM_MAX = 2;

	public const int VALUABLE_TYPE_POTENTIAL_UP = 3;

	public const int VALUABLE_TYPE_BOSS_CONQUEST_MEMBERS_NUM_MAX = 4;

	public const int VALUABLE_TYPE_DUNGEON_CONQUEST_MEMBERS_NUM_MAX = 5;

	public const int VALUABLE_TYPE_CONSTRUCTION_UP = 6;

	public const int VALUABLE_TYPE_ALL_RESIDENTS_MAX_HP_UP = 7;

	public const int VALUABLE_TYPE_ALL_RESIDENTS_MAX_MP_UP = 8;

	public const int VALUABLE_TYPE_ALL_RESIDENTS_MAX_ENERGY_UP = 9;

	public const int VALUABLE_TYPE_ALL_RESIDENTS_ATTACK_UP = 10;

	public const int VALUABLE_TYPE_ALL_RESIDENTS_DEFENSE_UP = 11;

	public const int VALUABLE_TYPE_ALL_FACILITIES_HP_UP = 12;

	public const int VALUABLE_TYPE_DISPATCH_COST_DOWN = 13;

	public const int VALUABLE_TYPE_BUILD_COST_DOWN = 14;

	public const int VALUABLE_TYPE_TIME_CUT_DOWN = 15;

	public const int VALUABLE_TYPE_DIA_COST_DOWN = 16;

	public const int VALUABLE_TYPE_END = 17;

	public const int MAX_STOCK = 999;

	public const int FLAG_SHOP_SALE = 1;

	public const int FLAG_SELL_ONLY_ONCE = 2;

	public const int FLAG_PRICE_RAISE = 4;

	private int stock_;

	private int purchaseCount_;

	public string name { get; private set; }

	public int type { get; private set; }

	public int sortId { get; private set; }

	public int rank { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int[][] saleTerm { get; private set; }

	public int coinPrice { get; private set; }

	public int[][] buyTerm { get; private set; }

	public string explain { get; private set; }

	public int bonusCategory { get; private set; }

	public int bonusType { get; private set; }

	public int bonusMinValue { get; private set; }

	public int bonusMaxValue { get; private set; }

	public int stock => 0;

	[NotSerialized]
	public int maxStock => 0;

	public bool isInStock => false;

	public bool purcahsed => false;

	public bool isShopItem => false;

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

	public int GetCoinPrice()
	{
		return 0;
	}

	public void AddPurchaseCount()
	{
	}

	public int GetBonusValue()
	{
		return 0;
	}

	public bool EnableSale()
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
