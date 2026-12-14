using java.io;
using kairo.unity.attribute;

namespace kairo.unity.ecs;

[NotSerialized]
public abstract class BaseIntervalSystem : BaseSystem, IUpdateSystem, ISystem
{
	private int frame_;

	protected abstract int interval { get; }

	public BaseIntervalSystem(World world)
		: base(null)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public abstract void Update(int frameCount);

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
