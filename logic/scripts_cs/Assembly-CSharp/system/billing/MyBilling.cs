using form;
using kairo.unity.ui;
using main;
using system.billing.ui;

namespace system.billing;

public class MyBilling : BillingManager
{
	internal static IApplication app_;

	internal static FormManager fm_;

	internal static AppData apdat_;

	public const int SUBSCRIPTION_HIGH_SPEED_MODE = 1;

	public const int ITEM_BASE_ID = 10;

	public const int ITEM_FACILITY_LEVEL_UP = 10;

	public const int ITEM_CUSTOMER_LEVEL_UP = 11;

	public const int ITEM_MAP_RESTART = 12;

	public const int TICKET_MAX = 9999;

	public const string TICKET_PRODUCT = "dia";

	public const string ITEM_PRODUCT = "item";

	public const string SUBSCRIPTION_PRODUCT = "subscription";

	public const int SHOP_OWNER = 6;

	public const string GIFT_PRODUCT_ITEM = "item";

	public const string GIFT_PRODUCT_TRESURE = "treasure";

	public const string GIFT_PRODUCT_BAN_RELEASE = "BanRelease";

	public const string GIFT_PRODUCT_JOB = "job";

	public const string GIFT_PRODUCT_PLAY_TIME_ADD = "PlayTimeAdd";

	private string[][] GetBillingTable()
	{
		return null;
	}

	private MyBilling()
	{
	}

	public new static MyBilling GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public override bool ExecuteApplyTask(ApplyTask task)
	{
		return false;
	}

	public override void Provisioning(ApplyTask task)
	{
	}

	public static int GetTaskObjectId(ApplyTask task, string productTag)
	{
		return 0;
	}

	public override void Cancel(ApplyTask task)
	{
	}

	public override bool CheckPlayingGame()
	{
		return false;
	}

	public bool CheckMaintenance()
	{
		return false;
	}
}
