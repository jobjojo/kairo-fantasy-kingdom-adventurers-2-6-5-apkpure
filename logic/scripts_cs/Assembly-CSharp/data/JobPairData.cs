namespace data;

public class JobPairData : BaseData
{
	private static int uniqueId_;

	public int group1 { get; private set; }

	public int group2 { get; private set; }

	public int resultGroup { get; private set; }

	public int affinity { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
