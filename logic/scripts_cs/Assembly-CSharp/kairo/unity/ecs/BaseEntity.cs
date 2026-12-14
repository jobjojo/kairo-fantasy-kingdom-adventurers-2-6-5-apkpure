using java.io;

namespace kairo.unity.ecs;

public class BaseEntity : Entity
{
	private IComponent[] components_;

	public override int type => 0;

	internal BaseEntity(long id, int componentTypesCount, World world)
		: base(0L, null)
	{
	}

	internal BaseEntity(World world)
		: base(0L, null)
	{
	}

	public override Entity Add(int componentType, IComponent component)
	{
		return null;
	}

	public override Entity RemoveAll()
	{
		return null;
	}

	public override Entity Remove(int componentType)
	{
		return null;
	}

	public override Entity Change(int componentType, IComponent newComponent)
	{
		return null;
	}

	public override bool Contains(int componentType)
	{
		return false;
	}

	public override bool ContainsAll(params int[] componentTypes)
	{
		return false;
	}

	public override bool ContainsAny(params int[] componentTypes)
	{
		return false;
	}

	public override IComponent GetComponent(int componentType)
	{
		return null;
	}

	protected override void CopyComponents(Entity clone, Entity entity)
	{
	}

	public override void SerializeComponents(OutputStream stream)
	{
	}

	public override void DeserializeComponents(InputStream stream)
	{
	}

	public override void OnDeserializedComponents()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
