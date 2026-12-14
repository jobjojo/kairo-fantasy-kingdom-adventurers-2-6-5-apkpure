using System.Collections.Generic;
using kairo.unity.form;
using kairo.unity.ui;

namespace game.ui;

public class Toast
{
	private struct ToasMsg(string msg, int color, int x, int y)
	{
		public FormBase Form = null;

		public string Message = null;

		public long Time = 0L;

		public int Color = 0;

		public int X = 0;

		public int Y = 0;
	}

	private static readonly int FONT_SIZE;

	private static List<ToasMsg> messages_;

	public static int COLOR_RED;

	public static int COLOR_BLUE;

	public static int COLOR_AQUA;

	public static void Add(string message)
	{
	}

	public static void Add(string message, int color)
	{
	}

	public static void Add(string message, int color, int x, int y)
	{
	}

	public static void Draw(Graphics g)
	{
	}

	public static void Clear()
	{
	}
}
