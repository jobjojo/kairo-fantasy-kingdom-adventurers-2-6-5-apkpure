using java.io;
using kairo.unity.util;

namespace game;

public class Ship : ISerializable
{
	public const int STATE_NONE = 0;

	public const int STATE_ARRIVAL = 1;

	public const int STATE_STAY = 2;

	public const int STATE_DEPARTURE = 3;

	public float X;

	public float Y;

	public float Z;

	public int State;

	public int Frame;

	public long DepartureTimeMillis;

	public long PortId;

	public long RemainingStayTimeMillis => 0L;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
