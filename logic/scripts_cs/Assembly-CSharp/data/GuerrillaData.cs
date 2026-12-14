using java.io;

namespace data;

public class GuerrillaData : BaseData
{
	private static int uniqueId_;

	private int shareDay_;

	public int date { get; private set; }

	public int hour { get; private set; }

	public int terrain { get; private set; }

	public int shareDayNumber => 0;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void SetShareDayNumber(int day)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
