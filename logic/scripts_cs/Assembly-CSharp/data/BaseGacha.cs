using java.io;
using kairo.unity.attribute;

namespace data;

public abstract class BaseGacha : BaseData
{
	[NotSerialized]
	private int[][] cacheGroupRateTable_;

	[NotSerialized]
	private int[][] cacheGroupSRankExtraRateTable_;

	public string explain => null;

	public int[][] GroupRateTable => null;

	public int[] RankRates => null;

	public int[][] GroupSRankExtraRateTable => null;

	public bool IsDuring => false;

	public int[] NumOfOccurrence => null;

	public override void NewGame()
	{
	}

	protected abstract int GetStartMonth();

	protected abstract int GetStartDate();

	protected abstract int GetFinishMonth();

	protected abstract int GetFinishDate();

	protected abstract string GetExplain();

	protected abstract string GetGroupRateTableString();

	protected abstract int[] GetRankRates();

	protected abstract string GetGroupSRankExtraRateString();

	protected abstract int[] GetNumOfOccurrence();

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
