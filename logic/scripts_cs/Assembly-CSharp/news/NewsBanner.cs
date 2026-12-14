using System.Collections.Generic;
using kairo.unity.ui;
using main;
using surface;

namespace news;

public class NewsBanner
{
	public struct KeyConfig(int scrollNext, int scrollPrev, int openBrowser)
	{
		public struct KeyId
		{
			public int Value = 0;

			public Keys KeyCode => (Keys)0;

			public KeyId(int value)
			{
			}
		}

		public static readonly KeyConfig Default;

		public KeyId ScrollNext = default;

		public KeyId ScrollPrev = default;

		public KeyId OpenBrowser = default;
	}

	private struct Banner(Image image, string bnrIntro, string intro, string url)
	{
		public const int Width = 218;

		public const int Height = 70;

		public readonly Image Image = null;

		public readonly string BnrIntro = null;

		public readonly string Intro = null;

		public readonly string Url = null;
	}

	public enum Anchor
	{
		CenterTop = 0,
		CenterBottom = 1
	}

	private enum State
	{
		ShowingBanner = 0,
		ScrollingInIntro = 1,
		ShowingIntro = 2,
		ScrollingInBanner = 3
	}

	private const int RECOMMEND_TYPE_PREV = 1;

	private const int RECOMMEND_TYPE_NEXT = 2;

	private readonly AppData apdat_;

	private readonly Canvas canvas_;

	private readonly GameView view_;

	private readonly KeyConfig keyConfig_;

	private readonly int drawingScale_;

	private readonly Image sozaiImg_;

	private readonly List<Banner> recommendList_;

	private State state_;

	private int recommend_;

	private int recommendFrame_;

	private int recommendScrollX_;

	private int recommendScrollX2_;

	private int recommendType_;

	private bool introScrolling_;

	private int introScrollX_;

	private int autoBannerScroll_;

	private TextLayout textlayout_;

	public int Width => 0;

	public int Height => 0;

	public NewsBanner()
	{
	}

	public NewsBanner(int drawingScale)
	{
	}

	public NewsBanner(KeyConfig keyConfig, int drawingScale = 100)
	{
	}

	public void Update()
	{
	}

	public void Draw(Graphics g, Anchor anchor)
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}
}
