using java.io;

namespace data;

public class PvPBattleData : BaseData
{
	private static int uniqueId_;

	public string _ { get; private set; }

	public int levelUpBorder { get; private set; }

	public int levelDownBorder { get; private set; }

	public int plusPointBase { get; private set; }

	public int minusPointBase { get; private set; }

	public int[][] bonusItem { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public static PvPBattleData GetData(int rank)
	{
		return null;
	}

	public static int GetExp(bool win, int myrank, int tagetrank)
	{
		return 0;
	}

	public static int GetRate(int rank, int point)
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
