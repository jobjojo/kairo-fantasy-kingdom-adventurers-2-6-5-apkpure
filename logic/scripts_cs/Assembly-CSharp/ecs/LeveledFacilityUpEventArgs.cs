using System;
using kairo.unity.ecs;

namespace ecs;

public class LeveledFacilityUpEventArgs : EventArgs
{
	public readonly Entity Entity;

	public LeveledFacilityUpEventArgs(Entity entity)
	{
	}
}
