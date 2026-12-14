using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class RotateSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	[NotSerialized]
	private Subset subset_;

	public RotateSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
