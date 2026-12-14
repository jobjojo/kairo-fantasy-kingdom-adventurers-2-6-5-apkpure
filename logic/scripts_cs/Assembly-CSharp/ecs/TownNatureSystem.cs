using System.Collections.Generic;
using ext.util;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class TownNatureSystem : BaseSystem, IInitSystem, ISystem
{
	[NotSerialized]
	private readonly Dictionary<int, HashSet<Entity>> townNatureTable_;

	public TownNatureSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void OnAddTownArea(TownArea area)
	{
	}

	private void OnRemoveTownArea(TownArea area)
	{
	}

	private void OnChangeMapChip(object[] objs)
	{
	}

	private void OnChangeMapChips(object[] objs)
	{
	}

	private void OnGrowNature(Entity e)
	{
	}

	private void OnEntityDestroyed(EntityDestroyedEventArgs args)
	{
	}

	public IEnumerable<Entity> EnumerateNaturesInTown(Entity town)
	{
		return null;
	}

	private void AddNaturesInRect(int townId, Rect rect)
	{
	}

	private void RemoveNaturesInRect(int townId, Rect rect)
	{
	}

	private bool AddNature(int townId, Entity e)
	{
		return false;
	}

	private bool RemoveNature(int townId, Entity e)
	{
		return false;
	}

	private static bool CanAddNature(Entity e)
	{
		return false;
	}
}
