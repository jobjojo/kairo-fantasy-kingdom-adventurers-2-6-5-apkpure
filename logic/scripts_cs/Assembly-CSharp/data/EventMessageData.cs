using java.io;

namespace data;

public class EventMessageData : BaseData
{
	public const int ID_DUMMY = 0;

	public const int ID_FIND_NEW_FACILITY = 1;

	public const int ID_GET_COIN = 2;

	public const int ID_GET = 3;

	public const int ID_NEW_RESIDENT = 4;

	public const int ID_SAD = 5;

	public const int ID_USE_ITEM = 6;

	public const int FLAG_FULL_SCREEN = 1;

	private static int uniqueId_;

	public bool isFullScreen => false;

	public int type { get; private set; }

	public string title { get; private set; }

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
