using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class GrowSystem : BaseIntervalSystem, IInitSystem, ISystem, IPausable
{
	public const int MAX_RATE = 40;

	public static readonly int[] NATURE_GROWABLE_CATEGORIES;

	private int farmFrame_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private IList<Entity>[] allChipLists_;

	[NotSerialized]
	private IList<Entity>[] territoryChipLists_;

	[NotSerialized]
	private IList<Entity>[] territoryEmptyChipLists_;

	[NotSerialized]
	private IList<Entity>[] territoryPlacedChipLists_;

	protected override int interval => 0;

	public List<IList<Entity>> territoryEmptyChipList => null;

	public GrowSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public int GetAllChipNum(int index)
	{
		return 0;
	}

	public int GetTerritoryChipNum(int index)
	{
		return 0;
	}

	public int GetTerritoryEmptyChipNum(int index)
	{
		return 0;
	}

	public int GetTerritoryPlacedChipNum(int index)
	{
		return 0;
	}

	public int GetTerritoryPlacedRate(int index)
	{
		return 0;
	}

	public int GetTerritoryMaxPlacableRate(int index)
	{
		return 0;
	}

	public int GetTerritoryMaxPlacableChipNum(int index)
	{
		return 0;
	}

	public override void Update(int frameCount)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	private void OnChangeMapChip(object[] objs)
	{
	}

	private void OnChangeMapChips(object[] objs)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructedMapChips(IEnumerable<Vector2D<int>> range)
	{
	}

	private void OnToTerritory(Entity chip)
	{
	}

	private int GetCategoryIndex(int category)
	{
		return 0;
	}

	private bool CheckNatureGrowable(Entity chip)
	{
		return false;
	}

	private bool HasNature(Entity chip)
	{
		return false;
	}

	private bool IsNature(Entity e)
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
