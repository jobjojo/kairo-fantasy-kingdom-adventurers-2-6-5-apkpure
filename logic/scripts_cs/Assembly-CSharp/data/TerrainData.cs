using java.io;

namespace data;

public class TerrainData : BaseData
{
	private static int uniqueId_;

	public const int CATEGORY_TERRAIN = 0;

	public const int CATEGORY_NATURE = 1;

	public const int CATEGORY_DANGEON = 2;

	public const int CATEGORY_LOG_BRIDGE = 3;

	public const int FLAG_ANIMATION = 1;

	public const int FLAG_GROW_NATURE = 2;

	public const int FLAG_HUMAN = 4;

	public static TerrainData nullData;

	public int type { get; private set; }

	public int category { get; private set; }

	public int natureId { get; private set; }

	public int natureGroupId { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int seb { get; private set; }

	public int frame { get; private set; }

	public int res2 { get; private set; }

	public int shoesImg { get; private set; }

	public int dataId { get; private set; }

	public int weaponId { get; private set; }

	public int[] materialPoints { get; private set; }

	public int monsterGroupId { get; private set; }

	public int dropGroupId { get; private set; }

	public int materialDropRate { get; private set; }

	public int itemDropRate { get; private set; }

	public int minDropNum { get; private set; }

	public int maxDropNum { get; private set; }

	public int hp { get; private set; }

	public int appearRate { get; private set; }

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
