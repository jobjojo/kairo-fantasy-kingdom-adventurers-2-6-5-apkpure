using System.Collections.Generic;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace surface;

public class GamePad : SurfaceBase
{
	internal static GamePad instance_;

	internal IApplication app_;

	internal Canvas canvas_;

	internal TouchEffectManager effMan_;

	internal static Image[] images_;

	internal static readonly string[] FILENAMES;

	internal static readonly int[] IMAGE_WIDTH;

	internal const int TEX_BG_HIDE1 = 0;

	internal const int TEX_BG_HIDE2_TOP = 1;

	internal const int TEX_BG_HIDE2_BOTTOM = 2;

	internal const int TEX_BUTTON = 3;

	internal const int TEX_BUTTON_L = 4;

	internal const int TEX_BUTTON_H = 5;

	internal const int TEX_SBUTTON = 6;

	internal const int TEX_SBUTTON_L = 7;

	internal const int TEX_SBUTTON_H = 8;

	internal const int TEX_KAIRO1 = 9;

	internal const int TEX_KAIRO2 = 10;

	internal const int TEX_COPYLIGHT = 11;

	internal const int TEX_COPYLIGHT_EN = 12;

	internal const int TEX_PAD_ON = 13;

	internal const int TEX_PAD_OFF = 14;

	internal const int TEX_SOFT1_FRAME = 15;

	internal const int TEX_SOFT2_FRAME = 16;

	internal static readonly int[][] TEXTURES;

	internal const int T_IMG = 0;

	internal const int T_X = 1;

	internal const int T_Y = 2;

	internal const int T_U = 3;

	internal const int T_V = 4;

	internal const int T_W = 5;

	internal const int T_H = 6;

	internal const int ID_SOFT1 = 0;

	internal const int ID_SOFT2 = 1;

	internal const int ID_SOFT3 = 2;

	internal const int ID_SOFT4 = 3;

	internal const int ID_SOFTM = 4;

	internal const int ID_WEB = 5;

	internal const int ID_DEBUG = 6;

	internal const int ID_SKIP = 7;

	internal const int ID_DIALOG = 8;

	internal const int ID_HITTEST = 9;

	internal const int ID_SLOW = 10;

	internal const int ID_OPTION = 11;

	internal const int ID_LAYOUT = 12;

	internal const int ID_PAUSE = 13;

	internal const int ID_CAPTCHA = 14;

	internal const int ID_HIDE = 15;

	internal const int ID_TEXTRECT = 16;

	internal const int ID_PAD_ON = 17;

	internal const int ID_PAD_OFF = 18;

	internal const int ID_SAVE = 19;

	internal const int ID_HIGH_SKIP = 20;

	internal static readonly int[][] COMPONENTS;

	internal const int C_L = 0;

	internal const int C_R = 1;

	internal const int C_T = 2;

	internal const int C_B = 3;

	internal const int C_TEX = 4;

	internal const int C_TEX_ON = 5;

	internal const int C_TEX_HIDE = 6;

	internal Font font_;

	internal bool visibleTouchRange_;

	internal long webTouchBegin_;

	internal bool hideDebugButton_;

	internal long padTouchBegin_;

	internal int optionPage_;

	internal int optionPageMax_;

	internal int layoutMode_;

	internal bool hide_;

	public static bool FULLMODE_ENABLE;

	public static int SIZE_FULL;

	public static int SIZE_PLAIN;

	public static int SIZE_PLAIN_MIN;

	internal static readonly string[] WEB_NAMES;

	public const int MODE_FULL = 0;

	public const int MODE_PLAIN = 1;

	public const int MODE_OVERLAP = 2;

	internal int mode_;

	private static Dictionary<string, object[]> dicLabels_;

	private static string optionCacheLabel_;

	private static int optionCachePage_;

	private static int[] debugButtonsBuffer_;

	private float[] getEvenlyDivisionArea_tmp_;

	private GamePad()
	{
	}

	public static void Load(JarInflater jar)
	{
	}

	public static GamePad GetInstance()
	{
		return null;
	}

	public int GetMode()
	{
		return 0;
	}

	public void SetMode(int mode)
	{
	}

	public override bool IsGameSurface()
	{
		return false;
	}

	private void AddTouch(Graphics g, float x, float y, int id)
	{
	}

	private void AddTouch(Graphics g, float x, float y, int id, int value)
	{
	}

	private void AddTouch(Graphics g, float x, float y, int id, int value, bool enable)
	{
	}

	protected override void OnTouchEvent(TouchEvent evt)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void DrawImage(Graphics g, float x, float y, int imgId)
	{
	}

	private void DrawScaledImage(Graphics g, float x, float y, float w, float h, int imgId)
	{
	}

	public override void RotateClear()
	{
	}

	private float[] GetDivisionArea(float left, float right, float padding, int index, int max)
	{
		return null;
	}

	public void SetLayoutMode(int mode)
	{
	}

	public int GetLayoutMode()
	{
		return 0;
	}

	public void SetOptionPage(int page)
	{
	}

	public int GetOptionPage()
	{
		return 0;
	}
}
