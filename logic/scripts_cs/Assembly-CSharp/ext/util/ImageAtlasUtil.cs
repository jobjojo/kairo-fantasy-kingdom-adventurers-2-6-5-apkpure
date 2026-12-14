using System.Collections.Generic;
using kairo.unity.ui;

namespace ext.util;

public class ImageAtlasUtil
{
	public class Hint
	{
		public class ImageInfo
		{
			public string name_;

			public int x_;

			public int y_;

			public int w_;

			public int h_;

			public ImageInfo(string text)
			{
			}

			public bool Check(Image img, List<string> imgCount)
			{
				return false;
			}
		}

		public string text_;

		public int atlasIndex_;

		public List<int[]> heightPointList_;

		public List<ImageInfo> imgInfoList_;

		public int imgSize => 0;

		public Hint(int index, string text)
		{
		}
	}

	public static List<Hint> hints_;

	public static List<int[]> loadList_;

	public static bool Check(int size, Image[] imgs)
	{
		return false;
	}

	private static bool Check(Hint hint, Image[] imgs)
	{
		return false;
	}

	public static bool SetHint()
	{
		return false;
	}

	public static List<object[]> GetImgList(Image[] imgs)
	{
		return null;
	}

	private static int GetAtlasIndex(string name)
	{
		return 0;
	}

	public static byte[] Save()
	{
		return null;
	}

	public static bool Load(byte[] dat, int[][] list)
	{
		return false;
	}
}
