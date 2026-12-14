using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class FenceRemoveSystem : BaseSystem, IInitSystem, ISystem
{
	[NotSerialized]
	private MapComponent map_;

	public FenceRemoveSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void RemoveWall(Entity e, int dir)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
