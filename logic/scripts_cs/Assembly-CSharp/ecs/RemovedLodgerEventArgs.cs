using System;
using kairo.unity.ecs;

namespace ecs;

public class RemovedLodgerEventArgs : EventArgs
{
	public readonly Entity Lodger;

	public readonly Entity Land;

	public RemovedLodgerEventArgs(Entity lodger, Entity land)
	{
	}
}
