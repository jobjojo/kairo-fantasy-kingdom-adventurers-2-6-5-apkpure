using kairo.unity.ecs;

namespace ecs;

public class MyEntityManager : EntityManager
{
	public MyEntityManager(int componentTypesCount, World world)
		: base(0, null)
	{
	}

	protected override Entity Create(int type, long id)
	{
		return null;
	}

	protected override void OnBeforeSerialize()
	{
	}

	protected override void OnEntityDestroyed(Entity e)
	{
	}
}
