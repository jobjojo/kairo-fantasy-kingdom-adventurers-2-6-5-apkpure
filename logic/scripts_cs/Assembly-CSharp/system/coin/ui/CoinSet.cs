using java.io;
using kairo.unity.util;

namespace system.coin.ui;

public class CoinSet : ISerializable
{
	public SecureInt ItemId;

	public SecureString OrderId;

	public SecureInt Num;

	public SecureLong PurchaseTime;

	public SecureLong RemainDays;

	public bool Expiration;

	public CoinSet()
	{
	}

	public CoinSet(int itemId, int num)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
