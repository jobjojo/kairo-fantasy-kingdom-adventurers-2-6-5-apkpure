using java.io;
using kairo.unity.attribute;

namespace data;

public class GachaJobData : BaseGacha
{
	[NotSerialized]
	private string explain_;

	private static int uniqueId_;

	public int startMonth { get; private set; }

	public int startDate { get; private set; }

	public int finishMonth { get; private set; }

	public int finishDate { get; private set; }

	public string explainText { get; private set; }

	public string explainArg { get; private set; }

	public string _ { get; private set; }

	public int[][][] groupRateTable { get; private set; }

	public int[][][] groupSRankExtraRate { get; private set; }

	public int[] rankRates { get; private set; }

	public int[] numOfOccurrence { get; private set; }

	public override void NewGame()
	{
	}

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
