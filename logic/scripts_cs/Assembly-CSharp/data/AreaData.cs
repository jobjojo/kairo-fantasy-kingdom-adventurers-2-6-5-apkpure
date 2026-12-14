using java.io;

namespace data;

public class AreaData : BaseData
{
	public const int STATE_EXPLORED = 0;

	public const int STATE_OPENED = 1;

	public const int STATE_CLOSED = 2;

	public const int STATE_UNPLAYABLE = 3;

	public const int REWARD_NONE = 0;

	public const int REWARD_TOWN = 1;

	public const int REWARD_JOB = 2;

	private static int uniqueId_;

	public int initState { get; private set; }

	public int terrain { get; private set; }

	public int group { get; private set; }

	public int level { get; private set; }

	public int bossLevel { get; private set; }

	public int extraStamina { get; private set; }

	public int boss { get; private set; }

	public int followersNum { get; private set; }

	public int rewardType { get; private set; }

	public int jobId { get; private set; }

	public int gender { get; private set; }

	public int treasureId { get; private set; }

	public int secretChipId { get; private set; }

	public int[] materialPoints { get; private set; }

	public int townExpEnemy { get; private set; }

	public int townExpCloud { get; private set; }

	public int dungeonId { get; private set; }

	public string comment { get; private set; }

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
