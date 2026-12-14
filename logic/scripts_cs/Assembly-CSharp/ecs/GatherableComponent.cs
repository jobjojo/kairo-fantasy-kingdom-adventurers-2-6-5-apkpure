using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class GatherableComponent : IComponent
{
	public Entity carrier;

	public int lifeFrame;

	[NotSerialized]
	public Entity town;

	public bool isFree => false;

	public bool isBusy => false;

	public void Cancel(Entity e = null)
	{
	}

	public bool Reserve(Entity e)
	{
		return false;
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
