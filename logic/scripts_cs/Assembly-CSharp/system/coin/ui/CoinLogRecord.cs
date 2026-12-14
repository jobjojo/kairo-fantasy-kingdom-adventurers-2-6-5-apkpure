using java.io;
using kairo.unity.util;

namespace system.coin.ui;

public class CoinLogRecord : ISerializable
{
	public SecureInt Type;

	public SecureInt Before;

	public SecureInt After;

	public SecureLong Time;

	public SecureInt[] Params;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
