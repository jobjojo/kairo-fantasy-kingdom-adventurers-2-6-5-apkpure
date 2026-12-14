using java.io;
using kairo.unity.ecs;

namespace ecs;

public class SpeedComponent : IComponent
{
	public float vx;

	public float vy;

	public float vz;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
