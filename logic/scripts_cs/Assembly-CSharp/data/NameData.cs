using java.io;

namespace data;

public class NameData : BaseData
{
	private static int uniqueId_;

	public const int MAX_LENGTH = 14;

	public const int FLAG_MAN_ONLY = 1;

	public const int FLAG_WOMAN_ONLY = 2;

	public const int FLAG_LAST_NAME = 4;

	public const int FLAG_FIRST_NAME = 8;

	public const int FLAG_RANDOM_FOWARD = 16;

	public const int FLAG_RANDOM_BACK = 32;

	public const int FLAG_RANDOM_NONE = 64;

	public string name { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public static string GenerateName(int gender)
	{
		return null;
	}

	public override string ToString()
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
