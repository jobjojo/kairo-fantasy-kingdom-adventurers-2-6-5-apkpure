using java.io;

namespace data;

public class WallData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_WALL = 0;

	public const int TYPE_BARRIER = 1;

	public const int TYPE_FENCE = 2;

	public const int TYPE_ENTRANCE = 3;

	public static WallData nullData;

	public int type { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int seb { get; private set; }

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
