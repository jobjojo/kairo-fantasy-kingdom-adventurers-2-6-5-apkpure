using System;
using java.io;
using kairo.unity.util;

namespace kairo.unity.math;

public class Vector2D<T> : ISerializable where T : struct, IFormattable, IConvertible, IComparable
{
	public T x;

	public T y;

	public Vector2D()
	{
	}

	public Vector2D(Vector2D<T> v)
	{
	}

	public Vector2D(T x, T y)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
