using system.tapjoy.ui;

namespace system.tapjoy;

public class MyTapjoy : Tapjoy
{
	public const int CONTENT_TYPE_OFFERWALL = 0;

	public const int CONTENT_TYPE_MOVIE = 1;

	private const string SDK_KEY = "Z1aghtTTSKK6On-sgJDOBgEC4v5FmicdeV3yYS6Bd3yoY62chEBXwXxRraB-";

	private const string OFFEREALL_NAME = "GetFreeTicket";

	private const string MOVIEAD_NAME = "PlayAd";

	private const string FREEAD_NAME = "FreeAd";

	public MyTapjoy()
		: base(null, null, log: false)
	{
	}

	public new static MyTapjoy GetInstance()
	{
		return null;
	}
}
