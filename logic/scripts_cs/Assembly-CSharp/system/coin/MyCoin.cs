using system.coin.ui;

namespace system.coin;

public class MyCoin : CoinManager
{
	public const int LOGTYPE_ETC = 0;

	public const int LOGTYPE_LOGIN = 1;

	public const int LOGTYPE_NET = 2;

	public const int LOGTYPE_SHOP = 3;

	public const int LOGTYPE_GAME = 4;

	public const int LOGTYPE_RECOVERY = 5;

	public const int LOGTYPE_TAKE = 6;

	public const int LOGTYPE_INSTALL = 7;

	public const int LOGTYPE_TAPJOY = 8;

	public const int LOGTYPE_SUPPORT = 9;

	public const int LOGTYPE_EXPIRED = 10;

	public const int LOGTYPE_DEBUG = 11;

	public const int LOGTYPE_PUSH_NOTIFY = 12;

	public static readonly string[] LOGTYPENAMES;

	internal MyCoin()
	{
	}

	public new static MyCoin GetInstance()
	{
		return null;
	}
}
