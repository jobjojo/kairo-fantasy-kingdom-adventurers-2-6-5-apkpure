using java.io;
using kairo.unity.ecs;

namespace ecs;

public class PositionComponent : IComponent
{
	public float x;

	public float y;

	public float z;

	public float offsetX;

	public float offsetY;

	public float offsetZ;

	public Entity parent;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
