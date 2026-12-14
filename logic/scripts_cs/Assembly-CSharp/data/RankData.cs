using java.io;

namespace data;

public class RankData : BaseData
{
	private static int uniqueId_;

	public int rank { get; private set; }

	public int exp { get; private set; }

	public int rankupTimeSeconds { get; private set; }

	public int maxResidents { get; private set; }

	public int staminaPumpCapacity { get; private set; }

	public int staminaCapacity { get; private set; }

	public int staminaProductTimeSeconds { get; private set; }

	public int bonusCoin { get; private set; }

	public int bonusCoin2 { get; private set; }

	public int maxDangeons { get; private set; }

	public int maxEnemies { get; private set; }

	public int maxDangeonsEnemies { get; private set; }

	public int maxTreasureCapacity { get; private set; }

	public int maxItemCapacity { get; private set; }

	public int[] maxWarehouseNums { get; private set; }

	public long staminaProductTimeMillis => 0L;

	public override BaseData Load(string data)
	{
		return null;
	}

	public int GetRankupTimeSeconds()
	{
		return 0;
	}

	public long GetRankupTimeMillis()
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
