using System;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class StockSystem : BaseSystem, IInitSystem, ISystem, IDynamicDrawSystem, IDrawable
{
	[NotSerialized]
	private Subset subset_;

	public StockSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static void PushStock(Entity srcEntity, Entity dstEntity)
	{
	}

	public static Entity PopStock(Entity entity, int num, Func<int, Entity> clone)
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
