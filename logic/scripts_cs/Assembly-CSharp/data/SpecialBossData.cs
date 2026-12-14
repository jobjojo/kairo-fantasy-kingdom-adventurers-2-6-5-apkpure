using java.io;

namespace data;

public class SpecialBossData : BaseData
{
	private static int uniqueId_;

	private int defeatCount_;

	public string title { get; private set; }

	public int level { get; private set; }

	public int bossLevel { get; private set; }

	public int difficulty { get; private set; }

	public int boss { get; private set; }

	public int[][][] enemyTable { get; private set; }

	public int rewardGroupId { get; private set; }

	public int[][] AppearTerm { get; private set; }

	public int chipId { get; private set; }

	public string comment { get; private set; }

	public bool IsClear => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void AddDefeatCount(int add = 1)
	{
	}

	public int GetDefeatCount()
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
