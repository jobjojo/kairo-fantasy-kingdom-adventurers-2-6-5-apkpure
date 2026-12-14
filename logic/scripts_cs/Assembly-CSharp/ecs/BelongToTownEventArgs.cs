using System;
using kairo.unity.ecs;

namespace ecs;

public class BelongToTownEventArgs : EventArgs
{
	public readonly Entity Facility;

	public readonly Entity Town;

	public BelongToTownEventArgs(Entity facility, Entity town)
	{
	}
}
