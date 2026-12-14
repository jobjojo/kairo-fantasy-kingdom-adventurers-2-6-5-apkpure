using System;
using kairo.unity.ecs;

namespace ecs;

public class DetachingOwnerFromLandEventArgs : EventArgs
{
	public readonly Entity Owner;

	public readonly Entity Land;

	public DetachingOwnerFromLandEventArgs(Entity owner, Entity land)
	{
	}
}
