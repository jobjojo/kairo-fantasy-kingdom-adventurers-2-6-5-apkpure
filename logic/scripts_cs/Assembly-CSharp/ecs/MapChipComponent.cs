using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MapChipComponent : IComponent
{
	[Bytes(2, 4)]
	public int dataId;

	[NotSerialized]
	public long[] visitingHumanIds_;

	public MapChipData data => null;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
