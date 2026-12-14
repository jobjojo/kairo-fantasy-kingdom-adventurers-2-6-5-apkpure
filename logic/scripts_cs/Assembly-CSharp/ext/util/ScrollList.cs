using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace ext.util;

public class ScrollList
{
	private const int DEFAULT_VALUE_TYPE = 131072;

	private int scrollValue_;

	private int touchScroll_;

	private int overTouchScroll_;

	private float touchScrollSpeed_;

	private float touchScrollDecimal_;

	private float touchDragDistance_;

	private bool touchDragCamera_;

	private bool listTouchComponentEnable_;

	private bool firstTouched_;

	private Vector<int[]> touchCameraPoint_;

	private int scrollBarAlpha_;

	private int scrollBarFrame_;

	public const int OrientationVertical = 0;

	public const int OrientationHorizontal = 1;

	private static GameView view_;

	private static Canvas canvas_;

	private int width_;

	private int height_;

	private int elementsNum_;

	private int elementsMaxNum_;

	private int cursorX_;

	private int cursorY_;

	private int lineHeight_;

	private int lineSpace_;

	private int columnSpace_;

	private int[] margin_;

	private int elementWidth_;

	private int elementHeight_;

	private int scrollBarOffset_;

	private int touchingElementIndex_;

	private int valueType_;

	private int orientation_;

	private int listAreaOffsetX_;

	private int listAreaOffsetY_;

	private int listAreaWidthMax_;

	private int listAreaHeightMax_;

	private bool drawsScrollBar_;

	private int touchOptionFlag_;

	private bool addTouchEnabled_;

	public bool IsFirstTouched
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsTouchDragCamera
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool addTouchEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int elementWidth => 0;

	public int elementHeight => 0;

	public int elementsNum => 0;

	public int scrollBarOffset => 0;

	public int Orientation => 0;

	public ScrollList(int width, int height, int elementsNum, int elementsMaxNum, int lineHeight, int lineSpace, int valueType = 131072, int columnSpace = 0, bool drawsScrollBar = true)
	{
	}

	public int Update(bool keyInput = true)
	{
		return 0;
	}

	public int AutoScrollUpdate(float spd = 1f)
	{
		return 0;
	}

	public void ScrollUnit()
	{
	}

	public void ResetScroll()
	{
	}

	public void ClipRect(Graphics g, int x, int y, int w)
	{
	}

	public void ClipRect(Graphics g, int x, int y, int w, int h)
	{
	}

	public void PopClip(Graphics g)
	{
	}

	public void ClearClip(Graphics g)
	{
	}

	public void AddAreaTouch(Graphics g, int x, int y, int w)
	{
	}

	public void AddAreaTouch(Graphics g, int x, int y, int w, int value)
	{
	}

	public void AddElementTouch(Graphics g, int x, int y, int w, int topY, int index)
	{
	}

	public void AddElementTouch(Graphics g, int x, int y, int w, int h, int topY, int index)
	{
	}

	public void AddElementTouch(Graphics g, int x, int y, int w, int h, int topY, int index, int flag)
	{
	}

	public void AddElementTouch(Graphics g, int x, int y, int w, int h, int topY, int areaH, int index, int flag)
	{
	}

	public void AddElementTouch(Graphics g, int x, int y, int w, int h, int topY, int areaH, int index, int flag, int value)
	{
	}

	public void AddElementTouch(Graphics g, int x, int y, int w, int h, int topY, int areaH, int index, int flag, int value, int id)
	{
	}

	public void AddElementTouchHorizontal(Graphics g, int x, int y, int w, int h, int leftX, int areaW, int index, int flag)
	{
	}

	public int GetElementWidth()
	{
		return 0;
	}

	public int GetElementHeight()
	{
		return 0;
	}

	public int GetLineHeight()
	{
		return 0;
	}

	public int GetLineSpace()
	{
		return 0;
	}

	public int GetAreaWidth()
	{
		return 0;
	}

	public int GetAreaHeight()
	{
		return 0;
	}

	public int GetScroll()
	{
		return 0;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void OnTouchList(int type, int v, TouchEvent e)
	{
	}

	public void DrawScrollBar(Graphics g, int x, int y, bool alwaysShow = true)
	{
	}

	public int GetScrollBarAlpha()
	{
		return 0;
	}

	private int GetColumnsNum()
	{
		return 0;
	}

	private int GetLinesNum()
	{
		return 0;
	}

	private int GetCurrentColumnElementsNum()
	{
		return 0;
	}

	private int GetLineElementsNum(int lineNo)
	{
		return 0;
	}

	private int GetCurrentLineElementsNum()
	{
		return 0;
	}

	public void SetElementsNum(int num)
	{
	}

	public void SetElementsMaxNum(int num)
	{
	}

	public int GetWidth()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public void SetWidth(int width)
	{
	}

	public void SetHeight(int height)
	{
	}

	public int GetMaxNumElement()
	{
		return 0;
	}

	public int GetCursorIndex()
	{
		return 0;
	}

	public void SetCursorIndex(int index)
	{
	}

	public int GetTouchingElementIndex()
	{
		return 0;
	}

	public int GetTouchingElementIndex(int tx, int ty)
	{
		return 0;
	}

	public int GetColumnSpace()
	{
		return 0;
	}

	public ScrollList Margin(int left, int right, int top, int bottom)
	{
		return null;
	}

	public int[] GetMargin()
	{
		return null;
	}

	public ScrollList SetElementSize(int width, int height)
	{
		return null;
	}

	public ScrollList SetScrollBarOffset(int offset)
	{
		return null;
	}

	public ScrollList SetOrientation(int orientation)
	{
		return null;
	}

	public ScrollList SetListAreaWidthMax(int max)
	{
		return null;
	}

	public ScrollList SetListAreaHeightMax(int max)
	{
		return null;
	}

	public ScrollList SetDrawsScrollBar(bool draws)
	{
		return null;
	}

	public ScrollList SetListAreaOffsetX(int x)
	{
		return null;
	}

	public ScrollList SetListAreaOffsetY(int y)
	{
		return null;
	}

	public ScrollList SetTouchOptionFlag(int flag)
	{
		return null;
	}

	public ScrollList AddTouchOptionFlag(int flag)
	{
		return null;
	}

	public int GetTouchOptionFlag()
	{
		return 0;
	}

	public int GetTouchElementIndex(int listLeft, int listTop, int tx, int ty)
	{
		return 0;
	}

	public void UpdateListAreaHeight(int height)
	{
	}

	public void ScrollToBottom()
	{
	}
}
