using java.io;
using kairo.unity.ecs;

namespace ecs;

public class MiningComponent : IComponent
{
	public long lastUpdateTimeMillis;

	public long lastCollectTimeMillis;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
