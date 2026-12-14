using java.io;
using kairo.unity.attribute;

namespace data;

public class TrophyData : BaseData
{
	private static int uniqueId_;

	public const int STATE_COMPLETED = 2;

	public const int STATE_REWARD_RECEIVED = 3;

	public const int REWARD_TYPE_NONE = 0;

	public const int REWARD_TYPE_COIN = 1;

	public const int REWARD_TYPE_END = 2;

	public const int FLAG_INIT_FIND = 1;

	[NotSerialized]
	private string name_;

	[NotSerialized]
	private long[] tmpProgress_;

	public string _ { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int[][] findScript { get; private set; }

	public int[][] termScript { get; private set; }

	public int rewardType { get; private set; }

	public int rewardId { get; private set; }

	public int num { get; private set; }

	public string nameText { get; private set; }

	public int nameArg { get; private set; }

	public bool canReceiveReward => false;

	public bool isCompleted => false;

	public bool isRewardReceived => false;

	public string dispProgress => null;

	public string name => null;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void SetDispProgress(long[] val)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
