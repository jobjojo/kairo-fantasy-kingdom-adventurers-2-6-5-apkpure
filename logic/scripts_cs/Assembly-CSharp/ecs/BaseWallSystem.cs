using System.Collections.Generic;
using data;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public abstract class BaseWallSystem : BaseSystem
{
	[NotSerialized]
	protected MapComponent map_;

	protected BaseWallSystem(World world)
		: base(null)
	{
	}

	public override void OnEnabled()
	{
	}

	protected abstract void OnPlaceMapChips(List<Entity> entities);

	protected abstract void OnDestructMapChips(List<Entity> entities, bool byAttack);

	protected static bool IsWallEnabled(Entity e)
	{
		return false;
	}

	protected static bool IsEntrance(MapChipData data)
	{
		return false;
	}

	protected static bool IsBridge(MapChipData data)
	{
		return false;
	}
}
