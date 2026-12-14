using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class AnimationComponent : IComponent
{
	[Bytes(1, 4)]
	public int rate;

	[Bytes(2, 4)]
	public int backupBehavior;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
