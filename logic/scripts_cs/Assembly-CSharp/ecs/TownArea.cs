using ext.util;
using kairo.unity.ecs;
using kairo.unity.type;

namespace ecs;

public struct TownArea
{
	public kairo.unity.type.Rect rect { get; private set; } = default;

	public Entity centerChip { get; private set; } = null;

	public Entity town { get; private set; } = null;

	public TownArea(ext.util.Rect rect, Entity centerChip, Entity town)
	{
	}

	public TownArea(kairo.unity.type.Rect rect, Entity centerChip, Entity town)
	{
	}
}
