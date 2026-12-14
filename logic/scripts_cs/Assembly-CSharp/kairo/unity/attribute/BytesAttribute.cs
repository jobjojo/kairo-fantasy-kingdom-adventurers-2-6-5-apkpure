using System;

namespace kairo.unity.attribute;

[AttributeUsage(AttributeTargets.Field)]
public class BytesAttribute : Attribute
{
	public int size { get; set; }

	public int arrayLengthBytes { get; set; }

	public BytesAttribute(int size, int arrayLengthBytes = 4)
	{
	}
}
