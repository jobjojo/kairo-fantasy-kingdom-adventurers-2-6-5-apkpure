using System;

namespace kairo.unity.math;

public struct Location(int x, int y) : IEquatable<Location>
{
	public int x = 0;

	public int y = 0;

	public bool Equals(Location other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(Location a, Location b)
	{
		return false;
	}

	public static bool operator !=(Location a, Location b)
	{
		return false;
	}
}
