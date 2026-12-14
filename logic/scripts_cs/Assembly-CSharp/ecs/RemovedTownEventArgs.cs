using System;

namespace ecs;

public class RemovedTownEventArgs : EventArgs
{
	public readonly int TonwId;

	public RemovedTownEventArgs(int townId)
	{
	}
}
