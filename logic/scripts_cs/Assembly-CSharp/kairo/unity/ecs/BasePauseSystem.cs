using kairo.unity.attribute;

namespace kairo.unity.ecs;

[NotSerialized]
public class BasePauseSystem : BaseSystem
{
	public BasePauseSystem(World world)
		: base(null)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}
}
