using java.io;

namespace data;

public class MaterialData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_GRASS = 1;

	public const int TYPE_WOOD = 2;

	public const int TYPE_STONE = 3;

	public const int TYPE_IRON = 4;

	public const int TYPE_MAGIC_STONE = 5;

	public const int TYPE_STAMINA = 6;

	public const int TYPE_TREASURE = 7;

	public const int TYPE_ITEM = 8;

	public const int TYPE_EGG = 9;

	public string name { get; private set; }

	public int type { get; private set; }

	public int res { get; private set; }

	public int[] imgs { get; private set; }

	public int seb { get; private set; }

	public int groupId { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public int GetDropImgId()
	{
		return 0;
	}

	public int GetWarehouseImgId()
	{
		return 0;
	}

	public int GetParamId()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
