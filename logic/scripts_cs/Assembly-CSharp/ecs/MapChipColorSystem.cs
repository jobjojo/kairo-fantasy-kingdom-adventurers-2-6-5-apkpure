using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class MapChipColorSystem : BaseSystem, IInitSystem, ISystem, ILateUpdateSystem
{
	private HashSet<Entity> coloredEntities_;

	private Subset subset_;

	private BaseSystem currentSystem_;

	private int oldColor_;

	private bool dirty_;

	private int forceUpdateFrame_;

	public MapChipColorSystem(World world)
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

	public void SetMapChipColors(bool force)
	{
	}

	private void SetColor(IEnumerable<Entity> entities, int r, int g, int b)
	{
	}

	private void SetColor(Entity e, int r, int g, int b)
	{
	}

	public void ClearColoredEntities()
	{
	}

	public void OnSystemEnabled(BaseSystem system)
	{
	}

	public void OnSystemDisabled(BaseSystem system)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnCameraTouchDrag(Vector2D<int> pos)
	{
	}

	private void OnCameraTouchPinch(int scale)
	{
	}

	private void OnGrowNature(Entity e)
	{
	}

	private void OnScreenOrientate(int orientation)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void ForceUpdate(int frames = 1)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
