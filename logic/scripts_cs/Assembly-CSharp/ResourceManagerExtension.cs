using kairo.unity.surface;
using kairo.unity.ui;

public static class ResourceManagerExtension
{
	private class AnimationTransform
	{
		public int x;

		public int y;

		public int scaleX;

		public int scaleY;

		public int angle;
	}

	private static AnimationTransform animationTrans_;

	public static void DrawSebEx(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame = -1, int scale = 100, int anchor = 17, int layer = -1)
	{
	}

	public static int DrawSebImg(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int imgId = -1, int layer = -1, int scale = 100, int anchor = 17)
	{
		return 0;
	}

	private static void DrawSebImg(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int[] imgIds, int scale = 100)
	{
	}

	private static AnimationTransform UpdateImageAnimation(this ResourceManager source, int imgId)
	{
		return null;
	}

	private static AnimationTransform PopOut(int frame)
	{
		return null;
	}

	private static AnimationTransform SwingUpDown(int frame)
	{
		return null;
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int scale)
	{
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int scale)
	{
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int layer, int scale, int imgId = -1, int anchor = 17)
	{
	}

	public static int DrawNum(this ResourceManager source, Graphics g, long value, int x, int y, int seb, int anchor = 17, int padding = 0, int scale = 100, int layer = 0)
	{
		return 0;
	}

	public static int DrawNum(this ResourceManager source, Graphics g, string value, int x, int y, int seb, int anchor = 17, int padding = 0, int scale = 100, int layer = 0)
	{
		return 0;
	}

	public static int[][] LoadImageAnimationInfos(this ResourceManager source)
	{
		return null;
	}

	public static short[] DrawButton(this ResourceManager source, Graphics g, int id, int x, int y, int sebId, int frame, int value, int anchor = 17, int scale = 100, int alignment = 34, int optionKey = -1, bool dark = false, bool resize = true, int layer = -1)
	{
		return null;
	}

	public static void DrawTouchButton(this ResourceManager source, Graphics g, int id, int x, int y, int sebId, int frame, int value, int anchor = 17, bool dynamic = false, TouchOption option = null, int scale = 100, int alignment = 34, bool dark = false, bool resize = true, int layer = -1)
	{
	}

	public static int GetMaxFrame(this ResourceManager source, int sebId)
	{
		return 0;
	}

	public static Image GetImage(this ResourceManager source, int sebId, int frame = 0, int layler = 0)
	{
		return null;
	}

	public static void DrawSebRepeatHorizontal(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int width, int anchor = 17, int space = 0)
	{
	}
}
