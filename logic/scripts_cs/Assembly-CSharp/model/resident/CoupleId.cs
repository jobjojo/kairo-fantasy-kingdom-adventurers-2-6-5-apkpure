using System;
using java.io;
using kairo.unity.util;

namespace model.resident;

public struct CoupleId(int id) : IComparable, IEquatable<CoupleId>, IComparable<CoupleId>, ISerializable
{
	public int Id = 0;

	public int CompareTo(object obj)
	{
		return 0;
	}

	public int CompareTo(CoupleId other)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(CoupleId other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static bool operator ==(CoupleId id1, CoupleId id2)
	{
		return false;
	}

	public static bool operator !=(CoupleId id1, CoupleId id2)
	{
		return false;
	}

	public static implicit operator int(CoupleId coupleId)
	{
		return 0;
	}

	public static implicit operator CoupleId(int id)
	{
		return default;
	}
}
