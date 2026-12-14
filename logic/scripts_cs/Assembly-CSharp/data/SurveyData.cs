using java.io;
using kairo.unity.attribute;

namespace data;

public class SurveyData : BaseData
{
	public enum SubState
	{
		Idling = 0,
		Running = 1
	}

	private static int uniqueId_;

	public const int FLAG_INIT_FIND = 1;

	[Bytes(1, 4)]
	private SubState subState_;

	private int successCount_;

	private int successRateLately_;

	private bool succeededLately_;

	private long cooldownFinishTimeMillis_;

	[NotSerialized]
	private string name_;

	public string _ { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int imgU { get; private set; }

	public int imgV { get; private set; }

	public int maxEarnableRewardCount { get; private set; }

	public int rewardType { get; private set; }

	public int rewardTreasureId { get; private set; }

	public int minCost { get; private set; }

	public int maxCost { get; private set; }

	public int minHearts { get; private set; }

	public int maxHearts { get; private set; }

	public int minSuccessRate { get; private set; }

	public int maxSuccessRate { get; private set; }

	public int jobGroupId { get; private set; }

	public int minAdditionTimeSeconds { get; private set; }

	public int maxAdditionTimeSeconds { get; private set; }

	public int cooldownTimeSeconds { get; private set; }

	public int terrain { get; private set; }

	public int minAreaLevel { get; private set; }

	public int costToEarnRewardUsingDia { get; private set; }

	public string nameText { get; private set; }

	public string nameArg { get; private set; }

	public SubState subState => SubState.Idling;

	public int successRateLately => 0;

	public bool succeededLately => false;

	public bool isRemainingEarnableRewardCount => false;

	public bool isInfiniteEarnableRewardCount => false;

	public bool canSurvey => false;

	public bool isCoolingdown => false;

	public long remainingCooldownTimeMillis => 0L;

	public long cooldownFinishTimeMillis
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public string name => null;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void DecideResult(int heart, JobGroupData jobGroup)
	{
	}

	public void ResetResult()
	{
	}

	public void AddSuccessCount()
	{
	}

	public void ChangeSubState(SubState state)
	{
	}

	public int GetSilverCoinCost()
	{
		return 0;
	}

	private int GetMinCost()
	{
		return 0;
	}

	private int GetMaxCost()
	{
		return 0;
	}

	public int GetAdditionTimeSeconds()
	{
		return 0;
	}

	public int GetSuccessRate(int heart, JobGroupData jobGroup)
	{
		return 0;
	}

	public bool IsJobGroupBonus(JobGroupData jobGroup)
	{
		return false;
	}

	private int GetHeartRate(int heart)
	{
		return 0;
	}

	private int EasingBySuccessCount(int min, int max)
	{
		return 0;
	}

	private int GetEasingLength()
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
