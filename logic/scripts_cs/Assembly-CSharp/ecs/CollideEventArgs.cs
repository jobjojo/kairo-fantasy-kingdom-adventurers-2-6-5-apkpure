using System;
using kairo.unity.ecs;

namespace ecs;

public class CollideEventArgs : EventArgs
{
	public readonly Entity Entity1;

	public readonly Entity Entity2;

	public CollideEventArgs(Entity e1, Entity e2)
	{
	}
}
