using java.io;
using kairo.unity.type;
using kairo.unity.util;

namespace model.conquest;

public class ProjectileComponent : IComponent, ISerializable
{
	public Point start { get; set; }

	public Point end { get; set; }

	public int speed { get; set; }

	public int maxFrame { get; set; }

	public int maxHeight { get; set; }

	public int frame { get; set; }

	public int angle { get; set; }

	public GameObject parent { get; set; }

	public ComponentType type => ComponentType.Battler;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
