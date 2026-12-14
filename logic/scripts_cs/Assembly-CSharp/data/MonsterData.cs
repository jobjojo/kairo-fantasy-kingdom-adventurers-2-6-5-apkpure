using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;

namespace data;

public class MonsterData : BaseData, IStock
{
	private static int uniqueId_;

	public const int TYPE_MONSTER = 0;

	public const int TYPE_ANIMAL = 1;

	public const int SIZE_S = 0;

	public const int SIZE_M = 1;

	public const int SIZE_L = 2;

	public const int SIZE_XL = 3;

	public const int DROP_DATA_TYPE_NONE = 0;

	public const int DROP_DATA_TYPE_MATERIAL = 1;

	public const int DROP_DATA_TYPE_TREASURE = 2;

	public const int FLAG_ENDLESS_MONSTER = 1;

	public const int FLAG_ENDLESS_BOSS = 2;

	public const int FLAG_FOR_ZOO = 4;

	public const int FLAG_UNRELEASED = 8;

	public static readonly int[] IMAGE_HEIGHTS;

	private static readonly Dictionary<int, int> PARAM_ID_TO_INDEX_TABLE;

	private static readonly int[] EXP_PARAM_IDS;

	private int defeatCount_;

	private int buyCount_;

	private int lastBuyDay_;

	[NotSerialized]
	private int stock_;

	[NotSerialized]
	private bool isUnreleased_;

	public string name { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int type { get; private set; }

	public int size { get; private set; }

	public int group { get; private set; }

	public int[][] parameters { get; private set; }

	public int[] exps { get; private set; }

	public int[][] saleCond { get; private set; }

	public int terrain { get; private set; }

	public int areaLevelMin { get; private set; }

	public int areaLevelMax { get; private set; }

	public int dropDataType { get; private set; }

	public int dropDataId { get; private set; }

	public int maxDropCount { get; private set; }

	public int dropNum { get; private set; }

	public int dropTakeTimeSeconds { get; private set; }

	public int dropRate { get; private set; }

	public int eggId { get; private set; }

	public int hatchCategory { get; private set; }

	public int minHatchBasis { get; private set; }

	public int maxHatchBasis { get; private set; }

	public int allyExpRate { get; private set; }

	public int skillId { get; private set; }

	public int skillAdditionItemId { get; private set; }

	public string bossComment { get; private set; }

	public int silverPrice { get; private set; }

	public int buyCount => 0;

	public int defeatCount => 0;

	public int lastBuyDay => 0;

	public int stock => 0;

	public int maxStock => 0;

	public bool isUnreleased => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void AddDefeatCount(int value)
	{
	}

	private static int ParamIdToParamArrayIndex(int paramId)
	{
		return 0;
	}

	private static int ParamIdToExpArrayIndex(int paramId)
	{
		return 0;
	}

	public int GetParameter(int paramId, int level)
	{
		return 0;
	}

	public int GetExp(int paramId, int level)
	{
		return 0;
	}

	public int RandomChoiceExpParamId(int level)
	{
		return 0;
	}

	public T GetDropData<T>() where T : BaseData
	{
		return null;
	}

	public void AddBuyCount(int value)
	{
	}

	public void UpdateLastBuyDay()
	{
	}

	public static int GetMaxAddableSkillSlotNum(int rank)
	{
		return 0;
	}

	public static int GetItemNumToAddSkillSlot(int currentSlotNum)
	{
		return 0;
	}

	public void AddStock(int value)
	{
	}

	public void SubStock(int value)
	{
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
