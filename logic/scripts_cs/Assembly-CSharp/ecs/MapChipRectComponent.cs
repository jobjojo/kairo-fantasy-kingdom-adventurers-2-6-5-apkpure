using ext.util;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MapChipRectComponent : IComponent
{
	[Bytes(2, 4)]
	public int xi;

	[Bytes(2, 4)]
	public int yi;

	[Bytes(2, 4)]
	public int width;

	[Bytes(2, 4)]
	public int height;

	public Rect ToRect()
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
