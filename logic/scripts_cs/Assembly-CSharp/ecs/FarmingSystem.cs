using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class FarmingSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private const int MAX_WORKERS = 3;

	private int frame_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> priorityResidents_;

	public FarmingSystem(World world)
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

	private List<Entity> CreatePriorityResidents()
	{
		return null;
	}

	private void SearchAndFarm()
	{
	}

	public static void AttachWorker(Entity chipEntity, Entity workerEntity)
	{
	}

	public static void DetachWorker(Entity chipEntity, Entity workerEntity)
	{
	}

	private static bool IsAvailableFarm(Entity e)
	{
		return false;
	}

	public IEnumerable<Entity> SearchAvailableFarms(Entity town)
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
