using java.io;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class StatusRenderSystem : BaseSystem, IInitSystem, ISystem, IDrawSystem, IDrawable
{
	public const int STATUS_BAR_WIDTH = 128;

	public const int STATUS_BAR_HEIGHT = 50;

	public StatusRenderSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	private static void DrawStatus(Graphics g, int value, int max, int x, int y, int offsetX = 0)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
