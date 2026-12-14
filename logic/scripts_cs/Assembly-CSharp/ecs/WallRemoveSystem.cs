using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class WallRemoveSystem : BaseWallSystem
{
	public WallRemoveSystem(World world)
		: base(null)
	{
	}

	protected override void OnPlaceMapChips(List<Entity> entities)
	{
	}

	protected override void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private static void RemoveWall(Entity e, int dir)
	{
	}

	private static Entity GetAncestor(Entity child)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
