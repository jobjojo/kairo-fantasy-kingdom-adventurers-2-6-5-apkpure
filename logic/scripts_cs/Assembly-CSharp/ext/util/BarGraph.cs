using kairo.unity.ui;

namespace ext.util;

public class BarGraph
{
	public const int WIDTH = 184;

	public const int HEIGHT = 47;

	private const int ASCENT = 30;

	private const int BAR_WIDTH = 12;

	private const int BAR_SPACE = 3;

	private const int BAR_STEP = 15;

	private const int MAX_UPWARD_BAR_HEIGHT = 27;

	private const int MAX_DOWNWARD_BAR_HEIGHT = 13;

	private static readonly int BG_COLOR;

	private static readonly int BG_FRAME_COLOR;

	private static readonly int BASE_LINE_COLOR;

	private static readonly int UPWARD_BAR_COLOR;

	private static readonly int DOWNWARD_BAR_COLOR;

	private static readonly int HIGHLIGHT_BG_COLOR;

	private static readonly int HIGHLIGHT_UPWARD_BAR_COLOR;

	private static readonly int HIGHLIGHT_DOWNWARD_BAR_COLOR;

	private int[] values_;

	private int maxValue_;

	private int highlightValueIndex_;

	private int x_;

	private int y_;

	private int frame_;

	public BarGraph()
	{
	}

	public BarGraph(int[] values)
	{
	}

	public BarGraph(int[] values, int x, int y)
	{
	}

	public void ChangeValues(int[] values)
	{
	}

	public void SetHighlightValueIndex(int index)
	{
	}

	public void ResetFrame()
	{
	}

	public void Flush()
	{
	}

	public void Update()
	{
	}

	private int ConvertValueToBarHeight(int value)
	{
		return 0;
	}

	private int CalculateHeightRatioOf(int index)
	{
		return 0;
	}

	private int GetBarAscentOf(int value)
	{
		return 0;
	}

	private int GetBarColorOf(int value, bool isHighlight)
	{
		return 0;
	}

	private int GetAnchorOf(int value)
	{
		return 0;
	}

	private void DrawBar(Graphics g, int x, int y, int height, int color, int anchor)
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}
}
