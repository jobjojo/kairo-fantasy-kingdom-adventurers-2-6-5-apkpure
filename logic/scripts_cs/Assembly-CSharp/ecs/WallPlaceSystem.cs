using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class WallPlaceSystem : BaseWallSystem
{
	public WallPlaceSystem(World world)
		: base(null)
	{
	}

	protected override void OnPlaceMapChips(List<Entity> entities)
	{
	}

	protected override void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	public static bool DestroyWall(Entity entity, int dir)
	{
		return false;
	}

	public static bool CheckChildHasWall(Entity entity, int dir)
	{
		return false;
	}

	public static Entity GetWall(Entity entity, int dir)
	{
		return null;
	}

	private void PlaceWalls(Entity e, int directions, int texId, int sebId)
	{
	}

	private Entity PlaceWall(Entity e, int dir, int texId, int sebId)
	{
		return null;
	}

	private Entity PlaceEntranceDoor(Entity e, int dir, int frame, int texId)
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
