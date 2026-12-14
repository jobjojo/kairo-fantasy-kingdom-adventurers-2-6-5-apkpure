using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class MenuSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	private const int MENU_GROW = 1;

	private const int MENU_SHOP = 2;

	private const int MENU_RESEARCH = 3;

	private const int MENU_DISPATCH = 4;

	private const int MENU_BUILD = 5;

	private const int MENU_MENU = 6;

	private const int MENU_LIST = 7;

	private const int MENU_KINGDOM = 8;

	private const int MENU_EMPTY = 9;

	public static readonly int[][] MENUS;

	public static readonly int[] MENU_STATES;

	private Entity[] menuList;

	private bool drawEnable;

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private int[] announceArray_;

	private bool[] menuNew_;

	public MenuSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public void ResetMenu(World world)
	{
	}

	public static int IndexOf(int menu)
	{
		return 0;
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

	public void DrawMenuOff()
	{
	}

	public void DrawMenuOn()
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	private void OnScreenOrientate(int orientation)
	{
	}

	private Entity GetMenu(int menu)
	{
		return null;
	}

	public Pos GetMenuPos(int index)
	{
		return default;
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
