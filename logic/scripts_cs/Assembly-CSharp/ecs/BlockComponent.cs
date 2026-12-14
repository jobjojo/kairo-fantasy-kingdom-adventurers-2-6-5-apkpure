using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class BlockComponent : IComponent
{
	public int townId;

	public List<Entity> entities;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
