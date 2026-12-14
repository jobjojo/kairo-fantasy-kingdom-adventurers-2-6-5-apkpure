using System;
using java.io;
using kairo.unity.util;

namespace model.resident;

public struct FamilyId(int id) : IComparable, IEquatable<FamilyId>, IComparable<FamilyId>, ISerializable
{
	public int Id = 0;

	public int CompareTo(object obj)
	{
		return 0;
	}

	public int CompareTo(FamilyId other)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(FamilyId other)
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

	public override string ToString()
	{
		return null;
	}

	public static bool operator ==(FamilyId id1, FamilyId id2)
	{
		return false;
	}

	public static bool operator !=(FamilyId id1, FamilyId id2)
	{
		return false;
	}

	public static implicit operator int(FamilyId familyId)
	{
		return 0;
	}

	public static implicit operator FamilyId(int id)
	{
		return default;
	}
}
