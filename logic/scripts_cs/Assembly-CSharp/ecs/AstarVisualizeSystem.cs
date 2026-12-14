using java.io;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class AstarVisualizeSystem : BaseSystem, IDynamicDrawSystem, IDrawable
{
	public AstarVisualizeSystem(World world)
		: base(null)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
