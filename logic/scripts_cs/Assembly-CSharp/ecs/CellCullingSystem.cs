using System.Collections.Generic;
using System.Collections.ObjectModel;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class CellCullingSystem : BaseSystem, IInitSystem, ISystem, ILateUpdateSystem
{
	private static ReadOnlyCollection<Entity> EmptyList;

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private Dictionary<int, List<Entity>> entities_;

	public bool AutoFill { get; set; }

	public CellCullingSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsLateUpdate()
	{
		return false;
	}

	public void LateUpdate()
	{
	}

	private void AddCellEntity(Entity entity, int componentType, IComponent component)
	{
	}

	private void RemoveCellEntity(Entity entity, int componentType, IComponent component)
	{
	}

	private void ChangeCellEntity(Entity entity, int oldCellIndex)
	{
	}

	public int GetCellKey(CellComponent c)
	{
		return 0;
	}

	public int GetCellKey(int xi, int yi)
	{
		return 0;
	}

	public static int GetCellKey(MapComponent map, int xi, int yi)
	{
		return 0;
	}

	public static int GetXiFromKey(MapComponent map, int key)
	{
		return 0;
	}

	public static int GetYiFromKey(MapComponent map, int key)
	{
		return 0;
	}

	public IList<Entity> GetCellEntities(int xi, int yi)
	{
		return null;
	}

	public IList<Entity> GetCellEntities(int key)
	{
		return null;
	}

	private void OnCellChange(Entity e, int oldCellIndex)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
