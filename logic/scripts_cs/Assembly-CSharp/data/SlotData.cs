using java.io;

namespace data;

public class SlotData : BaseData
{
	private static int uniqueId_;

	public const int FLAG_INIT_MISS = 1;

	public string name { get; private set; }

	public int type { get; private set; }

	public int rate { get; private set; }

	public int[][] execScript { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public string GetSlotTitle()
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
