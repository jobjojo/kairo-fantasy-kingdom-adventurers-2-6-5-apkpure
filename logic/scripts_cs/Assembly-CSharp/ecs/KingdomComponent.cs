using java.io;
using kairo.unity.ecs;

namespace ecs;

public class KingdomComponent : IComponent
{
	public int peaceRate;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
