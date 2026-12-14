using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

public class CursorRenderSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	[NotSerialized]
	private Vector2D<int> lastCursorPos_;

	[NotSerialized]
	public Entity focus_;

	[NotSerialized]
	public bool trackingFocus_;

	[NotSerialized]
	private int focusWait_;

	[NotSerialized]
	public Entity catchHuman_;

	public CursorRenderSystem(World world)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public void HideCursor()
	{
	}

	private void OnCameraTouchDown(Vector2D<int> touchPos)
	{
	}

	private void OnCameraTouchClick(Vector2D<int> touchPos)
	{
	}

	private Entity GetHuman(int x, int y)
	{
		return null;
	}

	public void StartCatch(Entity human)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
