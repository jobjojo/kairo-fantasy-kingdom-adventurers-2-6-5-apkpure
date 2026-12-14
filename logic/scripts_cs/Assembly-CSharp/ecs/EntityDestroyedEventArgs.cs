using System;
using kairo.unity.ecs;

namespace ecs;

public class EntityDestroyedEventArgs : EventArgs
{
	public readonly Entity Entity;

	public EntityDestroyedEventArgs(Entity e)
	{
	}
}
