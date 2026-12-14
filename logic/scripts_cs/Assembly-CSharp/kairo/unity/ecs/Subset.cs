using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace kairo.unity.ecs;

public class Subset
{
	public delegate void EntityAddedEvent(Entity entity, int componentType, IComponent component);

	public delegate void EntityRemovedEvent(Entity entity, int componentType, IComponent component);

	public delegate void EntityComponentChangedEvent(Entity entity, int componentType, IComponent oldComponent, IComponent newComponent);

	[CompilerGenerated]
	private EntityAddedEvent m_OnEntityAdded;

	[CompilerGenerated]
	private EntityRemovedEvent m_OnEntityRemoved;

	[CompilerGenerated]
	private EntityComponentChangedEvent m_OnEntityComponentChanged;

	private IFilter filter_;

	private HashSet<Entity> entities_;

	private Entity[] entitiesCache_;

	private bool dirty_;

	public int count => 0;

	public HashSet<Entity> entities => null;

	public Entity entity => null;

	public event EntityAddedEvent OnEntityAdded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event EntityRemovedEvent OnEntityRemoved
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event EntityComponentChangedEvent OnEntityComponentChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public Subset(IFilter filter)
	{
	}

	public bool Add(Entity entity)
	{
		return false;
	}

	public bool Add(Entity entity, int componentType, IComponent component)
	{
		return false;
	}

	public void Remove(Entity entity, int componentType, IComponent component)
	{
	}

	public void ChangeComponent(Entity entity, int componentType, IComponent oldComponent, IComponent newComponent)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
