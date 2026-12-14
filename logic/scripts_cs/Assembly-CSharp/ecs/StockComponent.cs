using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class StockComponent : IComponent
{
	[Bytes(2, 4)]
	public int num;

	[Bytes(1, 4)]
	public int anchor;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
