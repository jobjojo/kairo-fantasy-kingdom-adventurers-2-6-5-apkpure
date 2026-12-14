using java.io;
using kairo.unity.util;

namespace model.conquest;

public class AnimationComponent : IComponent, ISerializable
{
	public int sebId { get; set; }

	public int resSetType { get; set; }

	public ComponentType type => ComponentType.Battler;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
