using System.Diagnostics;
using java.io;

namespace data;

public class EventData : BaseData
{
	public const int EVENT_TYPE_GET_MONEY = 0;

	public const int EVENT_TYPE_GET_COIN = 1;

	public const int EVENT_TYPE_GET_POINT = 2;

	public const int EVENT_TYPE_GET_TRAIN = 3;

	public const int EVENT_TYPE_GET_CHIP = 4;

	public const int EVENT_TYPE_GET_ITEM = 5;

	private int execNum_;

	private static int uniqueId_;

	public int execNum => 0;

	public bool isExecuted => false;

	public bool onceLimit { get; private set; }

	public int[][] termScript { get; private set; }

	public int[][] execScript { get; private set; }

	public override void NewGame()
	{
	}

	public void AddExeCount(int num)
	{
	}

	[Conditional("DEBUG")]
	public void SubExeCount(int num)
	{
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
