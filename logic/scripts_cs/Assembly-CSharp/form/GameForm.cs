using UnityStandardAssets.ImageEffects;
using java.util;
using kairo.unity.ecs;
using kairo.unity.form;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class GameForm : MyFormBase
{
	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_BUILD_ROAD = 2;

	public const int STATE_DESTRUCT = 3;

	public const int STATE_REPLACE = 4;

	public const int STATE_LAND_PLACE = 5;

	public const int STATE_DISPATCH = 6;

	public const int STATE_CAPTURE = 7;

	public const int STATE_CAPTURE_EXE = 8;

	public const int STATE_CAMERA_SCROLL = 9;

	public int state_;

	private static readonly int[][] softLabels_;

	private const int DLGID_TESTLIMIT = 100;

	private const int DLGID_GET_TIME_FAILED = 99;

	private const int DLGID_STOCK_DOWN = 98;

	private const int DLGID_SITE_BANNER = 97;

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

	private static Offscreen offscreen_;

	private bool isUpdateStaticRender_;

	private int oldWidth_;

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

	public const int TIME_ZONE_COLOR_MAP = 0;

	public const int TIME_ZONE_COLOR_BG = 1;

	public const int TIME_ZONE_COLOR_END = 2;

	public int[] timeZoneColors_;

	public bool autoSave_;

	public World world_;

	public UnityStandardAssets.ImageEffects.Blur blur_;

	private int loopCounter_;

	private int frame_;

	private int wait_;

	private int errFunc_;

	private int errLine_;

	private int backScroll_;

	private Image.Format offscreenImageFormat_;

	private Vector<FormBase> delayForms_;

	private bool oldActive_;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal Vector<int[]> touchCameraPoint_;

	internal bool touchDragCamera_;

	internal bool touchBuildDrag_;

	private bool touchButton_;

	private long nextTime_;

	private int fpsCount_;

	private int skipFps_;

	private int fpsAveFocus_;

	private int[] fpsAve_;

	private bool frameSkip_;

	private int aveFps_;

	private int skipCount_;

	private int frameSkipCount_;

	private int[] frameSkipList_;

	private static bool firstServerConnect_;

	private static bool enableTouchEvent_;

	private int autoSaveDispTime_;

	private const int AUTO_SAVE_DISP_TIME = 5;

	private bool dragged_;

	private long dragStartTimeMillis_;

	public const int CAPTURE_MODE_NORMAL = 0;

	public const int CAPTURE_MODE_HIGHSCORE = 1;

	private bool captured_;

	private int oldDrawLevel_;

	private bool isSharing_;

	private int captureStep_;

	private int shopItemId_;

	private int captureMode_;

	private int[] getScaleRange_tmp;

	public static Image img_;

	private static long TapTimer;

	public int camX_ { get; private set; }

	public int camY_ { get; private set; }

	public bool WasCursorMoved { get; private set; }

	public override string ToString()
	{
		return null;
	}

	public GameForm()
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

	private void ExecDelayEvent()
	{
	}

	public void SetCursor(int x, int y)
	{
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	public bool MoveCursor()
	{
		return false;
	}

	public bool MoveCursor(bool key)
	{
		return false;
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	public void PlayBgm()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void DrawCaptureButton(Graphics g)
	{
	}

	private void DrawOffscreen(Graphics g)
	{
	}

	private void DrawOverlayTopAlpha(Graphics g)
	{
	}

	private void DrawPopup(Graphics g)
	{
	}

	private void DrawReturnTownPopup(Graphics g)
	{
	}

	private void DrawDebugInfo(Graphics g)
	{
	}

	public void DrawAutoSave(Graphics g)
	{
	}

	private void DrawPinchScaleForDebug(Graphics g)
	{
	}

	private void DrawDragSpeedForDebug(Graphics g)
	{
	}

	public void UpdateStaticRender()
	{
	}

	private void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public void SetRenderTextureFormat(Image.Format format)
	{
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool FirstServerConnect()
	{
		return false;
	}

	private bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void UpdateNotifyValue()
	{
	}

	private void ActiveForm()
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

	private void DisposeOffscreen()
	{
	}

	public void ChangeState(int state)
	{
	}

	private void PreChangeState()
	{
	}

	private void ChangedState()
	{
	}

	public void SetStateSoftLabel(int state)
	{
	}

	public void ResetOffscreen()
	{
	}

	private void InitOffscreen()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public static void SetTouchEnable(bool val)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void SetCameraPosition(int x, int y)
	{
	}

	public void CaptureMode(bool captureDirectly = false, bool sharing = true, int shopItemId = -1, int mode = 0)
	{
	}

	private void FinishCapture()
	{
	}

	public bool IsCaptureState()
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

	public void SetZoomOutScale(int scale)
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

	public int GetViewOffsetX()
	{
		return 0;
	}

	public int GetViewOffsetY()
	{
		return 0;
	}

	public void InitFpsBoost()
	{
	}

	public int GetFpsSkipNum()
	{
		return 0;
	}

	public bool CheckFpsBoost()
	{
		return false;
	}

	public void EnableOffscreen()
	{
	}

	public void DisableOffscreen()
	{
	}

	private void DebugCodeExe()
	{
	}
}
