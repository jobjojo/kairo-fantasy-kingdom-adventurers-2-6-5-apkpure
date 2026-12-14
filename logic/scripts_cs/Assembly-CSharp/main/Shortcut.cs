using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace main;

public class Shortcut
{
	public class TouchMargin
	{
		public int left_;

		public int right_;

		public int top_;

		public int bottom_;

		public TouchMargin(int left, int right, int top, int bottom)
		{
		}
	}

	public enum Type
	{
		Affinity = 0,
		Detail = 1,
		Ok = 2,
		GameSpeed = 3
	}

	private enum TextureElement
	{
		Seb = 0,
		Frame = 1,
		Width = 2,
		Height = 3
	}

	private static readonly int[][] Textures;

	private static AppData apdat_;

	private static GameView view_;

	private static Vector<Shortcut> shortcuts_;

	private Type type_;

	private object[] delayTouch_;

	private TouchComponent component_;

	private TouchMargin margin_;

	private int frame_;

	private bool scale_;

	static Shortcut()
	{
	}

	private Shortcut(Type type, object[] delayTouch, int frame, bool scale, TouchMargin margin)
	{
	}

	public static TouchMargin CreateTouchMargin(int left, int right, int top, int bottom)
	{
		return null;
	}

	public static void AddShortcut(Graphics g, Type type, int x, int y, int key, bool scaling = false, TouchMargin margin = null)
	{
	}

	public static void AddShortcut(Graphics g, Type type, int x, int y, int key, int frame, bool scaling = false, TouchMargin margin = null)
	{
	}

	public static void RegisterTouches()
	{
	}

	public static void removeAllShortcuts()
	{
	}

	public static void OnTouchEvent(TouchEvent e)
	{
	}

	private static Shortcut searchShortcut(TouchComponent component)
	{
		return null;
	}
}
