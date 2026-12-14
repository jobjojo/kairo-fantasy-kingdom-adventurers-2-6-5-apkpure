using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class CoinSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	[NotSerialized]
	private Dictionary<int, Dictionary<ItemData.CoinType, HashSet<Entity>>> townCoinBoxTable_;

	[NotSerialized]
	private int loopCounter_;

	public CoinSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void AddCoinBoxToSet(Entity coinBox)
	{
	}

	private void RemoveCoinBoxFromSet(Entity coinBox)
	{
	}

	public static void AddDeposit(Entity coinBox, ItemData itemData, int value)
	{
	}

	public static void SubDeposit(Entity coinBox, ItemData itemData, int value)
	{
	}

	public int AddDepositToTown(Entity town, ItemData itemData, int value)
	{
		return 0;
	}

	public bool SubDepositFromTown(Entity town, ItemData itemData, int value)
	{
		return false;
	}

	public IEnumerable<Entity> SearchCoinBoxes(Entity town, ItemData.CoinType coinType)
	{
		return null;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void OnPlacedMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnProjectileImpact(Entity e)
	{
	}

	private bool IsCorrectCoinBox(Entity e, ItemData.CoinType? coinType)
	{
		return false;
	}

	private static bool IsCoinBox(Entity e)
	{
		return false;
	}

	private static ItemData.CoinType? GetCoinType(MapChipData chipData)
	{
		return null;
	}

	private static ItemData.CoinType? GetCoinType(Entity coinBox)
	{
		return null;
	}

	public static int GetCoinParamId(MapChipData chipData)
	{
		return 0;
	}

	public static int GetCoinParamId(Entity coinBox)
	{
		return 0;
	}

	public static int GetDeposit(Entity coinBox)
	{
		return 0;
	}

	public bool CheckTownDeposit(Entity town, ItemData itemData, int value)
	{
		return false;
	}

	public int GetAllTownsDeposit(ItemData itemData)
	{
		return 0;
	}

	public int GetTownDeposit(Entity town, ItemData itemData)
	{
		return 0;
	}

	private Dictionary<ItemData.CoinType, HashSet<Entity>> CreateCoinBoxTable(Entity town)
	{
		return null;
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
