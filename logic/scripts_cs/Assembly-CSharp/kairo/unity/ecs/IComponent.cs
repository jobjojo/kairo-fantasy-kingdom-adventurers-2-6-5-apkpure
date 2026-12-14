using java.io;

namespace kairo.unity.ecs;

public abstract class IComponent
{
	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public virtual void SerializeExtra(OutputStream stream)
	{
	}

	public virtual void DeserializeExtra(InputStream stream)
	{
	}

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnDeserialized()
	{
	}
}
