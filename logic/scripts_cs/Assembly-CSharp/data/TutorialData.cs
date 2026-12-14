using java.io;

namespace data;

public class TutorialData : BaseData
{
	private static int uniqueId_;

	public const int TARGET_TYPE_NONE = 0;

	public const int TARGET_TYPE_MENU = 1;

	private bool end_;

	private int touchCount_;

	public string[] explains { get; private set; }

	public int[][] startTermScript { get; private set; }

	public int[][] endTermScript { get; private set; }

	public int[][] firstTouchScript { get; private set; }

	public int[][] everyTouchScript { get; private set; }

	public int targetType { get; private set; }

	public int targetValue { get; private set; }

	public bool isEnd => false;

	public int touchCount => 0;

	public bool isFirstTouch => false;

	public string firstExplain => null;

	public string everyExplain => null;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void Done()
	{
	}

	public int AddOneTouchCount()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
