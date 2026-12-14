using java.io;

namespace data;

public class EggData : BaseData
{
	private static int uniqueId_;

	public string name { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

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
