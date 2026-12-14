using java.io;
using kairo.unity.util;

namespace ext.util;

public class Rect : ISerializable
{
	public int x;

	public int y;

	public int width;

	public int height;

	public Rect()
	{
	}

	public Rect(Rect rect)
	{
	}

	public Rect(int x, int y, int width, int height)
	{
	}

	public bool Contains(int x, int y)
	{
		return false;
	}

	public Rect ToUpLeftAnchor()
	{
		return null;
	}

	public Rect ToDownRightAnchor()
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
