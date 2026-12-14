using System;
using System.Collections.Generic;
using form;
using java.util;
using kairo.unity.form;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace surface;

public class GameView : SurfaceBase
{
	internal static GameView instance_;

	internal IApplication app_;

	internal Canvas canvas_;

	internal TouchEffectManager effMan_;

	internal FormManager formMan_;

	internal static Image[] images_;

	internal static readonly string[] FILENAMES;

	internal static readonly int[] IMAGE_WIDTH;

	public const int TEX_LEFT_ARW = 0;

	public const int TEX_RIGHT_ARW = 1;

	public const int TEX_LEFT_ARW_L = 2;

	public const int TEX_RIGHT_ARW_L = 3;

	public const int TEX_MINUS = 4;

	public const int TEX_PLUS = 5;

	public const int TEX_MINUS_L = 6;

	public const int TEX_PLUS_L = 7;

	public const int TEX_MARKER_LEFT = 8;

	public const int TEX_MARKER_CENTER = 9;

	public const int TEX_MARKER_RIGHT = 10;

	public const int TEX_TRACK_BAR = 11;

	public const int TEX_NOTES = 12;

	public const int TEX_TOUCH = 13;

	public static readonly int[][] TEXTURES;

	internal const int T_IMG = 0;

	internal const int T_X = 1;

	internal const int T_Y = 2;

	internal const int T_U = 3;

	internal const int T_V = 4;

	internal const int T_W = 5;

	internal const int T_H = 6;

	internal Image render_;

	internal Graphics g_;

	public const int ID_TITLEMENU = 0;

	public const int ID_DLGPAGE = 1;

	public const int ID_DLGCMD = 2;

	public const int ID_DLGSEL = 3;

	public const int ID_DLGSEL2 = 4;

	public const int ID_KEYCLICK = 5;

	public const int ID_KEYPRESS = 6;

	public const int ID_KEYDOWN = 7;

	public const int ID_KEYUP = 8;

	public const int ID_MAINMENU = 9;

	public const int ID_SUBMENU = 10;

	public const int ID_LIST = 11;

	public const int ID_SLIST = 12;

	public const int ID_VSCROLLBAR = 13;

	public const int ID_VSCROLLBTN = 14;

	public const int ID_VSCROLLBAR2 = 15;

	public const int ID_VSCROLLBAR3 = 16;

	public const int ID_VSCROLLBAR4 = 17;

	public const int ID_UNMARKER = 18;

	public const int ID_CAMERA = 19;

	public const int ID_ARROW = 20;

	public const int ID_TRACKBAR = 21;

	public const int ID_PLUS = 22;

	public const int ID_MINUS = 23;

	public const int ID_OVER = 24;

	public const int ID_ARROWPRESS = 25;

	public const int ID_ARROWPRESS_L = 26;

	public const int ID_ARROWPRESS_R = 27;

	public const int ID_NOTES = 28;

	public const int ID_CARD = 29;

	public const int ID_TARGET = 30;

	public const int ID_TAB = 31;

	public const int ID_PLUS2 = 32;

	public const int ID_MINUS2 = 33;

	public const int ID_ENTER = 34;

	public const int ID_EXT_BUTTON = 35;

	public const int ID_DRUG_CLICK = 36;

	public const int ID_ARROW_UD = 37;

	public const int ID_ARROW_UD_PRESS = 38;

	public const int ID_BUTTON = 39;

	public const int ID_SCROLL_TOP = 40;

	public const int ID_SCROLL_BOTTOM = 41;

	public const int ID_BUTTON_PRESS = 42;

	public const int ID_LIST_REPEAT = 43;

	internal static int[][] TOUCHPARAMS;

	private const int TPARAM_LEFT = 0;

	private const int TPARAM_RIGHT = 1;

	private const int TPARAM_TOP = 2;

	private const int TPARAM_BOTTOM = 3;

	private const int TPARAM_COLLISION = 4;

	private const int TPARAM_SCREEN = 5;

	public const int VALUE_KEY = 65536;

	public const int VALUE_SELECT = 131072;

	public const int VALUE_SELMENU = 196608;

	public const int VALUE_SCROLL = 262144;

	public const int VALUE_BUILDCATEGORY = 327680;

	public const int VALUE_QUALITY = 393216;

	public const int VALUE_GAMESPEED = 458752;

	public const int VALUE_BGM_VOLUME = 524288;

	public const int VALUE_SE_VOLUME = 589824;

	public const int VALUE_CURRENCY = 655360;

	public const int VALUE_ORIENTATION = 720896;

	public const int VALUE_SELECT2 = 786432;

	public const int VALUE_ARMSSEL = 851968;

	public const int VALUE_PAGE = 917504;

	public const int VALUE_SELECTS = 983040;

	public const int VALUE_SELECT_1_2 = 1048576;

	public const int VALUE_CARD = 1114112;

	public const int VALUE_VIBRATION = 1179648;

	public const int VALUE_PLANEINFO_SUB_SELECT = 1245184;

