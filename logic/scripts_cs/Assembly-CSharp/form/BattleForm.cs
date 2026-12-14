using ecs;
using java.util;
using kairo.unity.ecs;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;
using model.battle;
using model.conquest;

namespace form;

public class BattleForm : MyFormBase
{
	private World world_;

	private int frame_;

	private int blurFrame_;

	private BossConquest conquest_;

	private Offscreen offscreen_;

	private Image.Format offscreenImageFormat_;

	public static int VIEW_X;

	public static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	private const int PINCH_SACLE_PADDING = 40;

	public const int PINCH_SCALE_MIN_PRIORITY_DRAWING = 45;

	public const int PINCH_SCALE_MIN_PRIORITY_PERFORMANCE = 85;

	private const int PinchScaleHideFrame = 40;

	public int scale_;

	private int pinchScaleValue_;

	private int pinchScaleFrame_;

	private bool isPinch_;

	public int scaleMin_;

	private int zoomOutScale_;

	private Vector3D touchCameraSpeed_;

	private Vector3D touchCameraDecimal_;

	private Vector<int[]> touchCameraPoint_;

	private bool touchDragCamera_;

	private bool touchBuildDrag_;

	private bool dragged_;

	private bool isBuildTrack_;

	private int buildDownX_;

	private int buildDownY_;

	private bool buildLock_;

	private int touchBuildDragFrame_;

	private bool touchSkip_;

	private bool touchCursorRevision_;

	public const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	public int cursorHideWait_;

	private Pos oldCursorPos_;

	private TeamMember[] members_;

	private BattleSystem battleSystem_;

	private static bool isPvP_;

	private static bool isGuerrilla_;

	private bool isCapturing_;

	private int captureStep_;

	private int[] getScaleRange_tmp;

	public override string ToString()
	{
		return null;
	}

	public BattleForm()
		: base(0)
	{
	}

	public static BattleForm CreateBossBattle(World world, BossConquest conquest, bool guerrilla = false)
	{
		return null;
	}

	public static BattleForm CreatePvPBattle(World world, TeamMember ownMember, TeamMember opponentMember)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public void CaptureMode()
	{
	}

	private void FinishCapture()
	{
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	public void PlayBgm()
	{
	}

	public override void Draw(Graphics g)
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

	private void DrawOffscreen(Graphics g, int x, int y)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private void SetScale(int scale)
	{
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	public void SetScaleMin(int scale)
	{
	}

	public override int GetGameWidth()
	{
		return 0;
	}

	public override int GetGameHeight()
	{
		return 0;
	}

	private void UpdateBlur()
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void SetCursor(int x, int y)
	{
	}

	public void SetCameraPosition(int x, int y)
	{
	}
}
