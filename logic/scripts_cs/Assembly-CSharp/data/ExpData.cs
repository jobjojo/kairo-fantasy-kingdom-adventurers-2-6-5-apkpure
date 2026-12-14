using java.io;

namespace data;

public class ExpData : BaseData
{
	private static int uniqueId_;

	public int exp { get; private set; }

	public int hatchTimeSeconds { get; private set; }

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
