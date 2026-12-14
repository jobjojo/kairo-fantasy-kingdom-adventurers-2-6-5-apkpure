using java.io;

namespace data;

public class CollectionData : BaseData, IStock, ICraft
{
	public const int CATEGORY_INSECT = 0;

	public const int CATEGORY_FISH = 1;

	public const int CATEGORY_ART = 2;

	public const int FLAG_CRAFTABLE = 1;

	public const int FLAG_MISS = 2;

	private int stock_;

	private int craftCount_;

	private static int uniqueId_;

	public int stock => 0;

	public int maxStock => 0;

	public int CraftTimeSec => 0;

	public int CraftTermStudioLevel => 0;

	public int CraftTermIntelligence => 0;

	public bool IsCraftable => false;

	public bool IsCrafted => false;

	public int category { get; private set; }

	public string name { get; private set; }

	public int res { get; private set; }

	public int seb { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int silverPrice { get; private set; }

	public int craftTermStudioLevel { get; private set; }

	public int craftTermIntelligence { get; private set; }

	public int craftTimeSeconds { get; private set; }

	public int terrain { get; private set; }

	public int areaLevel { get; private set; }

	public int rate { get; private set; }

	public int watchCountLimit { get; private set; }

	public void AddStock(int value)
	{
	}

	public void SubStock(int value)
	{
	}

	public void AddCraftCount(int value)
	{
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
