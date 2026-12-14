using ecs;
using ext.util;
using kairo.unity.ecs;
using kairo.unity.graphics;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class ExpeditionBattleForm : MyFormBase
{
	private static int VIEW_X;

	private static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	public const int SCALE = 50;

	public const int JOB_BUTTON_WIDTH = 38;

	public const int JOB_BUTTON_HEIGHT = 38;

	private World world_;

	private ExpeditionBattleSystem expeditionBattleSystem_;

	private Offscreen offscreen_;

	private Pos oldCursorPos_;

	private int loopCounter_;

	private int scale_;

	private int select_;

	private ScrollList scrollList_;

	public static ExpeditionBattleForm Create()
	{
		return null;
	}

	private ExpeditionBattleForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void DrawOffscreen(Graphics g)
	{
	}

	private void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override int GetGameWidth()
	{
		return 0;
	}

	public override int GetGameHeight()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
