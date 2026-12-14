using form;
using kairo.unity.ui;
using system.tapjoy;

namespace system.form;

public class TapjoyForm : MyFormBase
{
	public const int FORMID_TAPJOY = 907;

	public const int TYPE_GET_TAP_JOY = 0;

	public const int TYPE_OFFERWALL = 1;

	public const int TYPE_MOVIEAD = 2;

	public const int TYPE_FREEMOVIE = 3;

	public const int TYPE_CURRENCYSALE = 4;

	public int type_;

	private static readonly int[][] configData_;

	private const int MAKET_ITEM_GET_END_FRAME = 25;

	private const int MAKET_ITEM_GET_END_FRAME2 = 50;

	private const int SE_GET = 6;

	private const int SEB_PUSH = 47;

	private MyTapjoy tapjoy_;

	private int balance_;

	private int frame_;

	private int process_;

	private string text_;

	internal static int RESBILLING_OWNER_L;

	internal static int RESBILLING_OWNER_R;

	internal static int RESBILLING_TICKET;

	internal static int RESBILLING_TALK_ASSIST00R;

	internal static int RESBILLING_TALK_ASSIST01R;

	internal static int RESBILLING_FOUNDATION;

	internal static int RESBILLING_JUMP_ASSIST00;

	internal static int RESBILLING_JUMP_ASSIST01;

	internal static int RESBILLING_GET;

	internal static int RESBILLING_EFFECT00;

	internal static ResourceManager resBilling_;

	public override string ToString()
	{
		return null;
	}

	public TapjoyForm(int type)
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public static bool AcquireBalance()
	{
		return false;
	}

	public static void ShowOfferwall()
	{
	}

	public static void ShowMovieAd()
	{
	}

	public static void ShowFreeMovie()
	{
	}

	public static void ShowCurrencySale(string v)
	{
	}

	public static bool AlreadyTapjoyForm(int type)
	{
		return false;
	}

	public override bool CheckMainWindow()
	{
		return false;
	}
}
