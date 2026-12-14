using java.io;
using kairo.unity.attribute;

namespace data;

public class ResearchData : BaseData
{
	private static int uniqueId_;

	public const int CATEGORY_FACILITY = 0;

	public const int CATEGORY_EQUIP = 1;

	public const int CATEGORY_ITEM = 2;

	public const int FLAG_INIT_FIND = 1;

	public const int STATE_PREPARING_POINT = 2;

	public const int STATE_RESEARCH_STARTABLE = 3;

	public const int STATE_RESEARCHING = 4;

	private const int COST_TYPE_INDEX = 0;

	private const int MIN_COST_NUM_INDEX = 1;

	private const int MAX_COST_NUM_INDEX = 2;

	private int level_;

	[NotSerialized]
	private int[][] costTable_;

	[NotSerialized]
	private string name_;

	[NotSerialized]
	private string findTermText_;

	public string nameText { get; private set; }

	public int category { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int minLevel { get; private set; }

	public int maxLevel { get; private set; }

	public int findTermTextReleaseTownRank { get; private set; }

	public int[] minCosts { get; private set; }

	public int[] maxCosts { get; private set; }

	public int minTimeSeconds { get; private set; }

	public int maxTimeSeconds { get; private set; }

	public int rebirthTimeSeconds { get; private set; }

	public int researchMax { get; private set; }

	public int[][] findTermScript { get; private set; }

	public int[][] effectScript { get; private set; }

	public string _ { get; private set; }

	public string findTermTextBase { get; private set; }

	public string __ { get; private set; }

	public string findTermTextItemName1 { get; private set; }

	public int findTermTextItemNum1 { get; private set; }

	public string findTermTextItemName2 { get; private set; }

	public int findTermTextItemNum2 { get; private set; }

	public int level => 0;

	public long rebirthTimeMs => 0L;

	public bool infiniteResearch => false;

	public string name => null;

	public string findTermText => null;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	private void UpdateCosts()
	{
	}

	public int GetCostType(int index)
	{
		return 0;
	}

	public int GetCost(int index)
	{
		return 0;
	}

	public int GetFirstCostType()
	{
		return 0;
	}

	public int GetSecondCostType()
	{
		return 0;
	}

	public bool LevelUp()
	{
		return false;
	}

	public int GetTimeSeconds()
	{
		return 0;
	}

	public long GetTimeMillis()
	{
		return 0L;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
