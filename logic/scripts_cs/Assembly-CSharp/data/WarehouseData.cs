using java.io;

namespace data;

public class WarehouseData : BaseData
{
	private static int uniqueId_;

	public const int DATA_STRUCTURE_VALUE = 0;

	public const int DATA_STRUCTURE_LIST = 1;

	public const int FLAG_DISPLAY_STOCK = 1;

	public const int FLAG_HIDE_CONTENTS = 2;

	public int materialType { get; private set; }

	public int dataStructure { get; private set; }

	public int capacity { get; private set; }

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
