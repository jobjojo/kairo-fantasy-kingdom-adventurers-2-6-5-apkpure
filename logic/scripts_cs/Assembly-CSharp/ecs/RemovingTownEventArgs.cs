using System;
using kairo.unity.ecs;

namespace ecs;

public class RemovingTownEventArgs : EventArgs
{
	public readonly Entity Town;

	public RemovingTownEventArgs(Entity town)
	{
	}
}
