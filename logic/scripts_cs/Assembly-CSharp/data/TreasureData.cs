using System.Collections.Generic;
using java.io;
using kairo.unity.util;

namespace data;

public class TreasureData : BaseData
{
	public struct TreasureChance
	{
		public TreasureInfo Info;

		public int Rate;

		public int MinNum;

		public int MaxNum;
	}

	public class TreasureResult : ISerializable
	{
		public TreasureInfo Info;

		public int Num;

		public TreasureResult()
		{
		}

		public TreasureResult(TreasureInfo info, int num)
		{
		}

		public void Serialize(OutputStream stream)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class TreasureInfo : ISerializable
	{
		public int DataType;

		public int DataId;

		public void Serialize(OutputStream stream)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	private static int uniqueId_;

	public const int FLAG_SPECIAL = 1;

	public const int FLAG_SCORE_RANKING = 2;

	public const int FLAG_NON_LOST = 4;

	public const int FLAG_PVP_REWARD = 8;

	public static readonly Dictionary<int, string> DATA_TYPE_NAME_TABLE;

	public static readonly Dictionary<int, int> EFFECT_TYPE_TABLE;

	private readonly List<TreasureChance> treasureChanceList_;

	public string name { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int group { get; private set; }

	public int minLevel { get; private set; }

	public int maxLevel { get; private set; }

	public int hp { get; private set; }

	public int rank { get; private set; }

	public int week { get; private set; }

	public int equipId1 { get; private set; }

	public int equipRate1 { get; private set; }

	public int equipNum1 { get; private set; }

	public int equipId2 { get; private set; }

	public int equipRate2 { get; private set; }

	public int equipNum2 { get; private set; }

	public int equipId3 { get; private set; }

	public int equipRate3 { get; private set; }

	public int equipNum3 { get; private set; }

	public int itemId1 { get; private set; }

	public int itemRate1 { get; private set; }

	public int minItemNum1 { get; private set; }

	public int maxItemNum1 { get; private set; }

	public int itemId2 { get; private set; }

	public int itemRate2 { get; private set; }

	public int minItemNum2 { get; private set; }

	public int maxItemNum2 { get; private set; }

	public int itemId3 { get; private set; }

	public int itemRate3 { get; private set; }

	public int minItemNum3 { get; private set; }

	public int maxItemNum3 { get; private set; }

	public int furnitureId { get; private set; }

	public int furnitureRate { get; private set; }

	public int furnitureNum { get; private set; }

	public int valuableId { get; private set; }

	public int valuableRate { get; private set; }

	public int valuableNum { get; private set; }

	public int skillId { get; private set; }

	public int skillRate { get; private set; }

	public int skillNum { get; private set; }

	public int jobId { get; private set; }

	public int jobRate { get; private set; }

	public int jobNum { get; private set; }

	public List<TreasureChance> treasureChanceList => null;

	public bool isSpecial => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
