using form;
using java.lang;
using kairo.unity.ui;

namespace system.form;

public class ConnectForm : MyFormBase, JRunnable
{
	public delegate void DelegateFunction();

	public const int FORMID_CONNECT = 902;

	public static int frame_;

	public static bool close_;

	public static int randValue_;

	public static int hintId_;

	public static int localHintId_;

	public static int dispType_;

	public static int hintFlag_;

	public static bool dateCheck_;

	public static int rate_;

	public static int step_;

	private static ConnectForm form_;

	public const int DISP_TYPE_LOAD = 0;

	public const int DISP_TYPE_CONNECT = 1;

	public const int DISP_TYPE_GET_TIME = 2;

	public const int DISP_TYPE_LOAD_RESOURCE = 3;

	public const int DISP_TYPE_ATLAS = 4;

	public const int DISP_TYPE_MAP = 5;

	public const int DISP_TYPE_DEBUG = 6;

	internal static ResourceManager resConnect_;

	public const int RESCONNECT_SEB_CONNECT_BG = 0;

	public const int RESCONNECT_SEB_CONSTRUCT_WALL = 1;

	private JThread th_;

	public DelegateFunction func_;

	public static int hintChangedCount { get; private set; }

	public override string ToString()
	{
		return null;
	}

	public ConnectForm()
		: base(0)
	{
	}

	public static ConnectForm MakeConnectForm(DelegateFunction func, int hintFlag = 0, int dispType = 0, bool dateCheck = true, OnPopMethod onPop = null, int hintId = -1)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public void Run()
	{
	}

	public static void SetupConnectForm()
	{
	}

	public static void LotHintData()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	public static void DrawConnect(Graphics g, int type = 0, int rate = -1, int flag = 0)
	{
	}

	public static void Reset()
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

	public override int GetHashCode()
	{
		return 0;
	}
}
