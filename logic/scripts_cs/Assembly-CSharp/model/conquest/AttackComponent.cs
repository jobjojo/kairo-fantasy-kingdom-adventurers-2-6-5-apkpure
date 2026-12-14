using java.io;
using kairo.unity.util;

namespace model.conquest;

public class AttackComponent : IComponent, ISerializable
{
	public GameObject target { get; set; }

	public ComponentType type => ComponentType.Battler;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
