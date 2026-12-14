using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class TreasureComponent : IComponent
{
	[Bytes(2, 4)]
	public int dataId;

	public bool isOpenable;

	public Queue<TreasureData.TreasureResult> resultQueue;

	public TreasureData data => null;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
