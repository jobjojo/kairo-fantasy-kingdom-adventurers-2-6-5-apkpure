using java.io;

namespace data;

public class ExchangeData : BaseData
{
	public const int CATEOGRY_WEAPON = 0;

	public const int CATEOGRY_SHIELD = 1;

	public const int CATEOGRY_BODY = 2;

	public const int CATEOGRY_HEAD = 3;

	public const int CATEOGRY_ACCESSORY = 4;

	public const int FLAG_INIT_FIND = 1;

	private int exchangedCount_;

	private static int uniqueId_;

	public int exchangedCount => 0;

	public int requiredNum => 0;

	public int category { get; private set; }

	public int srcEquipId { get; private set; }

	public int dstEquipId { get; private set; }

	public int initRequiredNum { get; private set; }

	public int requiredNumRisingNum { get; private set; }

	public override void NewGame()
	{
	}

	public void AddExchangedCount(int count)
	{
	}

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
