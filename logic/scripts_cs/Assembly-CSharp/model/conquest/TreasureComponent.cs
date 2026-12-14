using data;
using java.io;
using kairo.unity.util;

namespace model.conquest;

public class TreasureComponent : IComponent, ISerializable
{
	public int dataId { get; set; }

	public int distanceRate { get; set; }

	public ComponentType type => ComponentType.Battler;

	public TreasureData data => null;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
