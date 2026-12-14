using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class ProjectileComponent : IComponent
{
	public Vector3 start;

	public Vector3 end;

	[Bytes(2, 4)]
	public int speed;

	[Bytes(2, 4)]
	public int maxHeight;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int maxFrame;

	public Entity parent;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
