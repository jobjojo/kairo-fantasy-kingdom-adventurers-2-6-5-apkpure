using java.io;
using java.util;

namespace game;

public class Gauge
{
	private const int ADD_VALUE_FRAME_LENGTH = 20;

	private const int ADD_VALUE_SHOW_FRAME_LENGTH = 50;

	private const int BUF_VALUE = 0;

	private const int BUF_NOW = 1;

	private const int BUF_FRAME = 2;

	private int value_;

	private int valueMax_;

	private int valueMaxAddValue_;

	private int fullCount_;

	private Vector<int[]> valueBuffer_;

	public Gauge(int valueMax, int valueMaxAddValue)
	{
	}

	public void AddValue(int value)
	{
	}

	public bool Update()
	{
		return false;
	}

	public int GetValueNumInBuffer()
	{
		return 0;
	}

	public int TotalBufferValue()
	{
		return 0;
	}

	public void Flush()
	{
	}

	public int GetCurrentAddValue()
	{
		return 0;
	}

	public int GetRate()
	{
		return 0;
	}

	public int GetValueMax()
	{
		return 0;
	}

	public bool IsFull()
	{
		return false;
	}

	public bool WillFull()
	{
		return false;
	}

	public void SubFullCount()
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
