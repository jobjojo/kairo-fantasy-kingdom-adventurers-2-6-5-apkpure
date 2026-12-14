using java.io;

namespace data;

public class VehicleData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_NONE = 0;

	public const int TYPE_HORSE = 1;

	public const int TYPE_REINDEER = 2;

	public const int TYPE_DRAGON = 3;

	public const int TYPE_SHIP = 4;

	public const int FLAG_AIR_MOVEMENT = 1;

	public const int FLAG_WATER_MOVEMENT = 2;

	public int type { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int res2 { get; private set; }

	public int seb { get; private set; }

	public int sebLoad { get; private set; }

	public int speedRate { get; private set; }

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
