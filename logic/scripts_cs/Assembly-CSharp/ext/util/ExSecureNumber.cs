using kairo.unity.util;

namespace ext.util;

public abstract class ExSecureNumber
{
	private SecureLong value_;

	public override string ToString()
	{
		return null;
	}

	public ExSecureNumber(long value)
	{
	}

	internal void SetLong(long value)
	{
	}

	internal long GetLong()
	{
		return 0L;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
