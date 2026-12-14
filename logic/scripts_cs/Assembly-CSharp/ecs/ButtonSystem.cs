using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class ButtonSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	[NotSerialized]
	private Subset subset_;

	public ButtonSystem(World world)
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

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawButtons(Graphics g, bool dynamic)
	{
	}

	private void OnTouchEvent(TouchEvent e)
	{
	}

	public static void DrawButton(Graphics g, int x, int y, int resId, int sebId, int frame, int value, int anchor, bool dynamic, TouchOption option = null)
	{
	}

	public static void DrawButton(Graphics g, int id, int x, int y, int resId, int sebId, int frame, int value, int anchor, bool dynamic, TouchOption option = null)
	{
	}

	public static void DrawGameButton(Graphics g, int x, int y, int sebId, int frame, int buttonId, bool enabled, params int[] args)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
