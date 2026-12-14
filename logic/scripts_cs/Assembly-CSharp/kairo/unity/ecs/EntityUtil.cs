using System.Collections.Generic;
using java.io;

namespace kairo.unity.ecs;

public static class EntityUtil
{
	public static void SerializeEntityRef(OutputStream stream, Entity e)
	{
	}

	public static Entity DeserializeEntityRef(InputStream stream)
	{
		return null;
	}

	public static void SerializeEntityRefArray(OutputStream stream, Entity[] entities)
	{
	}

	public static Entity[] DeserializeEntityRefArray(InputStream stream)
	{
		return null;
	}

	public static void SerializeEntityRefDoubleArray(OutputStream stream, Entity[][] entities)
	{
	}

	public static Entity[][] DeserializeEntityRefDoubleArray(InputStream stream)
	{
		return null;
	}

	public static void SerializeEntityList(OutputStream stream, List<Entity> list)
	{
	}

	public static List<Entity> DeserializeEntityList(InputStream stream)
	{
		return null;
	}

	public static void SerializeEntityQueue(OutputStream stream, Queue<Entity> queue)
	{
	}

	public static Queue<Entity> DeserializeEntityQueue(InputStream stream)
	{
		return null;
	}

	public static void SerializeEntityHashSet(OutputStream stream, HashSet<Entity> hashSet)
	{
	}

	public static HashSet<Entity> DeserializeEntityHashSet(InputStream stream)
	{
		return null;
	}

	public static void SerializeComponent(OutputStream stream, int componentType, IComponent component)
	{
	}

	public static IComponent DeserializeComponent(InputStream stream)
	{
		return null;
	}

	public static void SerializeDraftEntity(OutputStream stream, Entity e)
	{
	}

	public static Entity DeserializeDraftEntity(InputStream stream)
	{
		return null;
	}
}
