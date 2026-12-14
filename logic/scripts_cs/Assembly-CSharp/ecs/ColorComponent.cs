using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ColorComponent : IComponent
{
	[NotSerialized]
	public int r;

	[NotSerialized]
	public int g;

	[NotSerialized]
	public int b;

	[NotSerialized]
	public int a;

	public void Set(int r, int g, int b, int a = 255)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
