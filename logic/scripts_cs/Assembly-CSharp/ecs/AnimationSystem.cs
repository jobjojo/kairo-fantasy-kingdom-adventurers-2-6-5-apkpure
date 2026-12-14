using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class AnimationSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private ResourceManager[] resourceManagers_;

	public AnimationSystem(World world)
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
