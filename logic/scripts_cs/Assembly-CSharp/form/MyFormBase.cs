using System.Text;
using kairo.unity.form;
using kairo.unity.surface;
using kairo.unity.ui;
using main;
using surface;

namespace form;

public class MyFormBase : FormBase
{
	public delegate void OnPopMethod(int result);

	internal IApplication app_;

	internal AppData apdat_;

	internal Canvas canvas_;

	internal FormManager formMan_;

	internal GameView view_;

	internal GamePad pad_;

	internal int update_;

	internal int draw_;

	internal SubForm dialog_;

	internal int result_;

	internal int arwFrame_;

	internal bool touchCommandCnacel_;

	internal MyFormBase parent_;

	internal bool shouldDraw_;

	internal static int TITLE_HEIGHT;

	internal static int WNDFLAG_LEFT_ARW;

	internal static int WNDFLAG_RIGHT_ARW;

	internal static int WNDFLAG_BOX;

	internal static int WNDRET_TOP;

	internal static int WNDRET_RIGHT;

	internal static int WNDRET_BOTTOM;

	internal static int WNDRET_LEFT;

	internal static int WNDRET_WIDTH;

	internal static int WNDRET_HEIGHT;

	internal static int WNDRET_BOX_TOP;

	internal static int WNDRET_BOX_RIGHT;

	internal static int WNDRET_BOX_BOTTOM;

	internal static int WNDRET_BOX_LEFT;

	internal static int WNDRET_BOX_WIDTH;

	internal static int WNDRET_BOX_HEIGHT;

	internal static int WNDRET_BOX_END;

	internal OnPopMethod OnPop;

	private int[] drawWindow_tmp;

	private static StringBuilder sb_;

	private static int[] touchArea_;

	private static int[] touchCommand;

	internal MyFormBase(int id)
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

	public override void Draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override void Suspend()
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public static string Unit(long value, bool cs)
	{
		return null;
	}

	internal static string Comma(long value)
	{
		return null;
	}

	internal string Format(string str, int len)
	{
		return null;
	}

	internal string Format(string str, int len, char padding)
	{
		return null;
	}

	internal string Format(int v, int len)
	{
		return null;
	}

	internal string Format(int v, int len, char padding)
	{
		return null;
	}

	internal string Format(long v, int len)
	{
		return null;
	}

	internal string Format(long v, int len, char padding)
	{
		return null;
	}

	public static string Replace(string text, string arg)
	{
		return null;
	}

	public string Replace(string text, string oldStr, string newStr)
	{
		return null;
	}

	internal bool Active()
	{
		return false;
	}

	internal bool Push(string text)
	{
		return false;
	}

	internal bool Push(string text, string cmds)
	{
		return false;
	}

	internal bool Push(string text, string cmds, int defaultSelect)
	{
		return false;
	}

	internal bool Push(MyFormBase form, OnPopMethod method)
	{
		return false;
	}

	internal new bool Pop()
	{
		return false;
	}

	internal bool Pop(int result)
	{
		return false;
	}

	internal bool Check(int flag, int bit)
	{
		return false;
	}

	internal static bool Jp()
	{
		return false;
	}

	internal static bool En()
	{
		return false;
	}

	internal static bool Ko()
	{
		return false;
	}

	internal static bool ZhCN()
	{
		return false;
	}

	internal static bool Zh()
	{
		return false;
	}

	internal static bool Ch()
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

	public virtual bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public virtual void SetSoftLabel(int left, int right, int soft3 = -1, int soft4 = -1)
	{
	}

	public int Tv(int type, int value)
	{
		return 0;
	}

	internal int[] DrawWindow(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int flag)
	{
		return null;
	}

	internal int[] DrawWindow(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int flag, int page, int pageMax)
	{
		return null;
	}

	internal int[] DrawWindow(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int barArwSpace, int flag)
	{
		return null;
	}

	internal int[] DrawWindow(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int barArwSpace, int flag, int page, int pageMax)
	{
		return null;
	}

	public static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public static int GetBoxFooterY(int boxBottom)
	{
		return 0;
	}

	public static string LT(string text)
	{
		return null;
	}

	public static string LT(string text, params object[] args)
	{
		return null;
	}

	public static string LT(string text, string arg)
	{
		return null;
	}

	public static string LT(string text, long arg)
	{
		return null;
	}

	public TextFormat LF(string format)
	{
		return null;
	}

	public TextFormat LF(string format, Graphics g, string text, int width)
	{
		return null;
	}

	public static string YEN(string text, long value)
	{
		return null;
	}

	public static string YEN(long value, string text)
	{
		return null;
	}

	public static string YEN(long value)
	{
		return null;
	}

	public static string YEN(int value)
	{
		return null;
	}

	public static string YEN(long value, bool comma)
	{
		return null;
	}

	public static string YEN(long value, string text, bool comma)
	{
		return null;
	}

	public static string YEN(string text, long value, bool comma)
	{
		return null;
	}

	public static string UNI(string text, long value)
	{
		return null;
	}

	public static string UNI(string text, long value, bool comma)
	{
		return null;
	}

	public int[] AddTouch(Graphics g, int[] area, int[] command)
	{
		return null;
	}

	public int[] AddTouch(Graphics g, int x, int y, int w, int h, int[] command)
	{
		return null;
	}

	internal static int[] Camera(int value, sbyte marker)
	{
		return null;
	}

	internal void FillCommandArea(Graphics g, bool focus, int x, int y, int w, int h, int[] touch)
	{
	}

	internal void FillCommandArea(Graphics g, bool focus, int x, int y, int w, int h, bool finger, int[] touch)
	{
	}

	public int GetResult()
	{
		return 0;
	}

	protected static int Color(int r, int g, int b, int a = 255)
	{
		return 0;
	}

	public virtual bool CheckDraw()
	{
		return false;
	}

	public virtual int GetGameWidth()
	{
		return 0;
	}

	public virtual int GetGameHeight()
	{
		return 0;
	}
}
