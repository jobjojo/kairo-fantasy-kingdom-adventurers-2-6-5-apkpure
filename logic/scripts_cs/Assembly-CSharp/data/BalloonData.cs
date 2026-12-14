using java.io;

namespace data;

public class BalloonData : BaseData
{
	private static int uniqueId_;

	public string text { get; private set; }

	public int flag2 { get; private set; }

	public static BalloonData GetRandData(BalloonFlags flg)
	{
		return null;
	}

	public bool CheckFlag(BalloonFlags flg)
	{
		return false;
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
