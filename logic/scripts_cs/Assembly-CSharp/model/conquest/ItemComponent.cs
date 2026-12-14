using java.io;
using kairo.unity.util;

namespace model.conquest;

public class ItemComponent : IComponent, ISerializable
{
	public ComponentType type => ComponentType.Battler;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
