using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class AnimalSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private HashSet<Entity> feeds_;

	private HashSet<Entity> wildAnimals_;

	private HashSet<Entity> keptAnimals_;

	private HashSet<Entity> pastures_;

	private readonly List<Entity> removalAnimals_;

	private int loopCounter_;

	public AnimalSystem(World world)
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

	public Entity GenerateAnimal(int xi, int yi, Entity feed, bool forZoo)
	{
		return null;
	}

	private void GenerateAnimalsFromAllFeeds()
	{
	}

	public Entity SearchFeedWithAnimals(bool forZoo)
	{
		return null;
	}

	public Entity GetNearestAnimal(int xi, int yi, bool forZoo)
	{
		return null;
	}

	public void CaptureAnimal(Entity animal)
	{
	}

	public void KeepAnimal(Entity animal)
	{
	}

	public void RemoveKeptAnimal(Entity animal)
	{
	}

	public bool IsKept(Entity animal)
	{
		return false;
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnMonsterDown(Entity entity, Entity attacker)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}
}
