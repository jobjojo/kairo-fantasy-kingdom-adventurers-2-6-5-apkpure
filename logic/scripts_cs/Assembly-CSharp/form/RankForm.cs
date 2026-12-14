using java.lang;
using kairo.unity.ui;

namespace form;

public class RankForm : MyFormBase, JRunnable
{
	private int frame_;

	private int page_;

	private static int STATE_TOP;

	private static int STATE_RANK_MENU;

	private static int STATE_RANK;

	private static int STATE_MY_RANK;

	private int state_;

	private static int[][] softLabels_;

	private static string[] TOP_MENU;

	private static int TOPMENU_MY_RANK;

	private static int TOPMENU_RANK;

	private int topMenuSelect_;

	private static string[] RANK_MENU;

	private int rankMenuSelect_;

	private static int MYRANK_TODAY;

	private static int MYRANK_WEEK;

	private static int MYRANK_MONTH;

	private static int MYRANK_ALL;

	private static int MYRANK_END;

	private string[] myRank_;

	private long[] rankChanges_;

	private static int RANKFOCUS_MY;

	private static int RANKFOCUS_HIGH;

	private int rankPage_;

	private int rankPageNext_;

	private string[][] rankData_;

	private int rankFocus_;

	private int nextRankFocus_;

	private string url_;

	private byte[] recv_;

	private JThread th_;

	private bool connected_;

	public bool isDraw_;

	private bool darken_;

	public bool registered_;

	public bool rankUp_;

	public override string ToString()
	{
		return null;
	}

	public RankForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public void Connected()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private bool UpdateStateTop()
	{
		return false;
	}

	private void DrawStateTop(Graphics g)
	{
	}

	private bool UpdateStateRank()
	{
		return false;
	}

	private void DrawStateRank(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private void SetSoftLabel()
	{
	}

	private void Connect(string url)
	{
	}

	public void Run()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
