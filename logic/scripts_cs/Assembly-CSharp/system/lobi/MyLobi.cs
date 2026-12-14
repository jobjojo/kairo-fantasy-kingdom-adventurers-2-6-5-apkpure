using kairo.unity.system.lobi;
using main;

namespace system.lobi;

public class MyLobi : LobiManager
{
	private AppData apdat_;

	private static bool GLOBAL;

	public static int CHAT_NUMBER_GENERAL;

	public static int RANKING_NUMBER_PLAY_POINT;

	protected override long[][] GetScoreList()
	{
		return null;
	}

	private MyLobi()
	{
	}

	public new static MyLobi GetInstance()
	{
		return null;
	}

	protected override bool IsGlobal()
	{
		return false;
	}
}
