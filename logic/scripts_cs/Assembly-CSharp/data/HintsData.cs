using java.io;

namespace data;

public class HintsData : BaseData
{
	private static int uniqueId_;

	public const int FLAG_FIXED_AT_FIRST_GAME = 1;

	public const int FLAG_BEFORE_BATTLE_ONLY = 2;

	public string text { get; private set; }

	public int rate { get; private set; }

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
