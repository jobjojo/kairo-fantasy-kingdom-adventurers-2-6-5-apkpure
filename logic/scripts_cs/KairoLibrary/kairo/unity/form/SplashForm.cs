using java.lang;
using kairo.unity.surface;
using kairo.unity.ui;

namespace kairo.unity.form;

public class SplashForm : LibraryFormBase, JRunnable
{
	public enum KAIRO_PS4_RATING
	{
		NORMAL = 0,
		vsMONSTER = 1,
		vsHUMAN = 2,
		vsWARS = 3,
		NORMAL_GAMBLE = 4
	}

	public delegate TouchComponent AddTouchDelegate(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt);

	private int frame_;

	private const int FADE_MAX = 8;

	private const int STATE_SPLASHWAIT = 0;

	private const int STATE_FADEIN = 1;

	private const int STATE_CHECKBROKEN = 2;

	private const int STATE_TROPHYINIT = 3;

	private const int STATE_CHECKSPACE = 4;

	private const int STATE_CHECKSPACE_C = 5;

	private const int STATE_RESTART = 6;

	private const int STATE_RESTORE = 7;

	private const int STATE_AUTOSAVE = 8;

	private const int STATE_READY = 9;

	private const int STATE_EXITGAME = 10;

	private const int STATE_ARCADESPLASH = 11;

	private const int STATE_CLOUDLOAD = 12;

	private const int STATE_CLOUDWAIT = 13;

	public const int STATE_RESUMECHECK = 14;

	private const int STATE_CLOUDERROR = 15;

	private int state_;

	private int subState_;

	private const string SOFTLABEL_CANCEL = "ｷｬﾝｾﾙ";

	public int colorBG_;

	public int colorFont_;

	public int colorBold_;

	public FormBase nextForm_;

	private DialogForm dialogForm_;

	private bool trophySkip_;

	private bool tagChange_;

	private JThread th_;

	private const string ICLOUD_UPDATE_MESSAGE = "別の端末でiCloudのセーブデータが更新されました。<br>iCloudから受信すると現在のこの端末のデータに上書きされます。<br><br>このまま続けてプレイした後にセーブをすると、現在のデータがサーバーに上書きされます。";

	private const string ICLOUD_YES_RECEIVE = "データを受信してこの端末に上書きする";

	private const string ICLOUD_NO_CONTINUE = "このまま続けてプレイする";

	private const string ICLOUD_SAVE_ERROR = "iCloudのデータ保存に失敗しています。";

	private const string ICLOUD_SAVE_ERROR2 = "セーブデータの巻き戻りを抑えるために、アプリを一度終了してもよろしいでしょうか？";

	private const string ICLOUD_YES_CLOSE = "ゲームを終了する";

	private const string ICLOUD_JUMP_SITE = "問題を解決するには";

	private const string ICLOUD_SUPPORT_URL = "https://kairopark.jp/iphone/faq/faq_icloud.html";

	private bool saveAutoTextLayout_;

	private bool isInit_;

	private static int iCloudDataNum_;

	private static int colorCloudFont_;

	private const string PREF_ARCADE_DISP = "_arcade_disp";

	private const int SPLASH_ICON_CLOUDERROR = 20260326;

	private static int sebFrame_;

	public override string ToString()
	{
		return null;
	}

	public SplashForm()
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

	public void Run()
	{
	}

	public override void Draw(Graphics g)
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

	public void SetState(int state)
	{
	}

	public void SetTrophyData(int trophyMax)
	{
	}

	public void SetKairoRating(KAIRO_PS4_RATING pattern)
	{
	}

	public void SetReserveSaveSize(int reserveSize)
	{
	}

	public void SetiCloudDataNum(int dataNum)
	{
	}

	public static void DrawButtonCloudError(Graphics g, int x, int y, int id, AddTouchDelegate method, int type = 0)
	{
	}

	public static void OpenDialogCloudError()
	{
	}

	public static void SetColorCloudFont(int color)
	{
	}
}