	public const int VALUE_PLANEINFO_SUB_SCROLL = 1310720;

	public const int VALUE_SCROLL_SELECT = 1376256;

	public const int VALUE_FOCUS = 1441792;

	public const int VALUE_VISIBLE_FLOOR = 1507328;

	public const int VALUE_MINI_MENU_STATE = 1572864;

	public const int VALUE_MINI_MENU_SELECT = 1638400;

	public const int VALUE_PLATFORM_DIR = 1703936;

	public const int VALUE_PLATFORM_SELECT = 1769472;

	public const int VALUE_PRESENT = 1835008;

	public const int VALUE_SELECT3 = 1900544;

	public const int VALUE_BUTTON = 1966080;

	public const int VALUE_DRAW_WALL = 2031616;

	public const int VALUE_DRAW_FUKIDASHI_HUMAN = 2097152;

	public const int VALUE_DRAW_FUKIDASHI_BUILD = 2162688;

	public const int VALUE_DRAW_INFO = 2228224;

	public const int VALUE_RESOLUTION = 2293760;

	public const int VALUE_HUMAN_DRAW_CUT_RATE = 2359296;

	public const int VALUE_DRAW = 2424832;

	public const int VALUE_AUTO_SAVE = 2490368;

	public const int VALUE_EVENT_CUT = 2555904;

	public const int VALUE_MENU_BUTTON = 2621440;

	public const int VALUE_LAND_GIVE = 2686976;

	public const int VALUE_LAND_PLACE_ENTRANCE = 2752512;

	public const int VALUE_SUB_MENU_BUTTON = 2818048;

	public const int VALUE_1 = 2883584;

	public const int VALUE_RETURN_BUTTON = 2949120;

	public const int VALUE_RECRUIT_BUTTON = 3014656;

	public const int VALUE_ADD_RESIDENT_BUTTON = 3080192;

	public const int VALUE_POPUP_BAR_INFO_BUTTON = 3145728;

	public const int VALUE_POPUP_BAR_REPLACE_BUTTON = 3211264;

	public const int VALUE_POPUP_BAR_DESTRUCT_BUTTON = 3276800;

	public const int VALUE_MISSION_CANCEL_BUTTON = 3342336;

	public const int VALUE_HIGH_SPEED_MODE_BUTTON = 3407872;

	public const int VALUE_TOWN_ATTACK_NOTICE_BUTTON = 3473408;

	public const int VALUE_DRAW_NIGHT = 3538944;

	public const int VALUE_SCREEN = 3604480;

	public const int VALUE_ZOOM_OUT = 3670016;

	public const int VALUE_BONUS_BUTTON = 3735552;

	public const int VALUE_TUTORIAL_COMPLETE_BUTTON = 3801088;

	public const int VALUE_UI_BUTTON = 3866624;

	public const int VALUE_TUTORIAL_EXECUTE_BUTTON = 3932160;

	public const int VALUE_MISSION_COMPLETE = 3997696;

	public const int VALUE_DISPATCH_FLAG = 4063232;

	public const int VALUE_SCROLL2 = 4128768;

	public const int VALUE_GROW_SUB_MENU_BUTTON = 4194304;

	public const int VALUE_RESIDENT_LIST_SORT_ORDER_1 = 4259840;

	public const int VALUE_RESIDENT_LIST_SORT_ORDER_2 = 4325376;

	public const int VALUE_RESIDENT_LIST_SORT_ORDER_3 = 4390912;

	public const int VALUE_UNASSIGNED_LAND_DESTRUCT = 4915200;

	internal Font font_;

	internal long markComponentKey_;

	private int markComponentFrame_;

	private bool capture_;

	private string captureFile_;

	private int captureScale_;

	private string toastText_;

	private bool addScrollMargin_;

	private int notesFrame_;

	public long notesEffect_;

	private new Graphics graphics_;

	private const int DELAY_TOUCH_WITH_SEB = 0;

	private const int DELAY_TOUCH_WITH_AREA = 1;

	private Vector<object[]> delayTouches_;

	public const int KEYID_0 = 0;

	public const int KEYID_1 = 1;

	public const int KEYID_2 = 2;

	public const int KEYID_3 = 3;

	public const int KEYID_4 = 4;

	public const int KEYID_5 = 5;

	public const int KEYID_6 = 6;

	public const int KEYID_7 = 7;

	public const int KEYID_8 = 8;

	public const int KEYID_9 = 9;

	public const int KEYID_ASTERISK = 10;

	public const int KEYID_POUND = 11;

	public const int KEYID_LEFT = 16;

	public const int KEYID_UP = 17;

	public const int KEYID_RIGHT = 18;

	public const int KEYID_DOWN = 19;

	public const int KEYID_SELECT = 20;

	public const int KEYID_SOFT1 = 21;

	public const int KEYID_SOFT2 = 22;

	public const int KEYID_SOFT3 = 23;

	public const int KEYID_SOFT4 = 24;

	public const int KEYID_USER1 = 25;

	public const int KEYID_USER2 = 26;

	public const int KEYID_USER3 = 27;

