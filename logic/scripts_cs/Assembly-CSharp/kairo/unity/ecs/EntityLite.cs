namespace kairo.unity.ecs;

public abstract class EntityLite : Entity
{
	internal EntityLite(long id, World world)
		: base(0L, null)
	{
	}

	internal EntityLite(World world)
		: base(0L, null)
	{
	}

	protected abstract bool SetComponent(int componentType, IComponent component);
}
