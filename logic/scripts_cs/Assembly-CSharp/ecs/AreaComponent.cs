using data;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class AreaComponent : IComponent
{
	public int dataId;

	public int state;

	public long powId;

	public AreaData data => null;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
