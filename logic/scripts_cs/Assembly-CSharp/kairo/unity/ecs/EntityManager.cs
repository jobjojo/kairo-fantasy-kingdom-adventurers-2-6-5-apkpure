using System.Collections.Generic;
using java.io;

namespace kairo.unity.ecs;

public class EntityManager
{
	protected int componentTypesCount_;

	private long createdEntitesNum_;

	private Dictionary<long, Entity> entities_;

	private Dictionary<IFilter, Subset> subsets_;

	protected Entity[] serializationEntities_;

	protected World world_;

	public int componentTypesCount => 0;

	public int entitiesCount => 0;

	public int subsetsCount => 0;

	public ICollection<Entity> entities => null;

	public long createdEntitesNum => 0L;

	public EntityManager(int componentTypesCount, World world)
	{
	}

	public Entity CreateEntity(int type = 0, bool isDraft = false)
	{
		return null;
	}

	protected virtual Entity Create(int type, long id)
	{
		return null;
	}

	public bool IsNullOrDestroyed(long id)
	{
		return false;
	}

	public void DestroyEntity(Entity entity)
	{
	}

	public void DestroyEntity(long id)
	{
	}

	public void DestroyAllEntities()
	{
	}

	public void DestroyEntities(IEnumerable<Entity> entities, Entity exclude = null)
	{
	}

	private void AddEntity(Entity entity, bool isDraft)
	{
	}

	private void OnEntityComponentAdded(Entity entity, int componentType, IComponent component)
	{
	}

	private void OnEntityComponentRemoved(Entity entity, int componentType, IComponent component)
	{
	}

	private void OnEntityComponentChanged(Entity entity, int componentType, IComponent oldComponent, IComponent newComponent)
	{
	}

	public Subset GetSubSet(IFilter filter)
	{
		return null;
	}

	public Subset GetSubSet(int componentType)
	{
		return null;
	}

	public Entity GetEntity(long id)
	{
		return null;
	}

	public void UpdateSerializationEntities()
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	protected virtual void OnBeforeSerialize()
	{
	}

	protected virtual void OnAfterDeserialize()
	{
	}

	protected virtual void OnEntityDestroyed(Entity e)
	{
	}

	public void PrintSubsets()
	{
	}
}
