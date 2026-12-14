using java.io;

namespace data;

public class GachaFriendData : BaseGacha
{
	private new static readonly int[] NumOfOccurrence;

	private static int uniqueId_;

	public int startMonth { get; private set; }

	public int startDate { get; private set; }

	public int finishMonth { get; private set; }

	public int finishDate { get; private set; }

	public new string explain { get; private set; }

	public string groupRateTable { get; private set; }

	public int[] rankRates { get; private set; }

	public string groupSRankExtraRate { get; private set; }

	protected override int GetStartMonth()
	{
		return 0;
	}

	protected override int GetStartDate()
	{
		return 0;
	}

	protected override int GetFinishMonth()
	{
		return 0;
	}

	protected override int GetFinishDate()
	{
		return 0;
	}

	protected override string GetExplain()
	{
		return null;
	}

	protected override string GetGroupRateTableString()
	{
		return null;
	}

	protected override int[] GetRankRates()
	{
		return null;
	}

	protected override string GetGroupSRankExtraRateString()
	{
		return null;
	}

	protected override int[] GetNumOfOccurrence()
	{
		return null;
	}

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
