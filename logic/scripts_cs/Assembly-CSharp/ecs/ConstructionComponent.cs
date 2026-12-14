using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class ConstructionComponent : IComponent
{
	[Bytes(2, 4)]
	public int mapChipDataId;

	[Bytes(1, 4)]
	public int dir;

	public List<Vector2D<int>> range;

	public List<int> oldMapChipDataIds;

	public int passingFrame;

	public int endFrame;

	[Bytes(2, 4)]
	public int sebId;

	[Bytes(1, 4)]
	public int sebRes;

	[Bytes(2, 4)]
	public int sebFrame;

	[Bytes(1, 4)]
	public int sebLayer;

	[Bytes(1, 4)]
	public int overrideUnitWidth;

	[Bytes(1, 4)]
	public int overrideUnitHeight;

	public long workerId;

	[Bytes(2, 4)]
	public int parentXi;

	[Bytes(2, 4)]
	public int parentYi;

	public MapChipData data => null;

	public bool IsParent(Entity e)
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
