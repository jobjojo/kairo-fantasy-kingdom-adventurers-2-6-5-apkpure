using java.io;

namespace data;

public class StringData : BaseData
{
	private static int uniqueId_;

	public string text { get; private set; }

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