	public const int KEYID_USER4 = 28;

	public const int KEYID_USER5 = 29;

	public const int KEYID_USER6 = 30;

	internal Vector<int[]> delayPaintBuffer_;

	private int loopFrame_;

	private static List<TouchComponent> firstList_;

	private static List<TouchComponent> lastList_;

	private static float[] GetImageRect_result;

	private int[] drawVerticalScroll_tmp;

	private GameView()
	{
	}

	public static void Load(JarInflater jar)
	{
	}

	public static GameView GetInstance()
	{
		return null;
	}

	public int GetSideSoftWidth()
	{
		return 0;
	}

	public override bool IsGameSurface()
	{
		return false;
	}

	public override void BeginTouchRegist(Graphics g)
	{
	}

	public override void EndTouchRegist(Graphics g)
	{
	}

	public override void DoEnd()
	{
	}

	public static void AddTouchDelay(Graphics g, int id, int x, int y, Seb seb, int frame, int value, TouchOption opt = null)
	{
	}

	public static void AddTouchDelay(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt)
	{
	}

	public static void AddDelayTouches(Graphics g)
	{
	}

	public static TouchComponent AddButton(Graphics g, int button, int x, int y, int w, int h, int res, int seb, int frame = 0, int layer = 0, int key = -1, int[] margin = null, int[] args = null, int anchor = 17)
	{
		return null;
	}

	public static TouchComponent AddButtonPress(Graphics g, int button, int x, int y, int w, int h, int res, int seb, int frame = 0, int layer = 0, int key = -1, int[] margin = null)
	{
		return null;
	}

	public static TouchComponent AddTouch(int id)
	{
		return null;
	}

	public static TouchComponent AddTouch(int id, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(int id, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(int id, int value, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, int w, int h)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, int w, int h, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, Image img, int x, int y, int u, int v, int w, int h)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, Image img, int x, int y, int u, int v, int w, int h, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, Image img, int x, int y, int u, int v, int w, int h, int value, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, Seb seb, int frame)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, Seb seb, int frame, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, Seb seb, int frame, int value, TouchOption opt)
	{
		return null;
	}

	internal TouchComponent _addTouch(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt)
	{
		return null;
	}

	public static bool CheckMarker(long key)
	{
		return false;
	}

	public static bool CheckMarker(int id, int value)
	{
		return false;
	}

	public static void ClearMarker()
	{
	}

	public override void OnKeyDown(int key)
	{
	}

	internal void Set(int value, TouchComponent c)
	{
	}

	internal void Set(TouchValueAccessor va, int value, TouchComponent c)
	{
	}

	internal void Set(int type, int value, TouchComponent c)
	{
	}

	internal void Set(TouchValueAccessor va, int type, int value, TouchComponent c)
	{
	}

	internal int Get(int type)
	{
		return 0;
	}

	internal int Get(TouchValueAccessor va, int type)
	{
		return 0;
	}

	internal bool CheckHitRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return false;
	}

	internal int Join(int type, int v)
	{
		return 0;
	}

	internal TouchValueAccessor GetTouchValueAccessor()
	{
		return null;
	}

	protected override void OnTouchEvent(TouchEvent e)
	{
	}

	internal void OnTouchTitleMenu(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchDlgPage(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchDlgCmd(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchDlgSel(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyClick(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyPress(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchArrowPress(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyDown(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyUp(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchMainMenu(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchSubMenu(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchList(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchListRepeat(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchScrollList(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchVScrollBar(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchVScrollButton(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchUnMarker(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchTrackBar(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchOver(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchTab(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchPlusMinus(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchButton(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchButtonPress(int type, int v, TouchEvent e)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void DrawDebugInfo(Graphics g, string text, int x, int y)
	{
	}

	private void DrawImage(Graphics g, float x, float y, int imgId)
	{
	}

	private void DrawScaledImage(Graphics g, float x, float y, float w, float h, int imgId)
	{
	}

	private static float[] GetImageRect(int imgId)
	{
		return null;
	}

	public int[] DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange, bool touch, int type)
	{
		return null;
	}

	public TouchEffect AddEffect(int id, int x, int y, int imgId, TouchComponent c)
	{
		return null;
	}

	public TouchEffect AddButtonEffect(TouchComponent c, Seb seb, int frame, int layer)
	{
		return null;
	}

	public override void RotateClear()
	{
	}

	public override void OnReceiveTouchEvent(MotionEvent evt)
	{
	}

	private int GetKey(TouchComponent c, int defaultKey)
	{
		return 0;
	}

	public new bool CanRegistComponent()
	{
		return false;
	}

	public new bool CanRegistComponent(FormBase form)
	{
		return false;
	}

	private void AddDelayPaintBuffer(Graphics g, int[] paint)
	{
	}

	public TouchComponent GetComponent(int id, int value, int optionKey)
	{
		return null;
	}

	public bool CheckTouch(Func<TouchComponent, bool> predicate)
	{
		return false;
	}

	public override int GetGameHeight()
	{
		return 0;
	}
}
