using java.io;
using kairo.unity.ecs;

namespace ecs;

public class CameraComponent : IComponent
{
	public int angle;

	public int scale;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
