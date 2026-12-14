using java.io;

namespace data;

public class ItemGroupData : BaseData
{
	private static int uniqueId_;

	public int[][][] items { get; private set; }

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
