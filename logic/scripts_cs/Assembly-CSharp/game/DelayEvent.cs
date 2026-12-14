using java.io;
using kairo.unity.util;

namespace game;

public class DelayEvent : ISerializable
{
	public int line_;

	public int wait_;

	public int[][] script_;

	public int[] argi_;

	public DelayEvent()
	{
	}

	public DelayEvent(int[][] script, int line, int wait, int[] argi)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
