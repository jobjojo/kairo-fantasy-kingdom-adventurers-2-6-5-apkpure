using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class ShortcutSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable
{
	private const int BUTTON_TYPE_TOGGLE_SHOW_HIDE = 0;

	private const int BUTTON_TYPE_TOWN = 1;

	private const int BUTTON_TYPE_DISPATCH = 2;

	private const int BUTTON_TYPE_DUNGEON = 3;

	private const int BUTTON_TYPE_END = 4;

	private const int BUTTON_WIDTH = 22;

	private const int BUTTON_HEIGHT = 22;

	private const int SLIDE_FRAME_LENGTH = 5;

	private InfoSystem infoSystem_;

	private TownSystem townSystem_;

	private DispatchSystem dispatchSystem_;

	private EnemyBaseSystem enemyBaseSystem_;

	private SurveySystem surveySystem_;

	private int townIndex_;

	private int dispatchIndex_;

	private int dungeonIndex_;

	private int frame_;

	private static bool showsButtons => false;

	private bool isSliding => false;

	public ShortcutSystem(World world)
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

	private void ToggleShowHide()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawButton(Graphics g, int type, int x, int y)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	private int GetButtonOffsetY(int type)
	{
		return 0;
	}

	private int GetButtonSebFrame(int type)
	{
		return 0;
	}

	private int GetButtonSebLayer(int type)
	{
		return 0;
	}

	private int GetTargetsNum(int type)
	{
		return 0;
	}
}
