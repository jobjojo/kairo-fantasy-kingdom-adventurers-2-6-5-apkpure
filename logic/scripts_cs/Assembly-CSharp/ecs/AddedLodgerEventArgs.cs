using System;
using kairo.unity.ecs;

namespace ecs;

public class AddedLodgerEventArgs : EventArgs
{
	public readonly Entity Lodger;

	public readonly Entity Land;

	public AddedLodgerEventArgs(Entity lodger, Entity land)
	{
	}
}
