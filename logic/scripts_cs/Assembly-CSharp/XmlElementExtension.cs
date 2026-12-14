using System.Xml;

public static class XmlElementExtension
{
	public static void SetAttribute<T>(this XmlElement source, string name, T value)
	{
	}

	public static void SetAttribute(this XmlElement source, string name, float value, string format)
	{
	}
}
