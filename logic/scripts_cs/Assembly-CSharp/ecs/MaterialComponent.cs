using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MaterialComponent : IComponent
{
	[Bytes(2, 4)]
	public int dataId;

	public MaterialData data => null;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
