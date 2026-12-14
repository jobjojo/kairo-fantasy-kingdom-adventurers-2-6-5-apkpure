using java.io;

namespace data;

public class CharaData : BaseData
{
	public const int TYPE_RESIDENT = 0;

	public const int TYPE_ENEMY = 1;

	public const int TYPE_SPECIAL = 2;

	public const int TYPE_VISITOR = 3;

	public const int ID_ASSIST = 2;

	public const int ID_WAIRO = 3;

	public const int FLAG_ANIMATION = 1;

	private static int uniqueId_;

	public bool isAnimation => false;

	public string name { get; private set; }

	public int type { get; private set; }

	public int dataId { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int imgU { get; private set; }

	public int imgV { get; private set; }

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
