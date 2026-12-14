using java.io;

namespace data;

public class DungeonData : BaseData
{
	public const int FLAG_ENDLESS = 1;

	private static int uniqueId_;

	public string name { get; private set; }

	public int distance { get; private set; }

	public int minExtraLv { get; private set; }

	public int maxExtraLv { get; private set; }

	public int defeatCountMaxExtraLv { get; private set; }

	public int enemyRate { get; private set; }

	public int treasureRate { get; private set; }

	public int minEnemyHitCount { get; private set; }

	public int maxEnemyHitCount { get; private set; }

	public int minTreasureHitCount { get; private set; }

	public int maxTreasureHitCount { get; private set; }

	public int monsterTerrain { get; private set; }

	public int[][][] enemyTable { get; private set; }

	public int[][][] treasureTable { get; private set; }

	public int boss { get; private set; }

	public int rewardTreasure { get; private set; }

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
