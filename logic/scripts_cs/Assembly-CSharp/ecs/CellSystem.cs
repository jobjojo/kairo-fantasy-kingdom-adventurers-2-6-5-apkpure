using System;
using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class CellSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private struct EntityAndKey
	{
		public Entity Entity;

		public int Key;
	}

	public delegate Location CalcCell(int x, int z, int stepX, int stepZ);

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private List<EntityAndKey> cellChangedEntities_;

	public CalcCell calcCell { get; set; }

	public CellSystem(World world)
		: base(null)
	{
	}

	public static bool AddChild(Entity parent, Entity child)
	{
		return false;
	}

	public static void DestroyChildren(Entity parent)
	{
	}

	public static bool DestroyChild(Entity parent, Entity child)
	{
		return false;
	}

	public static bool RemoveChild(Entity parent, Entity child)
	{
		return false;
	}

	public static List<Entity> SearchAllChildren(Entity parent, Func<Entity, bool> predicate = null)
	{
		return null;
	}

	private static List<Entity> SearchAllChildren(Entity parent, Func<Entity, bool> predicate, List<Entity> children)
	{
		return null;
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
