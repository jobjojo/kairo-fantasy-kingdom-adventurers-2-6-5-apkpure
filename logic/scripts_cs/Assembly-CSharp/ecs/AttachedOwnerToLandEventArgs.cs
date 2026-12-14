using System;
using kairo.unity.ecs;

namespace ecs;

public class AttachedOwnerToLandEventArgs : EventArgs
{
	public readonly Entity Owner;

	public readonly Entity Land;

	public AttachedOwnerToLandEventArgs(Entity owner, Entity land)
	{
	}
}
