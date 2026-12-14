using java.io;
using kairo.unity.util;

namespace kairo.unity.math;

public struct Index(int x, int y) : ISerializable
{
	public int x = 0;

	public int y = 0;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
