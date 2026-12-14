using java.io;
using kairo.unity.attribute;

namespace data;

public class MaterialShopData : BaseData
{
	private static int uniqueId_;

	[NotSerialized]
	private string name_;

	private int purchaseCount_;

	public string _ { get; private set; }

	public int saleItemId { get; private set; }

	public int saleAmount { get; private set; }

	public int priceMin { get; private set; }

	public int priceMax { get; private set; }

	public int saleEnableCount { get; private set; }

	public int[][] saleTerm { get; private set; }

	public string explain { get; private set; }

	public bool IsBuyLimit => false;

	public int RestBuyCount => 0;

	public string name => null;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public int GetPrice(ItemData.CoinType type)
	{
		return 0;
	}

	public void AddPurchaseCount()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
